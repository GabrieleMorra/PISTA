using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Drawing;
using System.Windows.Media;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Reflection;
using System.Security.Claims;

namespace PISTA
{
    public partial class Form_TO : Form
    {
        private void BuildAicraftData()
        {
            Form_Engine formEngine = new Form_Engine();

            AnalysisData.S             = double.Parse(inputS.Text);
            AnalysisData.M             = double.Parse(inputm.Text);
            AnalysisData.AR            = double.Parse(inputAR.Text);
            AnalysisData.MuRolling     = double.Parse(inputmu.Text);
            AnalysisData.RotationSpeed = double.Parse(inputVrotation.Text);
            AnalysisData.AlphaWing     = double.Parse(inputalpha.Text);
            AnalysisData.VlofVs        = double.Parse(inputVlofVs.Text);
        }   
        public Form_TO()
        {
            InitializeComponent();
            PerfoFunction.FormTakeOff = this;
        }

        public static (double T, double P, double rho, double mu, double a) ISA(double h, double ISAdev)
        {
            double R = 287.05;
            double g0 = 9.80665;
            double T0 = 288.15;
            double P0 = 101325;
            double mu0 = 1.7894e-5;
            double gamma = 1.4;
            double T, P, rho, mu, a;

            // Calcolo dei valori ISA
            if (h <= 11000) // Troposfera
            {
                T = T0 - 6.5e-3 * h + ISAdev;
                // Barometric formula: P = P0 * (T/T0)^(g0/(R*L))
                // T already includes ISAdev, so use it directly
                P = P0 * Math.Pow(T / T0, g0 / (R * 6.5e-3));
                rho = P / (R * T);
            }
            else // Stratosfera inferiore
            {
                T = 216.65 + ISAdev;
                // Pressure at tropopause using ISA standard temperature (without deviation)
                double T_tropopause_ISA = T0 - 6.5e-3 * 11000; // 216.65 K
                P = P0 * Math.Pow(T_tropopause_ISA / T0, g0 / (R * 6.5e-3)) * Math.Exp(-g0 * (h - 11000) / (R * T));
                rho = P / (R * T);
            }

            mu = mu0 * Math.Pow(T / T0, 3 / 2) * (T0 + 110) / (T + 110);
            a = Math.Sqrt(gamma * R * T);

            return (T, P, rho, mu, a);
        }

        public static double TAStoCAS(double TAS)
        {
            // The following routine accepts TAS in m, h in m and DISA in °C or K

            double rho0 = 1.225; // kg/m^3
            double p0 = 101325;  // Pa

            (_, double p, double rho, _, double a) = ISA(AnalysisData.H0, AnalysisData.DeltaISA);

            double delta = p / p0;
            double M = TAS / (a);

            double EAS = TAS * Math.Sqrt(rho / rho0);
            double CAS = EAS * (1.0 + 1.0 / 8.0 * (1.0 - delta) * M * M + 3.0 / 640.0 * (1.0 - 10.0 * delta + 9.0 * delta * delta) * Math.Pow(M, 4));

            return CAS;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radioOEI.Checked  = true;
            radioButton1.Checked = true;
            comboBox1.SelectedItem = "ft";
            //VarGlobal.CL_alpha_array = Utilities.ReadTable(Properties.Resources.CL_alpha);
            //VarGlobal.KTAS_T_array = Utilities.ReadTable(Properties.Resources.KTAS_T);
            InitializeArrays();
            inputh0.Text = "0";
            inputTOFL.Text = "0";
            inputdeltaISA.Text = "0";
            VarGlobal.rho = ISA(0, 0).Item3;
            inputVlofVs.Text = "1.1";
            comboBox2.Text = "ft";
            comboBox3.Text = "kts";
            comboBox4.Text = "kts";
            comboBox5.Text = "kts";
            comboBox6.Text = "m";
            comboBox7.Text = "ft";
            comboBox8.Text = "kts";
            comboBox9.Text = "ft";
            comboBox10.Text = "kts";
            comboBox11.Text = "kts";
            comboBox12.Text = "kts";
            VarGlobal.counter++;
            
        }

        private Bitmap Image1;
        
