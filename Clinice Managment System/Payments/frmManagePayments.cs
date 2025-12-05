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
    public partial class frmManagePayments : Form
    {
        public frmManagePayments()
        {
            InitializeComponent();
        }

        DataTable _dtPayments;

        private async Task _RefreshPAymentList()
        {
            _dtPayments = await clsPayment.GetAllPayment();
            dgvListPayments .DataSource = _dtPayments;
            lblRecordsCount.Text = dgvListPayments.Rows.Count.ToString();
        }

        private async void frmManagePayments_Load(object sender, EventArgs e)
        {
            await _RefreshPAymentList();
            dgvListPayments .DataSource = _dtPayments;
            cbFiterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvListPayments.Rows.Count.ToString();
            dgvListPayments.ColumnHeadersHeight = 30;
        }

        private void txtFiter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFiterBy.Text)
            {
                case "PaymentID":
                    FilterColumn = "PaymentID";
                    break;
                case "AmountPaid":
                    FilterColumn = "AmountPaid";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFiter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPayments.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListPayments.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "PaymentID"|| FilterColumn == "AmountPaid")

                _dtPayments.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFiter.Text.Trim());
            else
                _dtPayments.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFiter.Text.Trim());

            lblRecordsCount.Text = dgvListPayments .Rows.Count.ToString();
        }

        private void txtFiter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFiterBy.Text == "PaymentID"|| cbFiterBy.Text == "AmountPaid")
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
            int? PaymentID = (int)dgvListPayments .CurrentRow.Cells[0].Value;
            clsPayment Payment = clsPayment.Find(PaymentID.Value);
            if (Payment != null)
            {
                if (await  Payment.Delete())
                {
                    MessageBox.Show("Payment has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManagePayments_Load(null, null);
                }
            }
            else
                MessageBox.Show("Payment is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
      
        }

        private async void  editeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePayments frmAddUpdatePayments = new frmAddUpdatePayments((int)dgvListPayments.CurrentRow.Cells[0].Value);
            frmAddUpdatePayments.ShowDialog();
          await   _RefreshPAymentList();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPaymentDetails frmPatientDetails = new frmPaymentDetails((int)dgvListPayments.CurrentRow.Cells[0].Value);
            frmPatientDetails.ShowDialog();
        }

        private async void btnAddPayments_Click(object sender, EventArgs e)
        {
            frmAddUpdatePayments frmAddUpdatePayments = new frmAddUpdatePayments();
            frmAddUpdatePayments.ShowDialog();
            await  _RefreshPAymentList();

        }
    }
}
