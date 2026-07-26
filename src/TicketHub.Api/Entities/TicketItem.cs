namespace TicketHub.Api.Entities;

public class TicketItem
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int Quantity { get; set; }
    public required decimal UnitPrice { get; set; }
    public int TicketId { get; set; }
    public required Ticket Ticket { get; set; }
}