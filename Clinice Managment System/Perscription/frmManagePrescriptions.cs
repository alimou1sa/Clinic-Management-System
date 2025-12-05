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
    public partial class frmManagePrescriptions : Form
    {
        public frmManagePrescriptions()
        {
            InitializeComponent();
        }

        DataTable _dtPrescriptions;

        private async Task _RefreshPrescriptionsList()
        {
            _dtPrescriptions = await clsPrescriptions.GetAllPrescriptions();
            dgvListPrescriptions.DataSource = _dtPrescriptions;
            lblRecordsCount.Text = dgvListPrescriptions.Rows.Count.ToString();
        }

        private async void  frmManagePrescriptions_Load(object sender, EventArgs e)
        {
            await _RefreshPrescriptionsList();
            dgvListPrescriptions.DataSource = _dtPrescriptions;
            cbFiterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvListPrescriptions.Rows.Count.ToString();
            dgvListPrescriptions.ColumnHeadersHeight = 30;
        }

        private void txtFiter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiterBy.Text)
            {
                case "MedicalRecordID":
                    FilterColumn = "MedicalRecordID";
                    break;
                case "PrescriptionID":
                    FilterColumn = "PrescriptionID";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFiter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPrescriptions.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListPrescriptions .Rows.Count.ToString();
                return;
            }


            _dtPrescriptions.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiter.Text.Trim());


            lblRecordsCount.Text = dgvListPrescriptions .Rows.Count.ToString();
        }

        private void txtFiter_KeyPress(object sender, KeyPressEventArgs e)
        {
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
            int? PrescriptionID = (int)dgvListPrescriptions .CurrentRow.Cells[0].Value;
            clsPrescriptions prescriptions = clsPrescriptions.Find(PrescriptionID.Value);
            if (prescriptions != null)
            {
                if (await  prescriptions.Delete())
                {
                    MessageBox.Show("Prescriptions has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManagePrescriptions_Load(null, null);
                }
            }
            else
                MessageBox.Show("Prescriptions is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private async void  editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePrescription gg = new frmAddUpdatePrescription((int)dgvListPrescriptions.CurrentRow.Cells[0].Value,null);
            gg.ShowDialog();
          await   _RefreshPrescriptionsList();
        }
    }
}
