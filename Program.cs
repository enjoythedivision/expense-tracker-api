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
            new Expense { Title = "Ενοίκιο", Amount = 450, Category = "Σπίτι", Date = new DateOnly(2026, 10, 1) },
            new Expense { Title = "Σούπερ μάρκετ", Amount = 68.40f, Category = "Φαγητό", Date = new DateOnly(2026, 10, 3) },
            new Expense { Title = "Βενζίνη", Amount = 52.20f, Category = "Μετακίνηση", Date = new DateOnly(2026, 10, 5) },
            new Expense { Title = "Καφές", Amount = 4.80f, Category = "Coffee", Date = new DateOnly(2026, 10, 7) },
            new Expense { Title = "Netflix", Amount = 9.99f, Category = "Ψυχαγωγία", Date = new DateOnly(2026, 10, 8) }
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
    db.Expenses.Add(expense);
    await db.SaveChangesAsync();

    return Results.Created($"/expenses/{expense.Id}", expense);
});

app.MapPut("/expenses/{id}", async (int id, Expense inputExpense, ExpenseDb db) =>
{
    var expense = await db.Expenses.FindAsync(id);

    if (expense is null) return Results.NotFound();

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