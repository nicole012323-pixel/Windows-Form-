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

        // False until the owner updates the status, so the customer view keeps it blank
        public bool StatusUpdated { get; set; }
    }
}
