using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Gym_Management
{
    public partial class Newmember : Form
    {

        public Newmember()
        {
            InitializeComponent();
        }

        private void Newmember_Load(object sender, EventArgs e)
        {

        }

        private void save_Click(object sender, EventArgs e)
        {
            String name = nametxt.Text;
            string gender = "";
            if (maleButton.Checked)
            {
                gender = maleButton.Text;
            }
            else if (femButton.Checked)
            {
                gender = femButton.Text;
            }
            else
            {
                MessageBox.Show("Please select Male or Female.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            if (string.IsNullOrWhiteSpace(nametxt.Text) ||
                string.IsNullOrWhiteSpace(agetxt.Text) ||
                string.IsNullOrWhiteSpace(weightbox.Text) ||
                string.IsNullOrWhiteSpace(mobno.Text))
            {
                MessageBox.Show("Please fill in all required fields (Name, Age, Weight, Mobile).",
                                "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(agetxt.Text.Trim(), out int age) || age < 10 || age > 120)
            {
                MessageBox.Show("Please enter a valid age (number between 10 and 120).",
                                "Invalid Age", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                agetxt.Focus();
                return;
            }

            if (!decimal.TryParse(weightbox.Text.Trim(), out decimal weight) || weight <= 0)
            {
                MessageBox.Show("Please enter a valid weight (positive number, e.g. 68.5).",
                                "Invalid Weight", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                weightbox.Focus();
                return;
            }

            String planId = plantimebox.Text;

 
            string mobileNumber = mobno.Text.Trim();

            using (SqlConnection connect = new SqlConnection("Data Source=SHAMS\\SQLEXPRESS;Initial Catalog=GymDB;Integrated Security=True;"))
            {
                try
                {
                    connect.Open();

                    string insertQuery = @"INSERT INTO Members (Name, Age, Gender, Weight, JoinDate, PlanID, mobile_number, gym_time)
                VALUES (@Name, @Age, @Gender, @Weight, @JoinDate, @PlanID, @MobileNumber, @GymTime)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, connect))
                    {
                        cmd.Parameters.AddWithValue("@Name", nametxt.Text.Trim());
                        cmd.Parameters.AddWithValue("@Age", age);          
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Weight", weight);       
                        cmd.Parameters.AddWithValue("@JoinDate", joindatepick.Value.Date);
                        cmd.Parameters.AddWithValue("@PlanID", planId);      
                        cmd.Parameters.AddWithValue("@MobileNumber", mobileNumber);
                        cmd.Parameters.AddWithValue("@GymTime", gymtimebox.Text.Trim());

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Member added successfully!", "Success",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                       
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error:\n" + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void reset_Click(object sender, EventArgs e)
        {
            nametxt.Clear();
            agetxt.Clear();
            maleButton.Checked = false;
            femButton.Checked = false;
            weightbox.ResetText();
            plantimebox.ResetText();
            gymtimebox.ResetText();
            mobno.Clear();
            joindatepick.ResetText();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
