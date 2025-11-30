using MySql.Data.MySqlClient;

namespace WebServer;

public class WebServer
{
    /// <summary>
    /// The connection string.
    /// Your uID login name serves as both your database name and your uid
    /// </summary>
    private const string ConnectionString = "server=atr.eng.utah.edu;" +
                                            "database=u1449445;" +
                                            "uid=u1449445;" +
                                            "password=DBPassword44";


    /// <summary>
    ///  Test several connections and print the output to the console
    /// </summary>
    public static void Main()
    {
        AllPatrons();
        Console.WriteLine();

        AllPhones();
        Console.WriteLine();

        PatronsPhones();
        Console.ReadLine();
    }


    private static void AllPatrons()
    {
        // Connect to the DB
        using (MySqlConnection conn = new MySqlConnection(ConnectionString))
        {
            try
            {
                // Open a connection
                conn.Open();

                // Create a command
                MySqlCommand command = conn.CreateCommand();
                command.CommandText = "select CardNum, Name from Patrons";

                // Execute the command and cycle through the DataReader object
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["CardNum"] + " " + reader["Name"]);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }


    private static void AllPhones()
    {
        // Connect to the DB
        using (MySqlConnection conn = new MySqlConnection(ConnectionString))
        {
            try
            {
                // Open a connection
                conn.Open();

                // Create a command
                MySqlCommand command = conn.CreateCommand();
                command.CommandText = "select CardNum, Phone from Phones";

                // Execute the command and cycle through the DataReader object
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["CardNum"] + " " + reader["Phone"]);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }


    private static void PatronsPhones()
    {
        // Connect to the DB
        using (MySqlConnection conn = new MySqlConnection(ConnectionString))
        {
            try
            {
                // Open a connection
                conn.Open();

                // Create a command
                MySqlCommand command = conn.CreateCommand();
                command.CommandText = "select Name, Phone from Patrons join Phones on Patrons.CardNum = Phones.CardNum";

                // Execute the command and cycle through the DataReader object
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["Name"] + " " + reader["Phone"]);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
    
}