using System.Text.Json;
using System.Text.Json.Serialization;

namespace GUI.Client.Models;

/// <summary>
/// Public class representing a Snake object in a snake game.
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class Snake
{
    private int _snake = 0;
    private string _name = string.Empty;
    private List<Point2D> _body =  new List<Point2D>();
    private Point2D _dir =  new Point2D();
    private int _score = 0;
    private bool _died = false;
    private bool _alive = false;
    private bool _dc = false;
    private bool _join = false;

    public Snake()
    {
        
    }
    
    public Snake(string json)
    {
        Snake snake = JsonSerializer.Deserialize<Snake>(json);
        this._alive = snake._alive;
    }
}