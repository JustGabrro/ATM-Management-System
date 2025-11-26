using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ATM
{
    public partial class FastCash : Form
    {
        public FastCash()
        {
            InitializeComponent();

            // Cursor + hover events
            label12.MouseEnter += label12_MouseEnter;
            label12.MouseLeave += label12_MouseLeave;
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=JUSTGABRRO\SQLEXPRESS;Initial Catalog=ATMDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connect Timeout=30");

        string Acc = Login.accountNum;
        int balance = 0;

        // ------------------------------
        // LOAD BALANCE
        // ------------------------------
        public void GetBalanceMethod()
        {
            try
            {
                con.Open();

                string query = "SELECT Balance FROM AccountTbl WHERE AccNum = @acc";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@acc", Acc);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    balance = Convert.ToInt32(result);
                    BalanceLbl.Text = "Balance: $" + balance;
                }
                else
                {
                    balance = 0;
                    BalanceLbl.Text = "Balance: $0";
                    MessageBox.Show("No data found for this account number.");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ------------------------------
        // EXIT LABEL
        // ------------------------------
        private void label12_Click(object sender, EventArgs e) { Application.Exit(); }
        private void label12_MouseEnter(object sender, EventArgs e) { label12.BackColor = Color.Red; }
        private void label12_MouseLeave(object sender, EventArgs e) { label12.BackColor = Color.Transparent; }

        // ------------------------------
        // BACK BUTTON
        // ------------------------------
        private void button7_Click(object sender, EventArgs e)
        {
            HOME home = new HOME();
            home.Show();
            this.Hide();
        }

        // ------------------------------
        // FORM LOAD
        // ------------------------------
        private void FastCash_Load(object sender, EventArgs e)
        {
            GetBalanceMethod();
        }

        // ------------------------------
        // FAST CASH WITHDRAW FUNCTION
        // ------------------------------
        private void WithdrawFast(int amount)
        {
            if (balance < amount)
            {
                MessageBox.Show("Insufficient Balance.");
                return;
            }

            try
            {
                con.Open();
                string query = "UPDATE AccountTbl SET Balance = Balance - @amt WHERE AccNum = @acc";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@amt", amount);
                cmd.Parameters.AddWithValue("@acc", Acc);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show($"Successfully withdrawn ${amount}!");

                // Refresh balance
                GetBalanceMethod();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ------------------------------
        // BUTTON HANDLERS WITH SPECIFIC AMOUNTS
        // ------------------------------
        private void button1_Click_1(object sender, EventArgs e) 
        { 
            WithdrawFast(100); 
        }    
        private void button2_Click(object sender, EventArgs e)
        {
            { WithdrawFast(200); }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            { WithdrawFast(1000); }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            { WithdrawFast(500); }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            { WithdrawFast(3000); }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            { WithdrawFast(1500); }
        }
    }
}
