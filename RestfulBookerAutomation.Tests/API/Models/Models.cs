using System;

namespace RestfulBookerAutomation.Tests.API.Models
{
    public class AuthRequest
    {
        public string Username { get; set; } = "admin";
        public string Password { get; set; } = "password123";
    }

    public class AuthResponse
    {
        public string Token { get; set; }
    }

    public class BookingDates
    {
        public string Checkin { get; set; }
        public string Checkout { get; set; }
    }

    public class Booking
    {
        public int Roomid { get; set; } = 1;
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public bool Depositpaid { get; set; }
        public BookingDates Bookingdates { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class BookingResponse
    {
        public int Bookingid { get; set; }
        public Booking Booking { get; set; }
    }
}
