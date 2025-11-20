using TcpServerDemo.Services;

const int puerto = 50000;

// Cadena de conexión a MySQL en el host desde Docker
string connectionString =
    "Server=host.docker.internal;Database=scannerQR;User ID=sistemas;Password=U3cat3p3c;";

var db = new MySqlService(connectionString);
var server = new TcpServer(puerto, db);

Console.WriteLine("Iniciando servidor.\nPresiona Ctrl+C para salir.");

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

await server.StartAsync(cts.Token);
