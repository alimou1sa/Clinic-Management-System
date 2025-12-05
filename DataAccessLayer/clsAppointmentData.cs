
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsAppointmentData
    {

        public static async Task<DataTable> GetAllAppointment()
        {

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    string query = "select * from AppointmentInfo ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {





                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        if (reader.HasRows)

                        {
                            dt.Load(reader);
                        }

                        reader.Close();



                    }

                }

            }

            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                dt = null;
            }
            return dt;

        }


        public static async Task<int> AddNewAppointment(int PatientID, int StatusID, int MedicalRecordID, int PaymentID, int DoctorID, DateTime AppointmentDateAndTime)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[Appointment]  (              
 [PatientID],              
 [StatusID],              
 [MedicalRecordID],              
 [PaymentID],              
 [DoctorID],              
 [AppointmentDateAndTime])
  VALUES 
(@PatientID 
,@StatusID 
,@MedicalRecordID 
,@PaymentID 
,@DoctorID
,@AppointmentDateAndTime 
);  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"PatientID", PatientID);

                        command.Parameters.AddWithValue(@"StatusID", StatusID);
                        ;
                        if (MedicalRecordID != -1 )
                            command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);
                        else
                            command.Parameters.AddWithValue(@"MedicalRecordID", System.DBNull.Value); ;
                        if (PaymentID != -1 )
                            command.Parameters.AddWithValue(@"PaymentID", PaymentID);
                        else
                            command.Parameters.AddWithValue(@"PaymentID", System.DBNull.Value);
                        command.Parameters.AddWithValue(@"DoctorID", DoctorID);

                        command.Parameters.AddWithValue(@"AppointmentDateAndTime", AppointmentDateAndTime);



                        object result = await command.ExecuteScalarAsync();


                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                        {
                            ID = insertedID;
                        }

                    }

                }

            }

            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                return 0;
            }

            return ID;
        }


        public static async Task<bool> UpdateAppointment(int AppointmentID, int PatientID, int StatusID, int MedicalRecordID, int PaymentID, int DoctorID, DateTime AppointmentDateAndTime)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[Appointment]  set                   
 [PatientID] =@PatientID,                  
 [StatusID] =@StatusID,                  
 [MedicalRecordID] =@MedicalRecordID,                  
 [PaymentID] =@PaymentID,                  
 [DoctorID] =@DoctorID,                  
 [AppointmentDateAndTime] =@AppointmentDateAndTime
 Where AppointmentID=@AppointmentID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"AppointmentID", AppointmentID);

                        command.Parameters.AddWithValue(@"PatientID", PatientID);
                        command.Parameters.AddWithValue(@"StatusID", StatusID);
                        if (MedicalRecordID != -1 && MedicalRecordID != null)
                            command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);
                        else
                            command.Parameters.AddWithValue(@"MedicalRecordID", System.DBNull.Value);
                        if (PaymentID != -1 && PaymentID != null)
                            command.Parameters.AddWithValue(@"PaymentID", PaymentID);
                        else
                            command.Parameters.AddWithValue(@"PaymentID", System.DBNull.Value);
                        command.Parameters.AddWithValue(@"DoctorID", DoctorID);
                        command.Parameters.AddWithValue(@"AppointmentDateAndTime", AppointmentDateAndTime);


                        rowsAffected = await command.ExecuteNonQueryAsync();



                    }
                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                rowsAffected = -1;
            }
            return (rowsAffected > 0);
        }


        public static bool GetAppointmentInfoByID(int AppointmentID, ref int PatientID, ref int StatusID, ref int MedicalRecordID, ref int PaymentID, ref int DoctorID, ref DateTime AppointmentDateAndTime)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Appointment  where AppointmentID=@AppointmentID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"AppointmentID", AppointmentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;
                                PatientID = (int)reader["PatientID"];
                                StatusID = (int)reader["StatusID"];

                                if (reader["MedicalRecordID"] != DBNull.Value)
                                {
                                    MedicalRecordID = (int)reader["MedicalRecordID"];
                                }
                                else
                                {
                                    MedicalRecordID = -1;
                                }
                                if (reader["PaymentID"] != DBNull.Value)
                                {
                                    PaymentID = (int)reader["PaymentID"];
                                }
                                else
                                {
                                    PaymentID = -1;
                                }
                                DoctorID = (int)reader["DoctorID"];
                                AppointmentDateAndTime = (DateTime)reader["AppointmentDateAndTime"];



                            }
                            else
                            {
                                // The record was not found
                                isFound = false;
                            }


                        }
                    }
                }
            }
            catch (SqlException ex)
            {

                clsErrorEventLog.LogError(ex.Message);
                isFound = false;
            }


            return isFound;
        }


        public static async Task<bool> DeleteAppointment(int AppointmentID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete Appointment  where AppointmentID=@AppointmentID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"AppointmentID", AppointmentID);

                    try
                    {
                        rowsAffected = await command.ExecuteNonQueryAsync();
                    }
                    catch (SqlException ex)
                    {

                        clsErrorEventLog.LogError(ex.Message);
                        rowsAffected = -1;
                    }

                }

                return (rowsAffected > 0);

            }
        }



        public static async Task<bool> IsActiveAppointmentExisteByPatientIDAndDoctorID(int PatientID, int DoctorID)
        {
            bool IsFound = false;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();


                    string query = @" select Found=1 from Appointment where PatientID=@PatientID and DoctorID=@DoctorID
                                     and StatusID=1 and AppointmentDateAndTime >= GETDATE();";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PatientID", PatientID);
                        command.Parameters.AddWithValue("@DoctorID", DoctorID);

                        using (SqlDataReader reader =await command.ExecuteReaderAsync())
                        {

                            if (reader.Read())
                            {
                                IsFound = true;
                            }
                        }



                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);

                IsFound = false;

            }

            return IsFound;

        }






    }
}