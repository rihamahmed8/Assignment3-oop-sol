using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3_oop
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee must be a positive value");
                extraFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (decimal)(Weight * 5) + ExtraFee;
            }
        }
        public ExpressShipment(string trackingCode, string description,
            double weight, decimal deliveryFee, DeliveryAddress? destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");

            base.PrintShipment();

            Console.WriteLine($"Extra Fee:{ExtraFee} EGP");
        }
    }
}
