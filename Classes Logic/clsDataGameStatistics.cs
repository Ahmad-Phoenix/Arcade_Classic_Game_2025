using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace A_Game_Arcade
{
    public class clsDataGameStatistics
    {
        static private string ConnectionString = "Server=.;Database=Arcade_War_Space_Game;Integrated Security=True;";

        public static bool UpdateDataGameStatistics(int PlayerDeaths, long TotalHits, int ShipsDestroyed, float HighestScore, float TotalScore, int BossShipsDestroyed)
        {
            int PlayerDeaths1 = 0;
            long TotalHits1 = 0;
            int ShipsDestroyed1 = 0;
            float HighestScore1 = 0;
            float TotalScore1 = 0;
            int BossShipsDestroyed1 = 0;
            string Email = "";
            string Password = "";
            string FirstName = "";
            string LastName = "";

            GetDataGameStatistics(ref PlayerDeaths1, ref TotalHits1, ref ShipsDestroyed1, ref HighestScore1, ref TotalScore1, ref BossShipsDestroyed1, ref Email, ref Password, ref FirstName, ref LastName);

            PlayerDeaths += PlayerDeaths1;
            TotalHits += TotalHits1;
            ShipsDestroyed += ShipsDestroyed1;
            HighestScore += HighestScore1;
            TotalScore += TotalScore1;
            BossShipsDestroyed += BossShipsDestroyed1;

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"UPDATE Arcade_War_Space_Game  
                SET PlayerDeaths = @PlayerDeaths, 
                    TotalHits = @TotalHits, 
                    ShipsDestroyed = @ShipsDestroyed, 
                    HighestScore = @HighestScore, 
                    TotalScore = @TotalScore, 
                    BossShipsDestroyed = @BossShipsDestroyed
                    where Email = @Email AND Password = @Password";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@PlayerDeaths", PlayerDeaths);
            command.Parameters.AddWithValue("@TotalHits", TotalHits);
            command.Parameters.AddWithValue("@ShipsDestroyed", ShipsDestroyed);
            command.Parameters.AddWithValue("@HighestScore", HighestScore);
            command.Parameters.AddWithValue("@TotalScore", TotalScore);
            command.Parameters.AddWithValue("@BossShipsDestroyed", BossShipsDestroyed);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            //Console.WriteLine("Error: " + ex.Message);
            return false;
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static bool GetDataGameStatistics(ref int PlayerDeaths, ref long TotalHits, ref int ShipsDestroyed, ref float HighestScore, ref float TotalScore, ref int BossShipsDestroyed, ref string Email, ref string Password, ref string FirstName, ref string LastName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"select * from PlayerGameStatistics
                                where Email = @Email AND Password = @Password";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    if (reader["PlayerDeaths"] != DBNull.Value)
                    {
                        PlayerDeaths = (int)reader["PlayerDeaths"];
                    }

                    if (reader["TotalHits"] != DBNull.Value)
                    {
                        TotalHits = (long)reader["TotalHits"];
                    }

                    if (reader["ShipsDestroyed"] != DBNull.Value)
                    {
                        ShipsDestroyed = (int)reader["ShipsDestroyed"];
                    }

                    if (reader["HighestScore"] != DBNull.Value)
                    {
                        HighestScore = (int)reader["HighestScore"];
                    }

                    if (reader["TotalScore"] != DBNull.Value)
                    {
                        TotalScore = (int)reader["TotalScore"];
                    }

                    if (reader["BossShipsDestroyed"] != DBNull.Value)
                    {
                        BossShipsDestroyed = (int)reader["BossShipsDestroyed"];
                    }

                    if (reader["Email"] != DBNull.Value)
                    {
                        Email = (string)reader["Email"];
                    }

                    if (reader["Password"] != DBNull.Value)
                    {
                        Password = (string)reader["Password"];
                    }

                    if (reader["FirstName"] != DBNull.Value)
                    {
                        FirstName = (string)reader["FirstName"];
                    }                    
                    
                    if (reader["LastName"] != DBNull.Value)
                    {
                        LastName = (string)reader["LastName"];
                    }


                }
                else
                {
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }

        public static int AddNewDataToGameStatistics(string Email, string Password, string FirstName, string LastName)
        {
            int GameID = -1;
            int PlayerDeaths = 0;
            long TotalHits = 0;
            int ShipsDestroyed = 0;
            float HighestScore = 0;
            float TotalScore = 0;
            int BossShipsDestroyed = 0;

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = @"INSERT INTO PlayerGameStatistics (PlayerDeaths, TotalHits, ShipsDestroyed, HighestScore, TotalScore, BossShipsDestroyed, Email, Password, FirstName, LastName)
                             VALUES (@PlayerDeaths,@TotalHits,@ShipsDestroyed,@HighestScore,@TotalScore,@BossShipsDestroyed, @Email, @Password, @FirstName, @LastName);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlayerDeaths", PlayerDeaths);
            command.Parameters.AddWithValue("@TotalHits", TotalHits);
            command.Parameters.AddWithValue("@ShipsDestroyed", ShipsDestroyed);
            command.Parameters.AddWithValue("@HighestScore", HighestScore);
            command.Parameters.AddWithValue("@TotalScore", TotalScore);
            command.Parameters.AddWithValue("@BossShipsDestroyed", BossShipsDestroyed);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    GameID = insertedID;
                }
            }

            catch (Exception ex)
            {
            }

            finally
            {
                connection.Close();
            }

            return GameID;
        }

    }
}