namespace GUI.Client.Models;

/// <summary>
/// Public class that keeps track of entire World model in a snake game.
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public static class World
{
    /// <summary>
    ///     Holds all snake objects within the game
    /// </summary>
    private static readonly Dictionary<int, Snake> snakes = new();
    /// <summary>
    ///     Holds all wall objects within the game
    /// </summary>
    private static readonly Dictionary<int, Wall> walls = new();
    /// <summary>
    ///     Holds all powerup objects within the game
    /// </summary>
    private static readonly Dictionary<int, Powerup> powerups = new();

    /// <summary>
    ///     The id number of the snake the user is connected to
    /// </summary>
    public static int UserId
    {
        get;
        set;
    }

    /// <summary>
    ///     Stored width of the frame
    /// </summary>
    public static int Width { get; set; } = 1000;

    /// <summary>
    ///     Stored height of the frame
    /// </summary>
    public static int Height { get; set; } = 1000;

    /// <summary>
    ///     Retrieves the snake dictionary
    /// </summary>
    /// <returns>Dictionary holding the snakes</returns>
    public static Dictionary<int, Snake> GetSnakes()
    {
        return snakes;
    }
    
    /// <summary>
    ///     Retrieves the wall dictionary
    /// </summary>
    /// <returns>Dictionary holding the walls</returns>
    public static Dictionary<int, Wall> GetWalls()
    {
        return walls;
    }
    
    /// <summary>
    ///     Retrieves the powerup dictionary
    /// </summary>
    /// <returns>Dictionary holding the powerups</returns>
    public static Dictionary<int, Powerup> GetPowerups()
    {
        return powerups;
    }

    /// <summary>
    ///     Adds given snake to dictionary holding all snakes for model to keep track of
    /// </summary>
    /// <param name="snake">The given snake to add</param>
    public static void ReplaceSnake(Snake snake)
    {
        snakes[snake.snake] = snake;
    }

    /// <summary>
    ///     Adds given wall to dictionary holding all walls for model to keep track of
    /// </summary>
    /// <param name="wall">The given wall to add</param>
    public static void ReplaceWall(Wall wall)
    {
        walls[wall.wall] = wall;
    }

    /// <summary>
    ///     Adds given powerup to dictionary holding all powerups for model to keep track of
    /// </summary>
    /// <param name="powerup">The given powerup to add</param>
    public static void ReplacePowerup(Powerup powerup)
    {
        powerups[powerup.power] =  powerup;
    }

    /// <summary>
    ///     Removes given snake to dictionary holding all snakes for model to keep track of
    /// </summary>
    /// <param name="snake">The given snake to remove</param>
    public static void RemoveSnake(Snake snake)
    {
        snakes.Remove(snake.snake);
    }

    /// <summary>
    ///     Removes given wall to dictionary holding all walls for model to keep track of
    /// </summary>
    /// <param name="wall">The given wall to remove</param>
    public static void RemoveWall(Wall wall)
    {
        walls.Remove(wall.wall);
    }

    /// <summary>
    ///     Removes given powerup to dictionary holding all powerups for model to keep track of
    /// </summary>
    /// <param name="powerup">The given powerup to remove</param>
    public static void RemovePowerup(Powerup powerup)
    {
        powerups.Remove(powerup.power);
    }
    

    /// <summary>
    ///     Retreives snake from snake dictionary using specific id
    /// </summary>
    /// <param name="snakeId">The id for the particular snake</param>
    /// <returns>snake from snake dictionary using specific id</returns>
    public static Snake GetUserSnake()
    {
        return snakes[UserId];
    }
}