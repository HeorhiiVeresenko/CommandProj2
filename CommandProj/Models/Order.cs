namespace CommandProj.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Created";

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
