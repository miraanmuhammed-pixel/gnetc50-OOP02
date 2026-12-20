namespace assigmentOOP02.route;



    public abstract partial class Shipment
    {
        public string TrackingStatus { get; private set; }

        //10 Partial Method
        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }
}