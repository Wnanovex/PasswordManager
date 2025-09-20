using Microsoft.VisualBasic.ApplicationServices;
using PasswordManager.WinForms.ApiClients;
using PasswordManager.WinForms.DTOs;
using PasswordManager.WinForms.Settings;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PasswordManager.WinForms
{
    public partial class frmPasswordManager : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;

        private PasswordEntryApiClient _apiClient;

        private UserApiClient _userApiClient;

        private static DataTable _dtPasswordEntries;

        private static PasswordEntryDTO _entry;

        public frmPasswordManager()
        {
            InitializeComponent();
            _apiClient = new PasswordEntryApiClient("http://192.168.1.5:5001/");
            _userApiClient = new UserApiClient("http://192.168.1.5:5001/");
        }

        private void _ResetDefualtValues()
        {
            //lblUserIDValue.Text = "N/A";
            txtTitle.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtUrl.Clear();
            txtNotes.Clear();

            _entry = new PasswordEntryDTO();
            _Mode = enMode.AddNew;
            lblTitle.Text = "Add Password";
        }

        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            // Get all the public instance properties of T
            var properties = typeof(T).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            foreach (var prop in properties)
            {
                Type propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                dataTable.Columns.Add(prop.Name, propType);
            }

            foreach (var item in items)
            {
                var values = new object[properties.Length];
                for (int i = 0; i < properties.Length; i++)
                    values[i] = properties[i].GetValue(item, null);
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        private async Task LoadPasswordEntries()
        {
            _ResetDefualtValues();

            var result = await _apiClient.GetAllPasswordEntriesAsync();

            if (result.IsSuccess)
            {
                if (result.Data!.Count == 0)
                    MessageBox.Show("No password entries found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    _dtPasswordEntries = ToDataTable(result.Data);
                    dgvPasswordEntries.DataSource = _dtPasswordEntries;
                    cbFilterBy.SelectedIndex = 0;
                }
            }
            else
                MessageBox.Show(result.ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void frmPasswordManager_Load(object sender, EventArgs e)
        {
            if(await _userApiClient.isUsingDefaultCredentials())
                btnSettings.PerformClick();

            try
            {
                await LoadPasswordEntries();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load entries: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                _entry.Title = txtTitle.Text;
                _entry.Username = txtUsername.Text;
                _entry.Password = txtPassword.Text;
                _entry.Url = txtUrl.Text;
                _entry.Notes = txtNotes.Text;

                switch (_Mode)
                {
                    case enMode.AddNew:
                        var addResult = await _apiClient.AddPasswordEntryAsync(_entry);
                        if (addResult.IsSuccess)
                            MessageBox.Show("Password Entry Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show(addResult.ErrorMessage, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        await LoadPasswordEntries();
                        break;
                    case enMode.Update:
                        var updateResult = await _apiClient.UpdatePasswordEntryAsync(_entry.Id, _entry);
                        if (updateResult.IsSuccess)
                            MessageBox.Show("Password Entry Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show(updateResult.ErrorMessage, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        await LoadPasswordEntries();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _ResetDefualtValues();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "Title":
                    FilterColumn = "Title";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPasswordEntries.DefaultView.RowFilter = "";
                //lblRecordsCount.Text = dgvPeople.Rows.Count.ToString();
                return;
            }

            //if (FilterColumn == "UserID")
            //    //in this case we deal with integer not string.             
            //    _dtPasswordEntries.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            //else
            _dtPasswordEntries.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            //lblRecordsCount.Text= dgvPeople.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void _LoadUserData()
        {
            //lblUserIDValue.Text = _User.ID.ToString();
            txtTitle.Text = _entry.Title;
            txtUsername.Text = _entry.Username;
            txtPassword.Text = _entry.Password;
            txtUrl.Text = _entry.Url;
            txtNotes.Text = _entry.Notes;
        }

        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            var result = await _apiClient.GetByIdPasswordEntryAsync((int)dgvPasswordEntries.CurrentRow.Cells[0].Value);

            if (!result.IsSuccess && result.Data == null)
            {
                MessageBox.Show(result.ErrorMessage ?? "Password entry not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _entry = result.Data;
            lblTitle.Text = "Edit Password";
            _LoadUserData();
            _Mode = enMode.Update;
        }

        private async void deletePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete Password Entry [" + dgvPasswordEntries.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                var result = await _apiClient.DeletePasswordEntryAsync((int)dgvPasswordEntries.CurrentRow.Cells[0].Value);
                if (result.IsSuccess)
                {
                    MessageBox.Show("Password Entry has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadPasswordEntries();
                }
                else
                    MessageBox.Show(result.ErrorMessage ?? "Password entry not Deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e) {
            frmSettings frm = new frmSettings();
            frm.ShowDialog();
        }
    }
}
