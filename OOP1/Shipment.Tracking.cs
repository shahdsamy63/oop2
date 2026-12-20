using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public abstract partial class Shipment
    {
        private string trackingCode;
        public abstract string TrackingStatus { get; set; }
        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }
        partial void OnTrackingStatusChanged(string newStatus);
        public void UpdateTrackingStatus(string newStatus)
        {
            if (TrackingStatus == newStatus) return;
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}
