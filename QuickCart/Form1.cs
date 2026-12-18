using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuickCart
{
    public partial class Loginpage : Form
    {
        public Loginpage()
        {
            InitializeComponent();

            // ১. সাদা ফ্ল্যাশ এবং কাঁপাকাপি বন্ধ করার জন্য উন্নত সেটিংস
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.DoubleBuffer |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        // ২. এই মেথডটি ১-২ সেকেন্ড সাদা হয়ে থাকা (White Flash) একদম বন্ধ করে দেবে
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: পুরো ফর্ম একসাথে লোড করবে
                return cp;
            }
        }

        private void Loginpage_Load(object sender, EventArgs e)
        {
            // ComboBox-এর ড্রপডাউন স্টাইল ফিক্স করা যাতে টাইপ করা না যায়
            userType.DropDownStyle = ComboBoxStyle.DropDownList;

            if (userType.Items.Count > 0 && userType.SelectedIndex < 0)
                userType.SelectedIndex = 0;
        }

        // লগইন বাটনের লজিক
        private void login_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password", "Validation Error");
                return;
            }

            if (userType.SelectedItem == null)
            {
                MessageBox.Show("Please select a User Type", "Validation Error");
                return;
            }

            string selectedType = userType.SelectedItem.ToString().Trim().ToLower();

            try
            {
                using (SqlConnection con = DataAccess.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT UserId, UserType, IsActive FROM dbo.Users 
                                   WHERE Username = @username AND PasswordHash = @password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                MessageBox.Show("Invalid Username or Password", "Login Failed");
                                return;
                            }

                            int userId = Convert.ToInt32(dr["UserId"]);
                            string dbType = (dr["UserType"]?.ToString() ?? "").Trim().ToLower();
                            bool isActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]);

                            if (!isActive)
                            {
                                MessageBox.Show("This account is disabled. Contact admin.");
                                return;
                            }

                            if (selectedType != dbType)
                            {
                                MessageBox.Show($"UserType mismatch!\nSelected: {selectedType}\nAccount Type: {dbType}");
                                return;
                            }

                            MessageBox.Show("Login Successful", "Success");

                            if (dbType == "admin")
                            {
                                Form2 adminDashboard = new Form2();
                                adminDashboard.Show();
                            }
                            else if (dbType == "seller")
                            {
                                Form8 sellerDashboard = new Form8(userId);
                                sellerDashboard.Show();
                            }
                            else if (dbType == "customer")
                            {
                                Form11 customerDashboard = new Form11(userId);
                                customerDashboard.Show();
                            }

                            this.Hide();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void userType_Click(object sender, EventArgs e)
        {
            userType.DroppedDown = true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Environment.Exit(0);
        }

        private void txtusername_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void userType_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
