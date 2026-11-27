namespace WindowformsAct
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // LOGIN BUTTON
        private void button1_Click(object sender, EventArgs e)
        {

            // textBox1 = Username, textBox2 = Password
            if (string.IsNullOrWhiteSpace(userbox.Text) || string.IsNullOrWhiteSpace(passbox.Text))
            {
                MessageBox.Show("Please enter your username and password.");
                userbox.Focus();
                return;
            }


            // Go to the next tab (0 = Login, 1 = Customer, 2 = Orders)
            tabcontrol.SelectedIndex = 1;
        }

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            // CUSTOMER DROPDOWN
            drplist_cstmrbox.Items.Clear();

            // PAPER SIZE DROPDOWN
            drplist_papersizebox.Items.Clear();
            drplist_papersizebox.Items.Add("Short");
            drplist_papersizebox.Items.Add("Long/Legal");
            drplist_papersizebox.Items.Add("A4");
            drplist_papersizebox.SelectedIndex = 2;

            // COPIES
            numericUpDown_copies.Minimum = 1;
            numericUpDown_copies.Maximum = 50;
            numericUpDown_copies.Value = 1;

            // ORDER STATUS DROPDOWN
            comboBox2.Items.Add("Pending");
            comboBox2.Items.Add("Printing");
            comboBox2.Items.Add("Done");
            comboBox2.SelectedIndex = 0;

            // LOGIN: hide the password with dots
            passbox.UseSystemPasswordChar = true;
        }

        // ADD CUSTOMER (our own method, like ComputeTotal)
        private void AddCustomer()
        {
            string name = cstmr_txtbx.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a customer name.");
                cstmr_txtbx.Focus();
                return;
            }

            // Check duplicate customer names
            foreach (string customer in listBox3.Items)
            {
                if (customer.ToLower() == name.ToLower())
                {
                    MessageBox.Show("Customer already exists.");
                    return;
                }
            }

            // Add customer to the ListBox and the Customer ComboBox
            listBox3.Items.Add(name);
            drplist_cstmrbox.Items.Add(name);

            // Automatically select the newly added customer
            drplist_cstmrbox.SelectedItem = name;

            // Clear the TextBox
            cstmr_txtbx.Clear();
            cstmr_txtbx.Focus();

            MessageBox.Show("Customer added successfully!");
        }

        // ADD BUTTON
        private void button4_Click(object sender, EventArgs e)
        {
            AddCustomer();
        }

        // CREATE ORDER BUTTON
        private void button5_Click(object sender, EventArgs e)
        {
            // CHECK CUSTOMER
            if (drplist_cstmrbox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            // CHECK PAPER SIZE
            if (drplist_papersizebox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a paper size.");
                return;
            }

            // GET CUSTOMER, SIZE, AND COPIES
            string customer = drplist_cstmrbox.SelectedItem.ToString();
            string size = drplist_papersizebox.SelectedItem.ToString();
            int copies = (int)numericUpDown_copies.Value;

            // PRICE PER COPY
            int pricePerCopy = 0;

            if (size == "Short") pricePerCopy = 2;
            else if (size == "Long/Legal") pricePerCopy = 3;
            else if (size == "A4") pricePerCopy = 4;

            // CALCULATE TOTAL PRICE
            int totalPrice = pricePerCopy * copies;

            // GENERATE ORDER NUMBER
            int orderNumber = listView2.Items.Count + 1;

            // CREATE ORDER ROW
            ListViewItem item = new ListViewItem(orderNumber.ToString());

            // ADD VALUES IN THE CORRECT COLUMN ORDER
            item.SubItems.Add(customer);
            item.SubItems.Add(size);
            item.SubItems.Add(copies.ToString());
            item.SubItems.Add("₱" + totalPrice.ToString());
            item.SubItems.Add("Pending");

            // ADD TO ORDERS TABLE (Orders tab)
            listView2.Items.Add(item);

            // ADD THE SAME ORDER TO THE CUSTOMER TAB TABLE
            // The status stays empty until the order is updated in the Orders tab
            ListViewItem customerItem = new ListViewItem(orderNumber.ToString());
            customerItem.SubItems.Add(customer);
            customerItem.SubItems.Add(size);
            customerItem.SubItems.Add(copies.ToString());
            customerItem.SubItems.Add("₱" + totalPrice.ToString());
            customerItem.SubItems.Add("");
            crte_order_listView.Items.Add(customerItem);

            MessageBox.Show("Order created successfully!");

            // RESET CREATE ORDER INPUTS
            drplist_cstmrbox.SelectedIndex = -1;
            drplist_papersizebox.SelectedIndex = 2;
            numericUpDown_copies.Value = 1;
        }

        // UPDATE STATUS BUTTON
        private void button6_Click(object sender, EventArgs e)
        {
            // CHECK THAT AN ORDER IS SELECTED
            if (listView2.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an order to update.");
                return;
            }

            // CHECK THAT A STATUS IS SELECTED
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Select a status.");
                return;
            }

            // CHANGE THE STATUS COLUMN (the 6th column, index 5)
            ListViewItem selected = listView2.SelectedItems[0];
            string status = comboBox2.SelectedItem.ToString();
            selected.SubItems[5].Text = status;

            // SHOW THE STATUS IN THE CUSTOMER TAB TOO (same order number)
            foreach (ListViewItem row in crte_order_listView.Items)
            {
                if (row.SubItems[0].Text == selected.SubItems[0].Text)
                {
                    row.SubItems[5].Text = status;
                }
            }

            MessageBox.Show("Order status updated!");
        }

        // FIND ORDER ID (Customer tab)
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string keyword = order_id_txtbx1.Text.Trim();

            foreach (ListViewItem item in crte_order_listView.Items)
            {
                if (item.SubItems[0].Text.Contains(keyword))
                {
                    item.BackColor = Color.LightYellow;
                }
                else
                {
                    item.BackColor = Color.White;
                }
            }
        }

        // FILTER ORDERS BY CUSTOMER NAME
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            string keyword = filter_name_txtbx.Text.Trim().ToLower();

            foreach (ListViewItem item in listView2.Items)
            {
                string customer = item.SubItems[1].Text.ToLower();

                if (customer.Contains(keyword))
                {
                    item.BackColor = Color.LightYellow;
                }
                else
                {
                    item.BackColor = Color.White;
                }
            }
        }

        // EVENT HANDLERS STILL REFERENCED BY THE DESIGNER (Login tab)
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void Password_Click(object sender, EventArgs e)
        {
        }

        private void lblMenu_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            string keyword = order_id_txtbx2.Text.Trim();

            foreach (ListViewItem item in listView2.Items)
            {
                if (item.SubItems[0].Text.Contains(keyword))
                {
                    item.BackColor = Color.LightYellow;
                }
                else
                {
                    item.BackColor = Color.White;
                }
            }
        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }
    }
}