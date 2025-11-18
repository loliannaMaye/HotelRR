using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;
using System.Collections.Generic;

namespace HotelRS.Presenter
{
    public class ReservationPresenter
    {
        private readonly IReservationsView _listView;
        private readonly IReservationView _formView;
        private readonly IReservationRepository _repo;
        private readonly IGuestInterface _guestRepo;

        public ReservationPresenter(IReservationsView listView, IReservationRepository repo, IGuestInterface guestRepo)
        {
            _listView = listView;
            _repo = repo;
            _guestRepo = guestRepo;
        }

        public ReservationPresenter(IReservationView formView, IReservationRepository repo, IGuestInterface guestRepo)
        {
            _formView = formView;
            _repo = repo;
            _guestRepo = guestRepo;
        }

        public void LoadReservations()
        {
            var reservations = _repo.GetAll();
            _listView.DisplayReservations(reservations);
        }

        public void DeleteReservation(int id)
        {
            _repo.Delete(id);
            _listView.ShowMessage("Reservation deleted successfully.");
            LoadReservations();
        }

        public void SaveReservation()
        {
            var reservation = _formView.GetReservationInput();
            if (reservation.ReservationID == 0)
                _repo.Add(reservation);
            else
                _repo.Update(reservation);
            _formView.ShowMessage("Reservation saved successfully.");
            _formView.ClearForm();
        }

        public int GetNextReservationId()
        {
            return _repo.GetNextReservationId();
        }

        public int GetNextGuestId()
        {
            return _guestRepo.GetNextGuestId();  // Assumes IGuestInterface has this method
        }

        public void LoadGuests()
        {
            var guests = _guestRepo.GetAll();
            _formView.DisplayGuests(guests);
        }

        public MReservation GetReservationById(int id)
        {
            return _repo.GetById(id);
        }
    }
}
