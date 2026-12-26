namespace Assignment_09;

public abstract partial class Shipment
{
    public string TrackingStatus { get; private set; }

    // Partial method declaration
    partial void OnTrackingStatusChanged(string newStatus);

    public string GetTrackingStatus() => TrackingStatus;

    public void UpdateTrackingStatus(string newStatus)
    {
        TrackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }
}
