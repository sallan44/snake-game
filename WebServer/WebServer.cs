using GUI.Client.Controllers;
using MySql.Data.MySqlClient;

namespace WebServer;
public static class WebServer
{
    /// <summary>
    /// The connection string.
    /// Your uID login name serves as both your database name and your uid
    /// </summary>
    private const string ConnectionString = "server=atr.eng.utah.edu;" +
                                            "database=u1449445;" +
                                            "uid=u1449445;" +
                                            "password=DBPassword44";

    private const string httpOkHeader = "HTTP/1.1 200 OK\r\n" +
                                        "Connection: close\r\n" +
                                        "Content-Type: text/html; " +
                                        "charset=UTF-8\r\n\r\n";
    
    private const string httpBadHeader = "HTTP/1.1 404 Not Found\r\nConnection: close\r\nContent-Type: text/html; charset=UTF-8\r\n\r\n";
    
    static void Main()
    {
        Server.StartServer(HandleHttpConnection, 80);
        Console.Read();
    }
    /// <summary>
    ///     Sends html to server to display on browser depending on which hyperlink is clicked. Gathers
    ///     input from database for rendering.
    /// </summary>
    /// <param name="client">The network connection being used to communicate with the socket</param>
    private static void HandleHttpConnection(NetworkConnection client)
    {
        string message = client.ReadLine();
        if (message.Contains("GET / "))
        {
            string response = httpOkHeader;
            response += "<html>\n  " +
                            "<h3>Welcome to the Snake Games Database!</h3>\n  " +
                            "<a href=\"/games\">View Games</a>\n" +
                        "</html>";
            client.Send(response);
            client.Disconnect();
        }
        else if (message.StartsWith("GET /games ") && !message.Contains("?"))
        {
            string response = httpOkHeader;
            response += "<html>\n  " +
                        "<table border=\"1\">\n    " +
                        "   <thead>\n      " +
                        "       <tr>\n        " +
                        "           <td>ID</td><td>Start</td><td>End</td>\n      " +
                        "       </tr>\n    " +
                        "   </thead>\n    " +
                        "   <tbody>\n      ";
            
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand command = conn.CreateCommand();
                    command.CommandText = "Select * from Games";
                    MySqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        response += "<tr>\n            " +
                                        " <td><a href=\"/games?gid=" + reader["ID"] + "\">" + reader["ID"] + "</a></td> " +
                                        "<td>" + reader["Start"] + "</td>\n      " +
                                        "<td>"+ reader["End"] + "</td>\n      " +
                                    "</tr>\n";
                    }
                }
                catch
                {
                }
            }
            response +=   "         </tbody>\n  " +
                          "     </table>\n" +
                          "</html>";    
            client.Send(response); 
            client.Disconnect();
        }
        else if (message.StartsWith("GET /games?gid="))
        {
            string gidPart = message.Split(' ')[1];
            string gidString = gidPart.Replace("/games?gid=", "");
            int gid = int.Parse(gidString);
            
            string response = httpOkHeader;
            response += "<html>\n  " +
                        $"   <h3>Stats for Game {gid} </h3>\n  " +
                        "      <table border=\"1\">\n    " +
                            "      <thead>\n      " +
                            "           <tr>\n        " +
                            "               <td>Player ID</td>" +
                            "               <td>Player Name</td>" +
                            "               <td>Max Score</td>" +
                            "               <td>Enter Time</td>" +
                            "               <td>Leave Time</td>\n      " +
                            "           </tr>\n    " +
                            "       </thead>\n  "+ 
                            "       <tbody>\n";
                
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand command = conn.CreateCommand();
                    command.CommandText = "Select * from Players where `Game ID` = " + gid + ";";
                    MySqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        response += "<tr>\n        " +
                                    "   <td>" + reader["Player ID"] + "</td>" +
                                    "   <td>" + reader["Player Name"] + "</td>" +
                                    "   <td>" + reader["Max Score"] + "</td>" +
                                    "   <td>"+ reader["Enter Time"] + "</td>" +
                                    "   <td>"+ reader["Leave Time"] + "</td>\n      " +
                                    " </tr>\n      ";
                    }
                }
                catch
                {
                    
                }
            }
            response += "           </tbody>\n  " +
                        "       </table>\n" +
                        "   </html>";
            client.Send(response); 
            client.Disconnect();
        }
        else
        {
            string response = httpBadHeader;
            response += "Error: Could Not Retrieve Data.";
            client.Send(response);
            client.Disconnect();
        }
    }
}