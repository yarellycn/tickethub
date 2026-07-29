using TicketHub.Api.Contracts.Tickets;

namespace TicketHub.Tests.Tickets;

internal static class TicketTestData
{
    public static CreateTicketRequest CreateValidRequest()
    {
        return new CreateTicketRequest
        {
            Store = "Carrefour",
            PurchaseDate = new DateTime(2026, 7, 28),
            Items =
            [
                new CreateTicketItemRequest
                {
                    Name = "Milk",
                    Quantity = 2,
                    UnitPrice = 1.50m
                },
                new CreateTicketItemRequest
                {
                    Name = "Bread",
                    Quantity = 1,
                    UnitPrice = 2.20m
                }
            ]
        };
    }
}