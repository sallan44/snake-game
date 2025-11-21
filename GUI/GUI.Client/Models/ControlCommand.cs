using System.Text.Json.Serialization;

namespace GUI.Client.Models;

/// <summary>
/// Public class representing how the client will tell the server what it wants to do (what direction it wants to move).
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class ControlCommand
{
    /// <summary>
    ///     A string representing whether the player wants to move or not, and the desired
    ///     direction. Possible values are: "none", "up", "left", "down", "right".
    /// </summary>
    [JsonInclude]
    public string moving;

    /// <summary>
    ///     Constructor to instantiate a ControlCommand with a direction
    /// </summary>
    public ControlCommand(string moving)
    {
        this.moving = moving;
    }

    /// <summary>
    ///     Default Constructor to handle JSON use.
    /// </summary>
    public ControlCommand()
    {
        
    }
    
    
}
