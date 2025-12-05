
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
      
namespace Clinic__DataAccessLayer
{
    public class clsUsersData
    {

        public static async Task<DataTable> GetAllUsers()
        {

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    string query = "select * from UserInfo ";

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


        public static async Task<int> AddNewUsers(string UserName, string Password, int Permissions, int PersonID)
        {
            int ID = -1;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();
                    string query = @"INSERT INTO [dbo].[Users] 
(              
 [UserName],              
 [Password],              
 [Permissions],              
 [PersonID]
)
  VALUES 
(

@UserName 
,@Password
,@Permissions 
,@PersonID 

)
SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue(@"UserName", UserName);

                        command.Parameters.AddWithValue(@"Password", Password);

                        command.Parameters.AddWithValue(@"Permissions", Permissions);
                         
                        command.Parameters.AddWithValue(@"PersonID", PersonID);


                        object result = await command.ExecuteScalarAsync();

                        int insertedID = -1;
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


        public static async Task<bool> UpdateUsers(int UserID, string UserName, string Password, int Permissions, int PersonID)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {

                    await connection.OpenAsync();



                    string query = @"UPDATE [dbo].[Users]  set                   
 [UserName] =@UserName,                  
 [Password] =@Password,                  
 [Permissions] =@Permissions,                  
 [PersonID] =@PersonID
 Where UserID=@UserID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"UserID", UserID);

                        command.Parameters.AddWithValue(@"UserName", UserName);
                        command.Parameters.AddWithValue(@"Password", Password);
                        command.Parameters.AddWithValue(@"Permissions", Permissions);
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


        public static bool GetUsersInfoByID(int UserID, ref string UserName, ref string Password, ref int Permissions, ref int PersonID)
        {


            bool isFound = false;
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.OpenAsync();



                    string query = @"select * from Users  where UserID=@UserID ";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(@"UserID", UserID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;
                                UserName = (string)reader["UserName"];
                                Password = (string)reader["Password"];
                                Permissions = (int)reader["Permissions"];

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


        public static async Task<bool> DeleteUsers(int UserID)

        {

            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                await connection.OpenAsync();


                string query = @"Delete Users  where UserID=@UserID ";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"UserID", UserID);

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


        public static async Task<bool> IsUserExisteByUserName(string  UserName)
        {
            bool IsFound = false;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    await connection.OpenAsync();


                    string query = @" Select Found = 1 From Users Where UserName = @UserName";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", UserName);


                        using (SqlDataReader reader = command.ExecuteReader())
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



        public static bool GetUserInfoByUsernameAndPassword(string UserName, string Password,
            ref int UserID, ref int PersonID, ref int Permissions)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Users  WHERE Username = @Username and Password=@Password;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", UserName);
            command.Parameters.AddWithValue("@Password", Password);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    Permissions = (int)reader["Permissions"];
          

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                clsErrorEventLog.LogError(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }



    }

}