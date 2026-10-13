namespace ExpenseTrackerApi
{
    public class Expense
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required decimal Amount { get; set; }
        public required string Category { get; set; }
        public required DateOnly Date { get; set; }    }
}
