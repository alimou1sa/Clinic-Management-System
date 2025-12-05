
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
    public class clsDoctor:clsPeople
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int DoctorID { set; get; }

        public string Specialization { set; get; }


        public string PersonFullName
        {
            get
            {
                return base.FullName;

            }

        }
        public clsPeople PersonInfo;

        public clsCountries clsCountries;
        private clsDoctor(int DoctorID, string Specialization, int PersonID , string FirstName,
            string SecondName, string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth,
            byte Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
         

            this.DoctorID = DoctorID;
            this.Specialization = Specialization;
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


        public clsDoctor()
        {
            this.DoctorID = -1;

            this.Specialization = "";

            this.PersonID = -1;
            Mode = enMode.AddNew;
        }

        public static  async Task <DataTable> GetAllDoctor()
        {
            return await  clsDoctorData.GetAllDoctor();
        }

        private async Task<bool> _AddNewDoctor()
        {
            this.DoctorID = await clsDoctorData.AddNewDoctor(this.Specialization, this.PersonID);

            return (this.DoctorID != -1);

        }


        private async Task<bool> _UpdateDoctor()
        {
            return await clsDoctorData.UpdateDoctor(this.DoctorID, this.Specialization, this.PersonID);

        }


        public static clsDoctor Find(int DoctorID)
        {
            string Specialization = "";
            int PersonID = -1;

            bool ISFound = clsDoctorData.GetDoctorInfoByID(DoctorID, ref Specialization, ref PersonID);
   
            if (ISFound)
            {
                clsPeople person = clsPeople.Find(PersonID);

                return new clsDoctor (DoctorID,Specialization, PersonID, 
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
                    if (await _AddNewDoctor())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdateDoctor();

            }

            return false;
        }



        public async Task<bool> Delete()
        {
            bool IsDoctorDeleted = false;

            IsDoctorDeleted = await clsDoctorData.DeleteDoctor(this.DoctorID);
            if (!IsDoctorDeleted)
                return false;
            return await clsPeople.DeletePeople(this.PersonID);
        }






    }  

}  