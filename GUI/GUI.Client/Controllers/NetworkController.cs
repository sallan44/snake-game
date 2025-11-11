using System.Text.Json;
using GUI.Client.Models;

namespace GUI.Client.Controllers;

public class NetworkController
{
    // Connect to server and print what comes in.
    // Parse setup info (ID, world size, walls).
    // Deserialize JSON for snakes and powerups.
    // Update the model and log the current state.
    // Once data flow is stable, hook it to the GUI so it draws the model.
    // Then, add keyboard controls to send movement commands.

    public void UpdateWorld(string message, ref World world)
    {
        try
        {
            JsonDocument doc = JsonDocument.Parse(message);
            JsonElement root = doc.RootElement;
            string model = root.EnumerateObject().First().Name;
            if (model == "snake")
            {
                Snake snake = JsonSerializer.Deserialize<Snake>(message);
                // world.ReplaceSnake(snake);
            }
            else if (model == "wall")
            {
                Wall wall = JsonSerializer.Deserialize<Wall>(message);
                // world.ReplaceWall(wall);
            }
            else if (model == "power")
            {
                Powerup powerup = JsonSerializer.Deserialize<Powerup>(message);
                // World.ReplacePowerup(powerup);
            }
        }
        catch (Exception)
        {
            
        }

    }
    
}