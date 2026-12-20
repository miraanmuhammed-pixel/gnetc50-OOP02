namespace assigmentOOP02.route;

public abstract partial class Shipment
{
    // 4. Static Field 
    public static int TotalShipmentsCreated;

    private string _trackingCode = "DEFAULT";
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    // 5. Static Constructor
    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    // Abstract Members 
    public abstract decimal EstimatedCost { get; }
    public abstract void PrintShipment();

    // Constructor 1 (Chaining)
    protected Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Default City", "Default Street", 1))
    {
    }

    // Constructor 2
    protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
        TrackingStatus = "In Transit"; 

       
        TotalShipmentsCreated++;
    }

    // 6. Static Method 
    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    // 1. Object Copying (تتنفذ في الكلاسات الأبناء لأن Shipment عبارة عن abstract)
    public abstract Shipment CopyShipment();

    // 2. Shallow Copy باستخدام MemberwiseClone
    public Shipment ShallowCopy()
    {
        return (Shipment)this.MemberwiseClone();
    }

    // 3. Deep Copy 
    public virtual Shipment DeepCopy()
    {
        Shipment cloned = (Shipment)this.MemberwiseClone();
        cloned.Destination = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
        return cloned;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

    // 10. Partial Method
    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
}
