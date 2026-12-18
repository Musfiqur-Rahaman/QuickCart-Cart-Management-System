using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuickCart
{
    public partial class Form14 : Form
    {
        private int _userId;
        private int _customerId;

        public Form14() : this(0) { }

        public Form14(int userId)
        {
            InitializeComponent();
            _userId = userId;

            // Design-er shob button event eikhane connect kora holo
            button1.Click += button1_Click;
            button5.Click += button5_Click;
            this.Load += Form14_Load;
        }

        private void Form14_Load(object sender, EventArgs e)
        {
            if (!TryLoadCustomerId())
            {
                MessageBox.Show("Customer not found. Please login again.");
                return;
            }
            LoadCart();

            // Payment methods add kora
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.Add("Cash on Delivery");
            cmbPaymentMethod.Items.Add("bKash");
            cmbPaymentMethod.Items.Add("Card");
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // --- ERROR FIXING METHODS (Jeta tor error ashchilo) ---
        private void Checkout_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e); // Checkout click korle order confirm hobe
        }

        private void lblPayment_Click(object sender, EventArgs e)
        {
            // Bhul e click porle jeno error na dey
        }

        private void cmbPaymentMethod_Click(object sender, EventArgs e)
        {
            // Tir chinho chara box-e click korle dropdown open hobe
            cmbPaymentMethod.DroppedDown = true;
        }

        // --- CORE LOGIC ---
        private bool TryLoadCustomerId()
        {
            try
            {
                using (SqlConnection con = DataAccess.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 CustomerId FROM dbo.Customers WHERE UserId=@uid", con))
                    {
                        cmd.Parameters.AddWithValue("@uid", _userId);
                        object obj = cmd.ExecuteScalar();
                        if (obj == null) return false;
                        _customerId = Convert.ToInt32(obj);
                        return true;
                    }
                }
            }
            catch { return false; }
        }

        private void LoadCart()
        {
            try
            {
                using (SqlConnection con = DataAccess.GetConnection())
                {
                    con.Open();
                    string q = @"SELECT ci.CartItemId, p.ProductName, ci.Quantity, ci.UnitPrice, (ci.Quantity * ci.UnitPrice) AS LineTotal 
                                 FROM dbo.CartItems ci JOIN dbo.Products p ON p.ProductId = ci.ProductId 
                                 JOIN dbo.Carts c ON c.CartId = ci.CartId
                                 WHERE c.CustomerId = @cid AND c.Status = 'Active'";
                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@cid", _customerId);
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dataGridView1.DataSource = dt;

                    decimal total = 0;
                    foreach (DataRow r in dt.Rows) total += Convert.ToDecimal(r["LineTotal"]);
                    textBox1.Text = total.ToString("0.00");
                }
            }
            catch (Exception ex) { MessageBox.Show("Cart Load Error: " + ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e) // Confirm Order
        {
            if (cmbPaymentMethod.SelectedItem == null)
            {
                MessageBox.Show("Please select a Payment Method!");
                return;
            }

            try
            {
                using (SqlConnection con = DataAccess.GetConnection())
                {
                    con.Open();
                    // Orders table-e save kora
                    string q = @"
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @actualTotal DECIMAL(18,2);

    SELECT @actualTotal = SUM(ci.Quantity * ci.UnitPrice)
    FROM dbo.CartItems ci
    JOIN dbo.Carts c ON ci.CartId = c.CartId
    WHERE c.CustomerId = @cid AND c.Status = 'Active';

    IF @actualTotal IS NULL
        THROW 50001, 'Your cart is empty.', 1;

    INSERT INTO dbo.Orders
        (CustomerId, OrderDate, TotalAmount, PaymentMethod, Status)
    VALUES
        (@cid, GETDATE(), @actualTotal, @pay, 'Pending');

    DECLARE @orderId INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems
        (OrderId, ProductId, Quantity, UnitPrice)
    SELECT @orderId, ci.ProductId, ci.Quantity, ci.UnitPrice
    FROM dbo.CartItems ci
    JOIN dbo.Carts c ON ci.CartId = c.CartId
    WHERE c.CustomerId = @cid AND c.Status = 'Active';

    UPDATE dbo.Carts
    SET Status = 'Completed'
    WHERE CustomerId = @cid AND Status = 'Active';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;";

                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@cid", _customerId);
                    cmd.Parameters.AddWithValue("@total", Convert.ToDecimal(textBox1.Text));
                    cmd.Parameters.AddWithValue("@pay", cmbPaymentMethod.SelectedItem.ToString());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order Placed Successfully!");
                    LoadCart(); // Cart khali hoye jabe
                }
            }
            catch (Exception ex) { MessageBox.Show("Order Error: " + ex.Message); }
        }

        private void button5_Click(object sender, EventArgs e) // Back Button
        {
            Form11 dash = new Form11(_userId);
            dash.Show();
            this.Hide();
            this.Dispose();
        }

        // TASK MANAGER-er jhamela shesh korar jonno eita dorkar
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Environment.Exit(0);
        }

        // Grid Click (Dorkar hole)
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnSearch_Click(object sender, EventArgs e) { LoadCart(); }
        private void btnAdd_Click(object sender, EventArgs e) { }
        private void btnDelete_Click(object sender, EventArgs e) { }
    }
}
