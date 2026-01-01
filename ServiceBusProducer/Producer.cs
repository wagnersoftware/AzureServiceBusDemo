using Azure.Messaging.ServiceBus;

string connectionString = "<YOUR_CONNECTION_STRING>";
string topicName = "mytopic";

//create client
await using var client = new ServiceBusClient(connectionString);
ServiceBusSender sender = client.CreateSender(topicName);

// sebd nmessages
for (int i = 1; i <= 5; i++)
{
    ServiceBusMessage message = new ServiceBusMessage($"Message {i}");
    await sender.SendMessageAsync(message);
    Console.WriteLine($"Sent: Message {i}");
}

Console.WriteLine("All messages have been sent.");
