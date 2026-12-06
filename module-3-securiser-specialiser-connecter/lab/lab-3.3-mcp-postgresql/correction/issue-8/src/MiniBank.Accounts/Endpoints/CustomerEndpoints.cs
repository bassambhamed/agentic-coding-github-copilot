using MiniBank.Accounts.Data;
using MiniBank.Accounts.Domain;

namespace MiniBank.Accounts.Endpoints;

public sealed record CustomerDto(string Id, string FullName, string Segment, string City)
{
    public static CustomerDto From(Customer customer) =>
        new(customer.Id, customer.FullName, customer.Segment.ToString(), customer.City);
}

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers");

        group.MapGet("/", async (string? search, AccountStore store, CancellationToken cancellationToken) =>
            (await store.SearchCustomersAsync(search, cancellationToken)).Select(CustomerDto.From));

        group.MapGet("/{id}", async (string id, AccountStore store, CancellationToken cancellationToken) =>
            await store.FindCustomerAsync(id, cancellationToken) is { } customer
                ? Results.Ok(CustomerDto.From(customer))
                : Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Client introuvable"));

        return app;
    }
}
