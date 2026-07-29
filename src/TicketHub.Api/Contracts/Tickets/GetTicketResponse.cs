namespace TicketHub.Api.Contracts.Tickets;

public class GetTicketResponse
{
    public int Id { get; set; }
    public required string Store { get; set; }
    public DateTime PurchaseDate { get; set; }
    public List<GetTicketItemResponse> Items { get; set; } = [];
}