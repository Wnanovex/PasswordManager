using PasswordManager.WinForms.ApiClients;
using PasswordManager.WinForms.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PasswordManager.WinForms.Settings
{
    public partial class frmSettings : Form
    {
        private UserApiClient _apiClient;

        public frmSettings() {
            InitializeComponent();
            _apiClient = new UserApiClient("http://192.168.1.5:5001/");
        }

        private async void btnSave_Click(object sender, EventArgs e) {
            if(txtNewPassword.Text != txtConfirmPassword.Text) {
                MessageBox.Show("Confirm Password not much New Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UserDTO dto = new UserDTO();
            dto.Username = txtUsername.Text;
            dto.Password = txtNewPassword.Text;

            var updateResult = await _apiClient.UpdateUserAsync(1, dto);
             if (updateResult.IsSuccess)
                MessageBox.Show("User Credentials Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
             else
                MessageBox.Show(updateResult.ErrorMessage, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
