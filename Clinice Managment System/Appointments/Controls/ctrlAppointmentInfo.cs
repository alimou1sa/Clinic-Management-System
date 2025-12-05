using Clinic__BusinessLayer;
using Library_Manegment_System;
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
    public partial class ctrlAppointmentInfo : UserControl
    {
        public ctrlAppointmentInfo()
        {
            InitializeComponent();
        }


        private clsAppointment _Appointment = null;

        private int? _AppointmentID;

        public int? AppointmentID
        {
            get { return _AppointmentID; }
        }

        public clsAppointment SelectedAppointmentInfo
        {
            get { return _Appointment; }
        }

        public void LoadAppointmentInfo(int AppointmentID)
        {
            _Appointment = clsAppointment.Find(AppointmentID);
            if (_Appointment == null)
            {
                ResetAppointmentInfo();
                MessageBox.Show("No Appointment with AppointmentID = " + AppointmentID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillAppointmentInfo();
        }
        private void _FillAppointmentInfo()
        {
            _AppointmentID = _Appointment.AppointmentID;
            lblAppointmentDateAndTime.Text = _Appointment.AppointmentDateAndTime.ToString("yyyy:MM:dd:hh:mm");
            lblAppointmentID.Text = _Appointment.AppointmentID.ToString();
            lblMedicalRecordID.Text = _Appointment.MedicalRecordID.ToString();
            lblDoctorID.Text = _Appointment.DoctorID.ToString();
            lblPatientID.Text = _Appointment.PatientID.ToString();
            lblPaymentID.Text = _Appointment.PaymentID.ToString();
 
            lblStatus.Text=clsAppointment.ConvertStatusIDToString(_Appointment.StatusID);
        }

        public void ResetAppointmentInfo()
        {

            _AppointmentID = null;
            lblAppointmentDateAndTime.Text = "[????]";
            lblAppointmentID.Text = "[????]";
            lblMedicalRecordID.Text = "[????]";
            lblDoctorID.Text = "[????]";
            lblPatientID.Text = "[????]";
            lblPaymentID.Text = "[????]";
            lblStatus.Text = "[????]";
        }

        private void lblPatientID_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPatientDetails frmPatientDetails = new frmPatientDetails(_Appointment.PatientID);
            frmPatientDetails.ShowDialog();
        }

        private void lblDoctorID_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDoctorDetails frm=new frmDoctorDetails(_Appointment.DoctorID);
            frm.ShowDialog();
        }

        private void lblMedicalRecordID_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmMedicalRecordDetails frmMedicalRecordDetails =new frmMedicalRecordDetails (_Appointment.MedicalRecordID);
            frmMedicalRecordDetails.ShowDialog();
        }

        private void lblPaymentID_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPaymentDetails frmPatientDetails =new frmPaymentDetails(_Appointment.PaymentID);
            frmPatientDetails.ShowDialog();
        }
    }
}
