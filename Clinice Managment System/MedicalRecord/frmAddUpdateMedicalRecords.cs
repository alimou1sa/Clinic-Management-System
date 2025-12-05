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
    public partial class frmAddUpdateMedicalRecords : Form
    {
        public delegate void DataBackEventHandler(object sender, int MidicalRecordID);
        public event DataBackEventHandler DataBack;


        public frmAddUpdateMedicalRecords()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateMedicalRecords(int MidicalRecordID)
        {
            InitializeComponent();
            _MedicalRecordID = MidicalRecordID;
            _Mode=enMode.Update;
        }
        private int? _MedicalRecordID;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        clsMedicalRecord _MedicalRecord;


        private void _ResetDefualtValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Medical Record";
                this.Text = "Add New Medical Record";
                _MedicalRecord = new clsMedicalRecord();

            }
            else
            {
                lblTitel.Text = "Update Medical Record";
                this.Text = "Update Medical Record";
                btnSave.Enabled = true;
            }

            lblMedicalRecordID.Text = "[????]";
            txtDiagnosis.Text = "";
            txtNotes.Text = "";
            txtvisitDescription.Text = "";

        }

        private void _LoadData()
        {

            _MedicalRecord = clsMedicalRecord.Find(_MedicalRecordID.Value);

            if (_MedicalRecord == null)
            {
                MessageBox.Show("No MedicalRecord with ID = " + _MedicalRecordID.Value, "MedicalRecord Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }


            lblMedicalRecordID.Text = _MedicalRecord.MedicalRecordID.ToString();
            txtDiagnosis.Text = _MedicalRecord.Diagnosis.ToString();
            txtvisitDescription.Text = _MedicalRecord.visitDescription.ToString();
            txtNotes.Text = _MedicalRecord.Notes.ToString();

        }

        private void frmAddUpdateMedicalRecords_Load(object sender, EventArgs e)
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



            _MedicalRecord.Diagnosis =txtDiagnosis.Text;
            _MedicalRecord.Notes = txtNotes.Text;
            _MedicalRecord.visitDescription= txtvisitDescription.Text;



            if (await  _MedicalRecord.Save())
            {
                DataBack?.Invoke(this, _MedicalRecord.MedicalRecordID);
                if(_Mode==enMode.AddNew) 
                    btnPerescription.Enabled = true;

                 lblMedicalRecordID.Text = _MedicalRecord.MedicalRecordID.ToString();
                _Mode = enMode.Update;
                lblTitel.Text = "Update Medical Record";
                this.Text = "Update Medical Record";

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

        private void btnPerescription_Click(object sender, EventArgs e)
        {
            frmAddUpdatePrescription frmAddUpdatePrescription =new frmAddUpdatePrescription(_MedicalRecord.MedicalRecordID);
            frmAddUpdatePrescription.ShowDialog();
        }
    }
}
