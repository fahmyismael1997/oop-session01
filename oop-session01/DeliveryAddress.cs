using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace oop_session01
{
    internal struct DeliveryAddress
    {
        string City;
        string Street;
        int BuildingNumber;

        public DeliveryAddress(int buildingNumber, string street, string city)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street} , {City}";

        }
    }
}