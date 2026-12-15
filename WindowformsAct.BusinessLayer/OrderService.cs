using WindowformsAct.DataLayer;

namespace WindowformsAct.BusinessLayer
{
    public class OrderService
    {
        private readonly OrderRepository repository = new OrderRepository();

        public string[] GetPaperSizes()
        {
            return new string[] { "Short", "Long/Legal", "A4" };
        }

        public string[] GetStatuses()
        {
            return new string[] { "Pending", "Printing", "Done" };
        }

        public List<Order> GetAll()
        {
            return repository.GetAll();
        }

        public int GetPricePerCopy(string size)
        {
            if (size == "Short") return 2;
            if (size == "Long/Legal") return 3;
            if (size == "A4") return 4;

            return 0;
        }

        public Order CreateOrder(string customerName, string size, int copies)
        {
            Order order = new Order();
            order.Id = repository.GetAll().Count + 1;
            order.CustomerName = customerName;
            order.PaperSize = size;
            order.Copies = copies;
            order.TotalPrice = GetPricePerCopy(size) * copies;

            repository.Add(order);
            return order;
        }

        public void UpdateStatus(int orderId, string status)
        {
            Order? order = repository.FindById(orderId);

            if (order != null)
            {
                order.Status = status;
                order.StatusUpdated = true;
            }
        }
    }
}
