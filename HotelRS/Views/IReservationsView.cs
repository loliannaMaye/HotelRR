using System.Collections.Generic;
using HotelRS.Models;

namespace HotelRS.Views
{
    public interface IReservationsView
    {
        void DisplayReservations(IEnumerable<MReservation> reservations);
        void ShowMessage(string message);
    }
}
