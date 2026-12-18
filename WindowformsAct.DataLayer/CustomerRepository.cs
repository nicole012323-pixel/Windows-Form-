using Microsoft.Data.SqlClient;

namespace WindowformsAct.DataLayer
{
    public class CustomerRepository
    {
        public List<Customer> GetAll()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand("SELECT Name FROM Customers ORDER BY CustomerId", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Customer customer = new Customer();
                    customer.Name = reader.GetString(0);
                    customers.Add(customer);
                }
            }

            return customers;
        }

        public void Add(Customer customer)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand("INSERT INTO Customers (Name) VALUES (@name)", connection))
            {
                command.Parameters.AddWithValue("@name", customer.Name);
                command.ExecuteNonQuery();
            }
        }
    }
}
