using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }
        public abstract decimal EstimatedCost { get; set; }
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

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

        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("tracking code cant be null or whitespace");
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();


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


    }
}
