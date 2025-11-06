// <copyright file="ChatServer.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>

using Networking;

// ReSharper disable once CheckNamespace
namespace Chatting;

/// <summary>
///   A simple ChatServer that handles clients separately and replies with a static message.
/// </summary>
public abstract class ChatServer
{
    
    private static readonly Dictionary<string,NetworkConnection> _connections = new();
    
    /// <summary>
    ///   The main program.
    /// </summary>
    private static void Main( string[] _ )
    {
        Server.StartServer( HandleConnect, 11_000 );
        Console.Read(); // don't stop the program.
    }

    /// <summary>
    ///   <pre>
    ///     When a new connection is established, enter a loop that receives from and
    ///     replies to a client.
    ///   </pre>
    /// </summary>
    ///
    private static void HandleConnect( NetworkConnection connection )
    {
        string? name = null;
        // handle all messages until disconnect.
        try
        {
            
            while ( true )
            {
                
                if (name == null)
                {
                    name = connection.ReadLine();
                    lock (_connections)
                    {
                        _connections.Add(name, connection);
                        foreach (KeyValuePair<string, NetworkConnection> pair in _connections)
                        {
                            pair.Value.Send(name + " connected!");
                        }
                    }
                    
                    
                }
                else
                {
                    var message = connection.ReadLine();
                    lock (_connections)
                    {
                        foreach (KeyValuePair<string, NetworkConnection> pair in _connections)
                        {
                            pair.Value.Send(name+ ": " + message);
                        }
                    }
                    
                }
                
            }
        }
        catch ( Exception )
        {
            lock (_connections)
            {
                if (name != null)
                {
                    _connections.Remove(name);
                }
                connection.Dispose();
            }
        }
    }
}