
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowformsAct   
{
    public partial class Form1 : Form
    {
        public Form1()


        {
            InitializeComponent();
        }



        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            // CUSTOMER DROPDOWN
            comboBox3.Items.Clear();
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;

            // PAPER SIZE DROPDOWN
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Short");
            comboBox1.Items.Add("Long/Legal");
            comboBox1.Items.Add("A4");

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = 2;

            // COPIES
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 50;
            numericUpDown1.Value = 1;

            // ORDERS TABLE
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            // Keep the columns created in Form1.Designer.cs

            // FILTER NAME
            textBox2.TextChanged += textBox2_TextChanged;
        }

        // ADD CUSTOMER
        private void AddCustomer()
        {
            string name = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a customer name.");
                textBox1.Focus();
                return;
            }

            // Check duplicate customer names
            foreach (object customer in listBox1.Items)
            {
                if (string.Equals(
                    customer.ToString(),
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Customer already exists.");
                    return;
                }
            }

            // Add customer to ListBox
            listBox1.Items.Add(name);

            // Add customer to Customer ComboBox
            comboBox3.Items.Add(name);

            // Automatically select the newly added customer
            comboBox3.SelectedItem = name;

            // Clear TextBox
            textBox1.Clear();
            textBox1.Focus();

            MessageBox.Show("Customer added successfully!");
        }

        // ADD BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            AddCustomer();
        }

        // CREATE ORDER BUTTON
        private void button2_Click(object sender, EventArgs e)
        {
            // CHECK CUSTOMER
            if (comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            // CHECK PAPER SIZE
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a paper size.");
                return;
            }

            // GET CUSTOMER, SIZE, AND COPIES
            string customer = comboBox3.SelectedItem.ToString();

            string size = comboBox1.SelectedItem.ToString();

            int copies = (int)numericUpDown1.Value;

            // PRICE PER COPY
            int pricePerCopy = 0;

            if (size.Equals("Short",
                StringComparison.OrdinalIgnoreCase))
            {
                pricePerCopy = 2;
            }
            else if (size.Equals("Long/Legal",
                StringComparison.OrdinalIgnoreCase))
            {
                pricePerCopy = 3;
            }
            else if (size.Equals("A4",
                StringComparison.OrdinalIgnoreCase))
            {
                pricePerCopy = 4;
            }

            // CALCULATE TOTAL PRICE
            int totalPrice = pricePerCopy * copies;

            // GENERATE ORDER NUMBER
            int orderNumber = listView1.Items.Count + 1;

            // CREATE ORDER ROW
            ListViewItem item =
                new ListViewItem(orderNumber.ToString());

            // ADD VALUES IN THE CORRECT COLUMN ORDER
            item.SubItems.Add(customer);
            item.SubItems.Add(size);
            item.SubItems.Add(copies.ToString());
            item.SubItems.Add("₱" + totalPrice.ToString());
            item.SubItems.Add("Pending");

            // ADD TO ORDERS TABLE
            listView1.Items.Add(item);

            MessageBox.Show("Order created successfully!");

            // RESET CREATE ORDER INPUTS
            comboBox3.SelectedIndex = -1;
            comboBox1.SelectedIndex = 2;
            numericUpDown1.Value = 1;
        }

        // FILTER ORDERS BY CUSTOMER NAME
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string filter = textBox2.Text.Trim();

            foreach (ListViewItem item in listView1.Items)
            {
                string customer = item.SubItems[1].Text;

                if (customer.IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    item.BackColor = Color.LightYellow;
                }
                else
                {
                    item.BackColor = Color.White;
                }
            }
        }

        // OTHER DESIGNER EVENTS
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void Filter_Click(object sender, EventArgs e)
        {
        }
    }
}
