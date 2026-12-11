using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3_oop
{
    public class DeliveryCenter
    {
        private string centerName;
        private Shipment[] shipments;
        public Driver Driver { get; set; }
        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }
        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }
        public Shipment this[int index]
        {
            get
            {
                if (shipments is not null && index >= 0 && index < shipments.Length)
                    return shipments[index];
                return null!;
            }
            set
            {
                if (shipments is not null && index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (shipments is not null && !string.IsNullOrEmpty(trackingCode))
                    for (int i = 0; i < shipments.Length; i++)
                        if (shipments[i] is not null && shipments[i].TrackingCode.ToLower() == trackingCode.ToLower())
                            return shipments[i];
                return null!;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipments is null || shipment is null)
                return false;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            if (shipments is null || string.IsNullOrEmpty(trackingCode))
                return false;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is not null && shipments[i].TrackingCode.ToLower() == trackingCode.ToLower())
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipments.Length - 1] = null!;

                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("========================================");
            if (shipments is not null && shipments.Length > 0)
                foreach (Shipment shipment in shipments)
                {
                    if (shipment is not null)
                        shipment.PrintShipment();
                }
        }
    }
}
