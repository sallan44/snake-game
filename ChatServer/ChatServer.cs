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
        Dictionary<string, NetworkConnection> copy;
        string? name = null;
        // handle all messages until disconnect.
        try
        {
            
            while ( true )
            {
                string message = connection.ReadLine();
                Console.WriteLine("reading" + message);

                if (name == null)
                {
                    name = message;
                    lock (_connections)
                    {
                        _connections[message] = connection;
                    }

                    continue;
                }
                lock (_connections)
                {
                    foreach (var n in _connections.Keys)
                    {
                        Console.WriteLine("sending " + message);
                        _connections[n].Send(name +": " + message );
                        
                    }
                }
            }
        }
        catch ( Exception )
        {
            if (name != null)
            {
                lock (_connections)
                {
                    _connections.Remove(name);
                    // connection.Dispose();
                }
            }

        }
    }
}