namespace WindowformsAct.DataLayer
{
    public class CustomerRepository
    {
        private readonly List<Customer> customers = new List<Customer>();

        public List<Customer> GetAll()
        {
            return customers;
        }

        public void Add(Customer customer)
        {
            customers.Add(customer);
        }
    }
}
