namespace GUI.Client.Models;

/// <summary>
/// Public class representing a Wall object in a snake game.
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class Wall
{
    /// <summary>
    ///     An int representing the wall's unique ID
    /// </summary>
    public int wall {get; set;}
    /// <summary>
    ///     A Point2D representing one endpoint of the wall
    /// </summary>
    public Point2D p1 {get; set;}
    /// <summary>
    ///     A Point2D representing the other endpoint of the wall
    /// </summary>
    public Point2D p2 {get; set;}

    /// <summary>
    ///     Default constructor used for JSON libraries
    /// </summary>
    public Wall()
    {
        
    }
}