using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3_oop
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee must be a positive value");
                customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (decimal)(Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(string trackingCode, string description,
            double weight, decimal deliveryFee, DeliveryAddress? destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");

            base.PrintShipment();

            Console.WriteLine($"Destination Country:{DestinationCountry}");
            Console.WriteLine($"Customs Fee:{CustomsFee} EGP");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report Generated.");
        }
    }
}
