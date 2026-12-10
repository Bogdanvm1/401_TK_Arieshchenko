using OnlineStore.Domain;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<OrderService>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

var service = app.Services.GetRequiredService<OrderService>();

service.OrderPaid += order =>
    app.Logger.LogInformation("Order {Id} paid", order.Id);

app.MapGet("/health", () =>
    Results.Ok(new { status = "ok" }));

app.MapGet("/orders", (OrderService service, OrderStatus? status) =>
{
    var orders = service.GetAll();

    return Results.Ok(status.HasValue
        ? orders.Where(o => o.Status == status.Value).ToArray()
        : orders.ToArray());
});

app.MapGet("/orders/{id:guid}", (Guid id, OrderService service) =>
{
    var order = service.GetById(id);

    return order is null
        ? Results.NotFound(new { error = "Order not found" })
        : Results.Ok(order);
});

app.MapPost("/orders", (CreateOrderRequest request, OrderService service) =>
{
    try
    {
        var order = service.Create(
            request.CustomerId,
            request.ProductName,
            request.Amount);

        return Results.Created($"/orders/{order.Id}", order);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/orders/{id:guid}/pay", (Guid id, OrderService service) =>
{
    try
    {
        return Results.Ok(service.Pay(id));
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
});

app.Run();

public sealed record CreateOrderRequest(
    Guid CustomerId,
    string ProductName,
    decimal Amount
);
