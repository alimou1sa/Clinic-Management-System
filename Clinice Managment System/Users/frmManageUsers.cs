using Clinic__BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinice_Managment_System
{
    public partial class frmManageUsers : Form
    {
        public frmManageUsers()
        {
            InitializeComponent();
        }
        DataTable _dtUsers;//= clsUsers.GetAllUsers();

        private async Task _RefreshUsersList()
        {
            _dtUsers = await clsUsers.GetAllUsers();
            dgvListUsers.DataSource = _dtUsers;
            lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();
        }

        private async void  frmManageUsers_Load(object sender, EventArgs e)
        {
            await  _RefreshUsersList();
            dgvListUsers.DataSource = _dtUsers;
            cbFiterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();
            dgvListUsers.ColumnHeadersHeight = 30;
        }

        private void txtFiter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiterBy.Text)
            {
                case "UserID":
                    FilterColumn = "UserID";
                    break;
                case "UserName":
                    FilterColumn = "UserName";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFiter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtUsers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "UserID")

                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiter.Text.Trim());
            else
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiter.Text.Trim());

            lblRecordsCount.Text = dgvListUsers.Rows.Count.ToString();
        }

        private void txtFiter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiterBy.Text == "UserID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cbFiterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFiter.Visible = (cbFiterBy.Text != "None");
            if (cbFiterBy.Text == "None")
            {
                txtFiter.Enabled = false;
            }
            else
                txtFiter.Enabled = true;

            txtFiter.Text = "";
            txtFiter.Focus();
        }

        private async void  deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int? UserID = (int)dgvListUsers .CurrentRow.Cells[0].Value;
            clsUsers User = clsUsers.Find(UserID.Value);
            if (User != null)
            {
                if (await  User.Delete())
                {
                    MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManageUsers_Load(null, null);
                }
            }
            else
                MessageBox.Show("User is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private async void  addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.ShowDialog();
           await  _RefreshUsersList();
        }

        private async void  editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser((int)dgvListUsers.CurrentRow.Cells[0].Value);
            frmAddUpdateUser.ShowDialog();
            await  _RefreshUsersList();
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.ShowDialog();
            await  _RefreshUsersList();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserDetails frmUserDetails =new frmUserDetails((int)dgvListUsers.CurrentRow.Cells[0].Value);
            frmUserDetails.ShowDialog();
        }
    }
}
