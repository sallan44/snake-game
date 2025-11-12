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
    private Dictionary<int, Snake> snakes;
    /// <summary>
    ///     Holds all wall objects within the game
    /// </summary>
    private Dictionary<int, Wall> walls;
    /// <summary>
    ///     Holds all powerup objects within the game
    /// </summary>
    private Dictionary<int, Powerup> powerups;

    /// <summary>
    ///     Stored width of the frame
    /// </summary>
    public int Width { get; set; }
   
    /// <summary>
    ///     Stored height of the frame
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    ///     Adds given snake to dictionary holding all snakes for model to keep track of
    /// </summary>
    /// <param name="snake">The given snake to add</param>
    public void ReplaceSnake(Snake snake)
    {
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
    public void removeSnake(Snake snake)
    {
        snakes.Remove(snake.snake);
    }

    /// <summary>
    ///     Removes given wall to dictionary holding all walls for model to keep track of
    /// </summary>
    /// <param name="wall">The given wall to remove</param>
    public void removeWall(Wall wall)
    {
        walls.Remove(wall.wall);
    }

    /// <summary>
    ///     Removes given powerup to dictionary holding all powerups for model to keep track of
    /// </summary>
    /// <param name="powerup">The given powerup to remove</param>
    public void removePowerup(Powerup powerup)
    {
        powerups.Remove(powerup.power);
    }

    /// <summary>
    ///     Retreives snake from snake dictionary using specific id
    /// </summary>
    /// <param name="snakeId">The id for the particular snake</param>
    /// <returns>snake from snake dictionary using specific id</returns>
    public Snake getSnake(int  snakeId)
    {
        return snakes[snakeId];
    }
}