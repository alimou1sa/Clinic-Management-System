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
    public partial class frmManageAppointments : Form
    {
        public frmManageAppointments()
        {
            InitializeComponent();
        }
        DataTable _dtAppointments;

        private async Task _RefreshAppointmentsList()
        {
            _dtAppointments = await clsAppointment.GetAllAppointment();
            dgvListAppointments.DataSource = _dtAppointments;
            lblRecordsCount.Text = dgvListAppointments.Rows.Count.ToString();
        }

        private async void frmManageAppointments_Load(object sender, EventArgs e)
        {
            await _RefreshAppointmentsList();
            dgvListAppointments.DataSource = _dtAppointments;
            cbFiterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvListAppointments.Rows.Count.ToString();
            dgvListAppointments.ColumnHeadersHeight = 30;
        }

        private void txtFiter_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";

            switch (cbFiterBy.Text)
            {
                case "AppointmentID":
                    FilterColumn = "AppointmentID";
                    break;
                case "PatientID":
                    FilterColumn = "PatientID";
                    break;
                case "DoctorID":
                    FilterColumn = "DoctorID";
                    break;
                case "Status":
                    FilterColumn = "StatusName";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFiter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAppointments.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListAppointments .Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "StatusName")

                _dtAppointments.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiter.Text.Trim());
            else
                _dtAppointments.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiter.Text.Trim());

            lblRecordsCount.Text = dgvListAppointments.Rows.Count.ToString();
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

        private void txtFiter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiterBy.Text != "Status")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvListAppointments.CurrentRow.Cells[0].Value;
            clsAppointment appointment = clsAppointment.Find(AppointmentID);
            if (appointment != null)
            {
                if (await  appointment.Delete())
                {
                    MessageBox.Show("Appointment has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManageAppointments_Load(null, null);
                }
            }
            else
                MessageBox.Show("Appointment is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private async void btnAddAppointment_Click(object sender, EventArgs e)
        {
            frmAddUpdateAppointment frmAddUpdateAppointment = new frmAddUpdateAppointment();
            frmAddUpdateAppointment.ShowDialog();
           await _RefreshAppointmentsList();
        }

        private async void  addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateAppointment frmAddUpdateAppointment = new frmAddUpdateAppointment();
            frmAddUpdateAppointment.ShowDialog();
            await  _RefreshAppointmentsList();
        }

        private async void  editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateAppointment frmAddUpdateAppointment = new frmAddUpdateAppointment((int)dgvListAppointments.CurrentRow.Cells[0].Value);
            frmAddUpdateAppointment.ShowDialog();
            await  _RefreshAppointmentsList();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAppointmentDetails frmAppointmentDetails =new frmAppointmentDetails((int)dgvListAppointments.CurrentRow.Cells[0].Value);
            frmAppointmentDetails.ShowDialog();
        }

        private async void canceledToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvListAppointments.CurrentRow.Cells[0].Value;
            clsAppointment appointment = clsAppointment.Find(AppointmentID);
            if (appointment != null)
            {
                if (await  appointment.Cancele())
                {
                    MessageBox.Show("Appointment has been Canceled successfully", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManageAppointments_Load(null, null);
                }

            }
            else
                MessageBox.Show("Appointment is not Canceled due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
