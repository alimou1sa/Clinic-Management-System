
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsMedicalRecordData
    {

        public static async Task<DataTable> GetAllMedicalRecord()
        {

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    string query = "select * from MedicalRecord ";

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


        public static async Task<int> AddNewMedicalRecord(string visitDescription, string Diagnosis, string Notes)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[MedicalRecord]  (              
 [visitDescription],              
 [Diagnosis],              
 [Notes])
  VALUES 
(@visitDescription
,@Diagnosis 
,@Notes 
);  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        ;
                        if (visitDescription != "" && visitDescription != null)
                            command.Parameters.AddWithValue(@"visitDescription", visitDescription);
                        else
                            command.Parameters.AddWithValue(@"visitDescription", System.DBNull.Value); ;
                        if (Diagnosis != "" && Diagnosis != null)
                            command.Parameters.AddWithValue(@"Diagnosis", Diagnosis);
                        else
                            command.Parameters.AddWithValue(@"Diagnosis", System.DBNull.Value); ;
                        if (Notes != "" && Notes != null)
                            command.Parameters.AddWithValue(@"Notes", Notes);
                        else
                            command.Parameters.AddWithValue(@"Notes", System.DBNull.Value);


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


        public static async Task<bool> UpdateMedicalRecord(int MedicalRecordID, string visitDescription, string Diagnosis, string Notes)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[MedicalRecord]  set                   
 [visitDescription] =@visitDescription,                  
 [Diagnosis] =@Diagnosis,                  
 [Notes] =@Notes
 Where MedicalRecordID=@MedicalRecordID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);

                        if (visitDescription != "" && visitDescription != null)
                            command.Parameters.AddWithValue(@"visitDescription", visitDescription);
                        else
                            command.Parameters.AddWithValue(@"visitDescription", System.DBNull.Value);
                        if (Diagnosis != "" && Diagnosis != null)
                            command.Parameters.AddWithValue(@"Diagnosis", Diagnosis);
                        else
                            command.Parameters.AddWithValue(@"Diagnosis", System.DBNull.Value);
                        if (Notes != "" && Notes != null)
                            command.Parameters.AddWithValue(@"Notes", Notes);
                        else
                            command.Parameters.AddWithValue(@"Notes", System.DBNull.Value);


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


        public static bool GetMedicalRecordInfoByID(int MedicalRecordID, ref string visitDescription, ref string Diagnosis, ref string Notes)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from MedicalRecord  where MedicalRecordID=@MedicalRecordID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;

                                if (reader["visitDescription"] != DBNull.Value)
                                {
                                    visitDescription = (string)reader["visitDescription"];
                                }
                                else
                                {
                                    visitDescription = "";
                                }
                                if (reader["Diagnosis"] != DBNull.Value)
                                {
                                    Diagnosis = (string)reader["Diagnosis"];
                                }
                                else
                                {
                                    Diagnosis = "";
                                }
                                if (reader["Notes"] != DBNull.Value)
                                {
                                    Notes = (string)reader["Notes"];
                                }
                                else
                                {
                                    Notes = "";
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


        public static async Task<bool> DeleteMedicalRecord(int MedicalRecordID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete MedicalRecord  where MedicalRecordID=@MedicalRecordID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);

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