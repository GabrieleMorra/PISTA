using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PISTA
{
    public partial class Form_LGset : Form
    {
        public Form_LGset()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isinput = (inputmumethod.SelectedIndex == 1);

            if (isinput)
            {
                if (
                !double.TryParse(inputVappVs.Text, out double VappVs) ||
                !double.TryParse(inputDescentAngle.Text, out double GammaApp) ||
                !double.TryParse(inputH2.Text, out double H2) ||
                !double.TryParse(inputH1.Text, out double H1) ||
                !double.TryParse(inputOmegaFlare.Text, out double OmegaFlare) ||
                !double.TryParse (inputOmegaTD.Text, out double OmegaTD) ||
                !double.TryParse(inputkliftdumpers.Text, out double k) ||
                !double.TryParse(inputmuvalue.Text, out double mu) ||
                !double.TryParse(DelayOfSpoilers.Text, out double TimeDelaySpoilers) ||
                !double.TryParse(TimeToFullPressure.Text, out double BrakingTimeToFullPressure) ||
                !double.TryParse(inputbrakedelay.Text, out double BrakeDelay) ||
                !double.TryParse(inputpercentweight.Text, out double percentweight) ||

                VappVs <= 1 ||
                GammaApp >= 0 ||
                H2 <= 0 ||
                H1 < 0 ||
                H1 >= H2 ||
                OmegaFlare <= 0 ||
                OmegaTD >= 0 ||
                k <= 0 ||
                mu <= 0 ||
                TimeDelaySpoilers <= 0 ||
                BrakingTimeToFullPressure <= 0 ||
                percentweight < 0 ||
                percentweight > 100 ||
                BrakeDelay < 0)
                {
                    MessageBox.Show("Error: input valid values", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    AnalysisData.VappVs = VappVs;
                    AnalysisData.GammaApp = GammaApp;
                    AnalysisData.StartingHeight = H2;
                    AnalysisData.FlareHeight = H1;
                    AnalysisData.OmegaFlare = OmegaFlare;
                    AnalysisData.OmegaTD = OmegaTD;

                    BrakingData.KLiftDumpersOEI = k;
                    BrakingData.DelayOfSpoilers = TimeDelaySpoilers;
                    BrakingData.MuInputMethod = 1;
                    BrakingData.TimeToFullPressure = BrakingTimeToFullPressure;
                    BrakingData.BrakeDelay = BrakeDelay;
                    BrakingData.MuBraking = mu;
                    BrakingData.PercentWeight = percentweight;
                    this.Close();
                }
            }
            else
            {
                if (
                !double.TryParse(inputVappVs.Text, out double VappVs) ||
                !double.TryParse(inputDescentAngle.Text, out double GammaApp) ||
                !double.TryParse(inputH2.Text, out double H2) ||
                !double.TryParse(inputH1.Text, out double H1) ||
                !double.TryParse(inputOmegaFlare.Text, out double OmegaFlare) ||
                !double.TryParse(inputOmegaTD.Text, out double OmegaTD) ||
                !double.TryParse(inputkliftdumpers.Text, out double k) ||
                !double.TryParse(DelayOfSpoilers.Text, out double TimeDelaySpoilers) ||
                !double.TryParse(TimeToFullPressure.Text, out double BrakingTimeToFullPressure) ||
                !double.TryParse(inputbrakedelay.Text, out double BrakeDelay) ||
                !double.TryParse(inputpercentweight.Text, out double percentweight) ||

                VappVs <= 1 ||
                GammaApp <= 0 ||
                H2 <= 0 ||
                H1 < 0 ||
                H1 >= H2 ||
                OmegaFlare <= 0 ||
                OmegaTD >= 0 ||
                k <= 0 ||
                TimeDelaySpoilers <= 0 ||
                BrakingTimeToFullPressure <= 0 ||
                percentweight < 0 ||
                percentweight > 100 ||
                BrakeDelay < 0)
                {
                    MessageBox.Show("Error: input valid values", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    BrakingData.MuInputMethod = -1;

                    AnalysisData.VappVs = VappVs;
                    AnalysisData.GammaApp = GammaApp;
                    AnalysisData.StartingHeight = H2;
                    AnalysisData.FlareHeight = H1;
                    AnalysisData.OmegaFlare = OmegaFlare;
                    AnalysisData.OmegaTD = OmegaTD;

                    BrakingData.KLiftDumpersOEI = k;
                    BrakingData.DelayOfSpoilers = TimeDelaySpoilers;
                    BrakingData.MuInputMethod = 1;
                    BrakingData.TimeToFullPressure = BrakingTimeToFullPressure;
                    BrakingData.BrakeDelay = BrakeDelay;
                    BrakingData.PercentWeight = percentweight;
                    this.Close();
                }
            }
        }

        private void inputmumethod_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (inputmumethod.SelectedIndex != 1) inputmuvalue.Enabled = false;
            else inputmuvalue.Enabled = true;
        }
        private void Form_LGset_Load(object sender, EventArgs e)
        {
            inputVappVs.Text = AnalysisData.VappVs.ToString();
            inputDescentAngle.Text = AnalysisData.GammaApp.ToString();
            inputH2.Text = AnalysisData.StartingHeight.ToString();
            inputH1.Text = AnalysisData.FlareHeight.ToString();
            inputOmegaFlare.Text = AnalysisData.OmegaFlare.ToString();
            inputOmegaTD.Text = AnalysisData.OmegaTD.ToString();

            inputkliftdumpers.Text = BrakingData.KLiftDumpersOEI.ToString();
            DelayOfSpoilers.Text = BrakingData.DelayOfSpoilers.ToString();
            TimeToFullPressure.Text = BrakingData.TimeToFullPressure.ToString();
            inputbrakedelay.Text = BrakingData.BrakeDelay.ToString();
            inputpercentweight.Text = BrakingData.PercentWeight.ToString();

            if (BrakingData.MuInputMethod == 1)
            {
                inputmumethod.SelectedIndex = 1;
                inputmuvalue.Text = BrakingData.MuBraking.ToString();
            }
            else
            {
                inputmumethod.SelectedIndex = 0;
            }
        }
    }
}
