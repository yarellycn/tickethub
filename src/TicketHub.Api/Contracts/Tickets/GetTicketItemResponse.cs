namespace TicketHub.Api.Contracts.Tickets;

public class GetTicketItemResponse
{
    public required string Name { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}