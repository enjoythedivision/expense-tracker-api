using Microsoft.EntityFrameworkCore;
namespace ExpenseTrackerApi;


class ExpenseDb : DbContext
{
    public ExpenseDb(DbContextOptions<ExpenseDb> options)
        : base(options) { }

    public DbSet<Expense> Expenses => Set<Expense>();
}