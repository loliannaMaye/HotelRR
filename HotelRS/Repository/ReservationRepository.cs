using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HotelRS.Repository
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly string _connectionString;

        public ReservationRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IEnumerable<MReservation> GetAll()
        {
            var reservations = new List<MReservation>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                      SELECT r.ReservationID, r.GuestID, r.RoomID, r.CheckInDate, r.CheckOutDate, r.Total, r.ReservationStatus, r.EmployeeID, r.SpecialRequests,
                             CONCAT(g.LastName, ', ', g.FirstName) AS GuestFullName
                      FROM Reservations_tbl r
                      LEFT JOIN Guests_tbl g ON r.GuestID = g.GuestID";  // Assumes Guests_tbl exists
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservations.Add(new MReservation
                        {
                            ReservationID = Convert.ToInt32(reader["ReservationID"]),
                            GuestID = Convert.ToInt32(reader["GuestID"]),
                            RoomID = Convert.ToInt32(reader["RoomID"]),
                            CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                            CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                            Total = Convert.ToDecimal(reader["Total"]),
                            ReservationStatus = reader["ReservationStatus"].ToString(),
                            EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                            SpecialRequests = reader["SpecialRequests"].ToString(),
                            GuestFullName = reader["GuestFullName"]?.ToString()
                        });
                    }
                }
            }
            return reservations;
        }

        public MReservation GetById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                      SELECT r.ReservationID, r.GuestID, r.RoomID, r.CheckInDate, r.CheckOutDate, r.Total, r.ReservationStatus, r.EmployeeID, r.SpecialRequests,
                             CONCAT(g.LastName, ', ', g.FirstName) AS GuestFullName
                      FROM Reservations_tbl r
                      LEFT JOIN Guests_tbl g ON r.GuestID = g.GuestID
                      WHERE r.ReservationID = @id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MReservation
                            {
                                ReservationID = Convert.ToInt32(reader["ReservationID"]),
                                GuestID = Convert.ToInt32(reader["GuestID"]),
                                RoomID = Convert.ToInt32(reader["RoomID"]),
                                CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                                CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                                Total = Convert.ToDecimal(reader["Total"]),
                                ReservationStatus = reader["ReservationStatus"].ToString(),
                                EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                                SpecialRequests = reader["SpecialRequests"].ToString(),
                                GuestFullName = reader["GuestFullName"]?.ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void Add(MReservation reservation)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Reservations_tbl (GuestID, RoomID, CheckInDate, CheckOutDate, Total, ReservationStatus, EmployeeID, SpecialRequests) VALUES (@GuestID, @RoomID, @CheckInDate, @CheckOutDate, @Total, @ReservationStatus, @EmployeeID, @SpecialRequests)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GuestID", reservation.GuestID);
                    cmd.Parameters.AddWithValue("@RoomID", reservation.RoomID);
                    cmd.Parameters.AddWithValue("@CheckInDate", reservation.CheckInDate);
                    cmd.Parameters.AddWithValue("@CheckOutDate", reservation.CheckOutDate);
                    cmd.Parameters.AddWithValue("@Total", reservation.Total);
                    cmd.Parameters.AddWithValue("@ReservationStatus", reservation.ReservationStatus);
                    cmd.Parameters.AddWithValue("@EmployeeID", reservation.EmployeeID);
                    cmd.Parameters.AddWithValue("@SpecialRequests", reservation.SpecialRequests ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(MReservation reservation)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE Reservations_tbl SET GuestID = @GuestID, RoomID = @RoomID, CheckInDate = @CheckInDate, CheckOutDate = @CheckOutDate, Total = @Total, ReservationStatus = @ReservationStatus, EmployeeID = @EmployeeID, SpecialRequests = @SpecialRequests WHERE ReservationID = @ReservationID";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReservationID", reservation.ReservationID);
                    cmd.Parameters.AddWithValue("@GuestID", reservation.GuestID);
                    cmd.Parameters.AddWithValue("@RoomID", reservation.RoomID);
                    cmd.Parameters.AddWithValue("@CheckInDate", reservation.CheckInDate);
                    cmd.Parameters.AddWithValue("@CheckOutDate", reservation.CheckOutDate);
                    cmd.Parameters.AddWithValue("@Total", reservation.Total);
                    cmd.Parameters.AddWithValue("@ReservationStatus", reservation.ReservationStatus);
                    cmd.Parameters.AddWithValue("@EmployeeID", reservation.EmployeeID);
                    cmd.Parameters.AddWithValue("@SpecialRequests", reservation.SpecialRequests ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Reservations_tbl WHERE ReservationID = @id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetNextReservationId()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT ISNULL(MAX(ReservationID), 0) + 1 FROM Reservations_tbl";
                using (var cmd = new SqlCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}
