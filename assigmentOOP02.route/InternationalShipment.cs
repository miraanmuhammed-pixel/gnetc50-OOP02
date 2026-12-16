namespace assigmentOOP02.route;

public class InternationalShipment:Shipment
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee;

    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    // Including CustomsFee in EstimatedCost for international shipments
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
    }
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Generating standard customs report for {DestinationCountry}...");
    }

}