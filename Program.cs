using Microsoft.EntityFrameworkCore;
using ExpenseTrackerApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ExpenseDb>(opt => opt.UseInMemoryDatabase("ExpenseList"));
builder.Services.AddOpenApi();
var app = builder.Build();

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