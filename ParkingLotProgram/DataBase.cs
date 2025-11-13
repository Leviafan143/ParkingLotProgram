using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLotProgram
{
    internal class DataBase
    {
        MySqlConnection connection = new MySqlConnection("server=localhost;user id=root;password=root;port=3306;database=parkinglot_db");

        public void OpenConnection()
        {
            try
            {
                connection.Open();
                Console.WriteLine("Connection to database established.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Error connecting to database: " + ex.Message);
            }
        }

        public void CloseConnection()
        {
            try
            {
                connection.Close();
                Console.WriteLine("Connection to database closed.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Error closing database connection: " + ex.Message);
            }
        }

        public MySqlConnection getConnection()
        {
            return connection;
        }
    }
}
