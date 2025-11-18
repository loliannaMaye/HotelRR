using System.Collections.Generic;
using HotelRS.Models;

namespace HotelRS.Repository
{
    public interface IReservationRepository
    {
        IEnumerable<MReservation> GetAll();
        MReservation GetById(int id);
        void Add(MReservation reservation);
        void Update(MReservation reservation);
        void Delete(int id);
        int GetNextReservationId();
    }
}
