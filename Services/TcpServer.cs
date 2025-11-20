using System.Net;
using System.Net.Sockets;

namespace TcpServerDemo.Services;

public class TcpServer
{
    private readonly int _port;
    private TcpListener? _listener;

    public TcpServer(int port)
    {
        _port = port;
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

            _ = HandleClientAsync(client); // Ejecuta en segundo plano
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using var handler = new ClientHandler(client);
        await handler.ProcessAsync();
        Console.WriteLine("Cliente desconectado");
    }
}
