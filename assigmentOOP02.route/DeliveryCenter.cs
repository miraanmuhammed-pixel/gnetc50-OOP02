namespace assigmentOOP02.route;

public class DeliveryCenter
{
    private Shipment[] _shipments = new Shipment[10];
    public string CenterName { get; set; }
    public Driver? AssignedDriver { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Integer Indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
                return _shipments[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

    // String Indexer (Case-insensitive search)
    public Shipment this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return null;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    return _shipments[i];
                }
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null) return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null &&
                string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine($"\n=== Shipments in {CenterName} ===");
        if (AssignedDriver != null)
            Console.WriteLine($"Driver: {AssignedDriver.FullName}");

        bool hasShipments = false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("---------------------------------");
                hasShipments = true;
            }
        }

        if (!hasShipments)
        {
            Console.WriteLine("No shipments currently stored.");
        }
    }

    // الإضافة الجديدة لـ Assignment 04
    public void PrintTrackingStatuses()
    {
        Console.WriteLine($"\n=== Tracking Statuses in {CenterName} ===");
        bool hasTrackable = false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] is ITrackable trackableShipment)
            {
                Console.WriteLine(trackableShipment.GetTrackingStatus());
                hasTrackable = true;
            }
        }

        if (!hasTrackable)
        {
            Console.WriteLine("No trackable shipments currently stored.");
        }
    }
}
