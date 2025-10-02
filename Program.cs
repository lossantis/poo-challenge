using poo_challenge.Models;

Console.WriteLine("============ NOKIA TEST ============");

Smartphone nokia = new Nokia(
    model: "Big Brick",
    imei: "123456",
    memory: 16,
    number: "555-123-456"
);

Console.WriteLine($"Nokia MODEL: {nokia.Model}");
Console.WriteLine($"Nokia IMEI: {nokia.IMEI}");
Console.WriteLine($"Nokia MEMORY: {nokia.Memory}");
Console.WriteLine($"Nokia NUMBER: {nokia.Number}");

nokia.InstallApp("Shopee");

nokia.MakeCall();
nokia.ReceiveCall();

Console.WriteLine("\n============ IPHONE TEST ============");

Smartphone iphone = new Iphone(
    model: "Big Brick",
    imei: "654321",
    memory: 32
);

Console.WriteLine($"Iphone MODEL: {iphone.Model}");
Console.WriteLine($"Iphone IMEI: {iphone.IMEI}");
Console.WriteLine($"Iphone MEMORY: {iphone.Memory}");
Console.WriteLine($"Iphone NUMBER: {iphone.Number}");

iphone.InstallApp("Temu");

// This calls are going to fail without number
iphone.MakeCall();
iphone.ReceiveCall();

string iphoneNumber = "555-321-654";

// Add a number
Console.WriteLine($"Adding {iphoneNumber} to Iphone...");
iphone.Number = "555-321-654";

// This call will work now
iphone.MakeCall();
iphone.ReceiveCall();