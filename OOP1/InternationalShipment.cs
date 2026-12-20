using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal class InternationalShipment:Shipment,ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;
        private decimal estimatedCost;
        private string status = "has been Delivered";

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination,string destinationCountry, decimal customFee) : base(trackingCode, description, weight, deliveryFee, destination) {
            DestinationCountry=destinationCountry;
            CustomsFee = customFee;
        }

        public string DestinationCountry{
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) destinationCountry = value;
                else throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.");
            }

        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >=0) customsFee =value;
                else throw new ArgumentException("CustomsFee must be greater than or equal to 0.");
            }

        }

        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + customsFee; } set { estimatedCost =value; } }
        public override string TrackingStatus
        {
            get { return status; }
            set { status = value; }
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Shipment details >> trackingCode : {TrackingCode},description : {Description},weight : {Weight},deliveryFee : {DeliveryFee},Destination Country : {DestinationCountry},Custom Fee : {CustomsFee},Estimated Cost : {EstimatedCost} ");
        }

        public virtual void GenerateCustomsReport()
        {

        }
        public string GetTrackingStatus()
        {
           return($"Shipment {TrackingCode} is {status}.");
        }
        public string CalculateInsurance()
        {
            return ($"Shipment {TrackingCode} is {EstimatedCost * 0.12m}.");

        }
        public override Shipment CopyShipment()
        {
            return new InternationalShipment(TrackingCode, Description, Weight, DeliveryFee, Destination,destinationCountry,customsFee);
        }
        public override object Clone()
        {
            return new InternationalShipment
            (
                 TrackingCode,
                 Description,
                 Weight,
                 DeliveryFee,
                 Destination.DeepCopy(),
                 destinationCountry,
                 customsFee
            );
        }
    }
}
