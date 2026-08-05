using OOP02.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.Class
{
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get => trackingCode;
            private set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    trackingCode = value;
                }
            }
        }
        public string Description
        {
            get => description;
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    description = value;
                }
            }
        }
        public double Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get => deliveryFee;
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public virtual decimal EstimatedCost
        {
            get { return deliveryFee + (decimal)(weight * 5); }
        }

        public Shipment(string _trackingCode, string _description, double _weight, decimal _deliveryFee, DeliveryAddress _destination)
        {
            TrackingCode = "DEFAULT_CODE";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50m;


            TrackingCode = _trackingCode;
            Description = _description;
            Weight = _weight;
            DeliveryFee = _deliveryFee;
            Destination = _destination;
        }
        public Shipment(string _trackingCode)
        {
            TrackingCode = "DEFAULT_CODE";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50m;
            TrackingCode = _trackingCode;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("=== Shipment Details ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
            Console.WriteLine("========================");
        }
    }

    //StandardShipment Class

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, Double weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    //ExpressShipment Class

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set { if (value >= 0) _extraFee = value; }
        }
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }
        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _extraFee = 0;
            ExtraFee = extraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    //InternationalShipment Class

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set { if (!string.IsNullOrWhiteSpace(value)) _destinationCountry = value; }
        }
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set { if (value >= 0) _customsFee = value; }
        }
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }
        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = "UNKNOWN_COUNTRY";
            _customsFee = 0;
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Dest. Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
