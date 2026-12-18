using WindowformsAct.BusinessLayer;
using WindowformsAct.DataLayer;

namespace WindowformsAct.UILayer
{
    public partial class MainForm : Form
    {
        private readonly CustomerService customerService;
        private readonly OrderService orderService;

        public MainForm()
        {
            // One shared CustomerService so orders are checked against the customers added in the UI
            customerService = new CustomerService();
            orderService = new OrderService(customerService);

            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            string databaseError = Database.TestConnection();

            if (databaseError != "")
            {
                MessageBox.Show(databaseError, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            drplist_papersizebox.Items.AddRange(orderService.GetPaperSizes());
            drplist_papersizebox.SelectedIndex = 2;

            drplist_statusbox.Items.AddRange(orderService.GetStatuses());
            drplist_statusbox.SelectedIndex = 0;

            numericUpDown_copies.Minimum = 1;
            numericUpDown_copies.Maximum = OrderService.MaxCopies;
            numericUpDown_copies.Value = 1;

            SetupAutoColumns(listView1);
            SetupAutoColumns(crte_order_listView);

            LoadSavedData();
        }

        // Fills the customer list, the customer drop-down and both order tables from the database
        private void LoadSavedData()
        {
            try
            {
                foreach (string name in customerService.GetNames())
                {
                    listBox3.Items.Add(name);
                    drplist_cstmrbox.Items.Add(name);
                }

                foreach (Order order in orderService.GetAll())
                {
                    AddOrderRows(order);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load saved data.\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Makes the table columns stretch with the table when the window is resized or maximized
        private void SetupAutoColumns(ListView table)
        {
            foreach (ColumnHeader column in table.Columns)
            {
                column.Tag = column.Width;
            }

            table.Resize += (s, e) => FitColumns(table);
            FitColumns(table);
        }

        private void FitColumns(ListView table)
        {
            int baseTotal = 0;

            foreach (ColumnHeader column in table.Columns)
            {
                baseTotal += (int)column.Tag!;
            }

            int available = table.ClientSize.Width;

            if (available <= 0 || baseTotal == 0) return;

            foreach (ColumnHeader column in table.Columns)
            {
                column.Width = (int)column.Tag! * available / baseTotal;
            }
        }

        // CUSTOMER TAB

        private void addbtn_Click(object sender, EventArgs e)
        {
            string name = cstmr_txtbx.Text.Trim();
            string error = customerService.AddCustomer(name);

            if (error != "")
            {
                MessageBox.Show(error);
                cstmr_txtbx.Focus();
                return;
            }

            listBox3.Items.Add(name);
            drplist_cstmrbox.Items.Add(name);
            drplist_cstmrbox.SelectedItem = name;

            cstmr_txtbx.Clear();
            cstmr_txtbx.Focus();

            MessageBox.Show("Customer added successfully!");
        }

        private void createorder_btn_Click(object sender, EventArgs e)
        {
            string customer = drplist_cstmrbox.SelectedItem?.ToString() ?? "";
            string size = drplist_papersizebox.SelectedItem?.ToString() ?? "";
            int copies = (int)numericUpDown_copies.Value;

            string error = orderService.CreateOrder(customer, size, copies, out Order? order);

            if (error != "" || order == null)
            {
                MessageBox.Show(error, "Cannot create order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddOrderRows(order);

            MessageBox.Show($"Order #{order.Id} created! Total: ₱{order.TotalPrice}");

            drplist_cstmrbox.SelectedIndex = -1;
            drplist_papersizebox.SelectedIndex = 2;
            numericUpDown_copies.Value = 1;
        }

        // Adds the order to the Orders tab table and to the Customer tab table
        private void AddOrderRows(Order order)
        {
            ListViewItem ownerRow = new ListViewItem(order.Id.ToString());
            ownerRow.SubItems.Add(order.CustomerName);
            ownerRow.SubItems.Add(order.PaperSize);
            ownerRow.SubItems.Add(order.Copies.ToString());
            ownerRow.SubItems.Add("₱" + order.TotalPrice);
            ownerRow.SubItems.Add(order.Status);
            ownerRow.SubItems.Add(orderService.GetPaymentLabel(order));
            listView1.Items.Add(ownerRow);

            ListViewItem customerRow = new ListViewItem(order.Id.ToString());
            customerRow.SubItems.Add(order.CustomerName);
            customerRow.SubItems.Add(order.PaperSize);
            customerRow.SubItems.Add(order.Copies.ToString());
            customerRow.SubItems.Add("₱" + order.TotalPrice);
            customerRow.SubItems.Add(order.StatusUpdated ? order.Status : "");
            customerRow.SubItems.Add(orderService.GetPaymentLabel(order));
            crte_order_listView.Items.Add(customerRow);
        }

        private void order_id_txtbx1_TextChanged(object sender, EventArgs e)
        {
            Highlight(crte_order_listView, 0, order_id_txtbx1.Text);
        }

        // ORDERS TAB

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an order to update.");
                return;
            }

            if (drplist_statusbox.SelectedIndex == -1)
            {
                MessageBox.Show("Select a status.");
                return;
            }

            ListViewItem selected = listView1.SelectedItems[0];
            int orderId = int.Parse(selected.SubItems[0].Text);
            string status = drplist_statusbox.SelectedItem?.ToString() ?? "";

            string error = orderService.UpdateStatus(orderId, status);

            if (error != "")
            {
                MessageBox.Show(error, "Cannot update status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selected.SubItems[5].Text = status;

            foreach (ListViewItem row in crte_order_listView.Items)
            {
                if (row.SubItems[0].Text == selected.SubItems[0].Text)
                {
                    row.SubItems[5].Text = status;
                }
            }

            MessageBox.Show("Order status updated!");
        }

        // BILLING AND PAYMENT

        // The payment controls live on the Customer tab, so they work on the order selected in that table
        private void recordpaymentbtn_Click(object sender, EventArgs e)
        {
            if (crte_order_listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an order to pay.");
                return;
            }

            if (!int.TryParse(txtAmountPaid.Text.Trim(), out int amount))
            {
                MessageBox.Show("Please enter the amount paid as a whole number.");
                txtAmountPaid.Focus();
                return;
            }

            ListViewItem selected = crte_order_listView.SelectedItems[0];
            int orderId = int.Parse(selected.SubItems[0].Text);

            string error = orderService.RecordPayment(orderId, amount, out int change);

            if (error != "")
            {
                MessageBox.Show(error, "Cannot record payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmountPaid.Focus();
                return;
            }

            // Show "Paid" in both tables
            selected.SubItems[6].Text = "Paid";

            foreach (ListViewItem row in listView1.Items)
            {
                if (row.SubItems[0].Text == selected.SubItems[0].Text)
                {
                    row.SubItems[6].Text = "Paid";
                }
            }

            txtAmountPaid.Clear();

            MessageBox.Show($"Payment recorded! Change: ₱{change}");
            ShowReceipt(orderId);
        }

        private void receiptbtn_Click(object sender, EventArgs e)
        {
            if (crte_order_listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an order to show its receipt.");
                return;
            }

            int orderId = int.Parse(crte_order_listView.SelectedItems[0].SubItems[0].Text);
            ShowReceipt(orderId);
        }

        private void ShowReceipt(int orderId)
        {
            string error = orderService.GetReceipt(orderId, out string receipt);

            if (error != "")
            {
                MessageBox.Show(error, "No receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(receipt, "Receipt - Order #" + orderId);
        }

        private void order_id_txtbx2_TextChanged(object sender, EventArgs e)
        {
            Highlight(listView1, 0, order_id_txtbx2.Text);
        }

        private void filter_name_txtbx_TextChanged(object sender, EventArgs e)
        {
            Highlight(listView1, 1, filter_name_txtbx.Text);
        }

        // Colors the rows whose chosen column contains the typed text
        private void Highlight(ListView table, int column, string keyword)
        {
            keyword = keyword.Trim().ToLower();

            foreach (ListViewItem row in table.Items)
            {
                if (row.SubItems[column].Text.ToLower().Contains(keyword))
                {
                    row.BackColor = Color.LightYellow;
                }
                else
                {
                    row.BackColor = Color.White;
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
