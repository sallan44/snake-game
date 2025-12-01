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
    
    public static void StartGame()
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
                command.CommandText = "INSERT INTO Games (Start, End) VALUES (DateTime.Now.ToString( \"yyyy-MM-dd H:mm:ss\" ), Null)";
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }


    public static void AddSnake()
    {
        string s = "INSERT INTO Players (Game ID, Player ID, Player Name, Max Score, Enter Time, Leave Time) VALUES ()";
    }


    public static void UpdateMaxScore()
    {
        string s = "update <Players> set Max Score = () where Game ID = () Player ID = ()";
    }

    public void LeaveGame()
    {
        string s = "update <Players> set Leave Time = () where Game ID = () Player ID = ()";
    }

    public void EndGame()
    {
        string s = "update <Games> set Max End = DateTime.Now.ToString( \"yyyy-MM-dd H:mm:ss\" ) where Game ID = ()";
    }
    
}