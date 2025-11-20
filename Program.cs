using TcpServerDemo.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

const int puerto = 50000;

// Cadena de conexión a MySQL en el host
string connectionString =
    "Server=127.0.0.1;Database=scannerQR;User ID=sistemas;Password=U3cat3p3c;";

// Inicializa el servicio de MySQL
var db = new MySqlService(connectionString);

// Inicializa el servidor TCP
var server = new TcpServer(puerto, db);

Console.WriteLine("Iniciando servidor.\nPresiona Ctrl+C para salir.");

// Control de cancelación al presionar Ctrl+C
var cts = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

// Inicia el servidor TCP de manera asíncrona
await server.StartAsync(cts.Token);
