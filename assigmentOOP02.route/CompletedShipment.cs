namespace assigmentOOP02.route;

public class CompletedShipment:Shipment
{
    public DateTime CompletionDate { get; set; }

    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime completionDate)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        CompletionDate = completionDate;
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Completed On: {CompletionDate.ToShortDateString()}");
    }
}