namespace TicketHub.Api.Contracts.Tickets;

public class GetTicketListItemResponse
{
    public int Id { get; set; }
    public required string Store { get; set; }
    public DateTime PurchaseDate { get; set; }
}