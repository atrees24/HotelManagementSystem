using System;
using System.Linq;
using System.Windows.Forms;
using MetroFramework.Forms;
using HotelManagementSystem.Context.LoginManager;

namespace HotelManagementSystem.UI
{
    public partial class Login : MetroForm
    {
        public Login()
        {
            InitializeComponent();
            CenterToScreen();
        }
        private void signinButton_Click(object sender, EventArgs e)
        {
            try
            {
                string username = usernameTextBox.Text.Trim();
                string password = passwordTextBox.Text.Trim();

                if (verifier(UserType.Frontend, username, password))
                {
                    this.Hide();
                    Frontend frontendForm = new Frontend();
                    frontendForm.Show();
                }
                else if (verifier(UserType.Kitchen, username, password))
                {
                    this.Hide();
                    Kitchen kitchenForm = new Kitchen();
                    kitchenForm.Show();
                }
                else
                {
                    MetroFramework.MetroMessageBox.Show(
                        this,
                        "Username or Password is wrong, try again",
                        "Login Failed",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(
                    this,
                    ex.ToString(),
                    "Error",
                    MessageBoxButtons.RetryCancel,
                    MessageBoxIcon.Error
                );
            }
        }

        public enum UserType
        {
            Frontend,
            Kitchen
        }

        public bool verifier(UserType userType, string username, string password)
        {
            using (var context = new LoginManagerContext())
            {
                return userType switch
                {
                    UserType.Frontend => context.Frontends
                        .Any(u => u.UserName == username && u.Password == password),

                    UserType.Kitchen => context.Kitchens
                        .Any(u => u.UserName == username && u.Password == password),

                    _ => false
                };
            }
        }

        private void usernameTextBox_Click(object sender, EventArgs e)
        {
            if (usernameTextBox.Text == string.Empty)
                usernameLabel.Visible = true;

            if (usernameTextBox.Text != "Username" && usernameTextBox.Text != string.Empty)
                usernameLabel.Visible = false;
        }

        private void passwordTextBox_Click(object sender, EventArgs e)
        {
            if (passwordTextBox.Text == string.Empty)
                passwordLabel.Visible = true;

            if (passwordTextBox.Text != "Password" && passwordTextBox.Text != string.Empty)
                passwordLabel.Visible = false;
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (!usernameLabel.Bounds.Contains(e.Location) && usernameTextBox.Text == string.Empty)
                usernameLabel.Visible = false;

            if (!passwordLabel.Bounds.Contains(e.Location) && passwordTextBox.Text == string.Empty)
                passwordLabel.Visible = false;
        }

        private void login_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void LicenseCallButton_Click(object sender, EventArgs e)
        {
            License open_license = new License();
            open_license.ShowDialog();
        }
    }
}
