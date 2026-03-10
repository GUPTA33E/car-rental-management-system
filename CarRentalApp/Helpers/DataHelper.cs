using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Helpers
{
    public static class DataHelper
    {
        private static string DataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "CarRentalMS", "data.json");

        private static AppData _data = null!;

        public static AppData Data
        {
            get
            {
                if (_data == null) Load();
                return _data!;
            }
        }

        public static void Load()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DataPath)!);
                if (File.Exists(DataPath))
                {
                    string json = File.ReadAllText(DataPath);
                    _data = JsonConvert.DeserializeObject<AppData>(json) ?? new AppData();
                }
                else
                {
                    _data = new AppData();
                    SeedData();
                    Save();
                }
            }
            catch
            {
                _data = new AppData();
                SeedData();
                Save();
            }
        }

        public static void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DataPath)!);
            string json = JsonConvert.SerializeObject(_data, Formatting.Indented);
            File.WriteAllText(DataPath, json);
        }

        private static void SeedData()
        {
            // Admin user
            _data.Users.Add(new User
            {
                Id = 1,
                FullName = "Administrator",
                Email = "admin@carrental.com",
                Phone = "9999999999",
                Password = "admin123",
                DrivingLicense = "ADMIN001",
                IsAdmin = true,
                RegisteredOn = DateTime.Now
            });

            // Sample cars
            var cars = new List<Car>
            {
                new Car { Id=1, Name="Maruti Suzuki Swift", Brand="Maruti Suzuki", FuelType="Petrol", SeatingCapacity=5, PricePerDay=1500, IsAvailable=true, Color="Red", Year=2023, Description="Compact hatchback, perfect for city drives." },
                new Car { Id=2, Name="Hyundai Creta", Brand="Hyundai", FuelType="Diesel", SeatingCapacity=5, PricePerDay=2500, IsAvailable=true, Color="White", Year=2023, Description="Premium SUV with advanced features." },
                new Car { Id=3, Name="Tata Nexon", Brand="Tata Motors", FuelType="Petrol", SeatingCapacity=5, PricePerDay=2200, IsAvailable=true, Color="Blue", Year=2023, Description="Safe and stylish compact SUV." },
                new Car { Id=4, Name="Mahindra Scorpio", Brand="Mahindra", FuelType="Diesel", SeatingCapacity=7, PricePerDay=3000, IsAvailable=true, Color="Black", Year=2022, Description="Powerful SUV for tough terrains." },
                new Car { Id=5, Name="Toyota Innova Crysta", Brand="Toyota", FuelType="Diesel", SeatingCapacity=8, PricePerDay=3500, IsAvailable=true, Color="Silver", Year=2023, Description="Premium MPV, ideal for family trips." },
                new Car { Id=6, Name="Honda City", Brand="Honda", FuelType="Petrol", SeatingCapacity=5, PricePerDay=2000, IsAvailable=true, Color="White", Year=2023, Description="Elegant sedan with great fuel economy." },
                new Car { Id=7, Name="Kia Seltos", Brand="Kia", FuelType="Petrol", SeatingCapacity=5, PricePerDay=2800, IsAvailable=true, Color="Gray", Year=2023, Description="Feature-packed compact SUV." },
                new Car { Id=8, Name="MG Hector", Brand="MG Motors", FuelType="Petrol", SeatingCapacity=5, PricePerDay=3200, IsAvailable=false, Color="Red", Year=2022, Description="Internet car with panoramic sunroof." },
            };
            _data.Cars.AddRange(cars);
        }

        public static int GetNextUserId()
        {
            return _data.Users.Count > 0 ? _data.Users.Max(u => u.Id) + 1 : 1;
        }

        public static int GetNextBookingId()
        {
            return _data.Bookings.Count > 0 ? _data.Bookings.Max(b => b.Id) + 1 : 1;
        }

        public static int GetNextCarId()
        {
            return _data.Cars.Count > 0 ? _data.Cars.Max(c => c.Id) + 1 : 1;
        }

        public static User? AuthenticateUser(string email, string password)
        {
            return _data.Users.FirstOrDefault(u =>
                (u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) ||
                 u.FullName.Equals(email, StringComparison.OrdinalIgnoreCase)) &&
                u.Password == password && !u.IsAdmin);
        }

        public static User? AuthenticateAdmin(string username, string password)
        {
            return _data.Users.FirstOrDefault(u => u.IsAdmin &&
                (u.Email.Equals(username, StringComparison.OrdinalIgnoreCase) ||
                 username == "admin") &&
                u.Password == password);
        }
    }

    public static class AppState
    {
        public static User? CurrentUser { get; set; }
        public static Car? SelectedCar { get; set; }
        public static Booking? CurrentBooking { get; set; }
    }
}
