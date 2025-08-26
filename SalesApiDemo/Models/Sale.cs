namespace SalesApiDemo.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public string Product { get; set; }
        public string Region { get; set; }
        public Decimal Amount { get; set; }
    }
}
