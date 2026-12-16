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

        // New Method: RemoveShipment
        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    _shipments[i] = null; // Remove shipment
                    return true;
                }
            }
            return false;
        }

        // New Method: PrintAllShipments
        public void PrintAllShipments()
        {
            Console.WriteLine($"\n=== Shipments in {CenterName} ===");
            Console.WriteLine($"Driver: {(AssignedDriver != null ? AssignedDriver.FullName : "Unassigned")}");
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
}