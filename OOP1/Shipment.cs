using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public abstract partial class Shipment:ICloneable
    {
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        static public int TotalShipmentsCreated;
        public DeliveryAddress Destination { get; set; }
        public abstract decimal EstimatedCost { get; set; }
        public string Description
        {
            get { return description; }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if(value > 0)
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }


        //public virtual decimal EstimatedCost
        //{
        //    get { return (deliveryFee+(weight*5)); }
        //}

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");

        }
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("tracking code cant be null or whitespace");
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();

            ++TotalShipmentsCreated;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee,DeliveryAddress? destination):this(trackingCode)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) DeliveryFee = newFee;
        }
        public abstract void PrintShipment();

        //public virtual void PrintShipment()
        //{
        //    Console.WriteLine($"Shipment details >> trackingCode is {trackingCode},description is {description},weight is {weight},deliveryFee is {deliveryFee},destination is {Destination.GetFullAddress()} ");
        //}

        public void UpdateWeight(decimal shipmentWeight)
        {
            Weight = shipmentWeight;
        }

        public void UpdateWeight(decimal shipmentWeight,decimal extraWeight)
        {
            Weight = shipmentWeight+extraWeight;
        }

        //public Shipment CopyShipment(Shipment shipment)
        //{
        //    return (Shipment)shipment.MemberwiseClone();
        //}
        public abstract Shipment CopyShipment();
        public Shipment ShallowCopy()
        {
            ++TotalShipmentsCreated;
            return (Shipment)MemberwiseClone();

        }
        public Shipment DeepCopy()=>(Shipment)Clone();
        
        public abstract object Clone();
        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {TrackingStatus}");

        }

    }
}
