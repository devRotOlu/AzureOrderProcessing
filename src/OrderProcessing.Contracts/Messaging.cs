using System.Text.Json;

namespace OrderProcessing.Contracts;

public static class MessageTypes
{
    public const string OrderCreated = "OrderCreated";
}

public static class ContractJson
{
    public static readonly JsonSerializerOptions Options =
        new(JsonSerializerDefaults.Web);
}

public static class MessagingNames
{
    public const string OrderEventsTopic = "order-events";
}