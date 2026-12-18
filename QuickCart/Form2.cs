using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuickCart
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            // ছবির গ্লিচ বা কাঁপাকাপি বন্ধ করার প্রাথমিক ধাপ
            this.DoubleBuffered = true;
        }

        // ফর্মের সব ধরণের ফ্লিকারিং বা ভাইব্রেশন ১০০% বন্ধ করার জন্য এই মেথডটি কাজ করবে
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: এটি পুরো ফর্মকে একসাথে রেন্ডার করে
                return cp;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        // Manage Product Button
        private void button1_Click(object sender, EventArgs e)
        {
            Form3 manageProduct = new Form3();
            manageProduct.Show();
            this.Hide();
        }

        // Manage Order Button
        private void button3_Click(object sender, EventArgs e)
        {
            Form5 manageOrder = new Form5();
            manageOrder.Show();
            this.Hide();
        }

        // Manage Seller Button
        private void btnManageSeller_Click(object sender, EventArgs e)
        {
            Form4 manageSeller = new Form4();
            manageSeller.Show();
            this.Hide();
        }

        // Manage Customer Button
        private void button2_Click(object sender, EventArgs e)
        {
            Form6 manageCustomer = new Form6();
            manageCustomer.Show();
            this.Hide();
        }

        // Logout Button
        private void button5_Click(object sender, EventArgs e)
        {
            Loginpage login = new Loginpage();
            login.Show();
            this.Hide();
        }
    }
}