        public static void InitializeArrays()
        {
            HashSet<double> uniqueValues = new HashSet<double>();
            for (int i = 0; i < VarGlobal.CL_alpha_array.GetLength(0); i++)
            {
                uniqueValues.Add(VarGlobal.CL_alpha_array[i, 1]);
            }
            double[] uniqueArray = uniqueValues.ToArray();
            int[] counts = new int[3];
            for (int i = 0; i < VarGlobal.CL_alpha_array.GetLength(0); i++)
            {
                for (int j = 0; j < uniqueArray.Length; j++)
                {
                    if (VarGlobal.CL_alpha_array[i, 1] == uniqueArray[j]) counts[j]++;
                    
                }
            }
            if (counts.Length != 3) MessageBox.Show("Error: cruise/takeoff/landing values not given.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);


            //VarGlobal.alpha_cruise = new double[counts[0]];
            //VarGlobal.CL_cruise = new double[counts[0]];
            //for (int i = 1; i <= counts[0]; i++)
            //{
            //    VarGlobal.alpha_cruise[i - 1] = VarGlobal.CL_alpha_array[i - 1, 0];
            //    VarGlobal.CL_cruise[i - 1] = VarGlobal.CL_alpha_array[i - 1, 2] * AnalysisData.ClMaxCalib;
            //}
            //var (CL_max_cruise, idx_max_CL_cruise) = VarGlobal.CL_cruise.Select((n, i) => (n, i)).Max();
            //VarGlobal.idx_max_CL_cruise = idx_max_CL_cruise;
            //VarGlobal.CL_max_cruise = CL_max_cruise;

            //VarGlobal.alpha_takeoff = new double[counts[1]];
            //VarGlobal.CL_takeoff = new double[counts[1]];
            //for (int i = counts[0] + 1; i <= counts[1] + counts[0]; i++)
            //{
            //    VarGlobal.alpha_takeoff[i - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 0];
            //    VarGlobal.CL_takeoff[i - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 2] * AnalysisData.ClMaxCalib;
            //}
            //var (CL_max_takeoff, idx_max_CL_takeoff) = VarGlobal.CL_takeoff.Select((n, i) => (n, i)).Max();
            //VarGlobal.idx_max_CL_takeoff = idx_max_CL_takeoff;
            //VarGlobal.CL_max_takeoff = CL_max_takeoff;


            //VarGlobal.alpha_landing = new double[counts[2]];
            //VarGlobal.CL_landing = new double[counts[2]];
            //for (int i = counts[1] + counts[0] + 1; i <= counts[1] + counts[0] + counts[2]; i++)
            //{
            //    VarGlobal.alpha_landing[i - counts[1] - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 0];
            //    VarGlobal.CL_landing[i - counts[1] - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 2] * AnalysisData.ClMaxCalib;
            //}
            //var (CL_max_landing, idx_max_CL_landing) = VarGlobal.CL_landing.Select((n, i) => (n, i)).Max();
            //VarGlobal.idx_max_CL_landing = idx_max_CL_landing;
            //VarGlobal.CL_max_landing = CL_max_landing;



            //double[,] KTAS_T_array = Utilities.ReadTable(Properties.Resources.KTAS_T);
            //VarGlobal.KTAS = new double[KTAS_T_array.GetLength(0)];
            //VarGlobal.thrust = new double[KTAS_T_array.GetLength(0)];
            //for (int i = 1; i <= KTAS_T_array.GetLength(0); i++)
            //{
            //    VarGlobal.KTAS[i - 1] = KTAS_T_array[i - 1, 0];
            //    VarGlobal.thrust[i - 1] = KTAS_T_array[i - 1, 1];
            //}
            

            double[,] KTAS_mubreaking_array = Utilities.ReadTable(Properties.Resources.KTAS_mubreaking);
            for (int i = 1; i <= KTAS_mubreaking_array.GetLength(0); i++)
            {
                VarGlobal.KTAS_mubraking[i - 1] = KTAS_mubreaking_array[i - 1, 0];
                VarGlobal.mu_braking[i - 1] = KTAS_mubreaking_array[i - 1, 1];
            }

            //double[,] revT_array = Utilities.ReadTable(Properties.Resources.revT_failure);
            //for (int i = 1; i <= revT_array.GetLength(0); i++)
            //{
            //    VarGlobal.KTAS_revT[i - 1] = revT_array[i - 1, 0];
            //    VarGlobal.revT[i - 1] = revT_array[i - 1, 1];
            //}
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            //Check
            if (!double.TryParse(inputS.Text, out double temp) || temp < 0) { MessageBox.Show("Error: input wing surface not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputm.Text, out temp) || temp < 0 ) { MessageBox.Show("Error: input weight not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputAR.Text, out temp) || temp < 0) { MessageBox.Show("Error: input aspect ratio not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputalpha.Text, out _)) { MessageBox.Show("Error: input Alpha wing not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputVlofVs.Text, out double VlofVs) || VlofVs < 1) { MessageBox.Show("Error: input lift-off speed/stall speed ratio not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputTimeStep.Text, out double TimeStep) || TimeStep < 0) { MessageBox.Show("Error: input time step not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            BuildAicraftData();
            Utilities.ClearPerformanceData();

            AnalysisData.NeedDeckUpdate = true;
            AnalysisData.IsGroundEffectActive = checkBox2.Checked;
            AnalysisData.ThrustReverseActive = checkboxReverse.Checked;

            AnalysisData.VlofVs = VlofVs;
            AnalysisData.H0 = double.Parse(inputh0.Text);
            AnalysisData.DeltaISA = double.Parse(inputdeltaISA.Text);
            if (comboBox1.SelectedItem.ToString() == "ft") AnalysisData.H0 /= 3.281;

            VarGlobal.rho = ISA(AnalysisData.H0, AnalysisData.DeltaISA).Item3;
            
            double Vs = PerfoFunction.CalculateVs("takeoff");

            // Initial conditions
            double Alpha = AnalysisData.AlphaWing;
            double T0SingleEngine = Engine.T0_SingleEngine;
            int NEngines = Engine.NumberOfEngines;
            double Vr, Vx, sx;
            double RequiredTOFL;
            double V2, GammaEnd, ROC;

            // Check if aero is uploaded
            if (Aero.CLArray == null || Aero.AlphaArray == null)
            {
                Form_Aero formAero = new Form_Aero();
                formAero.UpdateCLalphaCurve();
            }
            
            
            switch (radioAEO.Checked)
            {
                case true:

                    switch (radioButton1.Checked)
                    {
                        // AEO: Calculate TOFL
                        case true:

                            double suppvar = BrakingData.CDincrement;
                            BrakingData.CDincrement = 0;

                            bool IsFeasibleAEO = PerfoFunction.IsTakeOffFeasible(NEngines * T0SingleEngine);
                            if (!IsFeasibleAEO) return;
                            
                            (sx, Vx, Alpha, Vr) = PerfoFunction.CalculateAEO(Alpha, NEngines * T0SingleEngine, TimeStep);

                            // Csi = (y[end] - y[end-1]) / (y_shouldbe - y[end-1])
                            int count = TimeHistory.AccelerationGoPerformance.SpeedX.Count;
                            double CsiCorr = (VlofVs * Vs - TimeHistory.AccelerationGoPerformance.SpeedX[count - 2]) / (TimeHistory.AccelerationGoPerformance.SpeedX[count - 1] - TimeHistory.AccelerationGoPerformance.SpeedX[count - 2]);
                            Utilities.CorrectLastStep("AccelerationGo", CsiCorr);

                            if (comboBox2.SelectedItem.ToString() == "m") outputgrdistance.Text = sx.ToString("F0");
                            else outputgrdistance.Text = (sx * 3.281).ToString("F0");

                            if (comboBox4.SelectedItem.ToString() == "m/s") outputV.Text = TAStoCAS(Vx).ToString("F2");
                            else outputV.Text = (TAStoCAS(Vx) * 1.944).ToString("F2");

                            outputAoA.Text = Alpha.ToString("F2");

                            if (comboBox3.SelectedItem.ToString() == "m/s") outputVr.Text = TAStoCAS(Vr).ToString("F2");
                            else outputVr.Text = (TAStoCAS(Vr) * 1.944).ToString("F2");

                            (sx, ROC, _, V2, GammaEnd) = PerfoFunction.CalculateAirborne(sx, Vx);

                            count = TimeHistory.AirbornePerformance.Time.Count;

                            outputgamma.Text = (GammaEnd*180/Math.PI).ToString("F2");
                            outputROC.Text = (ROC*196.85).ToString("F2");

                            if (comboBox8.SelectedItem.ToString() == "m/s") outputV2.Text = TAStoCAS(V2).ToString("F2");
                            else outputV2.Text = (TAStoCAS(V2) * 1.944).ToString("F2");
                            
                            if (comboBox9.SelectedItem.ToString() == "m") output50ftdistance.Text = (TimeHistory.AirbornePerformance.DistanceX[count - 1]).ToString("F0");
                            else output50ftdistance.Text = ((TimeHistory.AirbornePerformance.DistanceX[count - 1]) * 3.281).ToString("F0");
                            
                            outputreqT.Text = "";
                            BrakingData.CDincrement = suppvar;

                            //AddResultAccGo(sender, e);
                            GC.Collect();

                            break; 

                        // AEO: Calculate thrust
                        case false: 
                            if (!int.TryParse(inputNenginesTcalc.Text, out NEngines) || NEngines == 0) { MessageBox.Show("Error: input number of engines not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

                            suppvar = BrakingData.CDincrement;
                            BrakingData.CDincrement = 0;

                            if (comboBox7.SelectedItem.ToString() == "ft") RequiredTOFL = double.Parse(inputTOFL.Text) / 3.281;
                            else RequiredTOFL = double.Parse(inputTOFL.Text);

                            if (RequiredTOFL < 240 || RequiredTOFL > 5000)
                            {
                                MessageBox.Show("Error: TOFL out of range. Please insert a more reasonable value.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                throw new ArgumentException("Error: TOFL out of range");
                            }

                            Vs = PerfoFunction.CalculateVs("takeoff");

                            Cursor = System.Windows.Forms.Cursors.WaitCursor;
                            double requiredT = PerfoFunction.CalculateRequiredThrust(RequiredTOFL);
                            Cursor = System.Windows.Forms.Cursors.Default;

                            PerfoFunction.CalculateAEO(Alpha, NEngines * requiredT, TimeStep);

                            outputreqT.Text = requiredT.ToString("F0");
                            outputgrdistance.Text = "";
                            outputV.Text = "";
                            outputAoA.Text = "";
                            outputVr.Text = "";
                            outputV2.Text = "";
                            output50ftdistance.Text = "";
                            outputgamma.Text = "";
                            outputROC.Text = "";

                            BrakingData.CDincrement = suppvar;

                            break;
                    }
                    break;
                
                // OEI
                case false: 

                    Cursor = System.Windows.Forms.Cursors.WaitCursor;

                    Vs = PerfoFunction.CalculateVs("takeoff");

                    List<double> DistanceTakeoffOEI = new List<double>();
                    List<double> DistanceBrakingOEI = new List<double>();
                    List<double> CFLfunction = new List<double>();
                    List<double> V = new List<double>();

                    double TotalThrust = NEngines * T0SingleEngine * Form_Engine.Get_T_T0_T0N(0);
                    double ThrustOEI = (100 + BrakingData.ThrustIncrementOEI) / 100 * (NEngines - 1) * TotalThrust / NEngines;
                    bool IsFeasibleOEI = PerfoFunction.IsTakeOffFeasible(ThrustOEI);
                    if (!IsFeasibleOEI) { Cursor = System.Windows.Forms.Cursors.Default; return; }

                    Vr = PerfoFunction.CalculateVr(ThrustOEI);

                    double Sign = 100, Vfail = 0;
                    int i = 0;
                    while (Sign > -50)
                    {
                        DistanceTakeoffOEI.Add(PerfoFunction.CalculateDecolloOEI(Vr, Vfail, Alpha, NEngines * T0SingleEngine, TimeStep).sx);
                        DistanceBrakingOEI.Add(PerfoFunction.CalculateFrenataOEI(Vr, Vfail, Alpha, NEngines * T0SingleEngine, TimeStep));
                        CFLfunction.Add(DistanceTakeoffOEI[i] - DistanceBrakingOEI[i]);
                        Sign = CFLfunction[i];
                        V.Add(Vfail);
                        Vfail += 1 /1.944;
                        i++;
                        Utilities.ClearPerformanceData();
                    }
                    
                    double[] DistanceTakeoffOEIArray = DistanceTakeoffOEI.ToArray();
                    double[] DistanceBrakingOEIArray = DistanceBrakingOEI.ToArray();
                    double[] CFLfunctionArray = CFLfunction.ToArray();
                    double[] VArray = V.ToArray();

                    double V1 = MathMethods.FindZero(VArray, CFLfunctionArray, 1E-3);
                    double CFL = MathMethods.Interp1(VArray, DistanceBrakingOEIArray, V1);

                    PerfoFunction.CalculateFrenataOEI(Vr, V1, Alpha, NEngines * T0SingleEngine, TimeStep);
                    (_,double ax) = PerfoFunction.CalculateDecolloOEI(Vr, V1, Alpha, NEngines * T0SingleEngine, TimeStep);

                    // Csi = (y[end] - y[end-1]) / (y_shouldbe - y[end-1])
                    int N = TimeHistory.AccelerationGoPerformance.SpeedX.Count;
                    double Csi = (VlofVs * Vs - TimeHistory.AccelerationGoPerformance.SpeedX[N - 2]) / (TimeHistory.AccelerationGoPerformance.SpeedX[N - 1] - TimeHistory.AccelerationGoPerformance.SpeedX[N - 2]);
                    Utilities.CorrectLastStep("AccelerationGo", Csi);

                    // Csi = (y[end] - y[end-1]) / (y_shouldbe - y[end-1])  
                    N = TimeHistory.AccelerationStopPerformance.SpeedX.Count;
                    Csi = (0 - TimeHistory.AccelerationStopPerformance.SpeedX[N - 2]) / (TimeHistory.AccelerationStopPerformance.SpeedX[N - 1] - TimeHistory.AccelerationStopPerformance.SpeedX[N - 2]);
                    Utilities.CorrectLastStep("AccelerationStop", Csi);

                    Image1 = Utilities.PlotCFL(VArray, DistanceTakeoffOEIArray, DistanceBrakingOEIArray, pictureBox1);
                    pictureBox1.Image = Image1;

                    if (comboBox6.SelectedItem.ToString() == "m") outputCFL.Text = CFL.ToString("F0");
                    else outputCFL.Text = (CFL * 3.281).ToString("F0");

                    if (comboBox5.SelectedItem.ToString() == "m/s") outputV1.Text = (TAStoCAS(V1)).ToString("F2");
                    else outputV1.Text = (TAStoCAS(V1) * 1.944).ToString("F2");

                    if (comboBox12.SelectedItem.ToString() == "m/s") outVs.Text = (TAStoCAS(Vs)).ToString("F2");
                    else outVs.Text = (TAStoCAS(Vs) * 1.944).ToString("F2");

                    button2.Visible = true;
                    button3.Visible = true;


                    double VlofOEI = AnalysisData.VlofVs * Vs;

                    if (comboBox10.SelectedItem.ToString() == "m/s") outputVrOEI.Text = TAStoCAS(Vr).ToString("F2");
                    else outputVrOEI.Text = (TAStoCAS(Vr) * 1.944).ToString("F2");

                    if (comboBox11.SelectedItem.ToString() == "m/s") outputVlofOEI.Text = (TAStoCAS(VlofOEI)).ToString("F2");
                    else outputVlofOEI.Text = (TAStoCAS(VlofOEI) * 1.944).ToString("F2");

                    double SecondGradient;
                    if (ax < 0)
                    {
                        outGradient.Text = "N/A";
                        MessageBox.Show("Negative gradient at lift off. Thrust is lower than drag.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        (_, SecondGradient, _, _, _) = PerfoFunction.CalculateAirborneOEI(VlofOEI, NEngines * T0SingleEngine);
                        outGradient.Text = (SecondGradient).ToString("F2");
                    }

                    //AddResultAccGo(sender, e);
                    
                    GC.Collect();
                    Cursor = System.Windows.Forms.Cursors.Default;

                    break;
            }

            AddResult();
        }
        
        private void radioAEO_CheckedChanged(object sender, EventArgs e)
        {
            radioButton2.Text = "TOFL to thrust";
            radioButton1.Text = "Thrust to TOFL";
            tabControl1.SelectedIndex = 0;
            panel11.Visible = true;
            buttoneditOEI.Visible = false;  
        }
        private void radioOEI_CheckedChanged(object sender, EventArgs e)
        {
            radioButton2.Text = "CFL to thrust";
            radioButton1.Text = "Thrust to CFL";
            tabControl1.SelectedIndex = 1;
            panel11.Visible = false;

            if (radioOEI.Checked && !VarGlobal.input_data)
            {
                buttoneditOEI.Visible = true;
            }
            if (VarGlobal.input_data)
            {
                buttoneditOEI.Visible = true;
            }
            
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (AnalysisData.IsGroundEffectActive && !VarGlobal.input_data)
            {
                Form_Ground form2 = new Form_Ground();
                form2.ShowDialog();
                buttoneditground.Visible = true;
            }
            else buttoneditground.Visible = false;
            if (VarGlobal.input_data)
            {
                buttoneditground.Visible = true;
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void OpenImage_Click(object sender, EventArgs e)
        {
            Form formImmagine = new Form();
            PictureBox pictureBox = new PictureBox
            {
                Image = Image1,
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            formImmagine.Controls.Add(pictureBox);
            formImmagine.StartPosition = FormStartPosition.CenterScreen;
            Screen screen = Screen.PrimaryScreen;
            int width = screen.Bounds.Width;
            int height = screen.Bounds.Height;
            formImmagine.Size = new Size( (int)Math.Round(width*0.97), (int)Math.Round(height * 0.93));
            formImmagine.Icon = this.Icon;

            formImmagine.Show();
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                radioButton2.Checked = false;
            }
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                radioButton1.Checked = false;
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG Image|*.png";
            saveFileDialog.Title = "Salva immagine";
            saveFileDialog.FileName = "CFL Plot.png";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                Image1.Save(saveFileDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }        
        private void inputS_TextChanged(object sender, EventArgs e)
        {
            AnalysisData.S = double.Parse(inputS.Text);
        }
        private void inputdeltaISA_TextChanged(object sender, EventArgs e)
        {

        }
        private void inputh0_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void button10_Click(object sender, EventArgs e)
        {
            Form_Ground form2 = new Form_Ground();
            form2.ShowDialog();
            buttoneditground.Visible = true;
        }
        private string currentUnit_grd = "ft";
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newdistance;
            if (outputgrdistance.Text == "" || comboBox2.Text == currentUnit_grd) { }
            else
            {
                switch (comboBox2.Text)
                {
                    case "m":
                        newdistance = double.Parse(outputgrdistance.Text) / 3.281;
                        outputgrdistance.Text = newdistance.ToString("F0");
                        break;
                    case "ft":
                        newdistance = double.Parse(outputgrdistance.Text) * 3.281;
                        outputgrdistance.Text = newdistance.ToString("F0");
                        break;
                }
                currentUnit_grd = comboBox2.Text; // Aggiorna l'unità corrente
            }
        }
        private string currentUnit_Vrot = "kts";
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newspeed;
            if (outputVr.Text == "" || comboBox3.Text == currentUnit_Vrot) { }
            else
            {
                switch (comboBox3.Text)
                {
                    case "m/s":
                        newspeed = double.Parse(outputVr.Text) / 1.944;
                        outputVr.Text = newspeed.ToString("F2");
                        break;
                    case "kts":
                        newspeed = double.Parse(outputVr.Text) * 1.944;
                        outputVr.Text = newspeed.ToString("F2");
                        break;
                }
                currentUnit_Vrot = comboBox3.Text; // Aggiorna l'unità corrente
            }
        }

        private string currentUnit_Vlof = "kts";
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newspeed;
            if (outputV.Text == "" || comboBox4.Text == currentUnit_Vlof) { }
            else
            {
                switch (comboBox4.Text)
                {
                    case "m/s":
                        newspeed = double.Parse(outputV.Text) / 1.944;
                        outputV.Text = newspeed.ToString("F2");
                        break;
                    case "kts":
                        newspeed = double.Parse(outputV.Text) * 1.944;
                        outputV.Text = newspeed.ToString("F2");
                        break;
                }
                currentUnit_Vlof = comboBox4.Text;
            }
        }

        private string currentUnit_V1 = "kts";
        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newspeed;
            if (outputV1.Text == "" || comboBox5.Text == currentUnit_V1) { }
            else
            {
                switch (comboBox5.Text)
                {
                    case "m/s":
                        newspeed = double.Parse(outputV1.Text) / 1.944;
                        outputV1.Text = newspeed.ToString("F2");
                        break;
                    case "kts":
                        newspeed = double.Parse(outputV1.Text) * 1.944;
                        outputV1.Text = newspeed.ToString("F2");
                        break;
                }
                currentUnit_V1 = comboBox5.Text;
            }
        }

        private string currentUnit_OEIdist = "ft";
        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newdistance;
            if (outputCFL.Text == "" || comboBox6.Text == currentUnit_OEIdist) { }
            else
            {
                switch (comboBox6.Text)
                {
                    case "m":
                        newdistance = double.Parse(outputCFL.Text) / 3.281;
                        outputCFL.Text = newdistance.ToString("F0");
                        break;
                    case "ft":
                        newdistance = double.Parse(outputCFL.Text) * 3.281;
                        outputCFL.Text = newdistance.ToString("F0");
                        break;
                }
                currentUnit_OEIdist = comboBox6.Text; // Aggiorna l'unità corrente
            }
        }
        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private string currentUnit_V2 = "kts";
        private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newspeed;
            if (outputV2.Text == "" || comboBox8.Text == currentUnit_V2) { }
            else
            {
                switch (comboBox8.Text)
                {
                    case "m/s":
                        newspeed = double.Parse(outputV2.Text) / 1.944;
                        outputV2.Text = newspeed.ToString("F2");
                        break;
                    case "kts":
                        newspeed = double.Parse(outputV2.Text) * 1.944;
                        outputV2.Text = newspeed.ToString("F2");
                        break;
                }
                currentUnit_V2 = comboBox8.Text;
            }
        }
        private string currentUnit_50ftdistance = "ft";
        private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newdistance;
            if (output50ftdistance.Text == "" || comboBox9.Text == currentUnit_50ftdistance) { }
            else
            {
                switch (comboBox9.Text)
                {
                    case "m":
                        newdistance = double.Parse(output50ftdistance.Text) / 3.281;
                        output50ftdistance.Text = newdistance.ToString("F0");
                        break;
                    case "ft":
                        newdistance = double.Parse(output50ftdistance.Text) * 3.281;
                        output50ftdistance.Text = newdistance.ToString("F0");
                        break;
                }
                currentUnit_50ftdistance = comboBox9.Text; // Aggiorna l'unità corrente
            }
        }

        private void buttoneditOEI_Click(object sender, EventArgs e)
        {
            
            Form_OEI form = new Form_OEI();
            form.ShowDialog();
        }

        public void inputFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Crea una finestra di dialogo per la selezione del file
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "txt files (*.txt)|*.txt";
            saveFileDialog.FilterIndex = 2;
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Ottieni il percorso del file selezionato dall'utente
                string path = saveFileDialog.FileName;

                Utilities.WriteInputFileTakeOff(path);
            }
        }

        private void inputFileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "txt files (*.txt)|*.txt";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Ottieni il percorso del file selezionato dall'utente
                string path = openFileDialog.FileName;

                Utilities.ReadInputFileTakeOff(path, this);
            }

