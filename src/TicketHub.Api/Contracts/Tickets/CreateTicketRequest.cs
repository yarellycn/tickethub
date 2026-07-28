namespace TicketHub.Api.Contracts.Tickets;

public class CreateTicketRequest
{
    public string Store { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }

    public List<CreateTicketItemRequest> Items { get; set; } = [];
}