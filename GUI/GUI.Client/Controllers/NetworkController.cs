using System.Text.Json;
using GUI.Client.Models;
using MySql.Data.MySqlClient;

namespace GUI.Client.Controllers;

/// <summary>
///     Controller class used to connect world model and view for Snake game.
///     Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class NetworkController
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
    ///     The network connection used to speak with server
    /// </summary>
    private readonly NetworkConnection network = new();

    /// <summary>
    ///     Runs its own thread to connect and retrieve messages from the server and update world model in
    ///     the process. Also sets the user id of the snake, and world size before retrieving anything.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="host">The host for the network to connect to</param>
    /// <param name="port">The prot for the network to connect to</param>
    /// <param name="world">The world model to update after receiving messages</param>
    /// /// <param name="showError">A bool regarding gto show a connection error on the GUI</param>
    public bool HandleNetwork(string name, string host, int port, World world)
    {

        try
        {
            network.Connect(host, port);
            string command =
                "INSERT INTO Games (`Start`, `End`) VALUES (@date, Null);";
            SendSQLCommand(command);
        }
        catch
        {
            return true;
        }
            
        network.Send(name);
        
        string snakeID = network.ReadLine();
        world.UserId = int.Parse(snakeID);
        string worldSize = network.ReadLine();
        int worldSizeAsInt = int.Parse(worldSize);
        world.Width = worldSizeAsInt;
        world.Height = worldSizeAsInt;
                
        while ( network.IsConnected )
        {
                    
            try
            {
                string message = network.ReadLine();
                lock (world)
                {
                    UpdateWorld(message, world);
                }
                        
                // Since we are changing the UI from another thread, we need to 
                // use the dispatcher for StateHasChanged
            }
            catch (Exception)
            {
                // add anything needed here to handle a disconnection from the server
                // network.Disconnect();
                return false;
            }
        }
        // network.Disconnect();
        return false;
    }
    
    /// <summary>
    ///     Creates a ControlCommand object, serializes it, and sends it to the server when taking in inputs form the user.
    /// </summary>
    /// <param name="input">The input received from the user when clicking a letter</param>
    public void HandleUserInput(string input)
    {
        
        switch (input)
        {
            case "w":
                network.Send(JsonSerializer.Serialize(new ControlCommand("up")));
                break;
            case "a":
                network.Send(JsonSerializer.Serialize(new ControlCommand("left"))); 
                break;
            case "s":
                network.Send(JsonSerializer.Serialize(new ControlCommand("down")));
                break;
            case "d":
                network.Send(JsonSerializer.Serialize(new ControlCommand("right"))); 
                break;
            default:
                network.Send(JsonSerializer.Serialize(new ControlCommand("none")));
                break;
        }
    }

    /// <summary>
    ///     Easy way of accessing whether the network connection is connected
    /// </summary>
    /// <returns>A bool regarding whether the network connection is connected to the server</returns>
    public bool IsConnected()
    {
        return network.IsConnected;
    }

    /// <summary>
    ///     Sets IsConnected to false so that HandleNetwork can safely disconnect from the server as well.
    /// </summary>
    public void DisconnectFromServer()
    {
        network.Disconnect();
        //don't know if this should leave game or end it
        // string command = 
        //     "update Games set `End` = @date where `ID` = last_insert_id();";
        // string command = 
        //     "update Players set `Leave Time` = @date where `Game ID` = last_insert_id() and `Player ID` = " + ";";
        // SendSQLCommand(command);
    }
    
    /// <summary>
    ///     Helper method used to decide what kind of model to deserialize messages from the server
    ///     into and add to the world model.
    /// </summary>
    /// <param name="message">The json string to deserialize</param>
    /// <param name="world">the world model to update</param>
    private void UpdateWorld(string message, World world)
    {
        try
        {
            if (message.StartsWith("{\"snake\":"))
            {
                //update max score, adding new snake (join), leave time (dc) all right here
                Snake? snake = JsonSerializer.Deserialize<Snake>(message);
                if (snake.join)
                {
                    string command =
                        "INSERT INTO Players (`Game ID`, `Player ID`, `Player Name`, `Max Score`, `Enter Time`, `Leave Time`) VALUES (last_insert_id(), " + snake.snake + ", '" + snake.name +"', 0, @date, Null);";
                    SendSQLCommand(command);
                }
                if (snake.dc)
                {
                    //remove AI clients (doesn't work yet)
                    string command1 = 
                        "update Players set `Leave Time` = @date where `Game ID` = last_insert_id(), `Player ID` = " + snake.snake + ";";
                    SendSQLCommand(command1);
                    world.RemoveSnake(snake);
                    if (world.GetSnakes().Count == 0)
                    {
                        string command2 =
                            "update Games set `End` = @date where `ID` = last_insert_id();";
                        SendSQLCommand(command2);
                    }
                }
                else
                {
                    world.ReplaceSnake(snake);
                    //max score here most likely
                    // string command =
                    //     "update Players set `Max Score` = " + snake.maxScore + "where `Game ID` = select last_insert_id() and `Player ID` = " + snake.snake +";";
                    // SendSQLCommand(command);
                }
            } else if (message.StartsWith("{\"wall\":"))
            {
                Wall? wall = JsonSerializer.Deserialize<Wall>(message);
                world.ReplaceWall(wall);
            } else if (message.StartsWith("{\"power\":"))
            {
                Powerup? powerup = JsonSerializer.Deserialize<Powerup>(message);
                world.ReplacePowerup(powerup);
            }
        }
        catch
        {
            
        }

    }
    
    /// <summary>
    ///     Helper method used for sending SQL commands swiftly without reusing code.
    /// </summary>
    /// <param name="action">Specific string to send to MYSQL database</param>
    public void SendSQLCommand(string action)
    {
        using (MySqlConnection conn = new MySqlConnection(ConnectionString))
        {
            try
            {
                conn.Open();
                
                MySqlCommand command = conn.CreateCommand();
                command.CommandText = action;
                command.Parameters.AddWithValue("@date", DateTime.Now.ToString( "yyyy-MM-dd H:mm:ss"));
                command.ExecuteNonQuery();
            }
            catch
            {
                
            }
        }
    }
}