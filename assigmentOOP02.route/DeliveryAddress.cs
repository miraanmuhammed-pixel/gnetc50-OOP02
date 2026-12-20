namespace assigmentOOP02.route;

public struct DeliveryAddress
{
    //1. Keep DeliveryAddress as a struct (Value Object)
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
    public override string ToString() => $"{City}, {Street}";
}