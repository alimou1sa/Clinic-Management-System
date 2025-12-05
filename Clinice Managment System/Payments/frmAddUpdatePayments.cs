using Clinic__BusinessLayer;
using Clinice_Managment_System.Properties;
using Guna.UI2.HtmlRenderer.Adapters;
using Guna.UI2.WinForms;
using Library_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Library_Manegment_System.frmAddUpdatePersons;

namespace Clinice_Managment_System
{
    public partial class frmAddUpdatePayments : Form
    {
        public delegate void DataBackEventHandler(object sender, int paymentID);
        public event DataBackEventHandler DataBack;
        public frmAddUpdatePayments(int? paymentID)
        {
            InitializeComponent();
            _PaymentID = paymentID;
            _Mode=enMode.Update;
        }
        public frmAddUpdatePayments()
        {
            InitializeComponent();
        }

        private int? _PaymentID;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        clsPayment _Pymente;

        private void _ResetDefualtValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Pymente";
                this.Text = "Add New Pymente";
                _Pymente = new clsPayment();

            }
            else
            {
                lblTitel.Text = "Update Pymente";
                this.Text = "Update Pymente";
                btnSave.Enabled = true;
            }

            lblPaymentID.Text = "[????]";
            lblPaymentDate.Text = DateTime.Now.ToString("yyyy:dd:MM");
            txtAmount.Text = "";
            txtPaymentMethod.Text = "";
            txtPaymentMethod.Text = "";

        }


        private void _LoadData()
        {

            _Pymente = clsPayment.Find(_PaymentID.Value);

            if (_Pymente == null)
            {
                MessageBox.Show("No Payment with ID = " + _PaymentID.Value, "Payment Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }


            lblPaymentID.Text =  _Pymente.PaymentID.ToString();
            lblPaymentDate.Text= _Pymente.PaymentDate.ToString("yyyy:dd:MM");
            txtAmount.Text     = _Pymente.AmountPaid.ToString();
            txtNotes.Text =     _Pymente.Notes.ToString();
            txtPaymentMethod.Text=_Pymente.paymentMethod.ToString();

        }

        private void frmAddUpdatePayments_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

          
          _Pymente.PaymentDate= DateTime.Now;
          _Pymente.AmountPaid=Convert.ToInt32(txtAmount.Text);
          _Pymente.Notes=txtNotes.Text;
          _Pymente.paymentMethod=txtPaymentMethod.Text;



             if (await  _Pymente.Save())
            {
                lblPaymentID.Text = _Pymente.PaymentID.ToString();
                DataBack?.Invoke(this, _Pymente.PaymentID);
                _Mode = enMode.Update;
                lblTitel.Text = "Update Payment";
                this.Text = "Update Payment";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {


            Guna2TextBox Temp = ((Guna2TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {

                errorProvider1.SetError(Temp, null);
            }
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
