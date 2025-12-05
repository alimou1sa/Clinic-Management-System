
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsPatientData
    {

        public static async Task<DataTable> GetAllPatient()
        {

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    string query = "select * from PatientInfo";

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


        public static async Task<int> AddNewPatient(int PersonID)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[Patient] 
(              
 [PersonID])
  VALUES 
(
@PersonID 
)
SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
    
                        command.Parameters.AddWithValue(@"PersonID", PersonID);
                        object result = await command.ExecuteScalarAsync();

                        int insertedID = 0;
                        if (result != null && int.TryParse(result.ToString(), out insertedID))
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


        public static async Task<bool> UpdatePatient(int PatientID, int PersonID)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[Patient]  set                   
 [PersonID] =@PersonID
 Where PatientID=@PatientID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PatientID", PatientID);

                        if (PersonID != -1 && PersonID != null)
                            command.Parameters.AddWithValue(@"PersonID", PersonID);
                        else
                            command.Parameters.AddWithValue(@"PersonID", System.DBNull.Value);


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


        public static bool GetPatientInfoByID(int PatientID, ref int PersonID)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Patient  where PatientID=@PatientID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PatientID", PatientID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;

                                if (reader["PersonID"] != DBNull.Value)
                                {
                                    PersonID = (int)reader["PersonID"];
                                }
                                else
                                {
                                    PersonID = -1;
                                }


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


        public static async Task<bool> DeletePatient(int PatientID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete Patient  where PatientID=@PatientID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"PatientID", PatientID);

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