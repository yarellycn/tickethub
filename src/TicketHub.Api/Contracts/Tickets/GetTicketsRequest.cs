namespace TicketHub.Api.Contracts.Tickets;

public class GetTicketsRequest
{
    public string? Store { get; set; }
    public DateTime? PurchaseDateFrom { get; set; }
    public DateTime? PurchaseDateTo { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}