using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class FrontDesk : Form
    {
        public FrontDesk()
        {
            InitializeComponent();

            panel1.BackColor = Color.FromArgb(80, 255, 255, 255);
        }

        private void BtnFDLog_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void BtnBackFD_Click(object sender, EventArgs e)
        {
            TitlePage title = new TitlePage();
            title.Show();
            this.Hide();
        }
    }
}
