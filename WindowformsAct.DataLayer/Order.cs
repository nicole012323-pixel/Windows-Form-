namespace WindowformsAct.DataLayer
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public string PaperSize { get; set; } = "";
        public int Copies { get; set; }
        public int TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // False until the owner updates the status, so the customer view keeps it blank
        public bool StatusUpdated { get; set; }

        // Billing
        public bool IsPaid { get; set; }
        public int AmountPaid { get; set; }
        public int Change { get; set; }
        public DateTime? PaidAt { get; set; }
    }
}
