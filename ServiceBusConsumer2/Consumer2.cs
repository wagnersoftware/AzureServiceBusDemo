using Azure.Messaging.ServiceBus;

string connectionString = "<YOUR_CONNECTION_STRING>";
string topicName = "mytopic";
string subscriptionName = "sub2";

await using var client = new ServiceBusClient(connectionString);
ServiceBusProcessor processor = client.CreateProcessor(topicName, subscriptionName, new ServiceBusProcessorOptions());

// Event Handler
processor.ProcessMessageAsync += async args =>
{
    string body = args.Message.Body.ToString();
    Console.WriteLine($"Sub2 received: {body}");
    await args.CompleteMessageAsync(args.Message);
};

processor.ProcessErrorAsync += args =>
{
    Console.WriteLine($"Error: {args.Exception.Message}");
    return Task.CompletedTask;
};

await processor.StartProcessingAsync();
Console.WriteLine("Consumer2 running. Push enter to end process.");
Console.ReadLine();

await processor.StopProcessingAsync();
