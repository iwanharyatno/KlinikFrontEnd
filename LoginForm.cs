using KlinikFrontEnd.API;
using KlinikFrontEnd.API.DTO;
using KlinikFrontEnd.API.Models;
using System;
using System.Windows.Forms;

namespace KlinikFrontEnd
{
    using static GlobalVariables;
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                KlinikAPIResponse<UserLoginResponseDTO> loginResponse = await KlinikAPI.AuthEndpoint.Login(new UserLoginDTO
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text,
                });


                if (loginResponse != null)
                {
                    CurrentUser = loginResponse.Data.User;
                    CurrentUserToken = loginResponse.Data.Token;

                    var mainMenuForm = new MainMenuForm();
                    mainMenuForm.Show();
                    Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                var apiUrl = Properties.Settings.Default.API_BASE_URL;
            }
            Cursor = Cursors.Default;
        }

        private void chckShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chckShowPassword.Checked;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
