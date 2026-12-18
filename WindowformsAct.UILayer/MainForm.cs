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

        // EDIT AND DELETE (Customer tab only)

        private void editcustomerbtn_Click(object sender, EventArgs e)
        {
            if (listBox3.SelectedItem == null)
            {
                MessageBox.Show("Select a customer to edit.");
                return;
            }

            string oldName = listBox3.SelectedItem.ToString() ?? "";
            string newName = oldName;

            Label label = new Label { Text = "Customer name", AutoSize = true };
            TextBox nameBox = new TextBox { Text = oldName, Width = 320 };

            bool saved = ShowEditDialog("Edit customer", new Control[] { label, nameBox }, () => newName = nameBox.Text.Trim());

            if (!saved) return;

            string error = customerService.RenameCustomer(oldName, newName);

            if (error != "")
            {
                MessageBox.Show(error, "Cannot edit customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBox3.Items[listBox3.SelectedIndex] = newName;

            int comboIndex = drplist_cstmrbox.Items.IndexOf(oldName);
            if (comboIndex != -1) drplist_cstmrbox.Items[comboIndex] = newName;

            MessageBox.Show("Customer updated!");
        }

        private void deletecustomerbtn_Click(object sender, EventArgs e)
        {
            if (listBox3.SelectedItem == null)
            {
                MessageBox.Show("Select a customer to delete.");
                return;
            }

            string name = listBox3.SelectedItem.ToString() ?? "";

            DialogResult answer = MessageBox.Show($"Delete customer \"{name}\"?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            string error = customerService.DeleteCustomer(name);

            if (error != "")
            {
                MessageBox.Show(error, "Cannot delete customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBox3.Items.Remove(name);
            drplist_cstmrbox.Items.Remove(name);

            MessageBox.Show("Customer deleted.");
        }

        private void editorderbtn_Click(object sender, EventArgs e)
        {
            if (crte_order_listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an order to edit.");
                return;
            }

            ListViewItem selected = crte_order_listView.SelectedItems[0];
            int orderId = int.Parse(selected.SubItems[0].Text);

            // Once the order is Printing, Done or paid it is locked
            string locked = orderService.GetChangeError(orderId);

            if (locked != "")
            {
                MessageBox.Show(locked, "Order locked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Label sizeLabel = new Label { Text = "Paper size", AutoSize = true };
            ComboBox sizeBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
            sizeBox.Items.AddRange(orderService.GetPaperSizes());
            sizeBox.SelectedItem = selected.SubItems[2].Text;

            Label copiesLabel = new Label { Text = "Copies", AutoSize = true };
            NumericUpDown copiesBox = new NumericUpDown { Minimum = 1, Maximum = OrderService.MaxCopies, Width = 220 };
            copiesBox.Value = int.Parse(selected.SubItems[3].Text);

            string size = "";
            int copies = 0;

            bool saved = ShowEditDialog($"Edit order #{orderId}", new Control[] { sizeLabel, sizeBox, copiesLabel, copiesBox }, () =>
            {
                size = sizeBox.SelectedItem?.ToString() ?? "";
                copies = (int)copiesBox.Value;
            });

            if (!saved) return;

            string error = orderService.EditOrder(orderId, size, copies, out Order? updated);

            if (error != "" || updated == null)
            {
                MessageBox.Show(error, "Cannot edit order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update the order in both tables
            foreach (ListView table in new ListView[] { crte_order_listView, listView1 })
            {
                foreach (ListViewItem row in table.Items)
                {
                    if (row.SubItems[0].Text == orderId.ToString())
                    {
                        row.SubItems[2].Text = updated.PaperSize;
                        row.SubItems[3].Text = updated.Copies.ToString();
                        row.SubItems[4].Text = "₱" + updated.TotalPrice;
                    }
                }
            }

            MessageBox.Show($"Order #{orderId} updated! New total: ₱{updated.TotalPrice}");
        }

        private void deleteorderbtn_Click(object sender, EventArgs e)
        {
            if (crte_order_listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an order to delete.");
                return;
            }

            int orderId = int.Parse(crte_order_listView.SelectedItems[0].SubItems[0].Text);

            string locked = orderService.GetChangeError(orderId);

            if (locked != "")
            {
                MessageBox.Show(locked, "Order locked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show($"Delete order #{orderId}?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            string error = orderService.DeleteOrder(orderId);

            if (error != "")
            {
                MessageBox.Show(error, "Cannot delete order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (ListView table in new ListView[] { crte_order_listView, listView1 })
            {
                for (int i = table.Items.Count - 1; i >= 0; i--)
                {
                    if (table.Items[i].SubItems[0].Text == orderId.ToString())
                    {
                        table.Items.RemoveAt(i);
                    }
                }
            }

            MessageBox.Show($"Order #{orderId} deleted.");
        }

        // Small pop-up window with the given controls and Save / Cancel buttons.
        // "readValues" runs when Save is clicked, before the window is closed.
        private bool ShowEditDialog(string title, Control[] controls, Action readValues)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = title;
                dialog.Font = Font;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowInTaskbar = false;
                dialog.AutoSize = true;
                dialog.AutoSizeMode = AutoSizeMode.GrowAndShrink;

                TableLayoutPanel layout = new TableLayoutPanel();
                layout.AutoSize = true;
                layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                layout.ColumnCount = 1;
                layout.Padding = new Padding(15);

                foreach (Control control in controls)
                {
                    control.Margin = new Padding(0, 0, 0, 10);
                    layout.Controls.Add(control);
                }

                Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, AutoSize = true, MinimumSize = new Size(100, 36) };
                Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true, MinimumSize = new Size(100, 36) };

                FlowLayoutPanel buttons = new FlowLayoutPanel();
                buttons.AutoSize = true;
                buttons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                buttons.FlowDirection = FlowDirection.RightToLeft;
                buttons.Dock = DockStyle.Right;
                buttons.Controls.Add(cancel);
                buttons.Controls.Add(save);
                layout.Controls.Add(buttons);

                dialog.Controls.Add(layout);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;

                if (dialog.ShowDialog(this) != DialogResult.OK) return false;

                readValues();
                return true;
            }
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

        private void createorder_gbox_Enter(object sender, EventArgs e)
        {

        }

        private void lblAmountPaid_Click(object sender, EventArgs e)
        {

        }
    }
}