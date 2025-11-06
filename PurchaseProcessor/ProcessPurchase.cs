using System;
using System.Text.Json;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace PurchaseProcessor;

public static class ProcessPurchase
{
    [FunctionName("ProcessPurchase")]
    [return: Queue("purchases-processed", Connection = "AzureWebJobsStorage")]
    public static string Run([QueueTrigger("purchases", Connection = "AzureWebJobsStorage")] string queueMessage, ILogger log)
    {
        log.LogInformation($"Received queue message: {queueMessage}");

        var clean = queueMessage
            .Replace("\r", "")
            .Replace("\n", "")
            .Trim();

        var purchase = JsonSerializer.Deserialize<Purchase>(clean);

        var processed = new
        {
            purchase.PurchaseId,
            purchase.CustomerId,
            purchase.Items,
            ProcessedAt = DateTime.UtcNow
        };

        log.LogInformation($"Processed purchase for {purchase.CustomerId}");
        return JsonSerializer.Serialize(processed);
    }
}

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