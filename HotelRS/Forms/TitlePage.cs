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
    public partial class TitlePage : Form
    {
        public TitlePage()
        {
            InitializeComponent();

            panel1.BackColor = Color.FromArgb(80, 255, 255, 255);
        }

        private void BtnFDDeskLog_Click(object sender, EventArgs e)
        {
            FrontDesk front = new FrontDesk();
            front.Show();
            this.Hide();
        }

        private void BtnAdLog_Click(object sender, EventArgs e)
        {
            AdminLogin admin = new AdminLogin();
            admin.Show();
            this.Hide();
        }
    }
}
