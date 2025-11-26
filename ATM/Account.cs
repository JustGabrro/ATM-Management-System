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
    public partial class Account : Form
    {
        public Account()
        {
            InitializeComponent();

            // Cursor + hover events
            label12.MouseEnter += label12_MouseEnter;
            label12.MouseLeave += label12_MouseLeave;
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=JUSTGABRRO\SQLEXPRESS;Initial Catalog=ATMDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;Connect Timeout=30");

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            int Balance = 0;
            if (AccNumTb.Text == "" || AccNameTb.Text == "" || AccLnameTb.Text == "" ||
                AddressTb.Text == "" || PinTb.Text == "" || OccupationTb.Text == "" ||
                PhoneTb.Text == "" || EducationCb.SelectedItem == null)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();

                    string query = @"
                        INSERT INTO AccountTbl 
                            (AccNum, AccName, AccLname, Dob, Phone, Address, Education, Occupation, Balance, Pin)
                        VALUES
                            (@AccNum, @AccName, @AccLname, @Dob, @Phone, @Address, @Education, @Occupation, @Balance, @Pin);
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@AccNum", AccNumTb.Text);
                        cmd.Parameters.AddWithValue("@AccName", AccNameTb.Text);
                        cmd.Parameters.AddWithValue("@AccLname", AccLnameTb.Text);
                        cmd.Parameters.AddWithValue("@Dob", DOBdate.Value.Date.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Phone", PhoneTb.Text);
                        cmd.Parameters.AddWithValue("@Address", AddressTb.Text);
                        cmd.Parameters.AddWithValue("@Education", EducationCb.SelectedItem?.ToString());
                        cmd.Parameters.AddWithValue("@Occupation", OccupationTb.Text);

                        cmd.Parameters.Add("@Balance", SqlDbType.Int).Value = 0;
                        cmd.Parameters.Add("@Pin", SqlDbType.Int).Value = int.Parse(PinTb.Text);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Account Created Successfully");

                    Login log = new Login();
                    log.Show();
                    this.Hide();
                    con.Close();


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // -------------------------
        // Added hover effect handlers
        // -------------------------

        private void label12_MouseEnter(object sender, EventArgs e)
        {
            label12.BackColor = Color.Red;
        }

        private void label12_MouseLeave(object sender, EventArgs e)
        {
            label12.BackColor = Color.Transparent;
        }
    }
}
