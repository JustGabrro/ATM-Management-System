using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ATM
{
    public partial class MiniStatement : Form
    {
        public MiniStatement()
        {
            InitializeComponent();

            // Cursor + hover events for close label
            label12.MouseEnter += label12_MouseEnter;
            label12.MouseLeave += label12_MouseLeave;
        }

        // SQL Connection (valid)
        SqlConnection con = new SqlConnection(
            @"Data Source=JUSTGABRRO\SQLEXPRESS;Initial Catalog=ATMDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connect Timeout=30");

        // Logged-in account
        string Acc = Login.accountNum;

        // -----------------------------
        // Loads Transaction History
        // -----------------------------
        private void PopulateMethod()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM TransactionTbl";
                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sda.Fill(ds);

                TransactionDGV.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }




        // ==============================
        // EXIT LABEL
        // ==============================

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

        // ==============================
        // BACK BUTTON
        // ==============================

        private void button1_Click(object sender, EventArgs e)
        {
            HOME home = new HOME();
            home.Show();
            this.Hide();
        }

        // ==============================
        // FORM LOAD
        // ==============================

        private void MiniStatement_Load(object sender, EventArgs e)
        {
            PopulateMethod();
        }
    }
}
