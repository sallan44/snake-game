using System.Text.Json;
using GUI.Client.Controllers;
using GUI.Client.Models;

namespace Controller_Tests;

[TestClass]
public sealed class Test1
{
    //all commented out because changed methods to private
    
    [TestMethod]
    public void TestSnakeAddedToWorld()
    {
        World world = new();
        NetworkController controller = new();
        string json =
            "{\"snake\":0,\"name\":\"Travis\",\"body\":[{\"X\":-689,\"Y\":462},{\"X\":-809,\"Y\":462}],\"dir\":{\"X\":-1,\"Y\":0},\"score\":0,\"died\":false,\"alive\":true,\"dc\":false,\"join\":false}";
        // controller.UpdateWorld(json, world);
        Assert.AreEqual(1, world.GetSnakes().Count);
    }
    
    [TestMethod]
    public void TestWallAddedToWorld()
    {
        World world = new();
        NetworkController controller = new();
        string json =
            "{\"wall\":1,\"p1\":{\"X\":-575,\"Y\":-575},\"p2\":{\"X\":-575,\"Y\":575}}";
        // controller.UpdateWorld(json, world);
        Assert.AreEqual(1, world.GetWalls().Count);
    }
    
    [TestMethod]
    public void TestPowerupAddedToWorld()
    {
        World world = new();
        NetworkController controller = new();
        string json1 =
            "{\"power\":1,\"loc\":{\"X\":486,\"Y\":54},\"died\":false}";
        // controller.UpdateWorld(json1, world);
        string json2 =
            "{\"power\":1,\"loc\":{\"X\":486,\"Y\":54},\"died\":true}";
        // controller.UpdateWorld(json2, world);
        Assert.AreEqual(1, world.GetPowerups().Count);
    }
}