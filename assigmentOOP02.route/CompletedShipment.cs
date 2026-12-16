namespace assigmentOOP02.route;

public sealed class CompletedShipment : Shipment
{
    public DateTime CompletionDate { get; set; }

    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime completionDate)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        CompletionDate = completionDate;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public override void PrintShipment()
    {
        Console.WriteLine($"[{GetType().Name}]");
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Completed On: {CompletionDate.ToShortDateString()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}