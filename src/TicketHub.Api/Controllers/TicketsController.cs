using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    [HttpGet]
    public async Task<IActionResult> GetTicketsPaginated(
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page <= 0)
        {
            return BadRequest("Page must be greater than zero.");
        }

        if (pageSize <= 0)
        {
            return BadRequest("Page size must be greater than zero.");
        }

        if (pageSize > 100)
        {
            return BadRequest("Page size cannot be greater than 100.");
        }

        long ticketsToSkip = (long)pageSize * (page - 1);

        if (ticketsToSkip > int.MaxValue)
        {
            return BadRequest("Requested page is too large.");
        }

        int totalCount = await _dbContext.Tickets.CountAsync(cancellationToken);

        List<GetTicketListItemResponse> paginatedResult = await _dbContext.Tickets
            .AsNoTracking()
            .OrderByDescending(ticket => ticket.PurchaseDate)
            .ThenByDescending(ticket => ticket.Id)
            .Skip((int)ticketsToSkip)
            .Take(pageSize)
            .Select(ticket => new GetTicketListItemResponse
            {
                Id = ticket.Id,
                Store = ticket.Store,
                PurchaseDate = ticket.PurchaseDate
            }).ToListAsync(cancellationToken);

        GetTicketsResponse result = new()
        {
            Items = paginatedResult,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTicket(int id, CancellationToken cancellationToken)
    {
        Ticket? ticket = await _dbContext.Tickets
            .AsNoTracking()
            .Include(ticket => ticket.Items)
            .SingleOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);

        if (ticket is null)
        {
            return NotFound($"No ticket found with id {id}.");
        }

        GetTicketResponse response = new()
        {
            Id = ticket.Id,
            Store = ticket.Store,
            PurchaseDate = ticket.PurchaseDate,
            Items = ticket.Items.Select(item => new GetTicketItemResponse
            {
                Name = item.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList(),
        };

        return Ok(response);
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
