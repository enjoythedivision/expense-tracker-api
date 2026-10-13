using Microsoft.EntityFrameworkCore;
using ExpenseTrackerApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ExpenseDb>(opt => opt.UseInMemoryDatabase("ExpenseList"));
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("FrontendPolicy");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseDb>();

    if (!db.Expenses.Any())
    {
        db.Expenses.AddRange(
            new Expense { Title = "Ενοίκιο", Amount = 450m, Category = "Σπίτι", Date = new DateOnly(2026, 10, 1) },
            new Expense { Title = "Σούπερ μάρκετ", Amount = 68.40m, Category = "Φαγητό", Date = new DateOnly(2026, 10, 3) },
            new Expense { Title = "Βενζίνη", Amount = 52.20m, Category = "Μετακίνηση", Date = new DateOnly(2026, 10, 5) },
            new Expense { Title = "Καφές", Amount = 4.80m, Category = "Coffee", Date = new DateOnly(2026, 10, 7) },
            new Expense { Title = "Netflix", Amount = 9.99m, Category = "Ψυχαγωγία", Date = new DateOnly(2026, 10, 8) }
        );

        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/expenses", async (ExpenseDb db) =>
    await db.Expenses.ToListAsync());

app.MapPost("/expenses", async (Expense expense, ExpenseDb db) =>
{
    if (string.IsNullOrWhiteSpace(expense.Title))

        return Results.BadRequest("Το όνομα είναι υποχρεωτικό.");

    if (expense.Amount <= 0)
        return Results.BadRequest("Το ποσό πρέπει να είναι θετικό.");

    if (string.IsNullOrWhiteSpace(expense.Category))
        return Results.BadRequest("Η κατηγορία είναι υποχρεωτική.");

    if (expense.Date == default)
        return Results.BadRequest("Η ημερομηνία είναι υποχρεωτική.");

    db.Expenses.Add(expense);

    await db.SaveChangesAsync();

    return Results.Created($"/expenses/{expense.Id}", expense);
});

app.MapPut("/expenses/{id}", async (int id, Expense inputExpense, ExpenseDb db) =>
{
    var expense = await db.Expenses.FindAsync(id);

    if (expense is null) return Results.NotFound();

    if (string.IsNullOrWhiteSpace(inputExpense.Title))
        return Results.BadRequest("Το όνομα είναι υποχρεωτικό.");

    if (inputExpense.Amount <= 0)
        return Results.BadRequest("Το ποσό πρέπει να είναι θετικό.");

    if (string.IsNullOrWhiteSpace(inputExpense.Category))
        return Results.BadRequest("Η κατηγορία είναι υποχρεωτική.");

    if (inputExpense.Date == default)
        return Results.BadRequest("Η ημερομηνία είναι υποχρεωτική.");

    expense.Title = inputExpense.Title;
    expense.Amount = inputExpense.Amount;
    expense.Category = inputExpense.Category;
    expense.Date = inputExpense.Date;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/expenses/{id}", async (int id, ExpenseDb db) =>
{
    if (await db.Expenses.FindAsync(id) is Expense expense)
    {
        db.Expenses.Remove(expense);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    return Results.NotFound();
});

app.Run();