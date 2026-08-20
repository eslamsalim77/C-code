using System;

namespace ConsoleApp
{
    public class Driver
    {
        private int driverId;
        private string fullName = string.Empty;
        private string phoneNumber = string.Empty;

        public int DriverId
        {
            get { return driverId; }
            set
            {
                if (value > 0)
                    driverId = value;
                else
                    driverId = 1;
            }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fullName = value;
                else
                    fullName = "Unknown Driver";
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    phoneNumber = value;
                else
                    phoneNumber = "0000000000";
            }
        }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        public Driver()
            : this(1, "Unknown Driver", "0000000000")
        {
        }
    }
}
