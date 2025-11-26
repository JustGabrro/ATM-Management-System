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
    public partial class Withdraw : Form
    {
        public Withdraw()
        {
            InitializeComponent();
            // Cursor + hover events
            label12.MouseEnter += label12_MouseEnter;
            label12.MouseLeave += label12_MouseLeave;
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=JUSTGABRRO\SQLEXPRESS;Initial Catalog=ATMDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connect Timeout=30");
        string Acc = Login.accountNum;
        int balance;
        int newBalance;
        public void GetBalanceMethod()
        {
            con.Open();

            SqlDataAdapter sda = new SqlDataAdapter(
                "SELECT Balance FROM AccountTbl WHERE AccNum='" + Acc + "'", con);

            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                BalanceLbl.Text = "Balance Available $" + dt.Rows[0][0].ToString();
                balance = Convert.ToInt32(dt.Rows[0][0].ToString());
            }
            else
            {
                BalanceLbl.Text = "$0";
                MessageBox.Show("No data found for this account number.");
            }

            con.Close();
        }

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

        private void button2_Click(object sender, EventArgs e)
        {
            HOME home = new HOME();
            home.Show();
            this.Hide();
        }

        private void Withdraw_Load(object sender, EventArgs e)
        {
            GetBalanceMethod();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(WithdrawAmountTb.Text == "")
            {
                MessageBox.Show("Missing Amount");
            }
            else if (Convert.ToInt32(WithdrawAmountTb.Text) <= 0)
            {
                MessageBox.Show("Enter a valid amount");
            }
            else if (Convert.ToInt32(WithdrawAmountTb.Text) > balance)
            {
                MessageBox.Show("Insufficient Balance");
            }
            else
            {
                newBalance = balance - Convert.ToInt32(WithdrawAmountTb.Text);
                try
                {
                    con.Open();
                    string query = "UPDATE AccountTbl SET Balance=@newBalance WHERE AccNum=@acc";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@newBalance", newBalance);
                    cmd.Parameters.AddWithValue("@acc", Acc);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Withdrawal Successful");

                    Balance bal = new Balance();
                    bal.Show();
                    this.Hide();

                    con.Close();
                    GetBalanceMethod();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    con.Close();
                }
            }
        }
    }
}
