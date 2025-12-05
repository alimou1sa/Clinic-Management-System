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
    public partial class frmManageDoctors : Form
    {
        public frmManageDoctors()
        {
            InitializeComponent();
        }
        DataTable _dtDoctors;//= clsUsers.GetAllUsers();

        private  async Task   _RefreshDoctorsList()
        {
            _dtDoctors = await  clsDoctor.GetAllDoctor();
            dgvListDoctors.DataSource = _dtDoctors;
            lblRecordsCount.Text = dgvListDoctors.Rows.Count.ToString();
        }
        private  void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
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

        private  async void ManageDoctors_Load(object sender, EventArgs e)
        {
            await _RefreshDoctorsList();
            dgvListDoctors.DataSource = _dtDoctors;
            cbFiterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvListDoctors.Rows.Count.ToString();
            dgvListDoctors.ColumnHeadersHeight = 30;
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiterBy.Text)
            {
                case "DoctorID":
                    FilterColumn = "DoctorID";
                    break;
                case "Name":
                    FilterColumn = "Name";
                    break;
                case "Specialization":
                    FilterColumn = "Specialization";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFiter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtDoctors.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListDoctors.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "DoctorID")

                _dtDoctors.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiter.Text.Trim());
            else
                _dtDoctors.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiter.Text.Trim());

            lblRecordsCount.Text = dgvListDoctors.Rows.Count.ToString();
        }

        private void txtFiter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiterBy.Text == "DoctorID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DoctorID = (int)dgvListDoctors.CurrentRow.Cells[1].Value;
            clsDoctor Doctor = clsDoctor.Find(DoctorID);
            if (Doctor != null)
            {
                if (await  Doctor.Delete())
                {
                    MessageBox.Show("Doctor has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ManageDoctors_Load(null, null);
                }
            }
            else
                MessageBox.Show("Doctor is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private async void btnAddDoctor_Click(object sender, EventArgs e)
        {
            frmAddUpdateDoctor  addUpdateDoctor = new frmAddUpdateDoctor();
            addUpdateDoctor.ShowDialog();
            await  _RefreshDoctorsList();
        }

        private async void  editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateDoctor addUpdateDoctor = new frmAddUpdateDoctor((int)dgvListDoctors .CurrentRow.Cells[1].Value);
            addUpdateDoctor.ShowDialog();
            await  _RefreshDoctorsList();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDoctorDetails frmDoctorDetails = new frmDoctorDetails((int)dgvListDoctors.CurrentRow.Cells[1].Value);
            frmDoctorDetails.ShowDialog();
        }

        private async void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateDoctor addUpdateDoctor = new frmAddUpdateDoctor();
            addUpdateDoctor.ShowDialog();
            await  _RefreshDoctorsList();
        }
    }
}
