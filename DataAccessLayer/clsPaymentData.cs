
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsPaymentData
    {

        public static async Task<DataTable> GetAllPayment()
        {

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    string query = "select * from Payment ";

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


        public static async Task<int> AddNewPayment(DateTime PaymentDate, string paymentMethod, int AmountPaid, string Notes)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))

                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[Payment]  (              
 [PaymentDate],              
 [paymentMethod],              
 [AmountPaid],              
 [Notes])
  VALUES 
(@PaymentDate 
,@paymentMethod 
,@AmountPaid 
,@Notes 
);  SELECT SCOPE_IDENTITY();";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"PaymentDate", PaymentDate);

                        command.Parameters.AddWithValue(@"paymentMethod", paymentMethod);

                        command.Parameters.AddWithValue(@"AmountPaid", AmountPaid);
                        ;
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


        public static async Task<bool> UpdatePayment(int PaymentID, DateTime PaymentDate, string paymentMethod, int AmountPaid, string Notes)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[Payment]  set                   
 [PaymentDate] =@PaymentDate,                  
 [paymentMethod] =@paymentMethod,                  
 [AmountPaid] =@AmountPaid,                  
 [Notes] =@Notes
 Where PaymentID=@PaymentID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PaymentID", PaymentID);

                        command.Parameters.AddWithValue(@"PaymentDate", PaymentDate);
                        command.Parameters.AddWithValue(@"paymentMethod", paymentMethod);
                        command.Parameters.AddWithValue(@"AmountPaid", AmountPaid);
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


        public static bool GetPaymentInfoByID(int PaymentID, ref DateTime PaymentDate, ref string paymentMethod, ref int AmountPaid, ref string Notes)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Payment  where PaymentID=@PaymentID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"PaymentID", PaymentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;
                                PaymentDate = (DateTime)reader["PaymentDate"];
                                paymentMethod = (string)reader["paymentMethod"];
                                AmountPaid =Convert.ToInt32(reader["AmountPaid"]);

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


        public static async Task<bool> DeletePayment(int PaymentID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete Payment  where PaymentID=@PaymentID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"PaymentID", PaymentID);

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