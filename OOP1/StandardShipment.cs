using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination) :base(trackingCode,description,weight, deliveryFee, destination) {}
        private decimal estimatedCost;
        private const string status = "Out for Delivery";

        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } set { estimatedCost = value; } }
        public string TrackingStatus { get; set; }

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
    }
}
