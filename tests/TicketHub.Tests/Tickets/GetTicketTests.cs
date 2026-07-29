using System.Net;
using System.Net.Http.Json;
using TicketHub.Api.Contracts.Tickets;
using TicketHub.Tests.Infrastructure;

namespace TicketHub.Tests.Tickets;

public class GetTicketTests : IClassFixture<TicketHubApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly TicketHubApiFactory _factory;

    public GetTicketTests(TicketHubApiFactory factory)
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
    public async Task GetTicket_WithExistingId_ReturnsCompleteTicket()
    {
        // Arrange
        CreateTicketRequest request = TicketTestData.CreateValidRequest();

        HttpResponseMessage createResponse =
            await _client.PostAsJsonAsync("/api/tickets", request);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        CreateTicketResponse? createdTicket =
            await createResponse.Content.ReadFromJsonAsync<CreateTicketResponse>();

        Assert.NotNull(createdTicket);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync($"/api/tickets/{createdTicket.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketResponse>();

        Assert.NotNull(getResponseBody);
        Assert.Equal(createdTicket.Id, getResponseBody.Id);
        Assert.Equal(request.Store, getResponseBody.Store);
        Assert.Equal(request.PurchaseDate, getResponseBody.PurchaseDate);
        Assert.Equal(2, getResponseBody.Items.Count);

        Assert.Contains(
            getResponseBody.Items,
            item =>
            item.Name == "Milk"
            && item.Quantity == 2
            && item.UnitPrice == 1.50m);

        Assert.Contains(
            getResponseBody.Items,
            item =>
            item.Name == "Bread" &&
            item.Quantity == 1 &&
            item.UnitPrice == 2.20m);
    }

    [Fact]
    public async Task GetTicket_WithUnknownId_ReturnsNotFound()
    {
        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync($"/api/tickets/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}