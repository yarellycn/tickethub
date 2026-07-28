namespace TicketHub.Api.Contracts.Tickets;

public class CreateTicketItemRequest
{
    public required string Name { get; set; }
    public required int Quantity { get; set; }
    public required decimal UnitPrice { get; set; }
}