namespace WebServerDemo;
using Networking;
public static class WebServer
{
    private const string httpOkHeader = "HTTP/1.1 200 OK\r\n" +
                                        "Connection: close\r\n" +
                                        "Content-Type: text/html; " +
                                        "charset=UTF-8\r\n\r\n";
    private const string httpBadHeader = "HTTP/1.1 404 Not Found\r\nConnection: close\r\nContent-Type: text/html; charset=UTF-8\r\n\r\n";
    static void Main()
    {
        Console.WriteLine("Starting web server...");
// PS8: Listens for connections on port 80, runs a delegate when connectedServer.StartServer(HandleHttpConnection, 80);
        Console.Read(); // prevent main from returning
    }
    private static void HandleHttpConnection(NetworkConnection client)
    {
        Console.WriteLine("A client connected");
        string message = client.ReadLine();
        Console.WriteLine(message);
        if (message.Contains("GET / "))
        {
            string response = httpOkHeader;
            response += "<h2>HI THERE</h2>";
            client.Send(response);
            client.Disconnect();
        }
        else if (message.Contains("GET /Games "))
        {
            string response = httpOkHeader;
// We might want to make a table
            response += "<table>";
// Now I need to connect to the database
// New SQLConnection
// Connect
// Need a SQL command
// command.CommandText = "SELECT * FROM Games;"
// using (SQLReader reader... execute)
// while(reader.Read()) {
// Add some information to my response based on this
// particular row
// <tr>
// <td>reader["ID"]</td> + <td>reader["StartTime"]</td>
// </tr>
// }
// </table>
// this is the end of my response
            client.Send(response);
            client.Disconnect();
        }
        else
        {
            string response = httpBadHeader;
            response += "that is a bad webpage";
            client.Send(response);
            client.Disconnect();
        }
// Read what they were sending
// Respond with the appropriate header + webpage for their request
    }
}