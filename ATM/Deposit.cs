using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ATM
{
    public partial class Deposit : Form
    {
        public Deposit()
        {
            InitializeComponent();

            // Hover events
            label12.MouseEnter += label12_MouseEnter;
            label12.MouseLeave += label12_MouseLeave;
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=JUSTGABRRO\SQLEXPRESS;Initial Catalog=ATMDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connect Timeout=30");

        int oldBalance = 0;
        int newBalance = 0;

        private void label12_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label12_MouseEnter(object sender, EventArgs e)
        {
            label12.BackColor = Color.Red;
        }

        private void label12_MouseLeave(object sender, EventArgs e)
        {
            label12.BackColor = Color.Transparent;
        }

        // -----------------------------
        // GET BALANCE METHOD
        // -----------------------------
        public void GetBalanceMethod()
        {
            try
            {
                con.Open();

                string query = "SELECT Balance FROM AccountTbl WHERE AccNum = @acc";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@acc", Login.accountNum);

                object result = cmd.ExecuteScalar();

                if (result != null)
                    oldBalance = Convert.ToInt32(result);
                else
                    oldBalance = 0;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        private void Deposit_Load(object sender, EventArgs e)
        {
            GetBalanceMethod();
        }

        // -----------------------------
        // DEPOSIT BUTTON
        // -----------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(DepositAmountLbl.Text) ||
                !int.TryParse(DepositAmountLbl.Text, out int amount) ||
                amount <= 0)
            {
                MessageBox.Show("Enter a valid amount to deposit.");
                return;
            }

            // Load old balance
            GetBalanceMethod();

            // Calculate new balance
            newBalance = oldBalance + amount;

            try
            {
                con.Open();

                string query = "UPDATE AccountTbl SET Balance = @newBalance WHERE AccNum = @acc";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@newBalance", newBalance);
                cmd.Parameters.AddWithValue("@acc", Login.accountNum);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Deposit Successful!");

                con.Close();

                Balance bal = new Balance();
                bal.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // -----------------------------
        // BACK BUTTON
        // -----------------------------
        private void button2_Click(object sender, EventArgs e)
        {
            HOME home = new HOME();
            home.Show();
            this.Hide();
        }
    }
}
