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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void BtnGIDash_Click(object sender, EventArgs e)
        {

            GuestInformation guestInfo = new GuestInformation();
            guestInfo.Show();
            this.Hide();
        }

        private void BtnResDash_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }

        private void BtnRoDash_Click(object sender, EventArgs e)
        {

            Rooms rooms = new Rooms();
            rooms.Show();
            this.Hide();
        }

        private void BtnServDash_Click(object sender, EventArgs e)
        {
            Services services = new Services();
            services.Show();
            this.Hide();
        }

        private void BtnPayDash_Click(object sender, EventArgs e)
        {
            Payments payments = new Payments();
            payments.Show();
            this.Hide();
        }

        private void BtnStaffDash_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            TitlePage page = new TitlePage();
            page.Show();
            this.Hide();
        }
    }
}
