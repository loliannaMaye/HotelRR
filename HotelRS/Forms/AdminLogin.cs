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
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();

            panel1.BackColor = Color.FromArgb(80, 255, 255, 255);
        }

        private void BtnAdLog_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void BtnBackAd_Click(object sender, EventArgs e)
        {
            TitlePage page = new TitlePage();
            page.Show();
            this.Hide();
        }
    }
}
