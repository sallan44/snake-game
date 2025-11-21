
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GUI.Client.Models;

/// <summary>
/// Public class representing a Snake object in a snake game.
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class Snake
{
    /// <summary>
    ///     An int representing the snake's unique ID
    /// </summary>
    public int snake {get; set;}
    /// <summary>
    ///     A string representing the player's name
    /// </summary>
    public string name {get; set;}
    /// <summary>
    ///     A List of Point2D objects representing the entire body of the snake
    /// </summary>
    public List<Point2D> body {get; set;}
    /// <summary>
    ///     A Point2D representing the snake's orientation
    /// </summary>
    public Point2D dir {get; set;}
    /// <summary>
    ///     An int representing the player's score (the number of powerups it has eaten)
    /// </summary>
    public int score {get; set;}
    /// <summary>
    ///     A bool indicating if the snake died on this frame
    /// </summary>
    public bool died {get; set;}
    /// <summary>
    ///     A bool indicating whether a snake is alive or dead
    /// </summary>
    public bool alive {get; set;}
    /// <summary>
    ///     A bool indicating if the player controlling that snake disconnected on that frame
    /// </summary>
    public bool dc {get; set;}
    /// <summary>
    ///     A bool indicating if the player joined on this frame
    /// </summary>
    public bool join {get; set;}
    
    /// <summary>
    ///     Random color string generated using a Random variable for new snake colors.
    /// </summary>
    [JsonIgnore]
    public string color = $"#{new Random().Next(0x1000000):X6}";

    /// <summary>
    ///     Default constructor used for JSON libraries
    /// </summary>
    public Snake()
    {
    }

    /// <summary>
    /// Method used to get the Point2D object that represents the head of this snake object.
    /// </summary>
    /// <returns> Point2D object that represents the head of this snake. </returns>
    public Point2D GetHead()
    {
        return body[body.Count-1];
    }
}