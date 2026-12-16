namespace assigmentOOP02.route;

public class Driver
{

    private int _driverId;
    private string _fullName = "Unknown";
    private string _phoneNumber = "N/A";

    public int DriverId
    {
        get { return _driverId; }
        set { if (value > 0) _driverId = value; }
    }

    public string FullName
    {
        get { return _fullName; }
        set { if (!string.IsNullOrWhiteSpace(value)) _fullName = value; }
    }

    public string PhoneNumber
    {
        get { return _phoneNumber; }
        set { if (!string.IsNullOrWhiteSpace(value)) _phoneNumber = value; }
    }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}

