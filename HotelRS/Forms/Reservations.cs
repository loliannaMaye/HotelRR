using HotelRS.Views;
using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Presenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class Reservations : Form, IReservationsView
    {
        private readonly ReservationPresenter _presenter;

        public Reservations()
        {
            InitializeComponent();
            var connectionString = "Data Source=SHION\\SQLEXPRESS;Initial Catalog=HRS;Integrated Security=True";
            var repo = new ReservationRepository(connectionString);
            var guestRepo = new GuestRepository(connectionString);  // Add this: Instantiate GuestRepository
            _presenter = new ReservationPresenter( this, repo, guestRepo);

        }

        private void Reservations_Load(object sender, EventArgs e)
        {
            _presenter.LoadReservations();
        }

        public void DisplayReservations(IEnumerable<MReservation> reservations)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = reservations;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AdRess_Click_1(object sender, EventArgs e)
        {
            ReservationForm form = new ReservationForm(null, null, this, null);
            form.ShowDialog();
            _presenter.LoadReservations();
        }

        private void BtnDeleteRes_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = (int)dataGridView1.CurrentRow.Cells["ReservationID"].Value;
            _presenter.DeleteReservation(id);
        }

        private void BtnEditRes_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int reservationID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ReservationID"].Value);
            int guestID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["GuestID"].Value);
            if (guestID == 0)
            {
                MessageBox.Show("No guest selected. Please select a guest before saving the reservation.",
                                "Missing Guest ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var reservation = _presenter.GetReservationById(reservationID);  
            ReservationForm editForm = new ReservationForm( reservation, guestID, this, null);
            editForm.ShowDialog();
            _presenter.LoadReservations();
        }

        private void BtnGIRes_Click(object sender, EventArgs e)
        {
            GuestInformation guest = new GuestInformation();
            guest.Show();
            this.Hide();
        }

        private void BtnRoRes_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms();
            rooms.Show();
            this.Hide();
        }

        private void BtnServRes_Click(object sender, EventArgs e)
        {
            Services services = new Services();
            services.Show();
            this.Hide();
        }

        private void BtnPayRes_Click(object sender, EventArgs e)
        {
            Payments payments= new Payments();
            payments.Show();
            this.Hide();
        }

        private void BtnStaffRes_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void BtnDashRes_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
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
    
