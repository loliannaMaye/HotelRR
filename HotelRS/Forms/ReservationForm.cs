using HotelRS.Models;
using HotelRS.Presenter;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace HotelRS.Forms
{
    public partial class ReservationForm : Form, IReservationView
    {
        private readonly ReservationPresenter _presenter;
        private readonly Reservations _reservation;
        private readonly int? _guestID;
        private Form guestForm;
        private Form reservationsForm;
        private MReservation _res;

        public ReservationForm (MReservation res = null, int? guestID = null, Form fromReservations = null, Form fromGuest = null)
        {
            InitializeComponent();

            guestForm = fromGuest;
            reservationsForm = fromReservations;

            var connectionString = "Data Source=SHION\\SQLEXPRESS;Initial Catalog=HRS;Integrated Security=True";
            var repo = new ReservationRepository(connectionString);
            var guestRepo = new GuestRepository(connectionString);

            _presenter = new ReservationPresenter(this, repo, guestRepo);
          
            _guestID = guestID;
            reservationsForm = fromReservations;
            guestForm = fromGuest;

        }

        private void ReservationForm_Load(object sender, EventArgs e)
        {
            comboBox6.Text = _presenter.GetNextReservationId().ToString();

            if (_guestID.HasValue)
            {
                comboBox5.Text = _guestID.Value.ToString();
            }
        }

        public MReservation GetReservationInput()
        {
            return new MReservation
            {
                GuestID = int.Parse(comboBox5.Text),
                RoomID = int.Parse(textBox4.Text),
                CheckInDate = dateTimePicker1.Value,
                CheckOutDate = dateTimePicker2.Value,
                ReservationStatus = "Pending",
                EmployeeID = 1,
                SpecialRequests = textBox9.Text
            };
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        public void ClearForm()
        {
            textBox4.Clear();
            textBox9.Clear();
        }

        private void BtnSaveResF_Click(object sender, EventArgs e)
        {
            _presenter.SaveReservation();
        }

        private void BtnCancelResF_Click(object sender, EventArgs e)
        {
            if (guestForm != null)
            {
                guestForm.Show();
            }
            this.Close();
        }

        private void BtnBackGuest_Click(object sender, EventArgs e)
        {
            if (guestForm != null && !guestForm.IsDisposed)
                guestForm.Show();

            this.Close();
        }

        private void BtnPayRes_Click(object sender, EventArgs e)
        {
            PaymentForm paymentForm = new PaymentForm(this);
            this.Hide();
            paymentForm.Show();
        }
        public void DisplayGuests(IEnumerable<MGuest> guests)
        {
            comboBox5.DataSource = guests.ToList();
            comboBox5.DisplayMember = "FullName";
            comboBox5.ValueMember = "GuestID";
        }
        public void SetNextGuestID(int nextGuestID)
        {
            comboBox5.SelectedValue = nextGuestID.ToString();
        }
        public void SetNextReservationID(int nextReservationID)
        {
            comboBox6.Text = nextReservationID.ToString();
        }
    }
}
