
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
    public class clsPrescriptions
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int PrescriptionID { set; get; }

        public int MedicalRecordID { set; get; }

        public string MedicationName { set; get; }

        public string Dosage { set; get; }

        public string Frequency { set; get; }

        public DateTime StartDate { set; get; }

        public DateTime EndDate { set; get; }

        public string SpecialInstructions { set; get; }

        public clsMedicalRecord MedicalRecordInfo { set; get; }

        private clsPrescriptions(int PrescriptionID, int MedicalRecordID, string MedicationName, string Dosage, string Frequency, DateTime StartDate, DateTime EndDate, string SpecialInstructions)
        {
            MedicalRecordInfo = clsMedicalRecord.Find(MedicalRecordID);
            this.PrescriptionID = PrescriptionID;
            this.MedicalRecordID = MedicalRecordID;

            this.MedicationName = MedicationName;

            this.Dosage = Dosage;

            this.Frequency = Frequency;

            this.StartDate = StartDate;

            this.EndDate = EndDate;

            this.SpecialInstructions = SpecialInstructions;
            Mode = enMode.Update;
        }


        public clsPrescriptions()
        {
            this.PrescriptionID = -1;

            this.MedicalRecordID = -1;

            this.MedicationName = "";

            this.Dosage = "";

            this.Frequency = "";

            this.StartDate = DateTime.MinValue;

            this.EndDate = DateTime.MinValue;

            this.SpecialInstructions = "";
            Mode = enMode.AddNew;
        }



        public static async Task<DataTable> GetAllPrescriptions()
        {
            return await clsPrescriptionsData.GetAllPrescriptions();
        }



        private async Task<bool> _AddNewPrescriptions()
        {
            this.PrescriptionID = await clsPrescriptionsData.AddNewPrescriptions(this.MedicalRecordID, this.MedicationName, this.Dosage, this.Frequency, this.StartDate, this.EndDate, this.SpecialInstructions);

            return (this.PrescriptionID != -1);

        }


        private async Task<bool> _UpdatePrescriptions()
        {
            return await clsPrescriptionsData.UpdatePrescriptions(this.PrescriptionID, this.MedicalRecordID, this.MedicationName, this.Dosage, this.Frequency, this.StartDate, this.EndDate, this.SpecialInstructions);

        }


        public static clsPrescriptions Find(int PrescriptionID)
        {
            int MedicalRecordID = -1;
            string MedicationName = "";
            string Dosage = "";
            string Frequency = "";
            DateTime StartDate = DateTime.MinValue;
            DateTime EndDate = DateTime.MinValue;
            string SpecialInstructions = "";
            if (clsPrescriptionsData.GetPrescriptionsInfoByID(PrescriptionID, ref MedicalRecordID, ref MedicationName, ref Dosage, ref Frequency, ref StartDate, ref EndDate, ref SpecialInstructions))
                return new clsPrescriptions(PrescriptionID, MedicalRecordID, MedicationName, Dosage, Frequency, StartDate, EndDate, SpecialInstructions);
            else
                return null;
        }



        public async Task<bool> Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewPrescriptions())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdatePrescriptions();

            }

            return false;
        }



        public async Task<bool> Delete()
        {
            return await clsPrescriptionsData.DeletePrescriptions(this.PrescriptionID);
        }






    }

}  