using System.Net;
using System.Net.Sockets;
using System.Text;

const int puerto = 50000;

// Crea un servidor TCP que escucha en todas las interfaces (0.0.0.0) en el puerto 9000
var listener = new TcpListener(IPAddress.Any, puerto);

// Inicia el servidor
listener.Start();
Console.WriteLine("Servidor TCP escuchando en el puerto " + puerto);


Console.WriteLine("Cerrar con CTL+C");




// Bucle infinito: el servidor nunca se detiene
while (true)
{
    // Espera a que un cliente se conecte (bloqueante)
    var client = listener.AcceptTcpClient();
    Console.WriteLine("Cliente conectado");

    // Obtiene el canal de comunicación con el cliente
    var stream = client.GetStream();

    // Buffer para recibir datos
    byte[] buffer = new byte[1024];

    // Lee los bytes enviados por el cliente
    int read = stream.Read(buffer, 0, buffer.Length);

    // Convierte los bytes a texto (UTF-8)
    string text = Encoding.UTF8.GetString(buffer, 0, read);

    // Muestra el texto recibido
    Console.WriteLine("Recibido: " + text);

    // Cierra la conexión con el cliente
    client.Close();
    Console.WriteLine("Cliente desconectado");
}
