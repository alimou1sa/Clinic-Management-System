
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
    public class clsMedicalRecord
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int MedicalRecordID { set; get; }

        public string visitDescription { set; get; }

        public string Diagnosis { set; get; }

        public string Notes { set; get; }

        private clsMedicalRecord(int MedicalRecordID, string visitDescription, string Diagnosis, string Notes)
        {
            this.MedicalRecordID = MedicalRecordID;
            this.visitDescription = visitDescription;

            this.Diagnosis = Diagnosis;

            this.Notes = Notes;
            Mode = enMode.Update;
        }


        public clsMedicalRecord()
        {
            this.MedicalRecordID = -1;

            this.visitDescription = "";

            this.Diagnosis = "";

            this.Notes = "";
            Mode = enMode.AddNew;
        }



        public static async Task<DataTable> GetAllMedicalRecord()
        {
            return await clsMedicalRecordData.GetAllMedicalRecord();
        }



        private async Task<bool> _AddNewMedicalRecord()
        {
            this.MedicalRecordID = await clsMedicalRecordData.AddNewMedicalRecord(this.visitDescription, this.Diagnosis, this.Notes);

            return (this.MedicalRecordID != -1);

        }


        private async Task<bool> _UpdateMedicalRecord()
        {
            return await clsMedicalRecordData.UpdateMedicalRecord(this.MedicalRecordID, this.visitDescription, this.Diagnosis, this.Notes);

        }


        public static clsMedicalRecord Find(int MedicalRecordID)
        {
            string visitDescription = "";
            string Diagnosis = "";
            string Notes = "";
            if (clsMedicalRecordData.GetMedicalRecordInfoByID(MedicalRecordID, ref visitDescription, ref Diagnosis, ref Notes))
                return new clsMedicalRecord(MedicalRecordID, visitDescription, Diagnosis, Notes);
            else
                return null;
        }



        public async Task<bool> Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewMedicalRecord())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdateMedicalRecord();

            }

            return false;
        }



        public async Task<bool> Delete()
        {
            return await clsMedicalRecordData.DeleteMedicalRecord(this.MedicalRecordID);
        }






    }   

}  