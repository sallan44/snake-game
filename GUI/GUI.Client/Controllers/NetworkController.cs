using System.Diagnostics.Tracing;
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

    /// <summary>
    ///     Whether the network connection is connected or not
    /// </summary>
    public bool IsConnected { get; private set; }

    /// <summary>
    ///     
    /// </summary>
    /// <param name="message"></param>
    /// <param name="world"></param>
    public void UpdateWorld(string message, World world)
    {
        try
        {
            JsonDocument doc = JsonDocument.Parse(message);
            JsonElement root = doc.RootElement;
            string model = root.EnumerateObject().First().Name;
            switch (model)
            {
                case "snake":
                    Snake? snake = JsonSerializer.Deserialize<Snake>(message);
                    world.ReplaceSnake(snake);
                    break;
                case "wall":
                    Wall? wall = JsonSerializer.Deserialize<Wall>(message);
                    world.ReplaceWall(wall);
                    break;
                case "power":
                    Powerup? powerup = JsonSerializer.Deserialize<Powerup>(message);
                    world.ReplacePowerup(powerup);
                    break;
            }
        }
        catch (Exception)
        {
            
        }

    }

    
    public void HandleNetwork(string name, string host, int port, World world)
    {
        NetworkConnection network = new NetworkConnection();
            
        network.Connect( host, port);
        
        IsConnected = true;
        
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
            catch
            {
                // add anything needed here to handle a disconnection from the server
            }
        }
    }
}