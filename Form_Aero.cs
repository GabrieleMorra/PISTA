using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace PISTA
{
    public partial class Form_Aero : Form
    {

        private Bitmap Image1;

        public Form_Aero()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(MyForm_FormClosing);
        }

        private void Form_Aero_Load(object sender, EventArgs e)
        {
            if (Aero.CustomAero)
            {
                panelCustomAero.Visible = true;
                checkBoxCustomAero.Checked = true;

                inCLalpha.Text = Aero.CLalpha.ToString();
                inCLmax.Text = Aero.CLmax.ToString();
                inAlphaStar.Text = Aero.AlphaStar.ToString();
                inAlphaStall.Text = Aero.AlphaStall.ToString();
                inCD0.Text = Aero.CD0.ToString();
                inOswald.Text = Aero.Oswald.ToString();
                inputCDLandingGear.Text = Aero.CDLandingGear.ToString();

                inCLmaxcalib.Text = Aero.CLmax.ToString();

                if (Aero.CLArray != null && Aero.AlphaArray != null)
                {
                    Image1 = Utilities.Plot(Aero.AlphaArray, Aero.CLArray, pictureBox1, "Alpha [deg]", "CL");
                    pictureBox1.Image = Image1;
                    buttonUpdateAero(sender, e);
                }
            }
            else
            {
                panelCustomAero.Visible = false;
                checkBoxCustomAero.Checked = false;

                inCLmaxcalib.Text = Aero.CLmax.ToString();
                inCD0.Text = Aero.CD0.ToString();
                inOswald.Text = Aero.Oswald.ToString();
                inputCDLandingGear.Text = Aero.CDLandingGear.ToString();

                if (double.TryParse(inCLmaxcalib.Text, out _))
                {
                    Image1 = Utilities.Plot(Aero.AlphaArray, Aero.CLArray, pictureBox1, "Alpha [deg]", "CL");
                    pictureBox1.Image = Image1;
                }
            }
        }


        public (double AlphaZeroLift, double CLstar) UpdateCLalphaCurve()
        {
            if (Aero.CustomAero)
            {
                double a = (Aero.CLalpha / 180 * Math.PI) / (2 * (Aero.AlphaStar - Aero.AlphaStall));
                double b = -((Aero.CLalpha / 180 * Math.PI) * Aero.AlphaStall) / (Aero.AlphaStar - Aero.AlphaStall);
                double c = Aero.CLmax + ((Aero.CLalpha / 180 * Math.PI) / (2 * (Aero.AlphaStar - Aero.AlphaStall))) * Math.Pow(Aero.AlphaStall, 2);

                double CLstar = a * Math.Pow(Aero.AlphaStar, 2) + b * Aero.AlphaStar + c;
                double CL0 = CLstar - (Aero.CLalpha / 180 * Math.PI) * Aero.AlphaStar;
                double AlphaZeroLift = Aero.AlphaStar - CLstar / (Aero.CLalpha / 180 * Math.PI);


                // Costruisci un vettore di alpha che va da alphazerolift a 1.1*alphastall
                int len = 40;
                Aero.AlphaArray = new double[len];
                for (int i = 0; i < len; i++)
                {
                    Aero.AlphaArray[i] = AlphaZeroLift + i * (1.2 * Aero.AlphaStall - AlphaZeroLift) / len;
                }

                // Valuta i CL corrispondenti
                Aero.CLArray = new double[len];
                for (int i = 0; i < len; i++)
                {
                    if (Aero.AlphaArray[i] < Aero.AlphaStar)
                    {
                        Aero.CLArray[i] = CL0 + Aero.AlphaArray[i] * Aero.CLalpha / 180 * Math.PI;
                    }
                    else
                    {
                        Aero.CLArray[i] = a * Math.Pow(Aero.AlphaArray[i], 2) + b * Aero.AlphaArray[i] + c;
                    }
                }

                return (AlphaZeroLift, CLstar);
            }
            else
            {
                // Update aero in case of given CLmax
                Aero.AlphaArray = new double[] { -0.72, -0.25, 2.13, 4.51, 6.89, 9.27, 11.64, 14.03, 16.41, 19.0 };
                Aero.CLArray = new double[] { 0.76, 0.8, 1, 1.2, 1.4, 1.6, 1.8, 2, 2.2, 2.4 };
                Aero.AlphaStall = Aero.AlphaArray.Max();

                double CLmaxCalib = double.Parse(inCLmaxcalib.Text);
                double myCLmax = Aero.CLArray.Max();

                double calib = CLmaxCalib / myCLmax;
                for (int i = 0; i < Aero.CLArray.Length; i++)
                {
                    Aero.CLArray[i] = Aero.CLArray[i] * calib;
                }

                return(0, 0);
            }
            
        }


        private void buttonUpdateAero(object sender, EventArgs e)
        {
            if (Aero.CustomAero)
            {
                // Update aero in case of custom aero
                Aero.CLalpha = double.Parse(inCLalpha.Text);
                Aero.CLmax = double.Parse(inCLmax.Text);
                Aero.AlphaStar = double.Parse(inAlphaStar.Text);
                Aero.AlphaStall = double.Parse(inAlphaStall.Text);

                inCLmaxcalib.Text = Aero.CLmax.ToString();

                (double AlpaZeroLift, double CLstar) = UpdateCLalphaCurve();

                Image1 = Utilities.Plot(Aero.AlphaArray, Aero.CLArray, pictureBox1, "Alpha [deg]", "CL",
                                        new double[] { AlpaZeroLift }, new double[] { 0.0 },
                                        new double[] { Aero.AlphaStar }, new double[] { CLstar },
                                        new double[] { Aero.AlphaStall }, new double[] { Aero.CLmax });
                pictureBox1.Image = Image1;
                GC.Collect();

            }
            else
            {
                UpdateCLalphaCurve();

                Image1 = Utilities.Plot(Aero.AlphaArray, Aero.CLArray, pictureBox1, "Alpha [deg]", "CL");
                pictureBox1.Image = Image1;
                GC.Collect();
            }
            
        }

        private void checkBoxCustomDeck_CheckedChanged(object sender, EventArgs e)
        {
            Aero.CustomAero = checkBoxCustomAero.Checked;
            panelCustomAero.Visible = checkBoxCustomAero.Checked;
            if (Aero.CustomAero)
            {
                inCLmaxcalib.Enabled = false;
                if (double.TryParse(inAlphaStall.Text, out _) && double.TryParse(inAlphaStar.Text, out _) && double.TryParse(inCLalpha.Text, out _) && double.TryParse(inCLmax.Text, out _))
                {
                    buttonUpdateAero(sender, e);
                }
            }
            else
            {
                inCLmaxcalib.Enabled = true;
                if (double.TryParse(inCLmaxcalib.Text, out _))
                {
                    buttonUpdateAero(sender, e);
                }
            }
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
            formImmagine.Size = new Size((int)Math.Round(width * 0.97), (int)Math.Round(height * 0.93));
            formImmagine.Icon = this.Icon;

            formImmagine.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenImage_Click(sender, e);
        }

        private void MyForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            GC.Collect();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            buttonUpdateAero(sender, e);

            Aero.CD0 = double.Parse(inCD0.Text);
            Aero.Oswald = double.Parse(inOswald.Text);
            Aero.CDLandingGear = double.Parse(inputCDLandingGear.Text);
            if (checkBoxCustomAero.Checked)
            {
                Aero.CustomAero = true;
                Aero.CLalpha = double.Parse(inCLalpha.Text);
                Aero.CLmax = double.Parse(inCLmax.Text);
                Aero.AlphaStar = double.Parse(inAlphaStar.Text);
                Aero.AlphaStall = double.Parse(inAlphaStall.Text);
            }
            else
            {
                Aero.CustomAero = false;
                Aero.CLmax = double.Parse(inCLmaxcalib.Text);
            }

            GC.Collect();
            this.Close();
        }

        private void inputCLmaxcalib_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(inCLmaxcalib.Text, out double _))
            {
                buttonUpdateAero(sender, e);
            }
        }
    }
}
