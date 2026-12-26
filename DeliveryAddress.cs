using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_09
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
        }
    }

}
