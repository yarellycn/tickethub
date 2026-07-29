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
    public async Task CreateTicket_WithValidRequest_ReturnsCreatedResponse()
    {
        // Arrange
        CreateTicketRequest request = TicketTestData.CreateValidRequest();

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        CreateTicketResponse? responseBody =
            await response.Content.ReadFromJsonAsync<CreateTicketResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(responseBody);
        Assert.True(responseBody.Id > 0);
        Assert.NotNull(response.Headers.Location);

        Assert.Equal(
            $"/api/tickets/{responseBody.Id}",
            response.Headers.Location.ToString());
    }

    public static IEnumerable<object[]> InvalidRequests()
    {
        CreateTicketRequest emptyStore = TicketTestData.CreateValidRequest();
        emptyStore.Store = "";
        yield return ["empty store", emptyStore];

        CreateTicketRequest whitespaceStore = TicketTestData.CreateValidRequest();
        whitespaceStore.Store = "   ";
        yield return ["whitespace store", whitespaceStore];

        CreateTicketRequest noItems = TicketTestData.CreateValidRequest();
        noItems.Items = [];
        yield return ["no items", noItems];

        CreateTicketRequest nullItems = TicketTestData.CreateValidRequest();
        nullItems.Items = null!;
        yield return ["null items", nullItems];

        CreateTicketRequest emptyItemName = TicketTestData.CreateValidRequest();
        emptyItemName.Items[0].Name = "";
        yield return ["empty item name", emptyItemName];

        CreateTicketRequest zeroQuantity = TicketTestData.CreateValidRequest();
        zeroQuantity.Items[0].Quantity = 0;
        yield return ["zero quantity", zeroQuantity];

        CreateTicketRequest negativeQuantity = TicketTestData.CreateValidRequest();
        negativeQuantity.Items[0].Quantity = -1;
        yield return ["negative quantity", negativeQuantity];

        CreateTicketRequest negativeUnitPrice = TicketTestData.CreateValidRequest();
        negativeUnitPrice.Items[0].UnitPrice = -0.01m;
        yield return ["negative unit price", negativeUnitPrice];
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task CreateTicket_WithInvalidRequest_ReturnsBadRequest(
        string scenario,
        CreateTicketRequest request)
    {
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(
            response.StatusCode == HttpStatusCode.BadRequest,
            $"Scenario '{scenario}' returned {response.StatusCode} instead of BadRequest.");
    }

    [Fact]
    public async Task CreateTicket_WithZeroUnitPrice_ReturnsCreated()
    {
        // Arrange
        CreateTicketRequest request = TicketTestData.CreateValidRequest();
        request.Items[0].UnitPrice = 0m;

        // Act
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateTicket_WithValidRequest_SavesTicketAndAllItems()
    {
        // Arrange
        CreateTicketRequest request = TicketTestData.CreateValidRequest();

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