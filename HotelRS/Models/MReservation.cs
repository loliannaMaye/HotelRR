using System;

namespace HotelRS.Models
{
    public class MReservation
    {
        public int ReservationID { get; set; }
        public int GuestID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string ReservationStatus { get; set; }
        public int EmployeeID { get; set; }
        public string SpecialRequests { get; set; }
        public string GuestFullName { get; set; }

        public decimal Total { get; set; }

    }
}
