using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace QuickCart
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        // ১. ডাটা লোড করা
        private void LoadOrders()
        {
            try
            {
                using (SqlConnection con = DataAccess.GetConnection())
                {
                    string query = @"
                        SELECT o.OrderId, c.CustomerName, o.TotalAmount, o.PaymentMethod, o.OrderDate
                        FROM dbo.Orders o
                        INNER JOIN dbo.Customers c ON c.CustomerId = o.CustomerId
                        ORDER BY o.OrderId DESC;";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }

        // ২. ইনভয়েস জেনারেট এবং ডাটাবেস থেকে ডিলিট (রিলেশন এরর ফিক্স সহ)
        private void btnInvoice_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderID.Text))
            {
                MessageBox.Show("Please select an order from the list first.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text File|*.txt";
            sfd.FileName = "Invoice_" + txtOrderID.Text;

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // A. ইনভয়েস ফাইল সেভ
                    string content = "---------- QUICKCART INVOICE ----------\n" +
                                     "Order ID  : " + txtOrderID.Text + "\n" +
                                     "Customer  : " + txtCustomerName.Text + "\n" +
                                     "Total Bill: " + txtTotalAmount.Text + " TK\n" +
                                     "Date      : " + DateTime.Now.ToString() + "\n" +
                                     "---------------------------------------";
                    File.WriteAllText(sfd.FileName, content);

                    // B. ডাটাবেস থেকে ডিলিট করা
                    using (SqlConnection con = DataAccess.GetConnection())
                    {
                        con.Open();
                        SqlTransaction trans = con.BeginTransaction();
                        try
                        {
                            SqlCommand cmd1 = new SqlCommand("DELETE FROM dbo.OrderItems WHERE OrderId = @id", con, trans);
                            cmd1.Parameters.AddWithValue("@id", txtOrderID.Text);
                            cmd1.ExecuteNonQuery();

                            SqlCommand cmd2 = new SqlCommand("DELETE FROM dbo.Orders WHERE OrderId = @id", con, trans);
                            cmd2.Parameters.AddWithValue("@id", txtOrderID.Text);
                            cmd2.ExecuteNonQuery();

                            trans.Commit();
                            MessageBox.Show("Invoice Generated & Order Removed!");
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            MessageBox.Show("Database Error: " + ex.Message);
                        }
                    }
                    ClearFields();
                    LoadOrders();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        // ৩. ডিলিট বাটন (সরাসরি ইনভয়েস লজিক ব্যবহার করবে)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            btnInvoice_Click(sender, e);
        }

        // ৪. ব্যাক বাটন (গ্লিচ ফিক্স সহ)
        private void btnBack_Click(object sender, EventArgs e)
        {
            Form2 adminDs = new Form2(); // আপনার ড্যাশবোর্ড ফর্মের সঠিক নাম দিন
            adminDs.Show();
            this.Hide();
            this.Dispose();
        }

        // ৫. টেবিল থেকে ডাটা সিলেক্ট করা
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtOrderID.Text = row.Cells["OrderId"].Value.ToString();
                txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
                txtTotalAmount.Text = row.Cells["TotalAmount"].Value.ToString();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderID.Text)) { LoadOrders(); return; }
            LoadOrders(); // আপনার আগের সার্চ লজিক এখানে দিতে পারেন
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Orders are managed via Customer Panel.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadOrders();
        }

        private void ClearFields()
        {
            txtOrderID.Clear();
            txtCustomerName.Clear();
            txtTotalAmount.Clear();
        }

        // ৬. টাস্ক ম্যানেজার থেকে বারবার বন্ধ করা বন্ধ করার জন্য এই মেথড
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            // এটি সব ব্যাকগ্রাউন্ড প্রসেস বন্ধ করে দিবে, তাই ফাইল আর লক হবে না
            Environment.Exit(0);
        }
    }
}
