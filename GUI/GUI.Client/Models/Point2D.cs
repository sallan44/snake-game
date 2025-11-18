using System.Text.Json.Serialization;

namespace GUI.Client.Models;

/// <summary>
/// Public class representing two points for a grid system in a snake game.
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class Point2D
{
    /// <summary>
    ///     The X coordinate of the point
    /// </summary>
    [JsonInclude]
    public int X { get; set; }
    /// <summary>
    ///     The Y coordinate of the point
    /// </summary>
    [JsonInclude]
    public int Y { get; set; }

    /// <summary>
    ///     Default constructor used for JSON libraries
    /// </summary>
    public Point2D()
    {
        
    }
    
}