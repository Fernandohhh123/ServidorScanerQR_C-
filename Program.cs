using TcpServerDemo.Services;

const int puerto = 50000;

var server = new TcpServer(puerto);

Console.WriteLine("Iniciando servidor.");
Console.Writeline("CTL + C para cerrar");

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

await server.StartAsync(cts.Token);
