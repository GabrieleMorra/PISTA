using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PISTA
{
    public partial class Form_OEI : Form
    {

        public Form_OEI()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isinput = (inputmumethod.SelectedIndex == 1);

            if (isinput)
            {
                if (!double.TryParse(inputkliftdumpers.Text, out double k) ||
                !double.TryParse(inputTOEI.Text, out double TOEI) ||
                !double.TryParse(inputmuvalue.Text, out double mu) ||
                !double.TryParse(NTOtoGID.Text, out double TimeToIdle) ||
                !double.TryParse(DelayOfSpoilers.Text, out double TimeDelaySpoilers) ||
                !double.TryParse(TimeToFullPressure.Text, out double BrakingTimeToFullPressure) ||
                !double.TryParse(NTOtoFailed.Text, out double NTOFailed) ||
                !double.TryParse(inputCDincrement.Text, out double CDincrement) ||
                !double.TryParse(inputreactiontime.Text, out double ReactionTime) ||
                !double.TryParse(inputbrakedelay.Text, out double BrakeDelay) ||
                !double.TryParse(inputpercentweight.Text, out double percentweight) ||
                k <= 0 ||
                k > 1 ||
                TOEI < 0 ||
                mu <= 0 ||
                TimeToIdle <= 0 ||
                TimeDelaySpoilers <= 0 ||
                BrakingTimeToFullPressure <= 0 ||
                NTOFailed <= 0 || 
                CDincrement < 0 ||
                ReactionTime < 0 ||
                percentweight < 0 ||
                percentweight > 100 ||
                BrakeDelay < 0)
                {
                    MessageBox.Show("Error: input valid values", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    BrakingData.MuInputMethod = 1;
                    BrakingData.KLiftDumpersOEI = k;
                    BrakingData.ThrustIncrementOEI = TOEI;
                    BrakingData.MuBraking = mu;
                    BrakingData.NTOtoGID = TimeToIdle;
                    BrakingData.DelayOfSpoilers = TimeDelaySpoilers;
                    BrakingData.TimeToFullPressure = BrakingTimeToFullPressure;
                    BrakingData.NTOtoFailed = NTOFailed;
                    BrakingData.CDincrement = CDincrement;
                    BrakingData.ReactionTime = ReactionTime;
                    BrakingData.BrakeDelay = BrakeDelay;
                    BrakingData.PercentWeight = percentweight;
                    this.Close();
                }
            }
            else
            {
                if (!double.TryParse(inputkliftdumpers.Text, out double k) ||
                !double.TryParse(inputTOEI.Text, out double TOEI) ||
                !double.TryParse(NTOtoGID.Text, out double TimeToIdle) ||
                !double.TryParse(DelayOfSpoilers.Text, out double TimeDelaySpoilers) ||
                !double.TryParse(TimeToFullPressure.Text, out double BrakingTimeToFullPressure) ||
                !double.TryParse(NTOtoFailed.Text, out double NTOFailed) ||
                !double.TryParse(inputCDincrement.Text, out double CDincrement) ||
                !double.TryParse(inputreactiontime.Text, out double ReactionTime) ||
                !double.TryParse(inputbrakedelay.Text, out double BrakeDelay) ||
                !double.TryParse(inputpercentweight.Text, out double percentweight) ||
                k <= 0 ||
                k > 1 ||
                TOEI < 0 ||
                TimeToIdle <= 0 ||
                TimeDelaySpoilers <= 0 ||
                BrakingTimeToFullPressure <= 0 ||
                NTOFailed <= 0 ||
                CDincrement < 0 ||
                ReactionTime < 0 ||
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
                    BrakingData.KLiftDumpersOEI = k;
                    BrakingData.ThrustIncrementOEI = TOEI;
                    BrakingData.NTOtoGID = TimeToIdle;
                    BrakingData.DelayOfSpoilers = TimeDelaySpoilers;
                    BrakingData.TimeToFullPressure = BrakingTimeToFullPressure;
                    BrakingData.NTOtoFailed = NTOFailed;
                    BrakingData.CDincrement = CDincrement;
                    BrakingData.ReactionTime = ReactionTime;
                    BrakingData.BrakeDelay = BrakeDelay;
                    BrakingData.PercentWeight = percentweight;
                    this.Close();
                }
            }         
        }
        private void Form_OEI_Load(object sender, EventArgs e)
        {
            inputkliftdumpers.Text = BrakingData.KLiftDumpersOEI.ToString();
            inputTOEI.Text = BrakingData.ThrustIncrementOEI.ToString();
            NTOtoGID.Text = BrakingData.NTOtoGID.ToString();
            DelayOfSpoilers.Text = BrakingData.DelayOfSpoilers.ToString();
            TimeToFullPressure.Text = BrakingData.TimeToFullPressure.ToString();
            NTOtoFailed.Text = BrakingData.NTOtoFailed.ToString();
            inputCDincrement.Text = BrakingData.CDincrement.ToString();
            inputreactiontime.Text = BrakingData.ReactionTime.ToString();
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

            // Info button 1
            System.Drawing.Drawing2D.GraphicsPath graphics = new System.Drawing.Drawing2D.GraphicsPath();
            graphics.AddEllipse(1, 3, infoButton1.Width - 7, infoButton1.Height - 5);
            infoButton1.Region = new Region(graphics);
            toolTip1.SetToolTip(this.infoButton1, "Click to open tip");
        }
        private void Inputmumethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (inputmumethod.SelectedIndex != 1) inputmuvalue.Enabled = false;
            else inputmuvalue.Enabled = true;
        }

        private void infoButton1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("CD increment due to engine failure. There is a \ncontribution from the windmilling propeller and extra contributions\nfrom necessary rudder and ailerons deflections", "Info Window: ΔCD", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
