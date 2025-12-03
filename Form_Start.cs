using Microsoft.Win32;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PISTA
{
    public partial class Form_Start : Form
    {
        public Form_Start()
        {
            InitializeComponent();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
        }

        public void buttonTO_Click(object sender, EventArgs e)
        {
            this.Hide();
            var formTO = new Form_TO();
            formTO.Show();
            formTO.FormClosed += (s, args) => {
                this.Close();
            };
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void takeoffPerformancesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            buttonTO_Click(this, EventArgs.Empty);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            var formTO = new Form_LG();
            formTO.Show();
            formTO.FormClosed += (s, args) => {
                this.Close();
            };
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            string message = "BSD 3-Clause License  \r\n\r\nCopyright (c) 2025, Gabriele Morra\r\nAll rights reserved.  \r\n\r\nRedistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met:  \r\n\r\n1. Redistributions of source code must retain the above copyright notice, this list of conditions, and the following disclaimer.  \r\n2. Redistributions in binary form must reproduce the above copyright notice, this list of conditions, and the following disclaimer in the documentation and/or other materials provided with the distribution.  \r\n3.  The name of Gabriele Morra may not be used to endorse or promote products derived from this software without specific prior written permission.  \r\n\r\nTHIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS \"AS IS\" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.  ";
            string title = "License Agreement";

            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
