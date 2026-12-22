using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BistroFlow
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;

            btnRegister.Click -= btnRegister_Click;
            btnRegister.Click += btnRegister_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUserId.Text, out id) || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter a valid User ID and Password.");
                return;
            }

            try
            {
                User user = null;
                using (SqlConnection con = new DbConnection().GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT Name, Role FROM Users WHERE UserId=@id AND Password=@pass", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            if (r["Role"].ToString() == "Manager") user = new Manager();
                            else user = new Employee();
                            user.UserId = id;
                            user.Name = r["Name"].ToString();
                        }
                    }
                }

                if (user == null)
                {
                    MessageBox.Show("Incorrect User ID or Password. If you don't have an account, please register.");
                    btnRegister.Visible = true;
                    return;
                }

                txtPassword.Clear();
                Hide();
                Form dashboard = user.OpenDashboard();
                dashboard.FormClosed += (s, args) => Show();
                dashboard.Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Hide();
            RegisterForm register = new RegisterForm();
            register.FormClosed += (s, args) => Show();
            register.Show();
        }
    }
}