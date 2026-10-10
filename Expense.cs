namespace ExpenseTrackerApi
{
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public float Amount { get; set; }
        public string Category { get; set; }
        public DateOnly Date { get; set; }    }
}
