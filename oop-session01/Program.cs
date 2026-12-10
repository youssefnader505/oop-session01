using oop_session01;
const int ShipmentCount = 2;

DeliveryCenter center = new DeliveryCenter();

//ask for shipments and add them
for (int i = 1; i <= ShipmentCount; i++)
{
    Console.WriteLine($"Enter Shipment {i} Data");

    string trackingCode;
    while (true)
    {
        Console.Write("Tracking Code: ");
        string trackingCodeInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(trackingCodeInput))
        {
            trackingCode = trackingCodeInput.Trim();
            break;
        }
        Console.WriteLine("Value cannot be empty. Try again.");
    }

    string description;
    while (true)
    {
        Console.Write("Description: ");
        string descriptionInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(descriptionInput))
        {
            description = descriptionInput.Trim();
            break;
        }
        Console.WriteLine("Value cannot be empty. Try again.");
    }

    double weight;
    while (true)
    {
        Console.Write("Weight: ");
        if (double.TryParse(Console.ReadLine(), out weight) && weight > 0)
            break;
        Console.WriteLine("Please enter a number greater than 0.");
    }

    decimal fee;
    while (true)
    {
        Console.Write("DeliveryFee: ");
        if (decimal.TryParse(Console.ReadLine(), out fee) && fee > 0)
            break;
        Console.WriteLine("Please enter a number greater than 0.");
    }

    string city;
    while (true)
    {
        Console.Write("City: ");
        string cityInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(cityInput))
        {
            city = cityInput.Trim();
            break;
        }
        Console.WriteLine("Value cannot be empty. Try again.");
    }

    string street;
    while (true)
    {
        Console.Write("Street: ");
        string streetInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(streetInput))
        {
            street = streetInput.Trim();
            break;
        }
        Console.WriteLine("Value cannot be empty. Try again.");
    }

    int buildingNumber;
    while (true)
    {
        Console.Write("Building Number: ");
        if (int.TryParse(Console.ReadLine(), out buildingNumber) && buildingNumber > 0)
            break;
        Console.WriteLine("Please enter a valid positive integer.");
    }

    DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
    Shipment shipment = new Shipment(trackingCode, description, weight, fee, address);

    if (center.AddShipment(shipment))
        Console.WriteLine("Shipment added successfully.");
    else
        Console.WriteLine("Delivery center is full. Shipment not added.");

    Console.WriteLine();
}

//Print all shipments using indexer
Console.WriteLine("All Shipments");
for (int i = 0; i < ShipmentCount; i++)
{
    Shipment s = center[i];
    if (s != null)
    {
        s.PrintShipment();
        Console.WriteLine();
    }
}

//Search by tracking code using indexer
Console.Write("Enter a tracking code to search: ");
string code = Console.ReadLine();

Shipment found = center[code];
if (found != null)
    Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
else
    Console.WriteLine("Shipment not found.");


Console.WriteLine("####################################");

Console.WriteLine("Struct");

DeliveryAddress og= new DeliveryAddress("Cairo", "Tahrir Street", 15);
DeliveryAddress cp1 = og;

cp1.Street = "Makram Ebeid Street";
cp1.BuildingNumber = 20;

Console.WriteLine($"Original Address: {og.GetFullAddress()}");
Console.WriteLine($"Copied Address: {cp1.GetFullAddress()}");
