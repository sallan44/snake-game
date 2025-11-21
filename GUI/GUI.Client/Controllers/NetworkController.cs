using System.Text.Json;
using GUI.Client.Models;

namespace GUI.Client.Controllers;

/// <summary>
///     Controller class used to connect world model and view for Snake game.
///     Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class NetworkController
{
    // Connect to server and print what comes in.
    // Parse setup info (ID, world size, walls).
    // Deserialize JSON for snakes and powerups.
    // Update the model and log the current state.
    // Once data flow is stable, hook it to the GUI so it draws the model.
    // Then, add keyboard controls to send movement commands.

    private readonly NetworkConnection network = new();

    /// <summary>
    ///     Runs its own thread to connect and retrieve messages from the server and update world model in
    ///     the process. Also sets the user id of the snake, and world size before retrieving anything.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="host">The host for the network to connect to</param>
    /// <param name="port">The prot for the network to connect to</param>
    /// <param name="world">The world model to update after recieving messages</param>
    public void HandleNetwork(string name, string host, int port, World world)
    {
        // network = new NetworkConnection();
        
        network.Connect( host, port);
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
            catch (Exception e)
            {
                Console.WriteLine(e);
                // add anything needed here to handle a disconnection from the server
            }
        }
        network.Disconnect();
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
                Snake? snake = JsonSerializer.Deserialize<Snake>(message);
                // string color = world.GetSnakeColor(snake.snake);
                // snake.color = color;
                if (snake.dc)
                {
                    world.RemoveSnake(snake);
                }
                else world.ReplaceSnake(snake);
                //make sure to remove snakes for world, also color issue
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
        catch (Exception)
        {
            
        }

    }
}