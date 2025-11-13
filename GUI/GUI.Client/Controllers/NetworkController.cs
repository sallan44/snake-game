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
    
}