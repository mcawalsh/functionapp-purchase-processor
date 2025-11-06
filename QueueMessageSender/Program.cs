using System.Text.Json;
using Azure.Storage.Queues;

var connectionString = "UseDevelopmentStorage=true";

var queueName = "purchases";

var clientOptions = new QueueClientOptions
{
    MessageEncoding = QueueMessageEncoding.None
};

var queueClient = new QueueClient(connectionString, queueName, clientOptions);
queueClient.CreateIfNotExists();

Console.Write("Enter customer name: ");
var customerName = Console.ReadLine();

Console.Write("How many items? ");
int itemCount = int.Parse(Console.ReadLine() ?? "0");

var items = new List<Item>();
for (int i = 0; i < itemCount; i++)
{
    var item = new  Item();
    Console.WriteLine($"\nItem #{i + 1}");
    Console.Write("Name: ");
    item.Name = Console.ReadLine();

    Console.Write("Quantity: ");
    item.Quantity = int.Parse(Console.ReadLine() ?? "1");

    Console.Write("Price: ");
    item.Price = decimal.Parse(Console.ReadLine() ?? "0");

    items.Add(item);
}

var purchase = new Purchase
{
    PurchaseId = Guid.NewGuid().ToString(),
    CustomerId = customerName?.Trim().Replace(" ", "-").ToLower(),
    Items = items,
    Timestamp = DateTime.UtcNow
};

var json = JsonSerializer.Serialize(purchase);

queueClient.SendMessage(json);

Console.WriteLine("\nPurchase message sent to queue:");
Console.WriteLine(json);

public class Purchase
{
    public string PurchaseId { get; set; }
    public string CustomerId { get; set; }
    public List<Item> Items { get; set; }
    public DateTime Timestamp { get; set; }
}

public class Item
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}