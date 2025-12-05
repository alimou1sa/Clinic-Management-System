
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
    public class clsUsers:clsPeople
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int UserID { set; get; }

        public string UserName { set; get; }

        public string Password { set; get; }

        public int Permissions { set; get; }

        public string PersonFullName
        {
            get
            {
                return base.FullName;

            }

        }
        public clsPeople PersonInfo;

        public clsCountries clsCountries;

        private clsUsers(int UserID, string UserName, string Password, int Permissions, int PersonID, string FirstName,
            string SecondName, string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth,
            byte Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.Password = Password;
            this.Permissions = Permissions;

            this .PersonID = PersonID;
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

        public clsUsers()
        {
            this.UserID = -1;

            this.UserName = "";

            this.Password = "";

            this.Permissions = -1;

            this.PersonID = -1;
            Mode = enMode.AddNew;
        }


        public static async Task<DataTable> GetAllUsers()
        {
            return await clsUsersData.GetAllUsers();
        }

        private async Task<bool> _AddNewUsers()
        {
            this.UserID = await clsUsersData.AddNewUsers(this.UserName, this.Password, this.Permissions, this.PersonID);

            return (this.UserID != -1);

        }

        private async Task<bool> _UpdateUsers()
        {
            return await clsUsersData.UpdateUsers(this.UserID, this.UserName, this.Password, this.Permissions, this.PersonID);

        }

        public static clsUsers Find(int UserID)
        {
            string UserName = "";
            string Password = "";
            int Permissions = -1;
            int PersonID = -1;
            bool isFound = clsUsersData.GetUsersInfoByID(UserID, ref UserName, ref Password, ref Permissions, ref PersonID);

            if (isFound)
            {
                clsPeople person = clsPeople.Find(PersonID);

                return new clsUsers(UserID, UserName, Password, Permissions, PersonID, person.FirstName, person.SecondName,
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
                    if (await _AddNewUsers())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdateUsers();

            }

            return false;
        }

        public async Task<bool> Delete()
        {

            bool IsUserrDeleted = false;

            IsUserrDeleted =await  clsUsersData.DeleteUsers(this.UserID);
            if (!IsUserrDeleted)
                return false;
            return await clsPeople.DeletePeople(this.PersonID);

        }


        public enum enPermissions
        {
            FullAccess = -1, ManageDoctors = 1, ManageUsers = 2, ManagePatients = 4, ManagePayments = 8,
            ManageMedicalRecord = 16, ManageAppointments = 32,ManagePerscriptions=64
        };
        public enPermissions _permissions;


        public bool CheckAccessPermission(enPermissions Permission)
        {
            int _Permission = (int)Permission;

            if (this.Permissions == (int)enPermissions.FullAccess)
                return true;

            if ((_Permission & this.Permissions) == _Permission)
                return true;
            else
                return false;
        }

        public string GetPermissionAsString()
        {
            string Permissions = "";
   
            if (this.CheckAccessPermission(clsUsers.enPermissions.FullAccess))
            {
                Permissions += " Full Access , ";
                return Permissions.Remove(Permissions.Length - 2);
            }
            if (this.CheckAccessPermission(clsUsers.enPermissions.ManageDoctors))
                Permissions += " Manage Doctors ,";
            if (this.CheckAccessPermission(clsUsers.enPermissions.ManageUsers))
                Permissions += " Manage Users ,";
            if (this.CheckAccessPermission(clsUsers.enPermissions.ManagePatients))
                Permissions += " Manage Patients ,";
            if (this.CheckAccessPermission(clsUsers.enPermissions.ManagePayments))
                Permissions += " Manage Payments ,";
            if (this.CheckAccessPermission(clsUsers.enPermissions.ManageMedicalRecord))
                Permissions += " Manage Medical Record ,";
            if (this.CheckAccessPermission(clsUsers.enPermissions.ManageAppointments))
                Permissions += " Manage Appointments ,";
            if (this.CheckAccessPermission(clsUsers.enPermissions.ManagePerscriptions))
                Permissions += " Manage Perscriptions ,";
            return Permissions.Remove(Permissions.Length - 2);

        }

        public static async Task<bool> IsUserExisteByUserName(string  UserName)
        {
            return await clsUsersData.IsUserExisteByUserName(UserName);
        }
        public static clsUsers FindByUsernameAndPassword(string UserName, string Password)
        {
            int UserID = -1, Permissions = 0;
            int PersonID = -1;
            bool IsFound = clsUsersData.GetUserInfoByUsernameAndPassword
                                (UserName, Password, ref UserID, ref PersonID, ref Permissions);

            if (IsFound)
            {
                clsPeople person = clsPeople.Find(PersonID);

                return new clsUsers(UserID, UserName, Password, Permissions, PersonID, person.FirstName, person.SecondName,
                    person.ThirdName, person.LastName, person.NationalNo, person.DateOfBirth, person.Gendor
                    , person.Address, person.Phone, person.Email, person.NationalityCountryID, person.ImagePath);
            }

            else
                return null;
        }

    }



}

