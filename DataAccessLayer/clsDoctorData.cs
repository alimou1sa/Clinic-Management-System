
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsDoctorData
    {

        public static  async Task<DataTable> GetAllDoctor()
        {

            DataTable dtList = new DataTable();

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await  connection.OpenAsync();
                    string query = @"select * from DoctorInfo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {

                            if (reader.HasRows)
                            {

                                dtList.Load(reader);

                            }
                        }



                    }
                }
            }
            catch (SqlException ex)
            {
                clsErrorEventLog.LogError(ex.Message);
            }

            return dtList;

        }


        public static async Task<int> AddNewDoctor(string Specialization, int PersonID)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[Doctor]
(              
 [Specialization],              
 [PersonID]
)
  VALUES 
(
@Specialization
,@PersonID 
)
SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"Specialization", Specialization);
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


        public static async Task<bool> UpdateDoctor(int DoctorID, string Specialization, int? PersonID)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[Doctor]  set                   
 [Specialization] =@Specialization,                  
 [PersonID] =@PersonID
 Where DoctorID=@DoctorID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"DoctorID", DoctorID);

                        command.Parameters.AddWithValue(@"Specialization", Specialization);
                        command.Parameters.AddWithValue(@"PersonID", PersonID);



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


        public static bool GetDoctorInfoByID(int DoctorID, ref string Specialization, ref int PersonID)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Doctor  where DoctorID=@DoctorID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"DoctorID", DoctorID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;
                                Specialization = (string)reader["Specialization"];
                                PersonID = (int)reader["PersonID"];
                  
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


        public static async Task<bool> DeleteDoctor(int DoctorID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete from Doctor  where DoctorID=@DoctorID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"DoctorID", DoctorID);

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