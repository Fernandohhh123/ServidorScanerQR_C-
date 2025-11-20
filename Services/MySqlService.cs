using MySql.Data.MySqlClient;

namespace TcpServerDemo.Services;

public class MySqlService
{
    private readonly string _connectionString;

    public MySqlService(string connectionString)
    {
        // Solo asigna la cadena de conexión
        _connectionString = connectionString;
    }

    // Devuelve una tupla con nombre y duracion
    public async Task<(string nombre, string duracion)?> BuscarAlumnoPorMatriculaAsync(string matricula)
    {
        using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        string query = "SELECT nombre, duracion FROM alumnos WHERE matricula = @matricula LIMIT 1";

        using var cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@matricula", matricula);

        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            string nombre = reader["nombre"]?.ToString() ?? "";
            string duracion = reader["duracion"]?.ToString() ?? "";
            return (nombre, duracion);
        }

        return null;
    }
}
