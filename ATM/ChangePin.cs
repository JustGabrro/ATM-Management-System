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
    public partial class ChangePin : Form
    {
        public ChangePin()
        {
            InitializeComponent();

            // Cursor + hover effects
            label12.MouseEnter += label12_MouseEnter;
            label12.MouseLeave += label12_MouseLeave;
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=JUSTGABRRO\SQLEXPRESS;Initial Catalog=ATMDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connect Timeout=30");

        string Acc = Login.accountNum;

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

        private void button15_Click(object sender, EventArgs e)
        {
            string newPin = Pin1Tb.Text.Trim();
            string confirmPin = Pin2Tb.Text.Trim();

            // Check empty fields
            if (newPin == "" || confirmPin == "")
            {
                MessageBox.Show("Please enter the new PIN and confirm it.");
                return;
            }

            // Check if they match
            if (newPin != confirmPin)
            {
                MessageBox.Show("New PIN and Confirm PIN do not match.");
                return;
            }

            // Optional: restrict PIN length (example: 4 digits)
            if (newPin.Length != 4)
            {
                MessageBox.Show("PIN must be exactly 4 digits.");
                return;
            }

            // Optional: check digits only
            if (!newPin.All(char.IsDigit))
            {
                MessageBox.Show("PIN must contain only numbers (0–9).");
                return;
            }

            // Update the PIN in the database
            try
            {
                con.Open();

                string query = "UPDATE AccountTbl SET Pin = @newPin WHERE AccNum = @acc";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@newPin", newPin);
                cmd.Parameters.AddWithValue("@acc", Acc);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("PIN changed successfully!");

                Login log = new Login();
                log.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        private void button25_Click(object sender, EventArgs e)
        {
            HOME home = new HOME();
            home.Show();
            this.Hide();
        }
    }
}
