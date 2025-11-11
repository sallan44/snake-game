namespace GUI.Client.Models;

/// <summary>
/// Public class representing a Powerup object in a snake game.
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class Powerup
{
    /// <summary>
    ///     An int representing the powerup's unique ID
    /// </summary>
    public int power { get; set; }
    /// <summary>
    ///     A Point2D representing the location of the powerup
    /// </summary>
    public Point2D loc { get; set; }
    /// <summary>
    ///    A bool indicating if the powerup "died" (was collected by a player)
    ///     on this frame. The server will send the dead powerups only once 
    /// </summary>
    public bool died  { get; set; }

    /// <summary>
    ///     Default constructor used for JSON libraries
    /// </summary>
    public Powerup()
    {
        
    }
}