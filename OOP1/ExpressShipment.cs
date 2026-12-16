using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal class ExpressShipment:Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;
        private decimal estimatedCost;
        private const string status ="ready" ;
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination,decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination) {
            ExtraFee =extraFee;
        }

        public decimal ExtraFee
        {
            get{ return extraFee; }
            set{
                if (value >= 0) extraFee = value;
            }
        }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + extraFee; } set { estimatedCost = value; } }
        public string TrackingStatus { get; set; }

        public override void PrintShipment()
        {
            Console.WriteLine($"Shipment details >> trackingCode : {TrackingCode},description : {Description},weight : {Weight},deliveryFee : {DeliveryFee},Extra Fee : {ExtraFee},Estimated Cost : {EstimatedCost} ");
        }

        public string GetTrackingStatus()
        {
            return ($"Shipment {TrackingCode} is {status}.");
        }
        public string CalculateInsurance()
        {
            return ($"Shipment {TrackingCode} is {EstimatedCost * 0.08m}.");
        }
    }
}
