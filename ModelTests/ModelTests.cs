

using System.Text.Json;
using GUI.Client.Models;

namespace ModelTests;

[TestClass]
public sealed class Test1
{

    [TestMethod]
    public void TestDeserializeSnake()
    {
        string json =
            "{\"snake\":0,\"name\":\"Travis\",\"body\":[{\"X\":-689,\"Y\":462},{\"X\":-809,\"Y\":462}],\"dir\":{\"X\":-1,\"Y\":0},\"score\":0,\"died\":false,\"alive\":true,\"dc\":false,\"join\":false}";
        GUI.Client.Models.Snake snake = JsonSerializer.Deserialize<GUI.Client.Models.Snake>(json);
        Assert.AreEqual(0, snake.snake);
        Assert.AreEqual("Travis", snake.name);
        Assert.AreEqual(0, snake.score);
        Assert.AreEqual(false, snake.died);
        Assert.AreEqual(true, snake.alive);
        Assert.AreEqual(false, snake.dc);
        Assert.AreEqual(false, snake.join);
    }
    
    [TestMethod]
    public void TestDeserializePowerup()
    {
        string json = "{\"power\":1,\"loc\":{\"X\":486,\"Y\":54},\"died\":false}";
        GUI.Client.Models.Powerup powerup = JsonSerializer.Deserialize<GUI.Client.Models.Powerup>(json);
        Assert.AreEqual(1, powerup.power);
        Assert.AreEqual(false, powerup.died);
    }
    
    [TestMethod]
    public void TestDeserializeWall()
    {
        string json = "{\"wall\":1,\"p1\":{\"X\":-575,\"Y\":-575},\"p2\":{\"X\":-575,\"Y\":575}}";
        GUI.Client.Models.Wall wall = JsonSerializer.Deserialize<GUI.Client.Models.Wall>(json);
        Assert.AreEqual(1, wall.wall);
    }
    
    [TestMethod]
    public void TestDeserializePoint2D()
    {
        string json = "{\"X\":-689,\"Y\":462}";
        Point2D point = JsonSerializer.Deserialize<Point2D>(json);
        Assert.AreEqual(-689, point.X);
        Assert.AreEqual(462, point.Y);
    }
    
    [TestMethod]
    public void TestSerializePoint2D()
    {
        string json = "{\"X\":-689,\"Y\":462}";
        Point2D point = JsonSerializer.Deserialize<Point2D>(json);
        Assert.AreEqual(-689, point.X);
        Assert.AreEqual(462, point.Y);
    }

    [TestMethod]
    public void TestSerializeDeserializeCommand()
    {
        ControlCommand command = new ControlCommand("up");
        string json = JsonSerializer.Serialize(command);
        string expected = "{\"moving\":\"up\"}";
        Assert.AreEqual(expected, json);
    }
    
}