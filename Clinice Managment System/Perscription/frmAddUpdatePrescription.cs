using Clinic__BusinessLayer;
using Guna.UI2.WinForms;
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
    public partial class frmAddUpdatePrescription : Form
    {
        public delegate void DataBackEventHandler(object sender, int PrescriptionID);
        public event DataBackEventHandler DataBack;
        public frmAddUpdatePrescription(int? MedicalRecordID)
        {
            InitializeComponent();
            _MedicalRecordID= MedicalRecordID;
            _Mode = enMode.AddNew;
        }
        public frmAddUpdatePrescription(int? PrescriptionID,int ? MedicalRecordID)
        {
            InitializeComponent();
            _PrescriptionID = PrescriptionID;
            _MedicalRecordID = MedicalRecordID;
            _Mode = enMode.Update;
        }

        private int? _PrescriptionID;
        private int? _MedicalRecordID;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        clsPrescriptions _Prescriptions;

        private void _ResetDefualtValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Prescription";
                this.Text = "Add New Prescription";
                _Prescriptions = new clsPrescriptions();

            }
            else
            {
                lblTitel.Text = "Update Prescription";
                this.Text = "Update Prescription";
                btnSave.Enabled = true;
            }
            lblPrescriptionID.Text = "[????]";
            lblMedicalRecordID.Text = "[????]";
            txtMedicationName.Text = "";
            txtFrequency.Text = "";
            txtDosage.Text = "";
            dtPEndDate.Value = DateTime.Now.Date.AddDays(30);
            dtPStartDate.Value = DateTime.Now;

        }

        private void _LoadData()
        {

            _Prescriptions = clsPrescriptions.Find(_PrescriptionID.Value);

            if (_Prescriptions == null)
            {
                MessageBox.Show("No Prescription with ID = " + _PrescriptionID.Value, "Prescription Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }
            _MedicalRecordID=_Prescriptions.MedicalRecordID;
            lblPrescriptionID.Text=_Prescriptions.PrescriptionID.ToString();
            lblMedicalRecordID.Text = _Prescriptions.MedicalRecordID.ToString();
            txtDosage.Text = _Prescriptions.Dosage.ToString();
            txtFrequency.Text = _Prescriptions.Frequency.ToString();
            txtMedicationName.Text = _Prescriptions.MedicationName.ToString();
            txtSpecialInstructions.Text= _Prescriptions.SpecialInstructions.ToString();
            dtPEndDate.Value = _Prescriptions.EndDate;
            dtPStartDate.Value= _Prescriptions.StartDate;

        }

        private void frmAddPrescription_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private async void  btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }


            _Prescriptions.MedicalRecordID = _MedicalRecordID.Value;
            _Prescriptions.Frequency=txtFrequency.Text.Trim();
            _Prescriptions.Dosage=txtDosage.Text.Trim();
            _Prescriptions.SpecialInstructions=txtSpecialInstructions.Text.Trim();
            _Prescriptions.MedicationName=txtMedicationName.Text.Trim();
            _Prescriptions.EndDate=dtPEndDate.Value;
            _Prescriptions.StartDate=dtPStartDate.Value;





            if (await  _Prescriptions.Save())
            {
                DataBack?.Invoke(this, _Prescriptions.PrescriptionID);
                lblPrescriptionID.Text = _Prescriptions.PrescriptionID.ToString();

                _Mode = enMode.Update;
                lblTitel.Text = "Update Prescription";
                this.Text = "Update Prescription";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this .Close();
        }
    }
}
