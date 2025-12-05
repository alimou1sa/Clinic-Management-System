
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
 using Clinic__DataAccessLayer ;
    
namespace Clinic__BusinessLayer
{
    public class clsAppointment
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int AppointmentID { set; get; }

        public int PatientID { set; get; }

        public int StatusID { set; get; }

        public int MedicalRecordID { set; get; }

        public int PaymentID { set; get; }

        public int DoctorID { set; get; }

        public DateTime AppointmentDateAndTime { set; get; }

        public clsDoctor DoctorInfo { set; get; }

        public clsPatient PatientInfo { set; get; }

        public clsPayment PaymentInfo { set; get; }

        public clsMedicalRecord MedicalRecordInfo { set; get; }
        public clsAppointmentStatus StatusInfo { set; get; }

        private clsAppointment(int AppointmentID, int PatientID, int StatusID, int MedicalRecordID, int PaymentID, int DoctorID, DateTime AppointmentDateAndTime)
        {
            DoctorInfo = clsDoctor.Find(DoctorID);
            PatientInfo = clsPatient.Find(PatientID);
            PaymentInfo = clsPayment.Find(PaymentID);
            MedicalRecordInfo = clsMedicalRecord.Find(MedicalRecordID);
            StatusInfo=clsAppointmentStatus.Find(StatusID);
            this.AppointmentID = AppointmentID;
            this.PatientID = PatientID;

            this.StatusID = StatusID;

            this.MedicalRecordID = MedicalRecordID;

            this.PaymentID = PaymentID;

            this.DoctorID = DoctorID;

            this.AppointmentDateAndTime = AppointmentDateAndTime;
            Mode = enMode.Update;
        }


        public clsAppointment()
        {
            this.AppointmentID = -1;

            this.PatientID = -1;

            this.StatusID = -1;

            this.MedicalRecordID = -1;

            this.PaymentID = -1;

            this.DoctorID = -1;

            this.AppointmentDateAndTime = DateTime.MinValue;
            Mode = enMode.AddNew;
        }


        public enum enAppointmentStatus { Pending=1, Completed = 2, Canceled = 3}
        public   enAppointmentStatus appointmentStatus;

        public static async Task<DataTable> GetAllAppointment()
        {
            return await clsAppointmentData.GetAllAppointment();
        }



        private async Task<bool> _AddNewAppointment()
        {
            this.AppointmentID = await clsAppointmentData.AddNewAppointment(this.PatientID, this.StatusID, this.MedicalRecordID, this.PaymentID, this.DoctorID, this.AppointmentDateAndTime);

            return (this.AppointmentID != -1);

        }


        private async Task<bool> _UpdateAppointment()
        {
            return await clsAppointmentData.UpdateAppointment(this.AppointmentID, this.PatientID, this.StatusID, this.MedicalRecordID, this.PaymentID, this.DoctorID, this.AppointmentDateAndTime);

        }


        public static clsAppointment Find(int AppointmentID)
        {
            int PatientID = -1;
            int StatusID = -1;
            int MedicalRecordID = -1;
            int PaymentID = -1;
            int DoctorID = -1;
            DateTime AppointmentDateAndTime = DateTime.MinValue;
            if (clsAppointmentData.GetAppointmentInfoByID(AppointmentID, ref PatientID, ref StatusID, ref MedicalRecordID, ref PaymentID, ref DoctorID, ref AppointmentDateAndTime))
                return new clsAppointment(AppointmentID, PatientID, StatusID, MedicalRecordID, PaymentID, DoctorID, AppointmentDateAndTime);
            else
                return null;
        }



        public async Task<bool> Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewAppointment())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdateAppointment();

            }

            return false;
        }



        public async Task<bool> Delete()
        {
            return await clsAppointmentData.DeleteAppointment(this.AppointmentID);
        }


        public static string ConvertStatusIDToString(int StatusID)
        {
            switch (StatusID)
            {
                case 1:
                    return "Pending";
                    break;
                case 2:
                    return "Completed";
                    break;
                case 3:
                    return "Canceled";
                    break;
                default:
                    return "Pending";
            }

        }

        public static async Task<bool> IsActiveAppointmentExisteByPatientIDAndDoctorID(int PatientID,int DoctorID)
        {
            return await clsAppointmentData.IsActiveAppointmentExisteByPatientIDAndDoctorID(PatientID, DoctorID);
        }

        public async Task< bool> Cancele()
        {
            this.StatusID = (byte)enAppointmentStatus.Canceled;

            return await this._UpdateAppointment();
        }

    }

}  