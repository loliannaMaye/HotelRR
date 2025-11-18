using HotelRS.Models;

namespace HotelRS.Views
{
    public interface IReservationView
    {
        MReservation GetReservationInput();
        void ShowMessage(string message);
        void ClearForm();
        void DisplayGuests(IEnumerable<MGuest> guests);
        void SetNextGuestID(int nextGuestID);
        void SetNextReservationID(int nextReservationID);
    }
}
