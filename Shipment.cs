using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_09
{
    public abstract partial class Shipment
    {
        // Static field: shared by all shipments
        public static int TotalShipmentsCreated;

        // Static constructor: runs once, automatically
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public string TrackingCode { get; set; }
        public decimal Weight { get; set; }
        public DeliveryAddress DeliveryAddress { get; set; }

        public abstract string ShipmentType { get; }
        public abstract decimal EstimatedCost { get; }

        protected Shipment(string code, decimal weight, DeliveryAddress address, string status)
        {
            TrackingCode = code;
            Weight = weight;
            DeliveryAddress = address;
            TrackingStatus = status;
            TotalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

        public Shipment CopyShipment() => DeepCopy();

        public Shipment ShallowCopy() => (Shipment)MemberwiseClone();

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.DeliveryAddress = new DeliveryAddress(DeliveryAddress.City, DeliveryAddress.Street);
            return copy;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"{TrackingCode} | {ShipmentType} | {Weight} KG | " +
                              $"{DeliveryAddress.City} | Cost: {EstimatedCost}");
        }

        // Implementation of the partial method declared in Shipment.Tracking.cs
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
