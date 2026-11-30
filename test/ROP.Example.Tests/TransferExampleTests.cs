using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

using EdCourtenay.ROP.Example.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EdCourtenay.ROP.Example.Tests;

public class TransferExampleTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TransferExampleTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("7from", "7to", 10, "AccountFrom 7from not recognised")]
    [InlineData("1from", "7to", 10, "AccountTo 7to not recognised")]
    [InlineData("1from", "2to", 0, "Transfer amount 0 must be greater than zero")]
    [InlineData("1from", "2to", -10, "Transfer amount -10 must be greater than zero")]
    [InlineData("1from", "2to", 201, "Insufficient funds")]
    [InlineData("8from", "2to", 10, "Service timed out while attempting to ringfence 10 from account 8from")]
    public async Task Endpoint_returns_expected_failure_messages(string from, string to, int amount, string message)
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfer", new TransferRequest(from, to, amount, null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem.Detail.Should().Be(message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Endpoint_rejects_a_missing_account(string? accountFrom)
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfer", new TransferRequest(accountFrom!, "2to", 10, null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem.Detail.Should().StartWith("AccountFrom").And.EndWith("not recognised");
    }

    [Fact]
    public async Task Endpoint_returns_success()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfer", new TransferRequest("1from", "2to", 10, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var transfer = await response.Content.ReadFromJsonAsync<TransferResponse>();
        transfer.Should().NotBeNull();
        transfer.FromAccount.Should().Be("1from");
        transfer.ToAccount.Should().Be("2to");
        transfer.TransferAmount.Should().Be(10);
        transfer.RingfenceReference.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Endpoint_returns_network_failure()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/transfer", new TransferRequest("4from", "2to", 10, null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem.Detail.Should().StartWith("Network failure while attempting to fulfill ringfence ");
    }

    private HttpClient CreateClient() => _factory.CreateClient();
}