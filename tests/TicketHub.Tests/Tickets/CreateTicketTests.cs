using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TicketHub.Api.Contracts.Tickets;
using TicketHub.Api.Data;
using TicketHub.Api.Entities;
using TicketHub.Tests.Infrastructure;

namespace TicketHub.Tests.Tickets;

public class CreateTicketTests : IClassFixture<TicketHubApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly TicketHubApiFactory _factory;

    private static CreateTicketRequest CreateValidRequest()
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

    public CreateTicketTests(TicketHubApiFactory factory)
    {
        _client = factory.CreateClient();
        _factory = factory;
    }

    public async Task InitializeAsync()
    {
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public async Task CreateTicket_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithValidRequest_ReturnsGeneratedId()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        CreateTicketResponse? responseBody =
            await response.Content.ReadFromJsonAsync<CreateTicketResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(responseBody);
        Assert.True(responseBody.Id > 0);
    }

    [Fact]
    public async Task CreateTicket_WithValidRequest_ReturnsTicketLocation()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        CreateTicketResponse? responseBody =
            await response.Content.ReadFromJsonAsync<CreateTicketResponse>();

        // Assert
        Assert.NotNull(responseBody);
        Assert.NotNull(response.Headers.Location);

        Assert.Equal(
            $"/api/tickets/{responseBody.Id}",
            response.Headers.Location.ToString());
    }

    [Fact]
    public async Task CreateTicket_WithEmptyStore_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Store = "";

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithWhitespaceStore_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Store = "   ";

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithNoItems_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Items = [];

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithNullItems_ReturnsBadRequest()
    {
        CreateTicketRequest request = CreateValidRequest();
        request.Items = null!;

        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithEmptyItemName_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Items[0].Name = "";

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithWhitespaceItemName_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Items[0].Name = "   ";

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithZeroQuantity_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Items[0].Quantity = 0;

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithNegativeQuantity_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Items[0].Quantity = -1;

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithNegativeUnitPrice_ReturnsBadRequest()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Items[0].UnitPrice = -0.01m;

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithZeroUnitPrice_ReturnsCreated()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();
        request.Items[0].UnitPrice = 0m;

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithValidRequest_SavesMappedTicketAndAllItems()
    {
        // Arrange
        CreateTicketRequest request = CreateValidRequest();

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        CreateTicketResponse? responseBody =
            await response.Content.ReadFromJsonAsync<CreateTicketResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(responseBody);

        using IServiceScope scope = _factory.Services.CreateScope();

        TicketHubDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<TicketHubDbContext>();

        Assert.Equal(1, await dbContext.Tickets.CountAsync());

        Ticket? savedTicket = await dbContext.Tickets
            .Include(ticket => ticket.Items)
            .SingleOrDefaultAsync(ticket => ticket.Id == responseBody.Id);

        Assert.NotNull(savedTicket);
        Assert.Equal(request.Store, savedTicket.Store);
        Assert.Equal(request.PurchaseDate, savedTicket.PurchaseDate);

        Assert.Equal(2, savedTicket.Items.Count);

        Assert.Contains(
            savedTicket.Items,
            item =>
                item.Name == "Milk" &&
                item.Quantity == 2 &&
                item.UnitPrice == 1.50m);

        Assert.Contains(
            savedTicket.Items,
            item =>
                item.Name == "Bread" &&
                item.Quantity == 1 &&
                item.UnitPrice == 2.20m);
    }
}