using System.Net;
using System.Net.Http.Json;
using TicketHub.Api.Contracts.Tickets;
using TicketHub.Tests.Infrastructure;

namespace TicketHub.Tests.Tickets;

public class GetTicketsTests : IClassFixture<TicketHubApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly TicketHubApiFactory _factory;

    public GetTicketsTests(TicketHubApiFactory factory)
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

    private async Task CreateTicketsAsync(List<CreateTicketRequest> requests)
    {
        foreach (CreateTicketRequest request in requests)
        {
            HttpResponseMessage createResponse =
                await _client.PostAsJsonAsync("/api/tickets", request);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            CreateTicketResponse? createdTicket =
                await createResponse.Content.ReadFromJsonAsync<CreateTicketResponse>();

            Assert.NotNull(createdTicket);
        }
    }

    private async Task<List<(CreateTicketRequest Request, int Id)>> CreateTicketsWithIdsAsync(
        List<CreateTicketRequest> requests)
    {
        List<(CreateTicketRequest Request, int Id)> createdTickets = [];

        foreach (CreateTicketRequest request in requests)
        {
            HttpResponseMessage createResponse =
                await _client.PostAsJsonAsync("/api/tickets", request);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            CreateTicketResponse? createdTicket =
                await createResponse.Content.ReadFromJsonAsync<CreateTicketResponse>();

            Assert.NotNull(createdTicket);

            createdTickets.Add((request, createdTicket.Id));
        }

        return createdTickets;
    }

    [Fact]
    public async Task GetTickets_WithEmptyDatabase_ReturnsOkWithEmptyItems()
    {
        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);
        Assert.Empty(getResponseBody.Items);
        Assert.Equal(1, getResponseBody.Page);
        Assert.Equal(10, getResponseBody.PageSize);
        Assert.Equal(0, getResponseBody.TotalCount);
    }

    [Fact]
    public async Task GetTickets_WithExistingTickets_ReturnsMappedListItems()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequests();

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);
        Assert.Equal(5, getResponseBody.Items.Count);
        Assert.Equal(1, getResponseBody.Page);
        Assert.Equal(10, getResponseBody.PageSize);
        Assert.Equal(5, getResponseBody.TotalCount);

        foreach (CreateTicketRequest expectedTicket in requests)
        {
            GetTicketListItemResponse? returnedTicket =
                getResponseBody.Items.SingleOrDefault(
                    ticket => ticket.Store == expectedTicket.Store);

            Assert.NotNull(returnedTicket);
            Assert.True(returnedTicket.Id > 0);
            Assert.Equal(
                expectedTicket.Store,
                returnedTicket.Store);
            Assert.Equal(
                expectedTicket.PurchaseDate,
                returnedTicket.PurchaseDate);
        }
    }

    [Fact]
    public async Task GetTickets_WithoutPaginationParameters_UsesDefaultPagination()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequests();

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);
        Assert.Equal(1, getResponseBody.Page);
        Assert.Equal(10, getResponseBody.PageSize);
    }

    [Fact]
    public async Task GetTickets_WithCustomPagination_ReturnsRequestedPage()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequests();

        List<(CreateTicketRequest Request, int Id)> createdTickets =
            await CreateTicketsWithIdsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?page=2&pageSize=2");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);
        Assert.Equal(2, getResponseBody.Items.Count);
        Assert.Equal(2, getResponseBody.Page);
        Assert.Equal(2, getResponseBody.PageSize);
        Assert.Equal(5, getResponseBody.TotalCount);

        List<int> expectedIds = createdTickets
            .OrderByDescending(ticket => ticket.Request.PurchaseDate)
            .ThenByDescending(ticket => ticket.Id)
            .Skip(2)
            .Take(2)
            .Select(ticket => ticket.Id)
            .ToList();

        List<int> returnedIds = getResponseBody.Items
            .Select(ticket => ticket.Id)
            .ToList();

        Assert.Equal(expectedIds, returnedIds);
    }

    [Fact]
    public async Task GetTickets_WithExistingTickets_OrdersByPurchaseDateDescending()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequests();

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);

        List<DateTime> expectedDates = requests
            .OrderByDescending(ticket => ticket.PurchaseDate)
            .Select(ticket => ticket.PurchaseDate)
            .ToList();

        List<DateTime> returnedDates = getResponseBody.Items
            .Select(ticket => ticket.PurchaseDate)
            .ToList();

        Assert.Equal(expectedDates, returnedDates);
    }

    [Fact]
    public async Task GetTickets_WithSamePurchaseDate_OrdersByIdDescending()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequestsSamePurchaseDate();

        List<(CreateTicketRequest Request, int Id)> createdTickets =
            await CreateTicketsWithIdsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);

        List<int> expectedIds = createdTickets
            .OrderByDescending(ticket => ticket.Request.PurchaseDate)
            .ThenByDescending(ticket => ticket.Id)
            .Select(ticket => ticket.Id)
            .ToList();

        List<int> returnedIds = getResponseBody.Items
            .Select(ticket => ticket.Id)
            .ToList();

        Assert.Equal(expectedIds, returnedIds);
    }

    [Fact]
    public async Task GetTickets_WithPageLessThanOne_ReturnsBadRequest()
    {
        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?page=0");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, getResponse.StatusCode);
    }

    [Fact]
    public async Task GetTickets_WithPageSizeLessThanOne_ReturnsBadRequest()
    {
        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?pageSize=0");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, getResponse.StatusCode);
    }

    [Fact]
    public async Task GetTickets_WithPageSizeGreaterThanOneHundred_ReturnsBadRequest()
    {
        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?pageSize=101");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, getResponse.StatusCode);
    }
}