namespace assigmentOOP02.route;

public class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        if (shipment != null)
        {
            shipment.PrintShipment();
            Console.WriteLine("---------------------------------");
        }
    }
}