using HotelRS.Models;
using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views.Interfaces;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class GuestInformation : Form, IGuestView
    {
        private GuestPresenter _presenter;

        public GuestInformation()
        {
            InitializeComponent();
            this.Load += GuestInformation_Load;
            string connectionString = "Data Source=SHION\\SQLEXPRESS;Initial Catalog=HotelRS;Integrated Security=True"; 
            IGuestInterface repo = new GuestRepository(connectionString);
            _presenter = new GuestPresenter(this, repo);
        }

        private void GuestInformation_Load(object sender, EventArgs e)
        {
            _presenter.LoadGuests();
        }

        public void DisplayGuests(IEnumerable<MGuest> guests)
        {
            dataGridViewGI.DataSource = guests;
        }

        public void ShowMessage(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAddG_Click(object sender, EventArgs e)
        {
            var form = new GuestForm(_presenter);
            form.ShowDialog();
        }

        private void BtnEditG_Click(object sender, EventArgs e)
        {

            if (dataGridViewGI.CurrentRow == null) return;

            int guestID = (int)dataGridViewGI.CurrentRow.Cells["GuestID"].Value;
            var guest = (MGuest)dataGridViewGI.CurrentRow.DataBoundItem;

            var form = new GuestForm(_presenter, guest);
            form.ShowDialog();
        }

        private void BtnDeleteG_Click(object sender, EventArgs e)
        {
            if (dataGridViewGI.CurrentRow == null) return;

            int guestID = (int)dataGridViewGI.CurrentRow.Cells["GuestID"].Value;
            _presenter.DeleteGuest(guestID);
        }

        private void BtnResG_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }

        private void gueststblBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void BtnDashG_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void BtnRoG_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms();
            rooms.Show();
            this.Hide();
        }

        private void BtnServG_Click(object sender, EventArgs e)
        {
            Services services = new Services();
            services.Show();
            this.Hide();
        }

        private void BtnPayG_Click(object sender, EventArgs e)
        {
            Payments payments = new Payments();
            payments.Show();
            this.Hide();
        }

        private void BtnStaffGI_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void BtnLgout_Click(object sender, EventArgs e)
        {
            TitlePage title = new TitlePage();
            title.Show();
            this.Hide();
        }
    }
}
