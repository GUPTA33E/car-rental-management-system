using System;
using System.Collections.Generic;

namespace CarRentalManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Password { get; set; } = "";
        public string DrivingLicense { get; set; } = "";
        public DateTime RegisteredOn { get; set; } = DateTime.Now;
        public bool IsAdmin { get; set; } = false;
    }

    public class Car
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string FuelType { get; set; } = "";
        public int SeatingCapacity { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string ImagePath { get; set; } = "";
        public string Description { get; set; } = "";
        public string Color { get; set; } = "";
        public int Year { get; set; }
    }

    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string UserEmail { get; set; } = "";
        public int CarId { get; set; }
        public string CarName { get; set; } = "";
        public decimal PricePerDay { get; set; }
        public int RentalDays { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.Now;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Pending";  // Pending, Confirmed, Completed, Cancelled
        public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid, Paid, Verified
        public string TransactionId { get; set; } = "";
        public string PaymentScreenshotPath { get; set; } = "";
    }

    public class AppData
    {
        public List<User> Users { get; set; } = new List<User>();
        public List<Car> Cars { get; set; } = new List<Car>();
        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
