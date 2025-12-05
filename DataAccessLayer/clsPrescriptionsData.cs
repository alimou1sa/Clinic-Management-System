
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsPrescriptionsData
    {

        public static async Task<DataTable> GetAllPrescriptions()
        {

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    string query = "select * from Prescriptions ";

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


        public static async Task<int> AddNewPrescriptions(int MedicalRecordID, string MedicationName, string Dosage, string Frequency, DateTime StartDate, DateTime EndDate, string SpecialInstructions)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[Prescriptions]  (              
 [MedicalRecordID],              
 [MedicationName],              
 [Dosage],              
 [Frequency],              
 [StartDate],              
 [EndDate],              
 [SpecialInstructions])
  VALUES 
(@MedicalRecordID 
,@MedicationName
,@Dosage 
,@Frequency 
,@StartDate 
,@EndDate ,@SpecialInstructions )  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
     
                            command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);

                        if (MedicationName != "" && MedicationName != null)
                            command.Parameters.AddWithValue(@"MedicationName", MedicationName);
                        else
                            command.Parameters.AddWithValue(@"MedicationName", System.DBNull.Value); ;
                        if (Dosage != "" && Dosage != null)
                            command.Parameters.AddWithValue(@"Dosage", Dosage);
                        else
                            command.Parameters.AddWithValue(@"Dosage", System.DBNull.Value); ;
                        if (Frequency != "" && Frequency != null)
                            command.Parameters.AddWithValue(@"Frequency", Frequency);
                        else
                            command.Parameters.AddWithValue(@"Frequency", System.DBNull.Value); ;
                        if (StartDate != DateTime.MinValue && StartDate != null)
                            command.Parameters.AddWithValue(@"StartDate", StartDate);
                        else
                            command.Parameters.AddWithValue(@"StartDate", System.DBNull.Value); ;
                        if (EndDate != DateTime.MinValue && EndDate != null)
                            command.Parameters.AddWithValue(@"EndDate", EndDate);
                        else
                            command.Parameters.AddWithValue(@"EndDate", System.DBNull.Value); ;
                        if (SpecialInstructions != "" && SpecialInstructions != null)
                            command.Parameters.AddWithValue(@"SpecialInstructions", SpecialInstructions);
                        else
                            command.Parameters.AddWithValue(@"SpecialInstructions", System.DBNull.Value);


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


        public static async Task<bool> UpdatePrescriptions(int PrescriptionID, int MedicalRecordID, string MedicationName, string Dosage, string Frequency, DateTime StartDate, DateTime EndDate, string SpecialInstructions)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[Prescriptions]  set                   
 [MedicalRecordID] =@MedicalRecordID,                  
 [MedicationName] =@MedicationName,                  
 [Dosage] =@Dosage,                  
 [Frequency] =@Frequency,                  
 [StartDate] =@StartDate,                  
 [EndDate] =@EndDate,                  
 [SpecialInstructions] =@SpecialInstructions
 Where PrescriptionID=@PrescriptionID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PrescriptionID", PrescriptionID);

                        if (MedicalRecordID != -1 && MedicalRecordID != null)
                            command.Parameters.AddWithValue(@"MedicalRecordID", MedicalRecordID);
                        else
                            command.Parameters.AddWithValue(@"MedicalRecordID", System.DBNull.Value);
                        if (MedicationName != "" && MedicationName != null)
                            command.Parameters.AddWithValue(@"MedicationName", MedicationName);
                        else
                            command.Parameters.AddWithValue(@"MedicationName", System.DBNull.Value);
                        if (Dosage != "" && Dosage != null)
                            command.Parameters.AddWithValue(@"Dosage", Dosage);
                        else
                            command.Parameters.AddWithValue(@"Dosage", System.DBNull.Value);
                        if (Frequency != "" && Frequency != null)
                            command.Parameters.AddWithValue(@"Frequency", Frequency);
                        else
                            command.Parameters.AddWithValue(@"Frequency", System.DBNull.Value);
                        if (StartDate != DateTime.MinValue && StartDate != null)
                            command.Parameters.AddWithValue(@"StartDate", StartDate);
                        else
                            command.Parameters.AddWithValue(@"StartDate", System.DBNull.Value);
                        if (EndDate != DateTime.MinValue && EndDate != null)
                            command.Parameters.AddWithValue(@"EndDate", EndDate);
                        else
                            command.Parameters.AddWithValue(@"EndDate", System.DBNull.Value);
                        if (SpecialInstructions != "" && SpecialInstructions != null)
                            command.Parameters.AddWithValue(@"SpecialInstructions", SpecialInstructions);
                        else
                            command.Parameters.AddWithValue(@"SpecialInstructions", System.DBNull.Value);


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


        public static bool GetPrescriptionsInfoByID(int PrescriptionID, ref int MedicalRecordID, ref string MedicationName, ref string Dosage, ref string Frequency, ref DateTime StartDate, ref DateTime EndDate, ref string SpecialInstructions)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Prescriptions  where PrescriptionID=@PrescriptionID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PrescriptionID", PrescriptionID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;

                                if (reader["MedicalRecordID"] != DBNull.Value)
                                {
                                    MedicalRecordID = (int)reader["MedicalRecordID"];
                                }
                                else
                                {
                                    MedicalRecordID = -1;
                                }
                                if (reader["MedicationName"] != DBNull.Value)
                                {
                                    MedicationName = (string)reader["MedicationName"];
                                }
                                else
                                {
                                    MedicationName = "";
                                }
                                if (reader["Dosage"] != DBNull.Value)
                                {
                                    Dosage = (string)reader["Dosage"];
                                }
                                else
                                {
                                    Dosage = "";
                                }
                                if (reader["Frequency"] != DBNull.Value)
                                {
                                    Frequency = (string)reader["Frequency"];
                                }
                                else
                                {
                                    Frequency = "";
                                }
                                if (reader["StartDate"] != DBNull.Value)
                                {
                                    StartDate = (DateTime)reader["StartDate"];
                                }
                                else
                                {
                                    StartDate = DateTime.MinValue;
                                }
                                if (reader["EndDate"] != DBNull.Value)
                                {
                                    EndDate = (DateTime)reader["EndDate"];
                                }
                                else
                                {
                                    EndDate = DateTime.MinValue;
                                }
                                if (reader["SpecialInstructions"] != DBNull.Value)
                                {
                                    SpecialInstructions = (string)reader["SpecialInstructions"];
                                }
                                else
                                {
                                    SpecialInstructions = "";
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


        public static async Task<bool> DeletePrescriptions(int PrescriptionID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete Prescriptions  where PrescriptionID=@PrescriptionID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"PrescriptionID", PrescriptionID);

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