using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BistroFlow
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnBack.Click += (s, e) => Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (name == "" || name.Length > 50)
            {
                MessageBox.Show("Please enter your name");
                return;
            }
            if (txtPassword.Text.Length < 4 || txtPassword.Text.Length > 50)
            {
                MessageBox.Show("Password must be between 4 and 50 characters.");
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Please enter correct Passwords");
                return;
            }

            try
            {
                using (SqlConnection con = new DbConnection().GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Users (Name, Password, Role) OUTPUT INSERTED.UserId " +
                        "VALUES (@name, @pass, 'Employee')", con);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                    int id = (int)cmd.ExecuteScalar();
                    MessageBox.Show("Registration successful! Your User ID is: " + id);
                }
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}