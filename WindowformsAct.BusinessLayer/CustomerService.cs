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

        // A customer who already has orders is locked: their name and record can no longer be changed
        private const string HasOrdersMessage =
            "This customer already has orders, so they can no longer be edited or deleted.";

        // Returns an error message, or "" when the customer was renamed
        public string RenameCustomer(string oldName, string newName)
        {
            newName = newName.Trim();

            if (newName == "")
            {
                return "Please enter a customer name.";
            }

            if (newName == oldName)
            {
                return "The name is unchanged.";
            }

            try
            {
                if (!Exists(oldName))
                {
                    return "That customer no longer exists.";
                }

                if (repository.CountOrders(oldName) > 0)
                {
                    return HasOrdersMessage;
                }

                foreach (Customer existing in repository.GetAll())
                {
                    bool sameAsNew = existing.Name.ToLower() == newName.ToLower();
                    bool isTheCustomerItself = existing.Name.ToLower() == oldName.ToLower();

                    if (sameAsNew && !isTheCustomerItself)
                    {
                        return "Another customer already has that name.";
                    }
                }

                repository.Rename(oldName, newName);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            return "";
        }

        // Returns an error message, or "" when the customer was deleted
        public string DeleteCustomer(string name)
        {
            try
            {
                if (!Exists(name))
                {
                    return "That customer no longer exists.";
                }

                if (repository.CountOrders(name) > 0)
                {
                    return HasOrdersMessage;
                }

                repository.Delete(name);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            return "";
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
