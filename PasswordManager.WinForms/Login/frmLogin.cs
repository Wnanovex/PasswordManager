using PasswordManager.WinForms.DTOs;
using PasswordManager.WinForms.ApiClients;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PasswordManager.WinForms.Login
{
    public partial class frmLogin : Form
    {
        private UserApiClient _apiClient;

        public frmLogin()  {
            InitializeComponent();
            _apiClient = new UserApiClient("http://192.168.1.5:5001/");
        }

        private async void btnLogin_Click(object sender, EventArgs e) {
            LoginDTO dto = new LoginDTO();
            dto.Username = txtUsername.Text.Trim();
            dto.Password = txtPassword.Text.Trim();

            if(!await _apiClient.AuthenticationAsync(dto)) {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
                return;
            }

            //    // Navigate to main form
            Form frm = new frmPasswordManager();
            frm.ShowDialog();
        }

        private void frmLogin_Load(object sender, EventArgs e) {
            
        }
    }
}
