using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using MessageBox = System.Windows.Forms.MessageBox;

namespace CAC_EDMS
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string hashed_password = "";
            if (string.IsNullOrEmpty(username.Text) || string.IsNullOrEmpty(password.Text))
            {
                MessageBox.Show("Please ensure all fields are filled appropriately.", "Empty Field(s) Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    SqlCommand comm = new SqlCommand("SELECT password, role, username, fullname FROM tbl_users WHERE (username=@username OR email=@username)", conn);
                    comm.Parameters.Add("@username", SqlDbType.NVarChar).Value = username.Text;
                    SqlDataReader rd = comm.ExecuteReader();
                    if (rd.HasRows)//It means this username or email exists on the database. Halt the application from progressing
                    {
                        while (rd.Read())
                        {
                            hashed_password = rd["password"].ToString();
                            Program.role = rd["role"].ToString();
                            Program.user_full_name = rd["fullname"].ToString();
                            Program.user_name = rd["username"].ToString();
                        }

                        if (ValidatePassword(password.Text, hashed_password))
                        {
                            Program.Status = true;
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Login Credentials!", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid Login Credentials.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void loginForm_Load(object sender, EventArgs e)
        {
            // ----------------------------
            // 1. Define base resolution and form size
            // ----------------------------
            float baseFormWidth = 615f;
            float baseFormHeight = 333f;
            float baseScreenWidth = 1920f;   // Replace with your actual design screen width
            float baseScreenHeight = 1080f;  // Replace with your actual design screen height

            // ----------------------------
            // 2. Get current screen resolution and calculate scaling factors
            // ----------------------------
            float screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            float screenHeight = Screen.PrimaryScreen.WorkingArea.Height;

            float xScale = screenWidth / baseScreenWidth;
            float yScale = screenHeight / baseScreenHeight;

            // ----------------------------
            // 3. Set the scaled form size and center it
            // ----------------------------
            this.AutoScaleMode = AutoScaleMode.None;
            this.Width = (int)(baseFormWidth * xScale);
            this.Height = (int)(baseFormHeight * yScale);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ----------------------------
            // 4. Reset anchor for controls to avoid distortion
            // ----------------------------
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            // ----------------------------
            // 5. Scale all controls except buttons
            // ----------------------------
            ScaleAllControls(this, xScale, yScale);

            // ----------------------------
            // 6. Manually scale the LoginButton using design-time reference
            // ----------------------------
            float loginBtnX = 258f;
            float loginBtnY = 164f;
            float loginBtnWidth = 289f;
            float loginBtnHeight = 38f;

            loginButton.Left = (int)(loginBtnX * xScale);
            loginButton.Top = (int)(loginBtnY * yScale);
            loginButton.Width = (int)(loginBtnWidth * xScale);
            loginButton.Height = (int)(loginBtnHeight * yScale);

            float btnFontSize = loginButton.Font.Size * Math.Min(xScale, yScale);
            loginButton.Font = new Font(loginButton.Font.FontFamily, btnFontSize, loginButton.Font.Style);

            // ----------------------------
            // 7. Initialize placeholders
            // ----------------------------
            username.Text = "Enter Email Address or Username...";
            username.Font = new Font(username.Font, FontStyle.Italic);
            username.ForeColor = Color.Silver;

            password.Text = "Enter Password...";
            password.PasswordChar = '\0';
            password.Font = new Font(password.Font, FontStyle.Italic);
            password.ForeColor = Color.Silver;
        }
        private void ScaleAllControls(Control parent, float xScale, float yScale)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button)
                    continue;

                control.Left = (int)(control.Left * xScale);
                control.Top = (int)(control.Top * yScale);
                control.Width = (int)(control.Width * xScale);
                control.Height = (int)(control.Height * yScale);

                float fontSize = control.Font.Size * Math.Min(xScale, yScale);
                control.Font = new Font(control.Font.FontFamily, fontSize, control.Font.Style);

                if (control.HasChildren)
                {
                    ScaleAllControls(control, xScale, yScale);
                }
            }
        }

        private void username_Enter(object sender, EventArgs e)
        {
            username.Font = new Font(username.Font, FontStyle.Regular);
            if (username.Text == "Enter Email Address or Username...")
            {
                username.Text = null;
            }
        }

        private void username_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(username.Text))
            {
                username.Font = new Font(username.Font, FontStyle.Italic);
                username.Text = "Enter Email Address or Username...";
                username.ForeColor = Color.Silver;
            }
        }

        private void password_Enter(object sender, EventArgs e)
        {
            password.Font = new Font(password.Font, FontStyle.Regular);
            if (password.Text == "Enter Password...")
            {
                password.Text = null;
            }
        }

        private void password_KeyPress(object sender, KeyPressEventArgs e)
        {
            password.ForeColor = Color.Black;
            password.PasswordChar = '•';
        }

        private void password_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(password.Text))
            {
                password.Font = new Font(username.Font, FontStyle.Italic);
                password.Text = "Enter Password...";
                password.PasswordChar = '\0';
                password.ForeColor = Color.Silver;
            }
        }

        private static string GetRandomSalt()
        {
            return BCrypt.Net.BCrypt.GenerateSalt(12);
        }

        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, GetRandomSalt());
        }

        public static bool ValidatePassword(string password, string correctHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, correctHash);
        }

        private void loginForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void username_KeyPress(object sender, KeyPressEventArgs e)
        {
            username.ForeColor = Color.Black;
        }
    }
}

