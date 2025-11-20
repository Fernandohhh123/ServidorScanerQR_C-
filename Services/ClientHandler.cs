using System.Text;
using System.Net.Sockets;

namespace TcpServerDemo.Services;

public class ClientHandler : IDisposable
{
    private readonly TcpClient _client;

    public ClientHandler(TcpClient client)
    {
        _client = client;
    }

    public async Task ProcessAsync()
    {
        var stream = _client.GetStream();
        byte[] buffer = new byte[1024];

        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        if (bytesRead > 0)
        {
            string text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"Recibido: {text}");

            // Ejemplo: responder al cliente
            string response = "Mensaje recibido";
            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            await stream.WriteAsync(responseBytes);
        }
    }

    public void Dispose()
    {
        _client.Close();
    }
}
