using System;
using System.Windows.Forms;


namespace PISTA
{
    public partial class Form_Ground : Form
    {        
        public Form_Ground()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(inputb.Text, out double b) || !double.TryParse(inputh.Text, out double h) || h<=0 || b<=0)
            {
                MessageBox.Show("Error: input valid values", "Error message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                AnalysisData.BGround = b;
                AnalysisData.HGround = h;
                this.Close();
            }
        }

        private void Form_Ground_Load(object sender, EventArgs e)
        {
            inputb.Text = AnalysisData.BGround.ToString();
            inputh.Text = AnalysisData.HGround.ToString();
        }
    }
}
