using Clinic__BusinessLayer;
using Clinice_Managment_System.Properties;
using Guna.UI2.HtmlRenderer.Adapters;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Clinice_Managment_System
{
    public partial class frmAddUpdateAppointment : Form
    {
        public frmAddUpdateAppointment()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateAppointment(int AppointmentID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _AppointmentID = AppointmentID;
        }

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int? _AppointmentID;
        clsAppointment _Appointment;


        private int? _MidicalRecordID;
        private int? _PaymentID;

        private async Task _FillAppointmentStatusInComoboBox()
        {
            DataTable dtAppointmentStatus = await clsAppointmentStatus.GetAllAppointmentStatus();

            foreach (DataRow row in dtAppointmentStatus.Rows)
            {
                cbStatusAppointment.Items.Add(row["StatusName"]);
            }
        }

        private async Task _ResetDefualtValues()
        {
            await _FillAppointmentStatusInComoboBox();
            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Appointment";
                this.Text = "Add New Appointment";
                cbStatusAppointment.Enabled = false;
                cbStatusAppointment.SelectedIndex = 0;
                _Appointment = new clsAppointment();
                btnAddMedicalRecord.Enabled = false;
                btmAddPayments.Enabled = false;

            }
            else
            {
                cbStatusAppointment.SelectedIndex = 1;
                cbStatusAppointment.Enabled = true;
                lblTitel.Text = "Update Appointment";
                this.Text = "Update Appointment";
                btnSave.Enabled = true;
                btnAddMedicalRecord.Enabled = true;
                btmAddPayments.Enabled = true;

            }



            ctrlDoctorCardWithFilter1.ResetText();
            ctrlPatentCardWithFilter1.ResetText();
            lblMedicalRecordID.Text = "[????]";
            dtpAppointmentDate.Value = DateTime.Now.Date.AddDays(1);
            lblAppointmentID.Text = "[????]";
            lblPaymentID.Text = "[????]";

        }

        private void _LoadData()
        {

            _Appointment = clsAppointment.Find(_AppointmentID.Value);

            if (_Appointment == null)
            {
                MessageBox.Show("No Appointment with ID = " + _AppointmentID.Value.ToString(), "Appointment Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }
            ctrlDoctorCardWithFilter1.LoadDoctorInfo(_Appointment.DoctorID);
            ctrlPatentCardWithFilter1.LoadPatientInfo(_Appointment.PatientID);

            lblAppointmentID.Text = _Appointment.AppointmentID.ToString();
            dtpAppointmentDate.Value = _Appointment.AppointmentDateAndTime;
            lblMedicalRecordID.Text= _Appointment.MedicalRecordID==-1?"[????]":_Appointment.MedicalRecordID.ToString();
            lblPaymentID.Text= _Appointment.PaymentID==-1?"[????]":_Appointment.PaymentID.ToString();
            cbStatusAppointment.SelectedIndex=cbStatusAppointment.FindString(_Appointment.StatusInfo.StatusName);

          
        }

        private async void  frmAddUpdateAppointment_Load(object sender, EventArgs e)
        {
            await  _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private bool _IsAddPaymentAndMidicalRecord() =>(_MidicalRecordID.HasValue && _PaymentID.HasValue);
        
        private void AddMedicalRecordDataBackEvent(object sender, int MidicalRecordID)
        {
            _MidicalRecordID = MidicalRecordID;
           lblMedicalRecordID.Text= MidicalRecordID.ToString();
            btnAddMedicalRecord.Enabled=false;
            btnSave.Enabled = _IsAddPaymentAndMidicalRecord() ? true : false;
        }
        private void PaymentsDataBackEvent(object sender, int PaymentID)
        {
            _PaymentID = PaymentID;
            lblPaymentID.Text = PaymentID.ToString();
            btmAddPayments.Enabled = false;
            btnSave.Enabled = _IsAddPaymentAndMidicalRecord() ? true : false;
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
  

            int StatusID = clsAppointmentStatus.Find(cbStatusAppointment.Text).StatusID;

          if (_IsAddPaymentAndMidicalRecord()&& StatusID != (byte)clsAppointment.enAppointmentStatus.Completed)
            {
                MessageBox.Show("You Should to Change Status To Completed");
                return;
            }


            _Appointment.StatusID = StatusID;
            _Appointment.AppointmentDateAndTime = dtpAppointmentDate.Value ;
            _Appointment.MedicalRecordID = _MidicalRecordID??-1;
            _Appointment.PatientID = ctrlPatentCardWithFilter1.PatentID.Value;
            _Appointment.DoctorID=ctrlDoctorCardWithFilter1.DoctorID.Value;
            _Appointment.PaymentID = _PaymentID ?? -1;

            if (await _Appointment.Save())
            {
                cbStatusAppointment.Enabled = true ;
                btnAddMedicalRecord.Enabled = !_MidicalRecordID.HasValue;
                btmAddPayments.Enabled =! _PaymentID.HasValue;
                lblAppointmentID.Text =_Appointment.AppointmentID.ToString();
                _Mode = enMode.Update;
                lblTitel.Text = "Update Appointment";
                this.Text = "Update Appointment";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnAddMedicalRecord_Click(object sender, EventArgs e)
        {
            frmAddUpdateMedicalRecords ss=new frmAddUpdateMedicalRecords();
            ss.DataBack += AddMedicalRecordDataBackEvent;
            ss.ShowDialog();
        }

        private void btmAddPayments_Click(object sender, EventArgs e)
        {
            frmAddUpdatePayments ss = new frmAddUpdatePayments();
            ss.DataBack += PaymentsDataBackEvent;
            ss.ShowDialog();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {

                tpPatientInfo.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages["tpPatientInfo"];
                return;
            }


            if (ctrlDoctorCardWithFilter1.DoctorID.HasValue)
            {


                tpPatientInfo.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages["tpPatientInfo"];
            }
            else
            {
                MessageBox.Show("Please Select a Doctor", "Select a Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlDoctorCardWithFilter1.FilterFocus();
            }
        }

        private async void  guna2Button1_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                if (_Appointment.StatusID != (byte)clsAppointment.enAppointmentStatus.Pending)
                {
                    btnSave.Enabled = false;
                    btnAddMedicalRecord.Enabled = false;
                    btmAddPayments.Enabled = false;
                } 
                tpAppointmentInfo.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages["tpAppointmentInfo"];
                return;
            }
            else
            {

                if (ctrlPatentCardWithFilter1.PatentID.HasValue)
                {
                    if(await  clsAppointment.IsActiveAppointmentExisteByPatientIDAndDoctorID(ctrlPatentCardWithFilter1.PatentID.Value,ctrlDoctorCardWithFilter1.DoctorID.Value))
                    {
                        MessageBox.Show("This PatentID Oulredy has an active Appointment ", "Actve Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                    tpAppointmentInfo.Enabled = true;
                    tabControl1.SelectedTab = tabControl1.TabPages["tpAppointmentInfo"];
                    btnSave.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Please Select a Patent", "Select a Patent", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ctrlPatentCardWithFilter1.FilterFocus();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this .Close();
        }

        private void cbStatusAppointment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
