using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Data;
using OnlineStore.Domain;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Default")));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapGet("/health", () =>
    Results.Ok(new { status = "ok" }));

app.MapGet("/orders", async (
    StoreDbContext db, OrderStatus? status) =>
{
    var query = db.Orders
        .Include(o => o.Lines)
        .AsNoTracking()
        .AsQueryable();

    if (status.HasValue)
        query = query.Where(o => o.Status == status.Value);

    return Results.Ok(await query.ToListAsync());
});

app.MapGet("/orders/{id:guid}", async (
    Guid id, StoreDbContext db) =>
{
    var order = await db.Orders
        .Include(o => o.Lines)
        .AsNoTracking()
        .FirstOrDefaultAsync(o => o.Id == id);

    return order is null
        ? Results.NotFound(new { error = "Order not found" })
        : Results.Ok(order);
});

app.MapPost("/orders", async (
    CreateOrderRequest request, StoreDbContext db) =>
{
    if (request.CustomerId == Guid.Empty ||
        request.Lines is null ||
        request.Lines.Count == 0 ||
        request.Lines.Any(l =>
            string.IsNullOrWhiteSpace(l.ProductName) ||
            l.Quantity <= 0 || l.Price <= 0))
    {
        return Results.BadRequest(
            new { error = "Invalid order data" });
    }

    var order = new OrderRow
    {
        Id = Guid.NewGuid(),
        CustomerId = request.CustomerId,
        Status = OrderStatus.Pending
    };

    foreach (var line in request.Lines)
    {
        order.Lines.Add(new OrderLineRow
        {
            Id = Guid.NewGuid(),
            OrderRowId = order.Id,
            ProductName = line.ProductName,
            Quantity = line.Quantity,
            Price = line.Price
        });
    }

    db.Orders.Add(order);
    await db.SaveChangesAsync();

    return Results.Created($"/orders/{order.Id}", order);
});

app.MapPost("/orders/{id:guid}/pay", async (
    Guid id, StoreDbContext db) =>
{
    var order = await db.Orders
        .Include(o => o.Lines)
        .FirstOrDefaultAsync(o => o.Id == id);

    if (order is null)
        return Results.NotFound(
            new { error = "Order not found" });

    if (order.Status == OrderStatus.Paid)
        return Results.Conflict(
            new { error = "Order already paid" });

    order.Status = OrderStatus.Paid;
    await db.SaveChangesAsync();

    app.Logger.LogInformation("Order {Id} paid", id);

    return Results.Ok(order);
});

app.MapReturnEndpoints();

app.Run();

public sealed record CreateOrderLineRequest(
    string ProductName,
    int Quantity,
    decimal Price
);

public sealed record CreateOrderRequest(
    Guid CustomerId,
    List<CreateOrderLineRequest> Lines
);