            (_, _, double rho, _, _) = ISA(double.Parse(inputh0.Text), double.Parse(inputdeltaISA.Text));
            VarGlobal.rho = rho;
            VarGlobal.input_data = true;
        }

        private void nuovoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void runToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1.PerformClick();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "txt files (*.txt)|*.txt";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Ottieni il percorso del file selezionato dall'utente
                string path = openFileDialog.FileName;

                Utilities.ReadInputFileTakeOff(path,this);
            }

            (_, _, double rho, _, _) = ISA(double.Parse(inputh0.Text), double.Parse(inputdeltaISA.Text));
            VarGlobal.rho = rho;
            VarGlobal.input_data = true;
            AnalysisData.IsGroundEffectActive = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Cursor = System.Windows.Forms.Cursors.WaitCursor;

            if (radioAEO.Checked)
            {
                GenerateOpenHtmlAccelerationAEO();
            }
            else
            {
                GenerateOpenHtmlAccelerationGo();
                GenerateOpenHtmlAccelerationStop();
            }

            Cursor = System.Windows.Forms.Cursors.Default;
        }

        public void AddResult()
        {
            dataGridView1.Rows.Clear();
            dataGridView2.Rows.Clear();

            dataGridView2.ColumnCount = 11;
            dataGridView2.Columns[0].HeaderText = "Time [s]";
            dataGridView2.Columns[1].HeaderText = "Ground Distance [m]";
            dataGridView2.Columns[2].HeaderText = "Speed [kCAS]";
            dataGridView2.Columns[3].HeaderText = "g acceleration";
            dataGridView2.Columns[4].HeaderText = "Total Thrust [N]";
            dataGridView2.Columns[5].HeaderText = "Braking Force [N]";
            dataGridView2.Columns[6].HeaderText = "Lift [N]";
            dataGridView2.Columns[7].HeaderText = "Drag [N]";
            dataGridView2.Columns[8].HeaderText = "CL";
            dataGridView2.Columns[9].HeaderText = "CD";
            dataGridView2.Columns[10].HeaderText = "Eff";

            
            dataGridView1.ColumnCount = 14;
            dataGridView1.Columns[0].HeaderText = "Time [s]";
            dataGridView1.Columns[1].HeaderText = "Ground Distance [m]";
            dataGridView1.Columns[2].HeaderText = "Speed [kCAS]";
            dataGridView1.Columns[3].HeaderText = "g acceleration";
            dataGridView1.Columns[4].HeaderText = "Total Thrust [N]";
            dataGridView1.Columns[5].HeaderText = "Lift [N]";
            dataGridView1.Columns[6].HeaderText = "Drag [N]";
            dataGridView1.Columns[7].HeaderText = "CL";
            dataGridView1.Columns[8].HeaderText = "CD";
            dataGridView1.Columns[9].HeaderText = "Eff";
            dataGridView1.Columns[10].HeaderText = "Altitude [m]";
            dataGridView1.Columns[11].HeaderText = "Vertical Speed [kCAS]";
            dataGridView1.Columns[12].HeaderText = "Ramp Angle [°]";
            dataGridView1.Columns[13].HeaderText = "Climb-Out Gradient [%]";

            List<DataGridViewRow> rows1 = new List<DataGridViewRow>();
            for (int i = 0; i < TimeHistory.AccelerationGoPerformance.Time.Count; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridView1);

                row.Cells[0].Value = TimeHistory.AccelerationGoPerformance.Time[i].ToString("F3");
                row.Cells[1].Value = (TimeHistory.AccelerationGoPerformance.DistanceX[i]).ToString("F0");
                row.Cells[2].Value = (Form_TO.TAStoCAS(TimeHistory.AccelerationGoPerformance.SpeedX[i]) * 1.944).ToString("F2");
                row.Cells[3].Value = (TimeHistory.AccelerationGoPerformance.AccelerationX[i] / 9.81).ToString("F2");
                row.Cells[4].Value = TimeHistory.AccelerationGoPerformance.Thrust[i].ToString("F0");
                row.Cells[5].Value = TimeHistory.AccelerationGoPerformance.Lift[i].ToString("F0");
                row.Cells[6].Value = TimeHistory.AccelerationGoPerformance.Drag[i].ToString("F0");
                row.Cells[7].Value = TimeHistory.AccelerationGoPerformance.CL[i].ToString("F4");
                row.Cells[8].Value = TimeHistory.AccelerationGoPerformance.CD[i].ToString("F4");
                row.Cells[9].Value = TimeHistory.AccelerationGoPerformance.Efficiency[i].ToString("F2");
                row.Cells[10].Value = "0.00";
                row.Cells[11].Value = "0.00";
                row.Cells[12].Value = "0.00";
                row.Cells[13].Value = "0.00";

                rows1.Add(row);
            }
            dataGridView1.Rows.AddRange(rows1.ToArray());

            List<DataGridViewRow> rows1Ab = new List<DataGridViewRow>();
            for (int i = 0; i < TimeHistory.AirbornePerformance.Time.Count; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridView1);

                row.Cells[0].Value = TimeHistory.AirbornePerformance.Time[i].ToString("F3");
                row.Cells[1].Value = (TimeHistory.AirbornePerformance.DistanceX[i]).ToString("F0");
                row.Cells[2].Value = (Form_TO.TAStoCAS(TimeHistory.AirbornePerformance.SpeedX[i]) * 1.944).ToString("F2");
                row.Cells[3].Value = (TimeHistory.AccelerationGoPerformance.AccelerationX[i] / 9.81).ToString("F2");
                row.Cells[4].Value = TimeHistory.AirbornePerformance.Thrust[i].ToString("F0");
                row.Cells[5].Value = TimeHistory.AirbornePerformance.Lift[i].ToString("F0");
                row.Cells[6].Value = TimeHistory.AirbornePerformance.Drag[i].ToString("F0");
                row.Cells[7].Value = TimeHistory.AirbornePerformance.CL[i].ToString("F4");
                row.Cells[8].Value = TimeHistory.AirbornePerformance.CD[i].ToString("F4");
                row.Cells[9].Value = TimeHistory.AirbornePerformance.Efficiency[i].ToString("F2");
                row.Cells[10].Value = TimeHistory.AirbornePerformance.DistanceY[i].ToString("F2");
                row.Cells[11].Value = (Form_TO.TAStoCAS(TimeHistory.AirbornePerformance.SpeedY[i]) * 1.944).ToString("F2");
                row.Cells[12].Value = (TimeHistory.AirbornePerformance.RampAngle[i] * 180 / Math.PI).ToString("F2");
                row.Cells[13].Value = TimeHistory.AirbornePerformance.Gradient[i].ToString("F2");

                rows1Ab.Add(row);
            }
            dataGridView1.Rows.AddRange(rows1Ab.ToArray());

            List<DataGridViewRow> rows2 = new List<DataGridViewRow>();
            for (int i = 0; i < TimeHistory.AccelerationStopPerformance.Time.Count; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridView2);

                row.Cells[0].Value = TimeHistory.AccelerationStopPerformance.Time[i].ToString("F3");
                row.Cells[1].Value = (TimeHistory.AccelerationStopPerformance.DistanceX[i]).ToString("F0");
                row.Cells[2].Value = (Form_TO.TAStoCAS(TimeHistory.AccelerationStopPerformance.SpeedX[i]) * 1.944).ToString("F2");
                row.Cells[3].Value = (TimeHistory.AccelerationStopPerformance.AccelerationX[i] / 9.81).ToString("F2");
                row.Cells[4].Value = TimeHistory.AccelerationStopPerformance.Thrust[i].ToString("F0");
                row.Cells[5].Value = TimeHistory.AccelerationStopPerformance.Brake[i].ToString("F0");
                row.Cells[6].Value = TimeHistory.AccelerationStopPerformance.Lift[i].ToString("F0");
                row.Cells[7].Value = TimeHistory.AccelerationStopPerformance.Drag[i].ToString("F0");
                row.Cells[8].Value = TimeHistory.AccelerationStopPerformance.CL[i].ToString("F4");
                row.Cells[9].Value = TimeHistory.AccelerationStopPerformance.CD[i].ToString("F4");
                row.Cells[10].Value = TimeHistory.AccelerationStopPerformance.Efficiency[i].ToString("F2");

                rows2.Add(row);
            }
            dataGridView2.Rows.AddRange(rows2.ToArray());
        }

        public void GenerateOpenHtmlAccelerationAEO()
        {
            string folderPath = Path.Combine(Path.GetTempPath(), "PISTA");
            Directory.CreateDirectory(folderPath);
            string filePath = Path.Combine(folderPath, "Output_CFL.html");

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("<!DOCTYPE html>");
                sw.WriteLine("<html lang=\"en\">");
                sw.WriteLine("<head>");
                sw.WriteLine("<meta charset=\"UTF-8\">");
                sw.WriteLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
                sw.WriteLine("<title>Pista Analysis Report</title>");
                sw.WriteLine("<style>");
                sw.WriteLine("table { width: 100%; border-collapse: collapse; }");
                sw.WriteLine("th, td { border: 1px solid black; padding: 8px; text-align: left; }");
                sw.WriteLine("th { background-color: #f2f2f2; }");
                sw.WriteLine("</style>");
                sw.WriteLine("</head>");
                sw.WriteLine("<h2>Pista Analysis. CFL performances</h2>");
                sw.WriteLine("<p>Generated on: " + DateTime.Now.ToString() + "</p>");

                sw.WriteLine("<table>");
                sw.WriteLine("<tr>");
                sw.WriteLine(
                    "<th>" + dataGridView1.Columns[0].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[1].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[2].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[3].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[4].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[5].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[6].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[7].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[8].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[9].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[10].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[11].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[12].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[13].HeaderText + "</th>"
                             );
                sw.WriteLine("</tr>");

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    sw.WriteLine("<tr>");
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        sw.WriteLine("<td>" + dataGridView1.Rows[i].Cells[j].Value?.ToString() + "</td>");
                    }
                    sw.WriteLine("</tr>");
                }

                sw.WriteLine("</table>");
                sw.WriteLine("</body>");
                sw.WriteLine("</html>");
            }

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }
        public void GenerateOpenHtmlAccelerationGo()
        {
            string folderPath = Path.Combine(Path.GetTempPath(), "PISTA");
            Directory.CreateDirectory(folderPath);
            string filePath = Path.Combine(folderPath, "Output_CFL_AccelerationGo.html");

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("<!DOCTYPE html>");
                sw.WriteLine("<html lang=\"en\">");
                sw.WriteLine("<head>");
                sw.WriteLine("<meta charset=\"UTF-8\">");
                sw.WriteLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
                sw.WriteLine("<title>Pista Analysis Report</title>");
                sw.WriteLine("<style>");
                sw.WriteLine("table { width: 100%; border-collapse: collapse; }");
                sw.WriteLine("th, td { border: 1px solid black; padding: 8px; text-align: left; }");
                sw.WriteLine("th { background-color: #f2f2f2; }");
                sw.WriteLine("</style>");
                sw.WriteLine("</head>");
                sw.WriteLine("<h2>Pista Analysis. CFL performances Acceleration-Go</h2>");
                sw.WriteLine("<p>Generated on: " + DateTime.Now.ToString() + "</p>");

                sw.WriteLine("<table>");
                sw.WriteLine("<tr>");
                sw.WriteLine(
                    "<th>" + dataGridView1.Columns[0].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[1].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[2].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[3].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[4].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[5].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[6].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[7].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[8].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[9].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[10].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[11].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[12].HeaderText + "</th>" +
                    "<th>" + dataGridView1.Columns[13].HeaderText + "</th>"
                             );
                sw.WriteLine("</tr>");

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    sw.WriteLine("<tr>");
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        sw.WriteLine("<td>" + dataGridView1.Rows[i].Cells[j].Value?.ToString() + "</td>");
                    }
                    sw.WriteLine("</tr>");
                }

                sw.WriteLine("</table>");
                sw.WriteLine("</body>");
                sw.WriteLine("</html>");
            }

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }
        public void GenerateOpenHtmlAccelerationStop()
        {
            string folderPath = Path.Combine(Path.GetTempPath(), "PISTA");
            Directory.CreateDirectory(folderPath);
            string filePath = Path.Combine(folderPath, "Output_CFL_AccelerationStop.html");

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("<!DOCTYPE html>");
                sw.WriteLine("<html lang=\"en\">");
                sw.WriteLine("<head>");
                sw.WriteLine("<meta charset=\"UTF-8\">");
                sw.WriteLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
                sw.WriteLine("<title>Pista Analysis Report</title>");
                sw.WriteLine("<style>");
                sw.WriteLine("table { width: 100%; border-collapse: collapse; }");
                sw.WriteLine("th, td { border: 1px solid black; padding: 8px; text-align: left; }");
                sw.WriteLine("th { background-color: #f2f2f2; }");
                sw.WriteLine("</style>");
                sw.WriteLine("</head>");
                sw.WriteLine("<body>");
                sw.WriteLine("<h2>Pista Analysis. CFL performances Acceleration-Stop</h2>");
                sw.WriteLine("<p>Generated on: " + DateTime.Now.ToString() + "</p>");

                sw.WriteLine("<table>");
                sw.WriteLine("<tr>");
                sw.WriteLine(
                    "<th>" + dataGridView2.Columns[0].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[1].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[2].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[3].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[4].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[5].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[6].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[7].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[8].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[9].HeaderText + "</th>" +
                    "<th>" + dataGridView2.Columns[10].HeaderText + "</th>"
                             );
                sw.WriteLine("</tr>");

                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    sw.WriteLine("<tr>");
                    for (int j = 0; j < dataGridView2.Columns.Count; j++)
                    {
                        sw.WriteLine("<td>" + dataGridView2.Rows[i].Cells[j].Value?.ToString() + "</td>");
                    }
                    sw.WriteLine("</tr>");
                }

                sw.WriteLine("</table>");
                sw.WriteLine("</body>");
                sw.WriteLine("</html>");
            }

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }

        private string currentUnit_VrOEI = "kts";
        private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newspeed;
            if (outputVrOEI.Text == "" || comboBox10.Text == currentUnit_VrOEI) { }
            else
            {
                switch (comboBox10.Text)
                {
                    case "m/s":
                        newspeed = double.Parse(outputVrOEI.Text) / 1.944;
                        outputVrOEI.Text = newspeed.ToString("F2");
                        break;
                    case "kts":
                        newspeed = double.Parse(outputVrOEI.Text) * 1.944;
                        outputVrOEI.Text = newspeed.ToString("F2");
                        break;
                }
                currentUnit_VrOEI = comboBox10.Text;
            }
        }

        private string currentUnit_VlofOEI = "kts";
        private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
        {
            double newspeed;
            if (outputVlofOEI.Text == "" || comboBox11.Text == currentUnit_VlofOEI) { }
            else
            {
                switch (comboBox11.Text)
                {
                    case "m/s":
                        newspeed = double.Parse(outputVlofOEI.Text) / 1.944;
                        outputVlofOEI.Text = newspeed.ToString("F2");
                        break;
                    case "kts":
                        newspeed = double.Parse(outputVlofOEI.Text) * 1.944;
                        outputVlofOEI.Text = newspeed.ToString("F2");
                        break;
                }
                currentUnit_VlofOEI = comboBox11.Text;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            inputFileToolStripMenuItem1_Click(sender, e);
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            inputFileToolStripMenuItem_Click(sender, e);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenImage_Click(sender, e);
        }

        private void EngineForm_Click(object sender, EventArgs e)
        {
            Form_Engine form = new Form_Engine();
            form.ShowDialog();
        }

        private void AeroForm_Click(object sender, EventArgs e)
        {
            Form_Aero form = new Form_Aero();
            form.ShowDialog();
        }

        private void esciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void goToLandingPerformanceSoftwareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Dispose();
            Form_LG form = new Form_LG();
            form.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dataGridView1.SelectAll();
            dataGridView1.SelectAll();
            if (dataGridView1.GetCellCount(DataGridViewElementStates.Selected) > 0)
            {
                DataObject data = dataGridView1.GetClipboardContent();
                string dataText = data.GetText();
                DataObject newData = new DataObject();
                newData.SetText(dataText);
                Clipboard.SetDataObject(newData);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView2.SelectAll();
            dataGridView2.SelectAll();
            if (dataGridView2.GetCellCount(DataGridViewElementStates.Selected) > 0)
            {
                DataObject data = dataGridView2.GetClipboardContent();
                string dataText = data.GetText();
                DataObject newData = new DataObject();
                newData.SetText(dataText);
                Clipboard.SetDataObject(newData);
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            button5_Click(sender, e);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            button6_Click(sender, e);
        }
    }
}
