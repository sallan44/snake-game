using GUI.Client.Controllers;

namespace GUI.Client.Models;

/// <summary>
/// Public class that keeps track of entire World model in a snake game.
/// Designed and written by Sam Allan and Winston Rogers.
/// </summary>
public class World
{
    /// <summary>
    ///     Holds all snake objects within the game
    /// </summary>
    private readonly Dictionary<int, Snake> snakes = new();
    /// <summary>
    ///     Holds all wall objects within the game
    /// </summary>
    private readonly Dictionary<int, Wall> walls = new();
    /// <summary>
    ///     Holds all powerup objects within the game
    /// </summary>
    private readonly Dictionary<int, Powerup> powerups = new();

    /// <summary>
    ///     The id number of the snake the user is connected to
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    ///     Stored width of the frame
    /// </summary>
    public int Width { get; set; } = 1000;

    /// <summary>
    ///     Stored height of the frame
    /// </summary>
    public int Height { get; set; } = 1000;
    
    /// <summary>
    ///     Constructor used for creating a copy of a world object.
    /// </summary>
    /// <param name="world">The world to copy into he object</param>
    public World(World world)
    {
        snakes = world.snakes;
        walls = world.walls;
        powerups = world.powerups;
        UserId=world.UserId;
        Width = world.Width;
        Height = world.Height;
    }

    /// <summary>
    ///     Constructor used for instantiating new world model with no preset variables.
    /// </summary>
    public World()
    {
        
    }

    /// <summary>
    ///     Retrieves the snake dictionary
    /// </summary>
    /// <returns>Dictionary holding the snakes</returns>
    public Dictionary<int, Snake> GetSnakes()
    {
        return snakes;
    }
    
    /// <summary>
    ///     Retrieves the wall dictionary
    /// </summary>
    /// <returns>Dictionary holding the walls</returns>
    public Dictionary<int, Wall> GetWalls()
    {
        return walls;
    }
    
    /// <summary>
    ///     Retrieves the powerup dictionary
    /// </summary>
    /// <returns>Dictionary holding the powerups</returns>
    public Dictionary<int, Powerup> GetPowerups()
    {
        return powerups;
    }

   /// <summary>
   ///  Adds given snake to dictionary holding all snakes for model to keep track of. Also updates max score
   ///  if necessary for the score database.
   /// </summary>
   /// <param name="snake">The given snake to add</param>
   /// <returns>The snake that now has updated values</returns>
    public void ReplaceSnake(Snake snake)
    {
        if (snakes.ContainsKey(snake.snake))
        {
            Snake previousSnake = snakes[snake.snake];
            if (snake.score > previousSnake.maxScore)
            {
                snake.maxScore = snake.score;
                string command =
                    "update Players set `Max Score` = " + snake.maxScore +
                    " where `Game ID` = last_insert_id() AND `Player ID` = " + snake.snake + ";";
                NetworkController.SendSQLCommand(command);
            }
            else snake.maxScore = previousSnake.maxScore;
        }

        snakes[snake.snake] = snake;
    }

    /// <summary>
    ///     Adds given wall to dictionary holding all walls for model to keep track of
    /// </summary>
    /// <param name="wall">The given wall to add</param>
    public void ReplaceWall(Wall wall)
    {
        walls[wall.wall] = wall;
    }

    /// <summary>
    ///     Adds given powerup to dictionary holding all powerups for model to keep track of
    /// </summary>
    /// <param name="powerup">The given powerup to add</param>
    public void ReplacePowerup(Powerup powerup)
    {
        powerups[powerup.power] =  powerup;
    }

    /// <summary>
    ///     Removes given snake to dictionary holding all snakes for model to keep track of
    /// </summary>
    /// <param name="snake">The given snake to remove</param>
    public void RemoveSnake(Snake snake)
    {
        snakes.Remove(snake.snake);
    }
    
    /// <summary>
    ///     Retreives snake from snake dictionary using specific id
    /// </summary>
    /// <returns>snake from snake dictionary using specific id</returns>
    public Snake GetUserSnake()
    {
        return snakes[UserId];
    }
}