using MathNet.Numerics.Distributions;
using Microsoft.VisualBasic.PowerPacks;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PISTA
{
    public partial class Form_LG : Form
    {
        private void BuildAicraftData()
        {
            Form_Engine formEngine = new Form_Engine();

            AnalysisData.S = double.Parse(inputS.Text);
            AnalysisData.M = double.Parse(inputm.Text);
            AnalysisData.AR = double.Parse(inputAR.Text);
            AnalysisData.MuRolling = double.Parse(inputmurolling.Text);
            AnalysisData.AlphaWing = double.Parse(inputalpha.Text);
        }
        public Form_LG()
        {
            InitializeComponent();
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
                P = P0 * Math.Pow((T - ISAdev) / T0, g0 / (R * 6.5e-3));
                rho = P / (R * T);
            }
            else // Stratosfera inferiore
            {
                T = 216.65 + ISAdev;
                P = P0 * Math.Pow((T - ISAdev) / T0, g0 / (R * 6.5e-3)) * Math.Exp(-g0 * (h - 11000) / (R * T));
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
        private void Form_LG_Load(object sender, EventArgs e)
        {
            
            VarGlobal.CL_alpha_array = Utilities.ReadTable(Properties.Resources.CL_alpha);
            VarGlobal.KTAS_T_array = Utilities.ReadTable(Properties.Resources.KTAS_T);
            InitializeArrays();
            inputh0.Text = "0";
            inputdeltaISA.Text = "0";
            VarGlobal.rho = ISA(0, 0).Item3;
            comboBox0.SelectedItem = "m";
            comboBox1.SelectedItem = "kts";
            comboBox2.SelectedItem = "m";
            comboBox3.SelectedItem = "m";
            comboBox4.SelectedItem = "ft/s";
            comboBox5.SelectedItem = "m";
            comboBox6.SelectedItem = "m";
            comboBox7.SelectedItem = "kgf";
            comboBox8.SelectedItem = "m";
            //comboBox9.SelectedItem = "m";

            outputVs.Tag = "kts";
            outputGlideDistance.Tag = "m";
            outputFlareDistance.Tag = "m";
            outputVtd.Tag = "ft/s";
            outputRollDistance.Tag = "m";
            outputTotalDistance.Tag = "m";
            outputTapp.Tag = "kgf";
            //outputCalibratedDistance.Tag = "m";

            VarGlobal.counter++;
        }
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


            VarGlobal.alpha_cruise = new double[counts[0]];
            VarGlobal.CL_cruise = new double[counts[0]];
            for (int i = 1; i <= counts[0]; i++)
            {
                VarGlobal.alpha_cruise[i - 1] = VarGlobal.CL_alpha_array[i - 1, 0];
                VarGlobal.CL_cruise[i - 1] = VarGlobal.CL_alpha_array[i - 1, 2] * AnalysisData.ClMaxCalib;
            }
            var (CL_max_cruise, idx_max_CL_cruise) = VarGlobal.CL_cruise.Select((n, i) => (n, i)).Max();
            VarGlobal.idx_max_CL_cruise = idx_max_CL_cruise;
            VarGlobal.CL_max_cruise = CL_max_cruise;

            //VarGlobal.alpha_takeoff = new double[counts[1]];
            //VarGlobal.CL_takeoff = new double[counts[1]];
            //for (int i = counts[0]+1; i <= counts[1]+counts[0]; i++)
            //{
            //    VarGlobal.alpha_takeoff[i - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 0];
            //    VarGlobal.CL_takeoff[i - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 2] * AnalysisData.ClMaxCalib;
            //}
            //var (CL_max_takeoff, idx_max_CL_takeoff) = VarGlobal.CL_takeoff.Select((n, i) => (n, i)).Max();
            //VarGlobal.idx_max_CL_takeoff = idx_max_CL_takeoff;
            //VarGlobal.CL_max_takeoff = CL_max_takeoff;


            VarGlobal.alpha_landing = new double[counts[2]];
            VarGlobal.CL_landing = new double[counts[2]];
            for (int i = counts[1] + counts[0] + 1; i <= counts[1] + counts[0] + counts[2]; i++)
            {
                VarGlobal.alpha_landing[i - counts[1] - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 0];
                VarGlobal.CL_landing[i - counts[1] - counts[0] - 1] = VarGlobal.CL_alpha_array[i - 1, 2] * AnalysisData.ClMaxCalib;
            }
            var (CL_max_landing, idx_max_CL_landing) = VarGlobal.CL_landing.Select((n, i) => (n, i)).Max();
            VarGlobal.idx_max_CL_landing = idx_max_CL_landing;
            VarGlobal.CL_max_landing = CL_max_landing;


            double[,] KTAS_T_array = Utilities.ReadTable(Properties.Resources.KTAS_T);
            VarGlobal.KTAS = new double[KTAS_T_array.GetLength(0)];
            VarGlobal.thrust = new double[KTAS_T_array.GetLength(0)];
            for (int i = 1; i <= KTAS_T_array.GetLength(0); i++)
            {
                VarGlobal.KTAS[i - 1] = KTAS_T_array[i - 1, 0];
                VarGlobal.thrust[i - 1] = KTAS_T_array[i - 1, 1];
            }


            double[,] KTAS_mubreaking_array = Utilities.ReadTable(Properties.Resources.KTAS_mubreaking);
            for (int i = 1; i <= KTAS_mubreaking_array.GetLength(0); i++)
            {
                VarGlobal.KTAS_mubraking[i - 1] = KTAS_mubreaking_array[i - 1, 0];
                VarGlobal.mu_braking[i - 1] = KTAS_mubreaking_array[i - 1, 1];
            }

            double[,] revT_array = Utilities.ReadTable(Properties.Resources.revT_failure);
            for (int i = 1; i <= revT_array.GetLength(0); i++)
            {
                VarGlobal.KTAS_revT[i - 1] = revT_array[i - 1, 0];
                VarGlobal.revT[i - 1] = revT_array[i - 1, 1];
            }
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

        private void buttoneditground_Click(object sender, EventArgs e)
        {
            Form_Ground form2 = new Form_Ground();
            form2.ShowDialog();
            buttoneditground.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Check
            if (!double.TryParse(inputS.Text, out double S)) { MessageBox.Show("Error: input wing surface not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputm.Text, out double M)) { MessageBox.Show("Error: input weight not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputAR.Text, out double AR)) { MessageBox.Show("Error: input aspect ratio not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputalpha.Text, out double AoAwing)) { MessageBox.Show("Error: input Alpha wing not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            if (!double.TryParse(inputTimeStep.Text, out double TimeStep) && TimeStep > 0) { MessageBox.Show("Error: input time step not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputmurolling.Text, out double MuRolling)) { MessageBox.Show("Error: input rolling friction not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputh0.Text, out double H0)) { MessageBox.Show("Error: input altitude not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!double.TryParse(inputdeltaISA.Text, out double DeltaISA)) { MessageBox.Show("Error: input ISA deviation not valid.", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            BuildAicraftData();
            Utilities.ClearPerformanceData();
            dataGridView1.Rows.Clear();

            AnalysisData.NeedDeckUpdate = true;
            AnalysisData.IsGroundEffectActive = checkBox2.Checked;

            AnalysisData.S = S;
            AnalysisData.M = M;
            AnalysisData.AR = AR;
            AnalysisData.AlphaWing = AoAwing;
            AnalysisData.TimeStep = TimeStep;
            AnalysisData.MuRolling = MuRolling;
            AnalysisData.H0 = H0;
            AnalysisData.DeltaISA = DeltaISA;
            AnalysisData.ThrustReverseActive = checkboxReverse.Checked;

            if (comboBox0.SelectedItem.ToString() == "ft") AnalysisData.H0 /= 3.281;

            VarGlobal.rho = ISA(AnalysisData.H0, AnalysisData.DeltaISA).Item3;

            double Vs = PerfoFunction.CalculateVs("landing");
            double Vapp = AnalysisData.VappVs * Vs;

            // Initial conditions
            int NEngines = Engine.NumberOfEngines;

            // Check if aero is uploaded
            if (Aero.CLArray == null || Aero.AlphaArray == null)
            {
                Form_Aero formAero = new Form_Aero();
                formAero.UpdateCLalphaCurve();
            }
            double Ttot = NEngines * Engine.T0_SingleEngine;

            double Lapp = M * 9.81;
            double CLapp = Lapp / (0.5 * VarGlobal.rho * Math.Pow(Vapp, 2) * S);
            double AlphaApp = MathMethods.Interp1(Aero.CLArray, Aero.AlphaArray, CLapp);
            double Dapp = (Aero.CD0 + CLapp * CLapp / (Math.PI * AR * Aero.Oswald)) * (0.5 * VarGlobal.rho * Vapp * Vapp * S);
            double CDapp = Dapp / (0.5 * VarGlobal.rho * Vapp * Vapp * S);
            double Tapp = AnalysisData.GammaApp / 180 * Math.PI * M * 9.81 + Dapp;

            bool IsFeasibleAEO = PerfoFunction.IsLandingFeasible(Ttot, AlphaApp);
            if (!IsFeasibleAEO) MessageBox.Show("Required approach thrust is too high. Landing is theoretically not possibile.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // Glide e flare
            (double SxGlide, double SxFlare, double ThetaImpact, double AlphaImpact, double VerticalSpeedImpact) = PerfoFunction.CalculateAirborneLanding();

            // Counter-rotation after touchdown
            double CLground, CDground;
            double V0x = TimeHistory.AirbornePerformance.SpeedX[TimeHistory.AirbornePerformance.SpeedX.Count - 1];
            double Time = TimeHistory.AirbornePerformance.Time[TimeHistory.AirbornePerformance.Time.Count - 1];
            double SxTot = TimeHistory.AirbornePerformance.DistanceX[TimeHistory.AirbornePerformance.DistanceX.Count - 1];
            double ax, Kes, Thrust = 0, Tground = 0;
            double SxRoll = 0;
            double AlphaRotationTD = AlphaImpact;

            // K_T coefficient for thrust scaling da FID a GID. Transient time = 2 sec. Per modificare, cambiare il coefficiente K-=1/Transient*Timestep
            double K_T = 1;

            // Counter-rotation TouchDown
            while (AlphaRotationTD > AnalysisData.AlphaWing)
            {
                AlphaRotationTD += AnalysisData.OmegaTD * TimeStep;

                CLground = MathMethods.Interp1(Aero.AlphaArray, Aero.CLArray, AlphaRotationTD);
                if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
                else Kes = Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2));
                CDground = Aero.CD0 + CLground * CLground / (Math.PI * AR * Aero.Oswald) * Kes;

                double L = 0.5 * VarGlobal.rho * Math.Pow(V0x, 2) * S * CLground;
                double D = 0.5 * VarGlobal.rho * Math.Pow(V0x, 2) * S * CDground;
                double Friction = (L - M * 9.81) * AnalysisData.MuRolling;

                Tground = Engine.NumberOfEngines * Engine.T0_SingleEngine * Form_Engine.Get_T_T0_GID(V0x * 1.944);

                Thrust = Tapp * K_T + Tground * (1.0 - K_T);
                K_T -= 1.0 / 1.0 * TimeStep;
                K_T = Math.Max(0.0, K_T);

                ax = (Thrust - D - Friction) / M;
                V0x += ax * TimeStep;
                SxTot += V0x * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);
                SxRoll += V0x * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);

                Time += TimeStep;
                
                Utilities.AddAirbornePerformanceLanding(Time, SxTot, 0, V0x, 0, Thrust, L, AlphaRotationTD, AlphaRotationTD, D, CLground, CDground);
            }

            // Csi = (y_shouldbe - y[end-1]) / (y[end] - y[end-1])
            int N = TimeHistory.AccelerationStopPerformance.SpeedX.Count;
            double Csi = (AnalysisData.AlphaWing - (AlphaRotationTD - AnalysisData.OmegaTD * TimeStep)) / (AlphaRotationTD - (AlphaRotationTD - AnalysisData.OmegaTD * TimeStep));
            Utilities.CorrectLastStep("AirborneLanding", Csi);


            // Free roll
            CLground = MathMethods.Interp1(Aero.AlphaArray, Aero.CLArray, AnalysisData.AlphaWing);
            CDground = Aero.CD0 + Math.Pow(CLground, 2)/(Math.PI * AnalysisData.AR * Aero.Oswald);

            // Considero ground effect
            if (AnalysisData.BGround == 0 || AnalysisData.HGround == 0 || !AnalysisData.IsGroundEffectActive) Kes = 1;
            else Kes = Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2) / (1 + Math.Pow(16 * AnalysisData.HGround / AnalysisData.BGround, 2));
            CDground = Aero.CD0 + CLground * CLground / (Math.PI * AR * Aero.Oswald) * Kes;


            while (Time - TimeHistory.AirbornePerformance.Time[TimeHistory.AirbornePerformance.Time.Count - 1] < BrakingData.BrakeDelay)
            {
                double L = 0.5 * VarGlobal.rho * Math.Pow(V0x, 2) * S * CLground;
                double D = 0.5 * VarGlobal.rho * Math.Pow(V0x, 2) * S * CDground;
                double Friction = (L - M * 9.81) * AnalysisData.MuRolling;

                // Ground Idle after counter-rotation
                Tground = Engine.NumberOfEngines * Engine.T0_SingleEngine * Form_Engine.Get_T_T0_GID(V0x * 1.944);
                Thrust = Tapp * K_T + Tground * (1.0 - K_T);
                K_T -= 1.0 / 1.0 * TimeStep;
                K_T = Math.Max(0.0, K_T);

                ax = (Thrust - D - Friction) / M;
                V0x += ax * TimeStep;
                SxTot += V0x * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);
                SxRoll += V0x * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);

                Time += TimeStep;

                Utilities.AddAccelerationStopPerformance(Time, SxTot, V0x, ax, Thrust, 0, L, D, CLground, CDground);
            }

            double MuBrakingApplied = 0, KLiftDumpers = 1, K_BrakingForce = 0;

            // Frenata e thrust reverse/ground idle
            while (V0x > 0)
            {
                double L = 0.5 * VarGlobal.rho * Math.Pow(V0x, 2) * S * CLground;
                double D = 0.5 * VarGlobal.rho * Math.Pow(V0x, 2) * S * CDground;
                
                KLiftDumpers += (BrakingData.KLiftDumpersOEI - 1) / BrakingData.DelayOfSpoilers * TimeStep;
                KLiftDumpers = Math.Max(BrakingData.KLiftDumpersOEI, KLiftDumpers);

                if (BrakingData.MuInputMethod == 1) MuBrakingApplied = BrakingData.MuBraking;
                else MuBrakingApplied = MathMethods.Interp1(VarGlobal.KTAS_mubraking, VarGlobal.mu_braking, V0x * 1.944);

                // Considero il tempo necessario per raggiungere la pressione massima dei freni
                K_BrakingForce += 1 / BrakingData.TimeToFullPressure * TimeStep;
                K_BrakingForce = Math.Min(1, K_BrakingForce);
                double BrakingForce = - K_BrakingForce * (M * 9.81 * BrakingData.PercentWeight/100 - KLiftDumpers * L) * MuBrakingApplied;
                BrakingForce = Math.Min(BrakingForce, 0);   // Non può essere >0 

                double Friction = (KLiftDumpers * L - M * 9.81) * AnalysisData.MuRolling;
                Friction = Math.Min(Friction, 0);           // Non può essere >0          

                if (AnalysisData.ThrustReverseActive)
                {
                    Tground = Engine.NumberOfEngines * Engine.T0_SingleEngine * Form_Engine.Get_T_T0_MXR(V0x * 1.944);
                    Thrust = Tapp * K_T + Tground * (1.0 - K_T);
                    K_T -= 1.0 / 1.0 * TimeStep;
                    K_T = Math.Max(0.0, K_T);
                }
                else
                {
                    Tground = Engine.NumberOfEngines * Engine.T0_SingleEngine * Form_Engine.Get_T_T0_GID(V0x * 1.944);
                    Thrust = Tapp * K_T + Tground * (1.0 - K_T);
                    K_T -= 1.0 / 1.0 * TimeStep;
                    K_T = Math.Max(0.0, K_T);
                }

                double Fx = Thrust + BrakingForce + Friction - D;
                ax = Fx / M;
                V0x += + ax * TimeStep;
                SxTot += V0x * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);
                SxRoll += V0x * TimeStep + 0.5 * ax * Math.Pow(TimeStep, 2);
                Time += TimeStep;

                Utilities.AddAccelerationStopPerformance(Time, SxTot, V0x, ax, Thrust, BrakingForce, L, D, CLground, CDground);
            }

            // Csi = (y_shouldbe - y[end-1]) / (y[end] - y[end-1])
            N = TimeHistory.AccelerationStopPerformance.SpeedX.Count;
            Csi = (0 - TimeHistory.AccelerationStopPerformance.SpeedX[N - 2]) / (TimeHistory.AccelerationStopPerformance.SpeedX[N - 1] - TimeHistory.AccelerationStopPerformance.SpeedX[N - 2]);
            Utilities.CorrectLastStep("AccelerationStop", Csi);

            // Velocità di output in CAS
            Vs = TAStoCAS(Vs);
            VerticalSpeedImpact = TAStoCAS(VerticalSpeedImpact);


            // Visualizzazione dei risultati
            outputVs.Text            = comboBox1.Text == "m/s" ? Vs.ToString("f2") : (Vs * 1.944).ToString("f2");
            outputFlareDistance.Text = comboBox2.Text == "m" ? SxFlare.ToString("f2") : (SxFlare * 3.281).ToString("f2");
            outputGlideDistance.Text = comboBox3.Text == "m" ? SxGlide.ToString("f2") : (SxGlide * 3.281).ToString("f2");
            outputAirDistance.Text   = comboBox8.Text == "m" ? (SxFlare+SxGlide).ToString("f2") : ((SxFlare+SxGlide) * 3.281).ToString("f2");
            outputAlphaImpact.Text = AlphaImpact.ToString("f2");
            outputThetaImpact.Text = ThetaImpact.ToString("f2");
            outputVtd.Text = comboBox4.Text == "m/s" ? VerticalSpeedImpact.ToString() : (VerticalSpeedImpact * 3.281).ToString("f2");
            outputRollDistance.Text = comboBox5.Text == "m" ? SxRoll.ToString("f2") : (SxRoll * 3.281).ToString("f2");
            outputTotalDistance.Text = comboBox6.Text == "m" ? SxTot.ToString("f2") : (SxTot * 3.281).ToString("f2");

            //double CalibratedDistance = (((SxFlare + SxGlide) + 500/3.281) + SxRoll*1.15);
            //outputCalibratedDistance.Text = comboBox9.Text == "m" ? CalibratedDistance.ToString("f2") : (CalibratedDistance * 3.281).ToString("f2");


            if (comboBox7.Text == "N")
            {
                outputTapp.Text = Tapp.ToString("f0");
                outputTapp.Tag = "N";
            }
            else if (comboBox7.Text == "kgf")
            {
                outputTapp.Text = (Tapp / 9.81).ToString("f0");
                outputTapp.Tag = "kgf";
            }
            else if (comboBox7.Text == "lbf")
            {
                outputTapp.Text = (Tapp / 9.81 * 2.205).ToString("f0");
                outputTapp.Tag = "lbf";
            }

            AddResultLDG();
        }


        private void buttoneditLG_Click(object sender, EventArgs e)
        {
            Form_LGset form = new Form_LGset();
            form.ShowDialog();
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

        private void button9_Click(object sender, EventArgs e) 
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "txt files (*.txt)|*.txt";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Ottieni il percorso del file selezionato dall'utente
                string path = openFileDialog.FileName;

                Utilities.ReadInputFileLanding(path, this);
            }

            (_, _, double rho, _, _) = ISA(double.Parse(inputh0.Text), double.Parse(inputdeltaISA.Text));
            VarGlobal.rho = rho;
            VarGlobal.input_data = true;
        }

        private void button10_Click(object sender, EventArgs e)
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

                Utilities.WriteInputFileLanding(path);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputVs.Text)) return;

            double speed = double.Parse(outputVs.Text);
            double newSpeed = speed;

            if (comboBox1.Text == "m/s" && outputVs.Tag?.ToString() != "m/s")
            {
                newSpeed = speed / 1.944;
                outputVs.Tag = "m/s";
            }
            else if (comboBox1.Text == "kts" && outputVs.Tag?.ToString() != "kts")
            {
                newSpeed = speed * 1.944;
                outputVs.Tag = "kts";
            }

            outputVs.Text = newSpeed.ToString("F2");
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputGlideDistance.Text)) return;

            double distance = double.Parse(outputGlideDistance.Text);
            double newDistance = distance;

            if (comboBox2.Text == "m" && outputGlideDistance.Tag?.ToString() != "m")
            {
                newDistance = distance / 3.281;
                outputGlideDistance.Tag = "m";
            }
            else if (comboBox2.Text == "ft" && outputGlideDistance.Tag?.ToString() != "ft")
            {
                newDistance = distance * 3.281;
                outputGlideDistance.Tag = "ft";
            }

            outputGlideDistance.Text = newDistance.ToString("F2");
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputFlareDistance.Text)) return;

            double distance = double.Parse(outputFlareDistance.Text);
            double newDistance = distance;

            if (comboBox3.Text == "m" && outputFlareDistance.Tag?.ToString() != "m")
            {
                newDistance = distance / 3.281;
                outputFlareDistance.Tag = "m";
            }
            else if (comboBox3.Text == "ft" && outputFlareDistance.Tag?.ToString() != "ft")
            {
                newDistance = distance * 3.281;
                outputFlareDistance.Tag = "ft";
            }

            outputFlareDistance.Text = newDistance.ToString("F2");
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputVtd.Text)) return;

            double speed = double.Parse(outputVtd.Text);
            double newSpeed = speed;

            if (comboBox4.Text == "m/s" && outputVtd.Tag?.ToString() != "m/s")
            {
                newSpeed = speed / 3.281;
                outputVtd.Tag = "m/s";
            }
            else if (comboBox4.Text == "ft/s" && outputVtd.Tag?.ToString() != "ft/s")
            {
                newSpeed = speed * 3.281;
                outputVtd.Tag = "ft/s";
            }

            outputVtd.Text = newSpeed.ToString("F2");
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputRollDistance.Text)) return;

            double distance = double.Parse(outputRollDistance.Text);
            double newDistance = distance;

            if (comboBox5.Text == "m" && outputRollDistance.Tag?.ToString() != "m")
            {
                newDistance = distance / 3.281;
                outputRollDistance.Tag = "m";
            }
            else if (comboBox5.Text == "ft" && outputRollDistance.Tag?.ToString() != "ft")
            {
                newDistance = distance * 3.281;
                outputRollDistance.Tag = "ft";
            }

            outputRollDistance.Text = newDistance.ToString("F2");
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputTotalDistance.Text)) return;

            double distance = double.Parse(outputTotalDistance.Text);
            double newDistance = distance;

            if (comboBox6.Text == "m" && outputTotalDistance.Tag?.ToString() != "m")
            {
                newDistance = distance / 3.281;
                outputTotalDistance.Tag = "m";
            }
            else if (comboBox6.Text == "ft" && outputTotalDistance.Tag?.ToString() != "ft")
            {
                newDistance = distance * 3.281;
                outputTotalDistance.Tag = "ft";
            }

            outputTotalDistance.Text = newDistance.ToString("F2");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            GenerateOpenHtmlLDG();
        }

        private void AddResultLDG()
        {
            dataGridView1.ColumnCount = 15;
            dataGridView1.Columns[0].HeaderText = "Time [s]";
            dataGridView1.Columns[1].HeaderText = "Distance [m]";
            dataGridView1.Columns[2].HeaderText = "Altitude [ft]";
            dataGridView1.Columns[3].HeaderText = "Speed [kCAS]";
            dataGridView1.Columns[4].HeaderText = "g acceleration";
            dataGridView1.Columns[5].HeaderText = "Total Thrust [N]";
            dataGridView1.Columns[6].HeaderText = "Lift [N]";
            dataGridView1.Columns[7].HeaderText = "Drag [N]";
            dataGridView1.Columns[8].HeaderText = "CL";
            dataGridView1.Columns[9].HeaderText = "CD";
            dataGridView1.Columns[10].HeaderText = "Eff";
            dataGridView1.Columns[11].HeaderText = "Brake [N]";
            dataGridView1.Columns[12].HeaderText = "Vertical Speed [ft/s]";
            dataGridView1.Columns[13].HeaderText = "Alpha [deg]";
            dataGridView1.Columns[14].HeaderText = "Theta [deg]";

            List<DataGridViewRow> rows1 = new List<DataGridViewRow>();
            for (int i = 0; i < TimeHistory.AirbornePerformance.Time.Count; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridView1);

                row.Cells[0].Value = TimeHistory.AirbornePerformance.Time[i].ToString("F3");
                row.Cells[1].Value = (TimeHistory.AirbornePerformance.DistanceX[i]).ToString("F0");
                row.Cells[2].Value = (TimeHistory.AirbornePerformance.DistanceY[i] * 3.281).ToString("F2");
                row.Cells[3].Value = (Form_TO.TAStoCAS(TimeHistory.AirbornePerformance.SpeedX[i]) * 1.944).ToString("F2");
                row.Cells[4].Value = "---";
                row.Cells[5].Value = TimeHistory.AirbornePerformance.Thrust[i].ToString("F0");
                row.Cells[6].Value = TimeHistory.AirbornePerformance.Lift[i].ToString("F0");
                row.Cells[7].Value = TimeHistory.AirbornePerformance.Drag[i].ToString("F0");
                row.Cells[8].Value = TimeHistory.AirbornePerformance.CL[i].ToString("F4");
                row.Cells[9].Value = TimeHistory.AirbornePerformance.CD[i].ToString("F4");
                row.Cells[10].Value = TimeHistory.AirbornePerformance.Efficiency[i].ToString("F2");
                row.Cells[11].Value = "---";
                row.Cells[12].Value = (Form_TO.TAStoCAS(TimeHistory.AirbornePerformance.SpeedY[i]) * 3.281).ToString("F2");
                row.Cells[13].Value = TimeHistory.AirbornePerformance.Alpha[i].ToString("F2");
                row.Cells[14].Value = TimeHistory.AirbornePerformance.Theta[i].ToString("F2");

                rows1.Add(row);
            }

            for (int i = 0; i < TimeHistory.AccelerationStopPerformance.Time.Count; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridView1);

                row.Cells[0].Value = TimeHistory.AccelerationStopPerformance.Time[i].ToString("F3");
                row.Cells[1].Value = (TimeHistory.AccelerationStopPerformance.DistanceX[i]).ToString("F0");
                row.Cells[2].Value = "0.00";
                row.Cells[3].Value = (Form_TO.TAStoCAS(TimeHistory.AccelerationStopPerformance.SpeedX[i]) * 1.944).ToString("F2");
                row.Cells[4].Value = (TimeHistory.AccelerationStopPerformance.AccelerationX[i]/9.81).ToString("F2");
                row.Cells[5].Value = TimeHistory.AccelerationStopPerformance.Thrust[i].ToString("F0");
                row.Cells[6].Value = TimeHistory.AccelerationStopPerformance.Lift[i].ToString("F0");
                row.Cells[7].Value = TimeHistory.AccelerationStopPerformance.Drag[i].ToString("F0");
                row.Cells[8].Value = TimeHistory.AccelerationStopPerformance.CL[i].ToString("F4");
                row.Cells[9].Value = TimeHistory.AccelerationStopPerformance.CD[i].ToString("F4");
                row.Cells[10].Value = TimeHistory.AccelerationStopPerformance.Efficiency[i].ToString("F2");
                row.Cells[11].Value = TimeHistory.AccelerationStopPerformance.Brake[i].ToString("F0");
                row.Cells[12].Value = "0.00";
                row.Cells[13].Value = AnalysisData.AlphaWing.ToString("F2");
                row.Cells[14].Value = AnalysisData.AlphaWing.ToString("F2");
                
                rows1.Add(row);
            }
            dataGridView1.Rows.AddRange(rows1.ToArray());
        }

        public void GenerateOpenHtmlLDG()
        {
            string folderPath = Path.Combine(Path.GetTempPath(), "PISTA");
            Directory.CreateDirectory(folderPath);
            string filePath = Path.Combine(folderPath, "Output.html");

            // Elimina il file se esiste
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Scrive il file SENZA appendere i dati esistenti
            using (StreamWriter sw = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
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
                sw.WriteLine("<h2>Pista Analysis - Landing Performances</h2>");
                sw.WriteLine("<p>Generated on: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "</p>");

                // Intestazione tabella
                sw.WriteLine("<table>");
                sw.WriteLine("<tr>");
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    sw.WriteLine("<th>" + dataGridView1.Columns[j].HeaderText + "</th>");
                }
                sw.WriteLine("</tr>");

                // Righe della tabella
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    sw.WriteLine("<tr>");
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        sw.WriteLine("<td>" + (dataGridView1.Rows[i].Cells[j].Value?.ToString() ?? "") + "</td>");
                    }
                    sw.WriteLine("</tr>");
                }

                sw.WriteLine("</table>");
                sw.WriteLine("</body>");
                sw.WriteLine("</html>");
            }

            // Apri il file nel browser predefinito
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }


        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputTapp.Text)) return;

            double force = double.Parse(outputTapp.Text);
            double newForce = force;

            // A Newton
            if (comboBox7.Text == "N" && outputTapp.Tag?.ToString() == "kgf")
            {
                newForce = force * 9.81;
                outputTapp.Tag = "N";
            }
            else if (comboBox7.Text == "N" && outputTapp.Tag?.ToString() == "lbf")
            {
                newForce = force / 2.205 * 9.81;
                outputTapp.Tag = "N";
            }

            // A kgf
            if (comboBox7.Text == "kgf" && outputTapp.Tag?.ToString() == "N")
            {
                newForce = force / 9.81;
                outputTapp.Tag = "kgf";
            }
            else if (comboBox7.Text == "kgf" && outputTapp.Tag?.ToString() == "lbf")
            {
                newForce = force / 2.205;
                outputTapp.Tag = "kgf";
            }

            // A lbf
            if (comboBox7.Text == "lbf" && outputTapp.Tag?.ToString() == "N")
            {
                newForce = force / 9.81 * 2.205;
                outputTapp.Tag = "lbf";
            }
            else if (comboBox7.Text == "lbf" && outputTapp.Tag?.ToString() == "kgf")
            {
                newForce = force * 2.205;
                outputTapp.Tag = "lbf";
            }

            outputTapp.Text = newForce.ToString("F0");
        }

        private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(outputAirDistance.Text)) return;

            double distance = double.Parse(outputAirDistance.Text);
            double newDistance = distance;

            if (comboBox8.Text == "m" && outputAirDistance.Tag?.ToString() != "m")
            {
                newDistance = distance / 3.281;
                outputAirDistance.Tag = "m";
            }
            else if (comboBox8.Text == "ft" && outputAirDistance.Tag?.ToString() != "ft")
            {
                newDistance = distance * 3.281;
                outputAirDistance.Tag = "ft";
            }

            outputAirDistance.Text = newDistance.ToString("F2");
        }

        private void nuovoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void runToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1.PerformClick();
        }

        private void esciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void goToTakeoffPerformanceSoftwareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Dispose();
            Form_TO form = new Form_TO();
            form.Show();
        }

        private void copyButton_Click(object sender, EventArgs e)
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

    }
}
