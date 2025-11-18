using System;

namespace HotelRS.Models
{
    public class MGuest
    {
        public int GuestID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Suffix { get; set; }
        public DateTime Birthdate { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string HouseNumber { get; set; }
        public string ApartmentBuilding { get; set; }
        public string Street { get; set; }
        public string Barangay { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public int PostalCode { get; set; }
        public string Country { get; set; }
        public string CardholderName { get; set; }
        public string IDName { get; set; }
        public string IDType { get; set; }
        public string IDNumber { get; set; }

        public MGuest(string lastName, string firstName, string middleName, string suffix)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            Suffix = suffix;
        }

        public string FullName =>
            $"{LastName}, {FirstName} {MiddleName} {Suffix}".Trim();

        public string FullAddress =>
            $"{HouseNumber} {ApartmentBuilding} {Street}, {Barangay}, {City}, {StateProvince}, {PostalCode}, {Country}"
            .Replace("  ", " ")
            .Trim();

        public string AllDetailsConcatenated =>
            $"{FullName} | Birthdate: {Birthdate:yyyy-MM-dd} | Email: {Email} | Contact: {ContactNumber} | " +
            $"Address: {FullAddress} | Cardholder: {CardholderName} | ID: {IDName} ({IDType}) - {IDNumber}";
    }
}
