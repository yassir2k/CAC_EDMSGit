using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CAC_EDMS
{
    public partial class newUser : Form
    {
        public newUser()
        {
            InitializeComponent();
        }
        private static string GetRandomSalt()
        {
            return BCrypt.Net.BCrypt.GenerateSalt(10);
        }
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, GetRandomSalt());
        }
        private void addNewUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(fullName.Text) || string.IsNullOrEmpty(email.Text)
                || string.IsNullOrEmpty(userName.Text) || string.IsNullOrEmpty(role.SelectedItem.ToString())
                || string.IsNullOrEmpty(password.Text) || string.IsNullOrEmpty(retypePassword.Text))
            {
                MessageBox.Show("Empty field(s) detected. Please ensure all fields are completed.", "Missing Field(s)", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (password.Text != retypePassword.Text)
                {
                    MessageBox.Show("The two password fields do not match. Ensure the password fields values are exactly the same.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    SqlConnection conn = new SqlConnection(Properties.Settings.Default.DB_Connection_String);
                    try
                    {
                        conn.Open();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        //Check if either the username or email exists on the database
                        SqlCommand cmd = new SqlCommand("select * from tbl_users where username=@username OR email=@email", conn);
                        cmd.Parameters.AddWithValue("@username", userName.Text);
                        cmd.Parameters.AddWithValue("@email", email.Text);
                        SqlDataReader rd = cmd.ExecuteReader();
                        if (rd.HasRows)//It means this username or email exists on the database. Halt the application from progressing
                        {
                            MessageBox.Show("A User with this username or email already exists on the Database. Please try a different username or email.", "Existing User Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            userName.Text = email.Text = null;
                            rd.Close();
                        }
                        else//You can proceed to the subsequent steps
                        {
                            rd.Close();
                            string Query = "INSERT into tbl_users VALUES(@email, @username, @fullname, @password, @role, @active, @date)";
                            SqlCommand comm = new SqlCommand(Query, conn);
                            comm.Parameters.Add("@email", SqlDbType.NVarChar).Value = email.Text;
                            comm.Parameters.Add("@username", SqlDbType.NVarChar).Value = userName.Text;
                            comm.Parameters.Add("@fullname", SqlDbType.NVarChar).Value = fullName.Text;
                            comm.Parameters.Add("@password", SqlDbType.NVarChar).Value = HashPassword(password.Text);
                            comm.Parameters.Add("@role", SqlDbType.NVarChar).Value = role.Text;
                            comm.Parameters.Add("@active", SqlDbType.Bit).Value = 1;
                            comm.Parameters.Add("@date", SqlDbType.DateTime).Value = DateTime.Now;
                            // Let's ask the db to execute the query
                            int rowsAdded = comm.ExecuteNonQuery();
                            if (rowsAdded > 0) //We can be sure the above details have been captured successfully on the DB
                            {
                                MessageBox.Show(fullName.Text + " has been added successfully as a user with " + role.Text + " privileges", "Feedback", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                role.ResetText();
                                userName.Text = fullName.Text = password.Text = retypePassword.Text = email.Text = null;
                            }
                        }
                    }
                }
            }
        }
    }
}
