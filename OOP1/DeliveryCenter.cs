using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public class DeliveryCenter
    {
         private Shipment[]shipments;
        private string centerName;
        private int capacity = 20;
        public DeliveryCenter(){ shipments = new Shipment[capacity]; }

        public Shipment this[int index]
        {
            get {
                if (index >= capacity || index < 0)
                    throw new ArgumentException("");
                return shipments[index]; }
            set
            {
                if (index >= capacity || index < 0) return;
                    shipments[index] = value; }
        }

        public Shipment this[string trackCode]
        {
            get
            {
                foreach(Shipment shipment in shipments)
                {
                    if (shipment!=null && shipment.TrackingCode == trackCode)
                        return shipment;
                }
                 throw new ArgumentException("");
                
            }

        }

        public string CenterName
        {
            get{return centerName;}
            set {if(!string.IsNullOrWhiteSpace(value)) centerName = value; }

        }
        public string AddShipment(Shipment shipment)
        {
            for (int i=0; i<shipments.Length;++i)
            {
                if (shipments[i] == null)
                   { shipments[i] = shipment;
                    return "shipment added successfully";
                }


            }
            return "center is full";

        }

        public string RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; ++i)
            {
                if (shipments[i]!= null&& shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return "shipment removed successfully";
                }


            }
            return "shipment not found";

        }



        public void PrintAllShipments()
        {

            foreach (Shipment shipment in shipments)
            {
                if (shipment!= null )
                  shipment.PrintShipment();
            }

        }

        public Driver Driver { get; set; }
        public void PrintTrackingStatuses()
        {

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    ITrackable t = (ITrackable)shipment;
                    Console.WriteLine(t.GetTrackingStatus());
                   
                  

                }
            }

        }
        


    }
}
