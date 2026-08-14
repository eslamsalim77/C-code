using System;

namespace ConsoleApp
{
    public struct DeliveryAddress
    {
        private string street = string.Empty;
        private string city = string.Empty;
        private string zipCode = string.Empty;

        public string Street
        {
            get { return street; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    street = value;
                else
                    street = "Unknown Street";
            }
        }

        public string City
        {
            get { return city; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    city = value;
                else
                    city = "Unknown City";
            }
        }

        public string ZipCode
        {
            get { return zipCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    zipCode = value;
                else
                    zipCode = "00000";
            }
        }

        public DeliveryAddress(string street, string city, string zipCode)
        {
            Street = street;
            City = city;
            ZipCode = zipCode;
        }

        public override string ToString()
        {
            return Street + ", " + City + ", " + ZipCode;
        }
    }
}
