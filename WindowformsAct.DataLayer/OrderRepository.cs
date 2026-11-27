namespace WindowformsAct.DataLayer
{
    public class OrderRepository
    {
        private readonly List<Order> orders = new List<Order>();

        public List<Order> GetAll()
        {
            return orders;
        }

        public void Add(Order order)
        {
            orders.Add(order);
        }

        public Order? FindById(int id)
        {
            foreach (Order order in orders)
            {
                if (order.Id == id) return order;
            }

            return null;
        }
    }
}
