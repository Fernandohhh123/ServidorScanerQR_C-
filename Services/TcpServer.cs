namespace TcpServerDemo.Services;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;



public class TcpServer
{
    private readonly int _port;
    private readonly MySqlService _db;
    private TcpListener? _listener;

    public TcpServer(int port, MySqlService db)
    {
        _port = port;
        _db = db;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _listener = new TcpListener(IPAddress.Any, _port);
        _listener.Start();

        Console.WriteLine($"Servidor TCP escuchando en el puerto {_port}");

        while (!cancellationToken.IsCancellationRequested)
        {
            var client = await _listener.AcceptTcpClientAsync(cancellationToken);
            Console.WriteLine("Cliente conectado");

            _ = HandleClientAsync(client);
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using var handler = new ClientHandler(client, _db);
        await handler.ProcessAsync();
        Console.WriteLine("Cliente desconectado");
    }
}
