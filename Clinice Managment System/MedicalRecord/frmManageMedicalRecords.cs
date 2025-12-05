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
    public partial class frmManageMedicalRecords : Form
    {
        public frmManageMedicalRecords()
        {
            InitializeComponent();
        }

        DataTable _dtMedicalRecords;

        private async Task _RefreshMedicalRecordsList()
        {
            _dtMedicalRecords = await clsMedicalRecord.GetAllMedicalRecord();
            dgvListMedicalRecords .DataSource = _dtMedicalRecords;
            lblRecordsCount.Text = dgvListMedicalRecords.Rows.Count.ToString();
        }

        private async void  frmManageMedicalRecords_Load(object sender, EventArgs e)
        {
            await  _RefreshMedicalRecordsList();
            dgvListMedicalRecords .DataSource = _dtMedicalRecords;
            cbFiterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvListMedicalRecords.Rows.Count.ToString();
            dgvListMedicalRecords.ColumnHeadersHeight = 30;
        }

        private void txtFiter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiterBy.Text)
            {
                case "MedicalRecordID":
                    FilterColumn = "MedicalRecordID";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFiter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtMedicalRecords.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListMedicalRecords .Rows.Count.ToString();
                return;
            }


            _dtMedicalRecords.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiter.Text.Trim());
            

            lblRecordsCount.Text = dgvListMedicalRecords.Rows.Count.ToString();
        }

        private void txtFiter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiterBy.Text == "MedicalRecordID")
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
            int? MedicalRecordID = (int)dgvListMedicalRecords .CurrentRow.Cells[0].Value;
            clsMedicalRecord MedicalRecord = clsMedicalRecord.Find(MedicalRecordID.Value);
            if (MedicalRecord != null)
            {
                if (await  MedicalRecord.Delete())
                {
                    MessageBox.Show("Medical Record has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManageMedicalRecords_Load(null, null);
                }
            }
            else
                MessageBox.Show("Medical Record is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateMedicalRecords frmAddUpdateMedicalRecords = new frmAddUpdateMedicalRecords((int)dgvListMedicalRecords.CurrentRow.Cells[0].Value);
            frmAddUpdateMedicalRecords.ShowDialog();
           await  _RefreshMedicalRecordsList();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
frmMedicalRecordDetails frmMed=new frmMedicalRecordDetails((int)dgvListMedicalRecords.CurrentRow.Cells[0].Value);
            frmMed.ShowDialog();
        }
    }
}
