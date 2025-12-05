
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsAppointmentStatusData
    {

        public static async Task<DataTable> GetAllAppointmentStatus()
        {

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    string query = "select * from AppointmentStatus ";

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


        public static async Task<int> AddNewAppointmentStatus(string StatusName)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[AppointmentStatus]  (              
 [StatusName])
  VALUES 
(@              
 StatusName 
);  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"StatusName", StatusName);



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


        public static async Task<bool> UpdateAppointmentStatus(int StatusID, string StatusName)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[AppointmentStatus]  set                   
 [StatusName] =@StatusName
 Where StatusID=@StatusID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"StatusID", StatusID);

                        command.Parameters.AddWithValue(@"StatusName", StatusName);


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


        public static bool GetAppointmentStatusInfoByID(int StatusID, ref string StatusName)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from AppointmentStatus  where StatusID=@StatusID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"StatusID", StatusID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;
                                StatusName = (string)reader["StatusName"];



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


        public static bool GetAppointmentStatusInfoByStatusName(string StatusName, ref int StatusID)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from AppointmentStatus  where StatusName=@StatusName ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"StatusName", StatusName);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;
                                StatusID = (int)reader["StatusID"];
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

        public static async Task<bool> DeleteAppointmentStatus(int StatusID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete AppointmentStatus  where StatusID=@StatusID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"StatusID", StatusID);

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







    }
 
   }