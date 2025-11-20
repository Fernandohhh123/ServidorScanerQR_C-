using System;
using System.Text;
using System.Net.Sockets;

namespace TcpServerDemo.Services;

public class ClientHandler : IDisposable
{
    private readonly TcpClient _client;
    private readonly MySqlService _db;

    public ClientHandler(TcpClient client, MySqlService db)
    {
        _client = client;
        _db = db;
    }

    public async Task ProcessAsync()
    {
        var stream = _client.GetStream();
        byte[] buffer = new byte[1024];

        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        if (bytesRead > 0)
        {
            string matricula = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
            Console.WriteLine($"Matrícula recibida: {matricula}");

            // Buscar alumno en la base de datos
            var alumno = await _db.BuscarAlumnoPorMatriculaAsync(matricula);

            string respuesta;

            if (alumno is null)
            {
                respuesta = "NO_ENCONTRADO\n";
            }
            else
            {
                var (nombre, duracion) = alumno.Value;
                respuesta = $"{nombre}, {matricula}, {duracion}\n";
            }

            // Mostrar en la consola exactamente lo que se enviará al cliente
            Console.WriteLine($"Enviando al cliente: {respuesta.TrimEnd()}");

            byte[] responseBytes = Encoding.UTF8.GetBytes(respuesta);
            await stream.WriteAsync(responseBytes);
        }
    }

    public void Dispose()
    {
        _client.Close();
    }
}
