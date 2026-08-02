using System.Linq.Expressions;
using TicketHub.Api.Entities;

namespace TicketHub.Api.Filters.Tickets;

public static class TicketFilterExpressionBuilder
{
    public static Expression<Func<Ticket, bool>> Build(
        string? store,
        DateTime? purchaseDateFrom,
        DateTime? purchaseDateTo)
    {
        return ticket =>
            (string.IsNullOrWhiteSpace(store) ||
                ticket.Store.Contains(store)) &&
            (!purchaseDateFrom.HasValue ||
                ticket.PurchaseDate >= purchaseDateFrom.Value) &&
            (!purchaseDateTo.HasValue ||
                ticket.PurchaseDate <= purchaseDateTo.Value);
    }
}