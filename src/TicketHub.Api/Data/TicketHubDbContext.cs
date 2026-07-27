using Microsoft.EntityFrameworkCore;
using TicketHub.Api.Entities;

namespace TicketHub.Api.Data;

public class TicketHubDbContext(DbContextOptions<TicketHubDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets { get; set; }

    public DbSet<TicketItem> TicketItems { get; set; }
}