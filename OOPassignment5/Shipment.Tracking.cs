using System;

namespace Csharp
{
    // ---------------------------------------------------------------------------------
    // Shipment.Tracking.cs : tracking-related members of the Shipment partial class.
    // ---------------------------------------------------------------------------------
    public abstract partial class Shipment : ITrackable
    {
        private string _trackingStatus = "Ready";

        public string TrackingStatus
        {
            get { return _trackingStatus; }
        }

        // Used by the constructors of the child classes to set the first status (no notification)
        protected void SetInitialTrackingStatus(string status)
        {
            if (!string.IsNullOrWhiteSpace(status))
            {
                _trackingStatus = status;
            }
        }

        // ITrackable
        public string GetTrackingStatus()
        {
            if (string.Equals(_trackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase))
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }
            return $"Shipment {TrackingCode} is {_trackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return; // keep the previous valid status
            }

            _trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus); // partial method call
        }

        // Partial method DECLARATION (implemented in Shipment.cs).
        // If it had no implementation, the compiler would simply remove the declaration and the calls.
        partial void OnTrackingStatusChanged(string newStatus);
    }
}