namespace TicketHub.Api.Entities;
public class Ticket
{
    public int Id { get; set; }
    public required string Store { get; set; }
    public required DateTime PurchaseDate { get; set; }
    public List<TicketItem> Items { get; set; } = [];
}