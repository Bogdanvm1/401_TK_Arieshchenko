using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Data;
using OnlineStore.Domain;

public static class ReturnEndpoints
{
    private static object ToResponse(ReturnRequestRow r) => new
    {
        r.Id,
        r.OrderId,
        r.CreatedAt,
        r.Status,
        Items = r.Items.Select(i => new
        {
            i.Id,
            i.ProductName,
            i.Quantity,
            i.Reason
        }).ToArray()
    };

    public static void MapReturnEndpoints(this WebApplication app)
    {
        app.MapGet("/returns", async (StoreDbContext db) =>
        {
            var rows = await db.ReturnRequests
                .Include(r => r.Items)
                .AsNoTracking().ToListAsync();

            return Results.Ok(rows.Select(ToResponse));
        });

        app.MapGet("/returns/{id:guid}", async (
            Guid id, StoreDbContext db) =>
        {
            var row = await db.ReturnRequests
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id);

            return row is null
                ? Results.NotFound()
                : Results.Ok(ToResponse(row));
        });

        app.MapPost("/returns", async (
            CreateReturnRequest request, StoreDbContext db) =>
        {
            if (request.OrderId == Guid.Empty ||
                request.Items is null)
                return Results.BadRequest();

            var order = await db.Orders
                .Include(o => o.Lines)
                .FirstOrDefaultAsync(o => o.Id == request.OrderId);

            if (order is null)
                return Results.NotFound();

            var row = new ReturnRequestRow
            {
                Id = Guid.NewGuid(),
                OrderId = request.OrderId,
                CreatedAt = DateTime.UtcNow,
                Status = ReturnStatus.Pending
            };

            try
            {
                foreach (var item in request.Items)
                {
                    if (item is null)
                        return Results.BadRequest();

                    ReturnRules.ValidateItem(
                        item.ProductName,
                        item.Quantity,
                        item.Reason);

                    var available = order.Lines
                        .Where(l => l.ProductName == item.ProductName)
                        .Sum(l => l.Quantity);

                    var requested = row.Items
                        .Where(i => i.ProductName == item.ProductName)
                        .Sum(i => i.Quantity);

                    if (item.Quantity > available - requested)
                        return Results.BadRequest(new
                        {
                            error = "Invalid return quantity or product"
                        });

                    row.Items.Add(new ReturnItemRow
                    {
                        Id = Guid.NewGuid(),
                        ReturnRequestId = row.Id,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        Reason = item.Reason
                    });
                }
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }

            db.ReturnRequests.Add(row);
            await db.SaveChangesAsync();

            return Results.Created(
                $"/returns/{row.Id}", ToResponse(row));
        });

        app.MapPost("/returns/{id:guid}/approve",
            (Guid id, StoreDbContext db) =>
                ChangeStatus(id, db, true));

        app.MapPost("/returns/{id:guid}/reject",
            (Guid id, StoreDbContext db) =>
                ChangeStatus(id, db, false));
    }

    private static async Task<IResult> ChangeStatus(
        Guid id, StoreDbContext db, bool approve)
    {
        var row = await db.ReturnRequests
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (row is null)
            return Results.NotFound();

        try
        {
            row.Status = approve
                ? ReturnRules.Approve(row.Status, row.Items.Count)
                : ReturnRules.Reject(row.Status);

            await db.SaveChangesAsync();
            return Results.Ok(ToResponse(row));
        }
        catch (InvalidOperationException ex)
        {
            return Results.Conflict(new { error = ex.Message });
        }
    }
}

public sealed record CreateReturnItem(
    string ProductName,
    int Quantity,
    string Reason
);

public sealed record CreateReturnRequest(
    Guid OrderId,
    List<CreateReturnItem> Items
);
