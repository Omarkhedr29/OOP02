using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Class
{
    public class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] _shipments = new Shipment[20];
        private int _shipmentCount = 0;
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipmentCount; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return null;
            }
        }
        public void AddShipment(Shipment shipment)
        {
            if (_shipmentCount < 20)
            {
                _shipments[_shipmentCount] = shipment;
                _shipmentCount++;
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Center is full. Cannot add more shipments.");
            }
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipmentCount; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _shipmentCount - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }
                    _shipments[_shipmentCount - 1] = null;
                    _shipmentCount--;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine("\n==================================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("==================================================");

            for (int i = 0; i < _shipmentCount; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("\n--------------------------------------------------\n");
            }
        }
    }
}
