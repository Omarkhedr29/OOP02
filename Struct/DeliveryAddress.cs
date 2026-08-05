using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Struct
{
    public struct DeliveryAddress
    {
        public string city { get; set; }
        public string street { get; set; }
        public int buildingNumber { get; set; }

        public DeliveryAddress(string _city, string _street, int _buildingNumber)
        {
            city = _city;
            street = _street;
            buildingNumber = _buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"City : {city} , Street : {street}, Building Number : {buildingNumber}";
        }
    }
}
