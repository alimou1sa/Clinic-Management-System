
 using Clinic__DataAccessLayer ;
using Library_Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    
namespace Clinic__BusinessLayer
{
    public class clsPatient:clsPeople
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int PatientID { set; get; }
        public string PersonFullName
        {
            get
            {
                return base.FullName;

            }

        }
        public clsPeople PersonInfo;

        public clsCountries clsCountries;
        private clsPatient(int PatientID,  int PersonID, string FirstName,
            string SecondName, string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth,
            byte Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {

            this.PatientID = PatientID;
            this.PersonID = PersonID;

            this.PersonInfo = clsPeople.Find(PersonID);
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this.clsCountries = clsCountries.FindByID(NationalityCountryID);
            this.CountriesInfo = clsCountries;

            Mode = enMode.Update;
        }


        public clsPatient()
        {
            this.PatientID = -1;

            this.PersonID = -1;
            Mode = enMode.AddNew;
        }



        public static async Task<DataTable> GetAllPatient()
        {
            return await clsPatientData.GetAllPatient();
        }



        private async Task<bool> _AddNewPatient()
        {
            this.PatientID = await clsPatientData.AddNewPatient(this.PersonID);

            return (this.PatientID != -1);

        }


        private async Task<bool> _UpdatePatient()
        {
            return await clsPatientData.UpdatePatient(this.PatientID, this.PersonID);

        }


        public static clsPatient Find(int PatientID)
        {
            int PersonID = -1;

            bool ISFound = clsPatientData.GetPatientInfoByID(PatientID, ref PersonID);

            if (ISFound)
            {
                clsPeople person = clsPeople.Find(PersonID);

                return new clsPatient(PatientID, PersonID,
                    person.FirstName, person.SecondName,
                    person.ThirdName, person.LastName, person.NationalNo, person.DateOfBirth, person.Gendor
                    , person.Address, person.Phone, person.Email, person.NationalityCountryID, person.ImagePath);

            }
            else
                return null;
        }



        public async Task<bool> Save()
        {
            base._Mode = (clsPeople.enMode)Mode;
            if (!await base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewPatient())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdatePatient();

            }

            return false;
        }



        public async Task<bool> Delete()
        {
            bool IsPatientDeleted = false;

            IsPatientDeleted = await clsPatientData.DeletePatient(this.PatientID);
            if (!IsPatientDeleted)
                return false;
            return await clsPeople.DeletePeople(this.PersonID);


        }






    }

}  