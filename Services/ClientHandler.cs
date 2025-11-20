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

        try
        {
            while (_client.Connected)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                if (bytesRead == 0)
                {
                    // Cliente cerró la conexión
                    break;
                }

                string matricula = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                Console.WriteLine($"Matrícula recibida: {matricula}");

                var alumno = await _db.BuscarAlumnoPorMatriculaAsync(matricula);

                string respuesta;

                if (alumno is null)
                {
                    respuesta = "NO_ENCONTRADO";
                    Console.WriteLine("Alumno no encontrado en la base de datos.");
                }
                else
                {
                    var (nombre, duracion) = alumno.Value;
                    Console.WriteLine($"Alumno encontrado: Nombre = {nombre}, Duración = {duracion}");
                    respuesta = $"OK:{nombre}|{duracion}";
                }

                byte[] responseBytes = Encoding.UTF8.GetBytes(respuesta);
                await stream.WriteAsync(responseBytes);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error con el cliente: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Cliente desconectado");
            Dispose();
        }
    }

    public void Dispose()
    {
        _client?.Close();
        _client?.Dispose();
    }
}
