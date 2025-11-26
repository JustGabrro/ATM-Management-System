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
    public partial class Balance : Form
    {
        public Balance()
        {
            InitializeComponent();
            // Cursor + hover events
            label12.MouseEnter += label12_MouseEnter;
            label12.MouseLeave += label12_MouseLeave;
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=JUSTGABRRO\SQLEXPRESS;Initial Catalog=ATMDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connect Timeout=30");

        public void GetBalanceMethod()
        {
            con.Open();

            SqlDataAdapter sda = new SqlDataAdapter(
                "SELECT Balance FROM AccountTbl WHERE AccNum='" + AccNumLbl.Text + "'", con);

            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                BalanceLbl.Text = "$" + dt.Rows[0][0].ToString();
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

        private void Balance_Load(object sender, EventArgs e)
        {
            AccNumLbl.Text = Login.accountNum;
            GetBalanceMethod();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HOME home = new HOME();
            home.Show();
            this.Hide();
        }
    }
}
