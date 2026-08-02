using System.Net;
using System.Net.Http.Json;
using TicketHub.Api.Contracts.Tickets;
using TicketHub.Tests.Infrastructure;

namespace TicketHub.Tests.Tickets;

public class GetFilteredTicketsTests : IClassFixture<TicketHubApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly TicketHubApiFactory _factory;

    public GetFilteredTicketsTests(TicketHubApiFactory factory)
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
    public async Task GetTickets_WithStoreFilter_ReturnsOnlyMatchingTickets()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequests();

        CreateTicketRequest expectedTicket =
            requests.Single(request => request.Store == "Carrefour");

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?store=Carrefour");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);
        Assert.Equal(1, getResponseBody.TotalCount);
        Assert.Single(getResponseBody.Items);

        GetTicketListItemResponse returnedTicket =
            getResponseBody.Items.Single();

        Assert.Equal(expectedTicket.Store, returnedTicket.Store);
        Assert.Equal(expectedTicket.PurchaseDate, returnedTicket.PurchaseDate);
        Assert.True(returnedTicket.Id > 0);
    }

    [Fact]
    public async Task GetTickets_WithStoresWithSamePrefix_ReturnsOnlyMatchingTickets()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateRequestsForStoreFiltering();

        List<CreateTicketRequest> expectedTickets = requests
            .Where(request => request.Store.Contains("Carre"))
            .OrderByDescending(request => request.PurchaseDate)
            .ToList();

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?store=Carre");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);
        Assert.Equal(2, getResponseBody.TotalCount);
        Assert.Equal(2, getResponseBody.Items.Count);

        Assert.Equal(
            expectedTickets.Select(ticket => ticket.Store),
            getResponseBody.Items.Select(ticket => ticket.Store));
    }

    [Fact]
    public async Task GetTickets_WithToDateFilter_ReturnsOnlyMatchingTickets()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequests();

        DateTime purchaseDateTo = new(2026, 7, 28);

        List<CreateTicketRequest> expectedTickets = requests
            .Where(request => request.PurchaseDate <= purchaseDateTo)
            .OrderByDescending(request => request.PurchaseDate)
            .ToList();

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?purchaseDateTo=2026-07-28");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);

        Assert.Equal(expectedTickets.Count, getResponseBody.TotalCount);
        Assert.Equal(expectedTickets.Count, getResponseBody.Items.Count);

        Assert.All(
            getResponseBody.Items,
            ticket => Assert.True(ticket.PurchaseDate <= purchaseDateTo));
    }

        [Fact]
    public async Task GetTickets_WithFromDateFilter_ReturnsOnlyMatchingTickets()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateValidRequests();

        DateTime purchaseDateFrom = new(2026, 7, 28);

        List<CreateTicketRequest> expectedTickets = requests
            .Where(request => request.PurchaseDate >= purchaseDateFrom)
            .OrderByDescending(request => request.PurchaseDate)
            .ToList();

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?purchaseDateTo=2026-07-28");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);

        Assert.Equal(expectedTickets.Count, getResponseBody.TotalCount);
        Assert.Equal(expectedTickets.Count, getResponseBody.Items.Count);

        Assert.All(
            getResponseBody.Items,
            ticket => Assert.True(ticket.PurchaseDate >= purchaseDateFrom));
    }

    [Fact]
    public async Task GetTickets_WithCombinedFilters_ReturnsOnlyMatchingTickets()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateRequestsForCombinedFiltering();

        DateTime purchaseDateFrom = new(2026, 7, 27);
        DateTime purchaseDateTo = new(2026, 7, 29);

        List<CreateTicketRequest> expectedTickets = requests
            .Where(request =>
                request.Store.Contains("Carrefour") &&
                request.PurchaseDate >= purchaseDateFrom &&
                request.PurchaseDate <= purchaseDateTo)
            .OrderByDescending(request => request.PurchaseDate)
            .ToList();

        await CreateTicketsAsync(requests);

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?store=Carrefour&purchaseDateFrom=2026-07-27&purchaseDateTo=2026-07-29");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);

        Assert.Equal(expectedTickets.Count, getResponseBody.TotalCount);
        Assert.Equal(expectedTickets.Count, getResponseBody.Items.Count);

        Assert.All(
            getResponseBody.Items,
            ticket =>
            {
                Assert.Contains("Carrefour", ticket.Store);
                Assert.True(ticket.PurchaseDate >= purchaseDateFrom);
                Assert.True(ticket.PurchaseDate <= purchaseDateTo);
            });
    }

    [Fact]
    public async Task GetTickets_WithFilteredPagination_ReturnMatchingTickets()
    {
        // Arrange
        List<CreateTicketRequest> requests = TicketTestData.CreateRequestsForFiltedPagination();

        List<(CreateTicketRequest Request, int Id)> createdTickets =
            await CreateTicketsWithIdsAsync(requests);

        List<(CreateTicketRequest Request, int Id)> matchingTickets =
            createdTickets
                .Where(ticket =>
                    ticket.Request.Store.Contains("Carrefour"))
                .OrderByDescending(ticket =>
                    ticket.Request.PurchaseDate)
                .ThenByDescending(ticket => ticket.Id)
                .ToList();

        List<(CreateTicketRequest Request, int Id)> expectedPage =
            matchingTickets
                .Skip(2)
                .Take(2)
                .ToList();

        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?store=Carrefour&page=2&pageSize=2");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);

        Assert.Equal(2, getResponseBody.Page);
        Assert.Equal(2, getResponseBody.PageSize);

        Assert.Equal(expectedPage.Count, getResponseBody.Items.Count);
        Assert.Equal(matchingTickets.Count, getResponseBody.TotalCount);

        Assert.Equal(
            expectedPage.Select(ticket => ticket.Id),
            getResponseBody.Items.Select(ticket => ticket.Id));
    }

    [Fact]
    public async Task GetTickets_WithNoMatchingResults_ReturnOk()
    {
        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?store=NonexistentStore");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        GetTicketsResponse? getResponseBody =
            await getResponse.Content.ReadFromJsonAsync<GetTicketsResponse>();

        Assert.NotNull(getResponseBody);

        Assert.Equal(0, getResponseBody.TotalCount);
        Assert.Empty(getResponseBody.Items);
    }

    [Fact]
    public async Task GetTickets_WithInvalidDateRange_ReturnBadRequest()
    {
        // Act
        HttpResponseMessage getResponse =
            await _client.GetAsync("/api/tickets?purchaseDateFrom=2026-07-30&purchaseDateTo=2026-07-20");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, getResponse.StatusCode);
    }
}