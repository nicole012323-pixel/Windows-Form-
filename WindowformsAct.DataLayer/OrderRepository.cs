using Microsoft.Data.SqlClient;

namespace WindowformsAct.DataLayer
{
    public class OrderRepository
    {
        // Orders joined with Customers so CustomerName gets filled in
        private const string SelectOrders =
            "SELECT o.OrderId, c.Name, o.PaperSize, o.Copies, o.TotalPrice, o.Status, o.StatusUpdated, " +
            "o.CreatedAt, o.IsPaid, o.AmountPaid, o.ChangeGiven, o.PaidAt " +
            "FROM Orders o INNER JOIN Customers c ON c.CustomerId = o.CustomerId ";

        public List<Order> GetAll()
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand(SelectOrders + "ORDER BY o.OrderId", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    orders.Add(ReadOrder(reader));
                }
            }

            return orders;
        }

        // Saves a new order. The database assigns the Id, which is copied back into the order.
        public void Add(Order order)
        {
            const string sql =
                "INSERT INTO Orders (CustomerId, PaperSize, Copies, TotalPrice, Status, StatusUpdated, CreatedAt) " +
                "OUTPUT INSERTED.OrderId " +
                "SELECT CustomerId, @size, @copies, @total, @status, @statusUpdated, @createdAt " +
                "FROM Customers WHERE Name = @name";

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@name", order.CustomerName);
                command.Parameters.AddWithValue("@size", order.PaperSize);
                command.Parameters.AddWithValue("@copies", order.Copies);
                command.Parameters.AddWithValue("@total", order.TotalPrice);
                command.Parameters.AddWithValue("@status", order.Status);
                command.Parameters.AddWithValue("@statusUpdated", order.StatusUpdated);
                command.Parameters.AddWithValue("@createdAt", order.CreatedAt);

                object? newId = command.ExecuteScalar();

                if (newId == null)
                {
                    throw new InvalidOperationException("Customer \"" + order.CustomerName + "\" was not found in the database.");
                }

                order.Id = Convert.ToInt32(newId);
            }
        }

        public Order? FindById(int id)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand(SelectOrders + "WHERE o.OrderId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read()) return ReadOrder(reader);
                }
            }

            return null;
        }

        // Saves the changeable fields (size, copies, price, status, payment) of an existing order
        public void Update(Order order)
        {
            const string sql =
                "UPDATE Orders SET PaperSize = @size, Copies = @copies, TotalPrice = @total, Status = @status, StatusUpdated = @statusUpdated, IsPaid = @isPaid, " +
                "AmountPaid = @amountPaid, ChangeGiven = @change, PaidAt = @paidAt WHERE OrderId = @id";

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@size", order.PaperSize);
                command.Parameters.AddWithValue("@copies", order.Copies);
                command.Parameters.AddWithValue("@total", order.TotalPrice);
                command.Parameters.AddWithValue("@status", order.Status);
                command.Parameters.AddWithValue("@statusUpdated", order.StatusUpdated);
                command.Parameters.AddWithValue("@isPaid", order.IsPaid);
                command.Parameters.AddWithValue("@amountPaid", order.AmountPaid);
                command.Parameters.AddWithValue("@change", order.Change);
                command.Parameters.AddWithValue("@paidAt", (object?)order.PaidAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@id", order.Id);

                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand("DELETE FROM Orders WHERE OrderId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        private Order ReadOrder(SqlDataReader reader)
        {
            Order order = new Order();
            order.Id = reader.GetInt32(0);
            order.CustomerName = reader.GetString(1);
            order.PaperSize = reader.GetString(2);
            order.Copies = reader.GetInt32(3);
            order.TotalPrice = reader.GetInt32(4);
            order.Status = reader.GetString(5);
            order.StatusUpdated = reader.GetBoolean(6);
            order.CreatedAt = reader.GetDateTime(7);
            order.IsPaid = reader.GetBoolean(8);
            order.AmountPaid = reader.GetInt32(9);
            order.Change = reader.GetInt32(10);

            if (!reader.IsDBNull(11))
            {
                order.PaidAt = reader.GetDateTime(11);
            }

            return order;
        }
    }
}
