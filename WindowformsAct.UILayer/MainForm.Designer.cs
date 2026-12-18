namespace WindowformsAct.UILayer
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabcontrol = new TabControl();
            tabPage1 = new TabPage();
            menu_groupbx = new GroupBox();
            lblMenu = new Label();
            createorder_gbox = new GroupBox();
            crte_order_listView = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader14 = new ColumnHeader();
            lblAmountPaid = new Label();
            txtAmountPaid = new TextBox();
            recordpaymentbtn = new Button();
            receiptbtn = new Button();
            editorderbtn = new Button();
            deleteorderbtn = new Button();
            numericUpDown_copies = new NumericUpDown();
            Find_Orderid_lbl_crteoder_grpbox = new Label();
            drplist_cstmrbox = new ComboBox();
            order_id_txtbx1 = new TextBox();
            createorder_btn = new Button();
            copieslbl = new Label();
            cstmr_lbl_crt_order = new Label();
            papersize_lbl = new Label();
            drplist_papersizebox = new ComboBox();
            ctmrgroupbx = new GroupBox();
            addbtn = new Button();
            editcustomerbtn = new Button();
            deletecustomerbtn = new Button();
            listBox3 = new ListBox();
            ctmr_namelbl = new Label();
            cstmr_txtbx = new TextBox();
            tabPage2 = new TabPage();
            Orders_grpbx = new GroupBox();
            Find_Orderid_lbl_Orders_grpbox = new Label();
            order_id_txtbx2 = new TextBox();
            filter_name = new Label();
            filter_name_txtbx = new TextBox();
            label11 = new Label();
            drplist_statusbox = new ComboBox();
            updatebtn = new Button();
            listView1 = new ListView();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            columnHeader10 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            columnHeader13 = new ColumnHeader();
            columnHeader12 = new ColumnHeader();
            tabcontrol.SuspendLayout();
            tabPage1.SuspendLayout();
            menu_groupbx.SuspendLayout();
            createorder_gbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_copies).BeginInit();
            ctmrgroupbx.SuspendLayout();
            tabPage2.SuspendLayout();
            Orders_grpbx.SuspendLayout();
            SuspendLayout();
            // 
            // tabcontrol
            // 
            tabcontrol.Controls.Add(tabPage1);
            tabcontrol.Controls.Add(tabPage2);
            tabcontrol.Dock = DockStyle.Fill;
            tabcontrol.Location = new Point(0, 0);
            tabcontrol.Name = "tabcontrol";
            tabcontrol.SelectedIndex = 0;
            tabcontrol.Size = new Size(1340, 588);
            tabcontrol.TabIndex = 19;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(254, 224, 228);
            tabPage1.Controls.Add(menu_groupbx);
            tabPage1.Controls.Add(createorder_gbox);
            tabPage1.Controls.Add(ctmrgroupbx);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1332, 550);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Customer";
            // 
            // menu_groupbx
            // 
            menu_groupbx.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            menu_groupbx.Controls.Add(lblMenu);
            menu_groupbx.Location = new Point(320, 48);
            menu_groupbx.Name = "menu_groupbx";
            menu_groupbx.Size = new Size(260, 462);
            menu_groupbx.TabIndex = 23;
            menu_groupbx.TabStop = false;
            menu_groupbx.Text = "Menu";
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.BackColor = Color.White;
            lblMenu.Font = new Font("Bookman Old Style", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenu.Location = new Point(36, 40);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(173, 168);
            lblMenu.TabIndex = 0;
            lblMenu.Text = "Price per copy:\r\n\r\nShort:  ₱2\r\n\r\nLong/Legal:  ₱3\r\n\r\nA4:  ₱4";
            // 
            // createorder_gbox
            // 
            createorder_gbox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            createorder_gbox.Controls.Add(crte_order_listView);
            createorder_gbox.Controls.Add(lblAmountPaid);
            createorder_gbox.Controls.Add(txtAmountPaid);
            createorder_gbox.Controls.Add(recordpaymentbtn);
            createorder_gbox.Controls.Add(receiptbtn);
            createorder_gbox.Controls.Add(editorderbtn);
            createorder_gbox.Controls.Add(deleteorderbtn);
            createorder_gbox.Controls.Add(numericUpDown_copies);
            createorder_gbox.Controls.Add(Find_Orderid_lbl_crteoder_grpbox);
            createorder_gbox.Controls.Add(drplist_cstmrbox);
            createorder_gbox.Controls.Add(order_id_txtbx1);
            createorder_gbox.Controls.Add(createorder_btn);
            createorder_gbox.Controls.Add(copieslbl);
            createorder_gbox.Controls.Add(cstmr_lbl_crt_order);
            createorder_gbox.Controls.Add(papersize_lbl);
            createorder_gbox.Controls.Add(drplist_papersizebox);
            createorder_gbox.Location = new Point(607, 48);
            createorder_gbox.Name = "createorder_gbox";
            createorder_gbox.Size = new Size(706, 462);
            createorder_gbox.TabIndex = 19;
            createorder_gbox.TabStop = false;
            createorder_gbox.Text = "Create Order";
            // 
            // crte_order_listView
            // 
            crte_order_listView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            crte_order_listView.BackColor = Color.White;
            crte_order_listView.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader14 });
            crte_order_listView.FullRowSelect = true;
            crte_order_listView.GridLines = true;
            crte_order_listView.Location = new Point(21, 215);
            crte_order_listView.MultiSelect = false;
            crte_order_listView.Name = "crte_order_listView";
            crte_order_listView.Size = new Size(660, 176);
            crte_order_listView.TabIndex = 22;
            crte_order_listView.UseCompatibleStateImageBehavior = false;
            crte_order_listView.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Order id";
            columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Customer";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Size";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 80;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Copies";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 80;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Price";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 80;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Status";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 130;
            // 
            // columnHeader14
            // 
            columnHeader14.Text = "Payment";
            columnHeader14.TextAlign = HorizontalAlignment.Center;
            columnHeader14.Width = 100;
            // 
            // lblAmountPaid
            // 
            lblAmountPaid.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblAmountPaid.Location = new Point(21, 412);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(153, 25);
            lblAmountPaid.TabIndex = 24;
            lblAmountPaid.Text = "Amount paid (₱):";
            lblAmountPaid.Click += lblAmountPaid_Click;
            // 
            // txtAmountPaid
            // 
            txtAmountPaid.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtAmountPaid.BackColor = Color.White;
            txtAmountPaid.Location = new Point(179, 408);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.Size = new Size(130, 31);
            txtAmountPaid.TabIndex = 25;
            // 
            // recordpaymentbtn
            // 
            recordpaymentbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            recordpaymentbtn.BackColor = Color.LightCoral;
            recordpaymentbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            recordpaymentbtn.ForeColor = Color.FromArgb(64, 64, 64);
            recordpaymentbtn.Location = new Point(321, 407);
            recordpaymentbtn.Name = "recordpaymentbtn";
            recordpaymentbtn.Size = new Size(170, 38);
            recordpaymentbtn.TabIndex = 26;
            recordpaymentbtn.Text = "Record payment";
            recordpaymentbtn.UseVisualStyleBackColor = false;
            recordpaymentbtn.Click += recordpaymentbtn_Click;
            // 
            // receiptbtn
            // 
            receiptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            receiptbtn.BackColor = Color.LightCoral;
            receiptbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            receiptbtn.ForeColor = Color.FromArgb(64, 64, 64);
            receiptbtn.Location = new Point(509, 407);
            receiptbtn.Name = "receiptbtn";
            receiptbtn.Size = new Size(150, 38);
            receiptbtn.TabIndex = 27;
            receiptbtn.Text = "Show receipt";
            receiptbtn.UseVisualStyleBackColor = false;
            receiptbtn.Click += receiptbtn_Click;
            // 
            // editorderbtn
            // 
            editorderbtn.BackColor = Color.LightCoral;
            editorderbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editorderbtn.ForeColor = Color.FromArgb(64, 64, 64);
            editorderbtn.Location = new Point(21, 122);
            editorderbtn.Name = "editorderbtn";
            editorderbtn.Size = new Size(140, 33);
            editorderbtn.TabIndex = 28;
            editorderbtn.Text = "Edit order";
            editorderbtn.UseVisualStyleBackColor = false;
            editorderbtn.Click += editorderbtn_Click;
            // 
            // deleteorderbtn
            // 
            deleteorderbtn.BackColor = Color.LightCoral;
            deleteorderbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteorderbtn.ForeColor = Color.FromArgb(64, 64, 64);
            deleteorderbtn.Location = new Point(174, 122);
            deleteorderbtn.Name = "deleteorderbtn";
            deleteorderbtn.Size = new Size(140, 33);
            deleteorderbtn.TabIndex = 29;
            deleteorderbtn.Text = "Delete order";
            deleteorderbtn.UseVisualStyleBackColor = false;
            deleteorderbtn.Click += deleteorderbtn_Click;
            // 
            // numericUpDown_copies
            // 
            numericUpDown_copies.Location = new Point(387, 77);
            numericUpDown_copies.Name = "numericUpDown_copies";
            numericUpDown_copies.Size = new Size(134, 31);
            numericUpDown_copies.TabIndex = 30;
            // 
            // Find_Orderid_lbl_crteoder_grpbox
            // 
            Find_Orderid_lbl_crteoder_grpbox.AutoSize = true;
            Find_Orderid_lbl_crteoder_grpbox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Find_Orderid_lbl_crteoder_grpbox.Location = new Point(21, 170);
            Find_Orderid_lbl_crteoder_grpbox.Name = "Find_Orderid_lbl_crteoder_grpbox";
            Find_Orderid_lbl_crteoder_grpbox.Size = new Size(129, 25);
            Find_Orderid_lbl_crteoder_grpbox.TabIndex = 21;
            Find_Orderid_lbl_crteoder_grpbox.Text = "Find Order ID:";
            // 
            // drplist_cstmrbox
            // 
            drplist_cstmrbox.DropDownStyle = ComboBoxStyle.DropDownList;
            drplist_cstmrbox.FormattingEnabled = true;
            drplist_cstmrbox.Location = new Point(21, 77);
            drplist_cstmrbox.Name = "drplist_cstmrbox";
            drplist_cstmrbox.Size = new Size(183, 33);
            drplist_cstmrbox.TabIndex = 18;
            // 
            // order_id_txtbx1
            // 
            order_id_txtbx1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            order_id_txtbx1.BackColor = Color.White;
            order_id_txtbx1.Location = new Point(169, 170);
            order_id_txtbx1.Name = "order_id_txtbx1";
            order_id_txtbx1.Size = new Size(497, 31);
            order_id_txtbx1.TabIndex = 20;
            order_id_txtbx1.TextChanged += order_id_txtbx1_TextChanged;
            // 
            // createorder_btn
            // 
            createorder_btn.AccessibleRole = AccessibleRole.WhiteSpace;
            createorder_btn.BackColor = Color.LightCoral;
            createorder_btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            createorder_btn.ForeColor = Color.FromArgb(64, 64, 64);
            createorder_btn.Location = new Point(541, 75);
            createorder_btn.Name = "createorder_btn";
            createorder_btn.Size = new Size(124, 33);
            createorder_btn.TabIndex = 15;
            createorder_btn.Text = "Create Order";
            createorder_btn.UseVisualStyleBackColor = false;
            createorder_btn.Click += createorder_btn_Click;
            // 
            // copieslbl
            // 
            copieslbl.AutoSize = true;
            copieslbl.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            copieslbl.Location = new Point(387, 38);
            copieslbl.Name = "copieslbl";
            copieslbl.RightToLeft = RightToLeft.Yes;
            copieslbl.Size = new Size(68, 25);
            copieslbl.TabIndex = 16;
            copieslbl.Text = "Copies";
            // 
            // cstmr_lbl_crt_order
            // 
            cstmr_lbl_crt_order.AutoSize = true;
            cstmr_lbl_crt_order.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cstmr_lbl_crt_order.Location = new Point(21, 38);
            cstmr_lbl_crt_order.Name = "cstmr_lbl_crt_order";
            cstmr_lbl_crt_order.Size = new Size(93, 25);
            cstmr_lbl_crt_order.TabIndex = 15;
            cstmr_lbl_crt_order.Text = "Customer";
            // 
            // papersize_lbl
            // 
            papersize_lbl.AutoSize = true;
            papersize_lbl.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            papersize_lbl.Location = new Point(239, 38);
            papersize_lbl.Name = "papersize_lbl";
            papersize_lbl.RightToLeft = RightToLeft.Yes;
            papersize_lbl.Size = new Size(97, 25);
            papersize_lbl.TabIndex = 15;
            papersize_lbl.Text = "Paper Size";
            // 
            // drplist_papersizebox
            // 
            drplist_papersizebox.DropDownStyle = ComboBoxStyle.DropDownList;
            drplist_papersizebox.FormattingEnabled = true;
            drplist_papersizebox.Location = new Point(239, 77);
            drplist_papersizebox.Name = "drplist_papersizebox";
            drplist_papersizebox.Size = new Size(133, 33);
            drplist_papersizebox.TabIndex = 12;
            // 
            // ctmrgroupbx
            // 
            ctmrgroupbx.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ctmrgroupbx.Controls.Add(addbtn);
            ctmrgroupbx.Controls.Add(editcustomerbtn);
            ctmrgroupbx.Controls.Add(deletecustomerbtn);
            ctmrgroupbx.Controls.Add(listBox3);
            ctmrgroupbx.Controls.Add(ctmr_namelbl);
            ctmrgroupbx.Controls.Add(cstmr_txtbx);
            ctmrgroupbx.Location = new Point(26, 48);
            ctmrgroupbx.Name = "ctmrgroupbx";
            ctmrgroupbx.Size = new Size(267, 462);
            ctmrgroupbx.TabIndex = 12;
            ctmrgroupbx.TabStop = false;
            ctmrgroupbx.Text = "Customer";
            // 
            // addbtn
            // 
            addbtn.BackColor = Color.LightCoral;
            addbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addbtn.ForeColor = Color.FromArgb(64, 64, 64);
            addbtn.Location = new Point(14, 115);
            addbtn.Name = "addbtn";
            addbtn.Size = new Size(234, 33);
            addbtn.TabIndex = 13;
            addbtn.Text = "Add";
            addbtn.UseVisualStyleBackColor = false;
            addbtn.Click += addbtn_Click;
            // 
            // editcustomerbtn
            // 
            editcustomerbtn.BackColor = Color.LightCoral;
            editcustomerbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editcustomerbtn.ForeColor = Color.FromArgb(64, 64, 64);
            editcustomerbtn.Location = new Point(14, 160);
            editcustomerbtn.Name = "editcustomerbtn";
            editcustomerbtn.Size = new Size(111, 33);
            editcustomerbtn.TabIndex = 30;
            editcustomerbtn.Text = "Edit";
            editcustomerbtn.UseVisualStyleBackColor = false;
            editcustomerbtn.Click += editcustomerbtn_Click;
            // 
            // deletecustomerbtn
            // 
            deletecustomerbtn.BackColor = Color.LightCoral;
            deletecustomerbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deletecustomerbtn.ForeColor = Color.FromArgb(64, 64, 64);
            deletecustomerbtn.Location = new Point(139, 160);
            deletecustomerbtn.Name = "deletecustomerbtn";
            deletecustomerbtn.Size = new Size(111, 33);
            deletecustomerbtn.TabIndex = 31;
            deletecustomerbtn.Text = "Delete";
            deletecustomerbtn.UseVisualStyleBackColor = false;
            deletecustomerbtn.Click += deletecustomerbtn_Click;
            // 
            // listBox3
            // 
            listBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBox3.BackColor = Color.White;
            listBox3.BorderStyle = BorderStyle.FixedSingle;
            listBox3.Font = new Font("Microsoft Sans Serif", 8.25F);
            listBox3.ForeColor = Color.Black;
            listBox3.FormattingEnabled = true;
            listBox3.Location = new Point(14, 210);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(235, 202);
            listBox3.TabIndex = 14;
            // 
            // ctmr_namelbl
            // 
            ctmr_namelbl.AutoSize = true;
            ctmr_namelbl.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            ctmr_namelbl.Location = new Point(14, 38);
            ctmr_namelbl.Name = "ctmr_namelbl";
            ctmr_namelbl.Size = new Size(147, 25);
            ctmr_namelbl.TabIndex = 12;
            ctmr_namelbl.Text = "Customer Name";
            // 
            // cstmr_txtbx
            // 
            cstmr_txtbx.Location = new Point(14, 78);
            cstmr_txtbx.Name = "cstmr_txtbx";
            cstmr_txtbx.Size = new Size(235, 31);
            cstmr_txtbx.TabIndex = 15;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(254, 224, 228);
            tabPage2.Controls.Add(Orders_grpbx);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1332, 550);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Orders";
            // 
            // Orders_grpbx
            // 
            Orders_grpbx.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Orders_grpbx.Controls.Add(Find_Orderid_lbl_Orders_grpbox);
            Orders_grpbx.Controls.Add(order_id_txtbx2);
            Orders_grpbx.Controls.Add(filter_name);
            Orders_grpbx.Controls.Add(filter_name_txtbx);
            Orders_grpbx.Controls.Add(label11);
            Orders_grpbx.Controls.Add(drplist_statusbox);
            Orders_grpbx.Controls.Add(updatebtn);
            Orders_grpbx.Controls.Add(listView1);
            Orders_grpbx.Location = new Point(26, 43);
            Orders_grpbx.Name = "Orders_grpbx";
            Orders_grpbx.Size = new Size(1280, 482);
            Orders_grpbx.TabIndex = 21;
            Orders_grpbx.TabStop = false;
            Orders_grpbx.Text = "Orders";
            // 
            // Find_Orderid_lbl_Orders_grpbox
            // 
            Find_Orderid_lbl_Orders_grpbox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Find_Orderid_lbl_Orders_grpbox.AutoSize = true;
            Find_Orderid_lbl_Orders_grpbox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Find_Orderid_lbl_Orders_grpbox.Location = new Point(993, 62);
            Find_Orderid_lbl_Orders_grpbox.Name = "Find_Orderid_lbl_Orders_grpbox";
            Find_Orderid_lbl_Orders_grpbox.Size = new Size(129, 25);
            Find_Orderid_lbl_Orders_grpbox.TabIndex = 23;
            Find_Orderid_lbl_Orders_grpbox.Text = "Find Order ID:";
            // 
            // order_id_txtbx2
            // 
            order_id_txtbx2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            order_id_txtbx2.Location = new Point(1123, 55);
            order_id_txtbx2.Name = "order_id_txtbx2";
            order_id_txtbx2.Size = new Size(133, 31);
            order_id_txtbx2.TabIndex = 22;
            order_id_txtbx2.TextChanged += order_id_txtbx2_TextChanged;
            // 
            // filter_name
            // 
            filter_name.AutoSize = true;
            filter_name.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            filter_name.Location = new Point(26, 55);
            filter_name.Name = "filter_name";
            filter_name.Size = new Size(113, 25);
            filter_name.TabIndex = 17;
            filter_name.Text = "Filter Name:";
            // 
            // filter_name_txtbx
            // 
            filter_name_txtbx.Location = new Point(137, 55);
            filter_name_txtbx.Name = "filter_name_txtbx";
            filter_name_txtbx.Size = new Size(340, 31);
            filter_name_txtbx.TabIndex = 16;
            filter_name_txtbx.TextChanged += filter_name_txtbx_TextChanged;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label11.Location = new Point(26, 427);
            label11.Name = "label11";
            label11.Size = new Size(191, 25);
            label11.TabIndex = 20;
            label11.Text = "Set selected order to:";
            // 
            // drplist_statusbox
            // 
            drplist_statusbox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            drplist_statusbox.DropDownStyle = ComboBoxStyle.DropDownList;
            drplist_statusbox.FormattingEnabled = true;
            drplist_statusbox.Location = new Point(217, 423);
            drplist_statusbox.Name = "drplist_statusbox";
            drplist_statusbox.Size = new Size(260, 33);
            drplist_statusbox.TabIndex = 21;
            // 
            // updatebtn
            // 
            updatebtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            updatebtn.BackColor = Color.LightCoral;
            updatebtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            updatebtn.ForeColor = Color.FromArgb(64, 64, 64);
            updatebtn.Location = new Point(503, 420);
            updatebtn.Name = "updatebtn";
            updatebtn.Size = new Size(163, 38);
            updatebtn.TabIndex = 22;
            updatebtn.Text = "Update status";
            updatebtn.UseVisualStyleBackColor = false;
            updatebtn.Click += updatebtn_Click;
            // 
            // listView1
            // 
            listView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listView1.BackColor = Color.White;
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader7, columnHeader8, columnHeader9, columnHeader10, columnHeader11, columnHeader13, columnHeader12 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(26, 105);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(1230, 291);
            listView1.TabIndex = 19;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Order";
            columnHeader7.Width = 100;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "Customer";
            columnHeader8.TextAlign = HorizontalAlignment.Center;
            columnHeader8.Width = 250;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "Size";
            columnHeader9.TextAlign = HorizontalAlignment.Center;
            columnHeader9.Width = 150;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "Copies";
            columnHeader10.TextAlign = HorizontalAlignment.Center;
            columnHeader10.Width = 150;
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "Price";
            columnHeader11.TextAlign = HorizontalAlignment.Center;
            columnHeader11.Width = 150;
            // 
            // columnHeader13
            // 
            columnHeader13.DisplayIndex = 6;
            columnHeader13.Text = "Payment";
            columnHeader13.TextAlign = HorizontalAlignment.Center;
            columnHeader13.Width = 200;
            // 
            // columnHeader12
            // 
            columnHeader12.DisplayIndex = 5;
            columnHeader12.Text = "Status";
            columnHeader12.TextAlign = HorizontalAlignment.Center;
            columnHeader12.Width = 250;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(254, 224, 228);
            ClientSize = new Size(1340, 588);
            Controls.Add(tabcontrol);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Printing Shop";
            Load += MainForm_Load;
            tabcontrol.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            menu_groupbx.ResumeLayout(false);
            menu_groupbx.PerformLayout();
            createorder_gbox.ResumeLayout(false);
            createorder_gbox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_copies).EndInit();
            ctmrgroupbx.ResumeLayout(false);
            ctmrgroupbx.PerformLayout();
            tabPage2.ResumeLayout(false);
            Orders_grpbx.ResumeLayout(false);
            Orders_grpbx.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabcontrol;
        private TabPage tabPage2;
        private TabPage tabPage1;
        private GroupBox Orders_grpbx;
        private ListView listView1;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader10;
        private ColumnHeader columnHeader11;
        private ColumnHeader columnHeader12;
        private ColumnHeader columnHeader13;
        private ColumnHeader columnHeader14;
        private Button editorderbtn;
        private Button deleteorderbtn;
        private Button editcustomerbtn;
        private Button deletecustomerbtn;
        private Label lblAmountPaid;
        private TextBox txtAmountPaid;
        private Button recordpaymentbtn;
        private Button receiptbtn;
        private Label filter_name;
        private TextBox filter_name_txtbx;
        private Label label11;
        private ComboBox drplist_statusbox;
        private Button updatebtn;
        private GroupBox createorder_gbox;
        private NumericUpDown numericUpDown_copies;
        private ComboBox drplist_cstmrbox;
        private Button createorder_btn;
        private Label copieslbl;
        private Label cstmr_lbl_crt_order;
        private Label papersize_lbl;
        private ComboBox drplist_papersizebox;
        private GroupBox ctmrgroupbx;
        private Button addbtn;
        private Label ctmr_namelbl;
        private TextBox cstmr_txtbx;
        private ListView crte_order_listView;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Label Find_Orderid_lbl_crteoder_grpbox;
        private TextBox order_id_txtbx1;
        private GroupBox menu_groupbx;
        private Label lblMenu;
        private ListBox listBox3;
        private Label Find_Orderid_lbl_Orders_grpbox;
        private TextBox order_id_txtbx2;
    }
}