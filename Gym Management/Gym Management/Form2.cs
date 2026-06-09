using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace Gym_Management
{
    public partial class regform : Form
    {
        SqlConnection connect = new SqlConnection("Data Source=SHAMS\\SQLEXPRESS;Initial Catalog=GymDB;Integrated Security=True;");


        public regform()
        {
            InitializeComponent();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void signinregbtn_Click(object sender, EventArgs e)
        {
            signinform loginform = new signinform();
            loginform.Show();

            this.Hide();
        }

        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            passreg.PasswordChar = showpass.Checked ? '\0' : '*';
            confpass.PasswordChar = showpass.Checked ? '\0' : '*';

        }
        public bool emptyFields()
        {
            if (usernametextreg.Text == "" ||
                passreg.Text == "" || confpass.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void passreg_TextChanged(object sender, EventArgs e)
        {

        }

        private void confpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void signupregbtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();

                        string selectUsername = "SELECT * FROM users WHERE username = @usern"; 

                        using (SqlCommand checkUsername = new SqlCommand(selectUsername, connect))
                        {
                            checkUsername.Parameters.AddWithValue("@usern", usernametextreg.Text.Trim());

                            SqlDataAdapter adapter = new SqlDataAdapter(checkUsername);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count >= 1)
                            {
                                string usern = usernametextreg.Text.Substring(0, 1).ToUpper() + usernametextreg.Text.Substring(1);
                                MessageBox.Show(usern + " is already taken.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if (passreg.Text != confpass.Text)
                            {
                                MessageBox.Show("Password does not match.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if (passreg.Text.Length < 8)
                            {
                                MessageBox.Show("Invalid password, at least 8 characters are needed.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO users (username, password, role, status, date_reg) " +
                                    "VALUES(@usern, @pass, @role, @status, @date)";
                                DateTime today = DateTime.Today;

                                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@usern", usernametextreg.Text.Trim());
                                    cmd.Parameters.AddWithValue("@pass", passreg.Text.Trim());
                                    cmd.Parameters.AddWithValue("@role", "User");
                                    cmd.Parameters.AddWithValue("@status", "Active");
                                    cmd.Parameters.AddWithValue("@date", today);

                                    cmd.ExecuteNonQuery();

                                    MessageBox.Show("Registered successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                  
                                    signinform loginForm = new signinform();
                                    loginForm.Show();

                                    this.Hide();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection failed: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }

            }

        }
    }
}
        
    

