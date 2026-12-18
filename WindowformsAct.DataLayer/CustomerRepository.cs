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

        public int CountOrders(string name)
        {
            const string sql =
                "SELECT COUNT(*) FROM Orders o INNER JOIN Customers c ON c.CustomerId = o.CustomerId WHERE c.Name = @name";

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void Rename(string oldName, string newName)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand("UPDATE Customers SET Name = @newName WHERE Name = @oldName", connection))
            {
                command.Parameters.AddWithValue("@newName", newName);
                command.Parameters.AddWithValue("@oldName", oldName);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(string name)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand("DELETE FROM Customers WHERE Name = @name", connection))
            {
                command.Parameters.AddWithValue("@name", name);
                command.ExecuteNonQuery();
            }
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
