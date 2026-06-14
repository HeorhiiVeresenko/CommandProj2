namespace CommandProj.Models
{
    public static class OrderStatuses
    {
        public const string Created = "Created";
        public const string Paid = "Paid";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";

        public static readonly string[] All =
        {
            Created, Paid, Delivered, Cancelled
        };

        public static bool IsValid(string status) => All.Contains(status);
    }
}
