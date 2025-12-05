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
    public partial class frmManagePatients : Form
    {
        public frmManagePatients()
        {
            InitializeComponent();
        }
        DataTable _dtPatients;

        private async Task _RefreshPatientList()
        {
            _dtPatients = await clsPatient.GetAllPatient();
            dgvListPatients.DataSource = _dtPatients;
            lblRecordsCount.Text = dgvListPatients.Rows.Count.ToString();
        }
        private async void  frmManagePatients_Load(object sender, EventArgs e)
        {
            await _RefreshPatientList();
            dgvListPatients .DataSource = _dtPatients;
            cbFiterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvListPatients.Rows.Count.ToString();
            dgvListPatients.ColumnHeadersHeight = 30;
        }

        private void txtFiter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiterBy.Text)
            {
                case "PatientID":
                    FilterColumn = "PatientID";
                    break;
                case "Name":
                    FilterColumn = "Name";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFiter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPatients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListPatients.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "PatientID")

                _dtPatients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiter.Text.Trim());
            else
                _dtPatients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiter.Text.Trim());

            lblRecordsCount.Text = dgvListPatients .Rows.Count.ToString();
        }

        private void txtFiter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiterBy.Text == "PatientID")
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
            int? PatientID= (int)dgvListPatients .CurrentRow.Cells[0].Value;
            clsPatient Patient = clsPatient.Find(PatientID.Value);
            if (Patient != null)
            {
                if (await  Patient.Delete())
                {
                    MessageBox.Show("Patient has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManagePatients_Load(null, null);
                }
            }
            else
                MessageBox.Show("Patient is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private async void btnAddPatient_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frmAddUpdatePatient = new frmAddUpdatePatient();
            frmAddUpdatePatient.ShowDialog();
           await _RefreshPatientList();
        }

        private async void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frmAddUpdatePatient = new frmAddUpdatePatient();
            frmAddUpdatePatient.ShowDialog();
            await  _RefreshPatientList();
        }

        private async void  editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frmAddUpdatePatient = new frmAddUpdatePatient((int)dgvListPatients.CurrentRow.Cells[0].Value);
            frmAddUpdatePatient.ShowDialog();
            await  _RefreshPatientList();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPatientDetails   dd=new frmPatientDetails((int)dgvListPatients.CurrentRow.Cells[0].Value);
            dd.ShowDialog();
        }
    }
}
