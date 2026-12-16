using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public interface ITrackable
    {
        public string TrackingStatus { get; set; }
        string GetTrackingStatus();

    }
}
