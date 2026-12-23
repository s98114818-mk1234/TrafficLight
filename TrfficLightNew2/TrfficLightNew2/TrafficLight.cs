using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrfficLightNew2
{
    public partial class TrafficLight : Form
    {
        public TrafficLight()
        {
            InitializeComponent();
        }
       int interval=1000;
        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void btn1Start_Click(object sender, EventArgs e)
        {
            timer1.Start();

        }

        private void btn2stop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void btn3Restart_Click(object sender, EventArgs e)
        {
            btn4Red.BackColor = Color.White;
            btn5Yellou.BackColor = Color.White;
            btn6YGreen.BackColor = Color.White;
        }
    }
}
