using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3_oop
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description,
            double weight, decimal deliveryFee, DeliveryAddress? destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");
            base.PrintShipment();
        }
    }
}
