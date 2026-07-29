using Microsoft.AspNetCore.Mvc;
using TicketHub.Api.Contracts.Tickets;
using TicketHub.Api.Data;
using TicketHub.Api.Entities;

namespace TicketHub.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly TicketHubDbContext _dbContext;

    public TicketsController(TicketHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Store))
        {
            return BadRequest("Store name cannot be empty.");
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            return BadRequest("Items list cannot be empty.");
        }

        foreach (CreateTicketItemRequest item in request.Items)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                return BadRequest("Item name cannot be empty.");
            }

            if (item.Quantity <= 0)
            {
                return BadRequest("Item quantity must be greater than zero.");
            }

            if (item.UnitPrice < 0)
            {
                return BadRequest("Item unit price must not be negative.");
            }
        }

        Ticket ticket = new()
        {
            Store = request.Store,
            PurchaseDate = request.PurchaseDate,
            Items = request.Items.Select(item => new TicketItem
            {
                Name = item.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

        _dbContext.Tickets.Add(ticket);
        await _dbContext.SaveChangesAsync(cancellationToken);

        CreateTicketResponse response = new()
        {
            Id = ticket.Id
        };

        return Created($"/api/tickets/{ticket.Id}", response);
    }
}
