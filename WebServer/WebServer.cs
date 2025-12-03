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
                                        "charset=UTF-8\r\n\r\n" +
                                        "Content-Length: 89";
    private const string httpBadHeader = "HTTP/1.1 404 Not Found\r\nConnection: close\r\nContent-Type: text/html; charset=UTF-8\r\n\r\n";
    
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    [System.Runtime.Versioning.SupportedOSPlatform("linux")]
    [System.Runtime.Versioning.SupportedOSPlatform("macos")]
    static void Main()
    {
        Server.StartServer(HandleHttpConnection, 80);
        Console.Read();
    }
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
        else if (message.Contains("GET /games "))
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
                    command.ExecuteNonQuery();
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
            //may not need this because of content length (89)
            client.Disconnect();
        }
        else if (message.Contains("GET /games?gid={}"))
            //need a way to access game id clicked
        {
            string response = httpOkHeader;
            response += "<html>\n  " +
                        "   <h3>Stats for Game 9</h3>\n  " +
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
                    command.CommandText = "Select * from Players where `Game ID` = {};";
                    MySqlDataReader reader = command.ExecuteReader();
                    //need a way to access game id clicked
                    command.ExecuteNonQuery();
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
            //may not need this because of content length (89)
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