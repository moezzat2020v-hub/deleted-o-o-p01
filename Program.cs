using Ass_Opp_01;

var center = new DeliveryCenter();

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Enter Shipment {i + 1} Data");

    Console.Write("TrackingCode: ");
    string code = Console.ReadLine() ?? "";

    Console.Write("Description: ");
    string desc = Console.ReadLine() ?? "";

    Console.Write("Weight: ");
    double.TryParse(Console.ReadLine(), out double weight);

    Console.Write("DeliveryFee: ");
    decimal.TryParse(Console.ReadLine(), out decimal fee);

    Console.Write("City: ");
    string city = Console.ReadLine() ?? "";

    Console.Write("Street: ");
    string street = Console.ReadLine() ?? "";

    Console.Write("Building Number: ");
    int.TryParse(Console.ReadLine(), out int building);

    var address = new DeliveryAddress(city, street, building);
    var shipment = new Shipment(code, desc, weight, fee, address);

    Console.WriteLine(center.AddShipment(shipment)
        ? "Shipment added successfully.\n"
        : "Delivery center is full.\n");
}

Console.WriteLine("--- All Shipments ---");
for (int i = 0; i < 3; i++)
{
    center[i]?.PrintShipment();
    Console.WriteLine();
}

Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine() ?? "";
var found = center[searchCode];

Console.WriteLine(found != null
    ? $"Shipment found: {found.TrackingCode} - {found.Description}"
    : "Shipment not found.");

Console.WriteLine("\n--- Struct Copy Test ---");
var original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
var copied = original;
copied.Street = "Makram Ebeid Street";
copied.BuildingNumber = 20;

Console.WriteLine($"Original Address: {original.GetFullAddress()}");
Console.WriteLine($"Copied Address: {copied.GetFullAddress()}");