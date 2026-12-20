using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination) :base(trackingCode,description,weight, deliveryFee, destination) {}
        private decimal estimatedCost;
        private string status = "Out for Delivery";

        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } set { estimatedCost = value; } }
        public override string TrackingStatus
        {
            get { return status; }
            set { status = value; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Shipment details >> trackingCode : {TrackingCode},description : {Description},weight : {Weight} ,deliveryFee : {DeliveryFee},Estimated Cost : {EstimatedCost} ");
        }

        public string GetTrackingStatus()
        {
            return ($"Shipment {TrackingCode} is {status}.");
        }

        public string CalculateInsurance()
        {
            return ($"Shipment {TrackingCode} is {EstimatedCost * 0.05m}.");
        }

        public override Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode,Description,Weight,DeliveryFee,Destination); 
        }

        public override object Clone()
        {
            return new StandardShipment
            (
                 TrackingCode,
                 Description,
                 Weight,
                 DeliveryFee,
                 Destination.DeepCopy()
            );
        }
    }
}
