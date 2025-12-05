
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
    public class clsAppointmentStatus
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int StatusID { set; get; }

        public string StatusName { set; get; }

        private clsAppointmentStatus(int StatusID, string StatusName)
        {
            this.StatusID = StatusID;
            this.StatusName = StatusName;
            Mode = enMode.Update;
        }


        public clsAppointmentStatus()
        {
            this.StatusID = -1;

            this.StatusName = "";
            Mode = enMode.AddNew;
        }

        public static async Task<DataTable> GetAllAppointmentStatus()
        {
            return await clsAppointmentStatusData.GetAllAppointmentStatus();
        }



        private async Task<bool> _AddNewAppointmentStatus()
        {
            this.StatusID = await clsAppointmentStatusData.AddNewAppointmentStatus(this.StatusName);

            return (this.StatusID != -1);

        }


        private async Task<bool> _UpdateAppointmentStatus()
        {
            return await clsAppointmentStatusData.UpdateAppointmentStatus(this.StatusID, this.StatusName);

        }


        public static clsAppointmentStatus Find(int StatusID)
        {
            string StatusName = "";
            if (clsAppointmentStatusData.GetAppointmentStatusInfoByID(StatusID, ref StatusName))
                return new clsAppointmentStatus(StatusID, StatusName);
            else
                return null;
        }

        public static clsAppointmentStatus Find(string StatusName)
        {
            int StatusID = -1;
        
            if (clsAppointmentStatusData.GetAppointmentStatusInfoByStatusName(StatusName, ref StatusID))
                return new clsAppointmentStatus(StatusID, StatusName);
            else
                return null;
        }

        public async Task<bool> Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewAppointmentStatus())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdateAppointmentStatus();

            }

            return false;
        }



        public async Task<bool> Delete()
        {
            return await clsAppointmentStatusData.DeleteAppointmentStatus(this.StatusID);
        }






    }

}  