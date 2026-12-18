using WindowformsAct.DataLayer;

namespace WindowformsAct.BusinessLayer
{
    public class CustomerService
    {
        private readonly CustomerRepository repository = new CustomerRepository();

        public List<string> GetNames()
        {
            List<string> names = new List<string>();

            foreach (Customer customer in repository.GetAll())
            {
                names.Add(customer.Name);
            }

            return names;
        }

        public bool Exists(string name)
        {
            name = name.Trim().ToLower();

            foreach (Customer customer in repository.GetAll())
            {
                if (customer.Name.ToLower() == name) return true;
            }

            return false;
        }

        // Returns an error message, or "" when the customer was added
        public string AddCustomer(string name)
        {
            name = name.Trim();

            if (name == "")
            {
                return "Please enter a customer name.";
            }

            try
            {
                foreach (Customer existing in repository.GetAll())
                {
                    if (existing.Name.ToLower() == name.ToLower())
                    {
                        return "Customer already exists.";
                    }
                }

                Customer customer = new Customer();
                customer.Name = name;
                repository.Add(customer);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            return "";
        }
    }
}
