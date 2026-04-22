using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NADAL_IT201NS_LabExam1_Midterm
{
    partial class POS_Cashier
    {
        private IContainer components = null;

        private Panel panelLeft;
        private Label lblHeader;
        private Label lblItem;
        private Label lblQty;
        private Label lblPrice;
        private TextBox txtItem;
        private TextBox txtQty;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnClear;
        private Label lblCashRendered;
        private TextBox txtCashRendered;
        private Label lblChange;
        private TextBox txtChange;
        private ListView lvOrder;
        private ColumnHeader colItem;
        private ColumnHeader colQty;
        private ColumnHeader colPrice;
        private ColumnHeader colTotal;

        private FlowLayoutPanel flowProducts;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new Container();

            
            this.panelLeft = new Panel();
            this.lblHeader = new Label();
            this.lblItem = new Label();
            this.lblQty = new Label();
            this.lblPrice = new Label();
            this.txtItem = new TextBox();
            this.txtQty = new TextBox();
            this.txtPrice = new TextBox();
            this.btnAdd = new Button();
            this.btnClear = new Button();
            this.lblCashRendered = new Label();
            this.txtCashRendered = new TextBox();
            this.lblChange = new Label();
            this.txtChange = new TextBox();
            this.lvOrder = new ListView();
            this.colItem = new ColumnHeader();
            this.colQty = new ColumnHeader();
            this.colPrice = new ColumnHeader();
            this.colTotal = new ColumnHeader();

            
            this.flowProducts = new FlowLayoutPanel();

            
            this.SuspendLayout();

            
            this.panelLeft.Dock = DockStyle.Left;
            this.panelLeft.Width = 320;
            this.panelLeft.Padding = new Padding(12);
            this.panelLeft.BackColor = SystemColors.ControlLight;
            this.panelLeft.Controls.Add(this.lblHeader);
            this.panelLeft.Controls.Add(this.lblItem);
            this.panelLeft.Controls.Add(this.txtItem);
            this.panelLeft.Controls.Add(this.lblQty);
            this.panelLeft.Controls.Add(this.txtQty);
            this.panelLeft.Controls.Add(this.lblPrice);
            this.panelLeft.Controls.Add(this.txtPrice);
            this.panelLeft.Controls.Add(this.btnAdd);
            this.panelLeft.Controls.Add(this.btnClear);
            this.panelLeft.Controls.Add(this.lvOrder);
            this.panelLeft.Controls.Add(this.lblCashRendered);
            this.panelLeft.Controls.Add(this.txtCashRendered);
            this.panelLeft.Controls.Add(this.lblChange);
            this.panelLeft.Controls.Add(this.txtChange);

            
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblHeader.Location = new Point(12, 8);
            this.lblHeader.Text = "AJEE FOODS INC. - POS";

            
            this.lblItem.AutoSize = true;
            this.lblItem.Location = new Point(14, 48);
            this.lblItem.Text = "Name of Item:";

            
            this.txtItem.Location = new Point(16, 68);
            this.txtItem.Width = 280;
            this.txtItem.Name = "txtItem";

            
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new Point(14, 102);
            this.lblQty.Text = "Quantity:";

            
            this.txtQty.Location = new Point(16, 122);
            this.txtQty.Width = 80;
            this.txtQty.Name = "txtQty";

            
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(110, 102);
            this.lblPrice.Text = "Price:";

            
            this.txtPrice.Location = new Point(110, 122);
            this.txtPrice.Width = 100;
            this.txtPrice.Name = "txtPrice";

            
            this.btnAdd.Location = new Point(16, 156);
            this.btnAdd.Size = new Size(120, 30);
            this.btnAdd.Text = "Add to Order";
            this.btnAdd.Click += BtnAdd_Click;

            
            this.btnClear.Location = new Point(156, 156);
            this.btnClear.Size = new Size(120, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += BtnClear_Click;

            
            this.lvOrder.Location = new Point(16, 200);
            this.lvOrder.Size = new Size(280, 160);
            this.lvOrder.View = View.Details;
            this.lvOrder.FullRowSelect = true;
            this.lvOrder.GridLines = true;
            this.lvOrder.Columns.AddRange(new ColumnHeader[] { this.colItem, this.colQty, this.colPrice, this.colTotal });

            this.colItem.Text = "Item";
            this.colItem.Width = 120;
            this.colQty.Text = "Qty";
            this.colQty.Width = 40;
            this.colPrice.Text = "Price";
            this.colPrice.Width = 50;
            this.colTotal.Text = "Total";
            this.colTotal.Width = 60;

            
            this.lblCashRendered.AutoSize = true;
            this.lblCashRendered.Location = new Point(14, 374);
            this.lblCashRendered.Text = "Cash Rendered:";

            
            this.txtCashRendered.Location = new Point(16, 392);
            this.txtCashRendered.Width = 120;
            this.txtCashRendered.Name = "txtCashRendered";
            this.txtCashRendered.TextChanged += TxtCashRendered_TextChanged;

            
            this.lblChange.AutoSize = true;
            this.lblChange.Location = new Point(156, 374);
            this.lblChange.Text = "Change:";

            
            this.txtChange.Location = new Point(156, 392);
            this.txtChange.Width = 140;
            this.txtChange.Name = "txtChange";
            this.txtChange.ReadOnly = true;

            
            this.flowProducts.Dock = DockStyle.Fill;
            this.flowProducts.AutoScroll = true;
            this.flowProducts.Padding = new Padding(12);
            this.flowProducts.BackColor = SystemColors.Window;
            this.flowProducts.FlowDirection = FlowDirection.LeftToRight;
            this.flowProducts.WrapContents = true;

            
            for (int i = 1; i <= 12; i++)
            {
                var tile = new Panel();
                tile.Width = 160;
                tile.Height = 140;
                tile.Margin = new Padding(8);
                tile.BorderStyle = BorderStyle.FixedSingle;

                var pic = new PictureBox();
                pic.Width = 140;
                pic.Height = 90;
                pic.Location = new Point(8, 8);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BackColor = Color.FromArgb(240, 240, 240);
                pic.Name = "pictureProduct" + i;
                

                var lblName = new Label();
                lblName.AutoSize = false;
                lblName.TextAlign = ContentAlignment.MiddleLeft;
                lblName.Location = new Point(8, 104);
                lblName.Width = 140;
                lblName.Height = 18;
                lblName.Text = "Product " + i;

                var lblPrice = new Label();
                lblPrice.AutoSize = false;
                lblPrice.TextAlign = ContentAlignment.MiddleLeft;
                lblPrice.Location = new Point(8, 122);
                lblPrice.Width = 140;
                lblPrice.Height = 16;
                lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                lblPrice.Text = "$0.00";

                tile.Controls.Add(pic);
                tile.Controls.Add(lblName);
                tile.Controls.Add(lblPrice);

                
                Action tileClickAction = () =>
                {
                    txtItem.Text = lblName.Text;
                    txtPrice.Text = lblPrice.Text.Replace("$", "").Trim();
                    txtQty.Text = "1";
                };

                
                tile.Click += (s, e) => tileClickAction();
                pic.Click += (s, e) => tileClickAction();
                lblName.Click += (s, e) => tileClickAction();
                lblPrice.Click += (s, e) => tileClickAction();

                this.flowProducts.Controls.Add(tile);
            }

            
            this.Controls.Add(this.flowProducts);
            this.Controls.Add(this.panelLeft);

            
            this.Text = "POS Cashier";
            this.ClientSize = new Size(1100, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            this.ResumeLayout(false);
        }

        #endregion

        
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text))
                return;

            int qty = 1;
            decimal price = 0m;
            int.TryParse(txtQty.Text, out qty);
            decimal.TryParse(txtPrice.Text, out price);
            var total = qty * price;

            var lvi = new ListViewItem(txtItem.Text);
            lvi.SubItems.Add(qty.ToString());
            lvi.SubItems.Add(price.ToString("F2"));
            lvi.SubItems.Add(total.ToString("F2"));
            lvOrder.Items.Add(lvi);

            
            txtItem.Text = "";
            txtQty.Text = "";
            txtPrice.Text = "";
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtItem.Text = "";
            txtQty.Text = "";
            txtPrice.Text = "";
            lvOrder.Items.Clear();
            txtCashRendered.Text = "";
            txtChange.Text = "";
        }

        private void TxtCashRendered_TextChanged(object sender, EventArgs e)
        {
            decimal cash = 0m;
            decimal.TryParse(txtCashRendered.Text, out cash);

            decimal sum = 0m;
            foreach (ListViewItem it in lvOrder.Items)
            {
                decimal t = 0m;
                decimal.TryParse(it.SubItems[3].Text, out t);
                sum += t;
            }

            var change = cash - sum;
            txtChange.Text = (change >= 0) ? change.ToString("F2") : "0.00";
        }
    }
}