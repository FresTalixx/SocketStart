using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.WriteLine("Server");



int port = 5000;

Socket serverSocket = new Socket(
    AddressFamily.InterNetwork,  // IPv4
    SocketType.Stream,
    ProtocolType.Tcp
    );

/*
 * Мережеві інтерфейси - це фізичні або віртуальні пристрої, які забезпечують підключення комп'ютера до мережі. Вони можуть бути Ethernet-картами, Wi-Fi адаптерами, Bluetooth адаптерами та іншими пристроями, які дозволяють комп'ютеру обмінюватися даними з іншими пристроями в мережі.
 * 
 * 
 */
//var myIpAddress = "192.168.1.141";
//var loopbackIpAddress = "127.0.0.1";

IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, port);

serverSocket.Bind(localEndPoint);

serverSocket.Listen(10);

while (true)
{
    Socket clientSocket = serverSocket.Accept();
    Console.WriteLine($"Client connected: {clientSocket.RemoteEndPoint}");
    Console.WriteLine("Local endpoint: " + clientSocket.LocalEndPoint);

    var isRunning = true;
    while (isRunning)
    {

        // приймемо від клієнта дані
        var buffer = new byte[1024];
        int bytesRead = clientSocket.Receive(buffer);
        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Console.WriteLine($"Received from client: {message}");


        // відправимо клієнту PONG
        var messageToClient = string.Empty;
        if (message == "PING")
        {
            messageToClient = "PONG";
        }
        else if (message == "DATETIME")
        {
            messageToClient = DateTime.Now.ToString();
        }
        else if (message == "RANDOM")
        {
            messageToClient = new Random().Next(0, 1000).ToString();
        }
        else if (message == "UPTIME")
        {
            messageToClient = (DateTime.Now - Process.GetCurrentProcess().StartTime).ToString();
        }
        else if (message == "EXIT")
        {
            messageToClient = "Goodbye!";
            isRunning = false;
        }
        else
        {
            messageToClient = "Unknown command";
        }

        byte[] messageBytes = Encoding.UTF8.GetBytes(messageToClient);
        clientSocket.Send(messageBytes);
    }
    clientSocket.Close();
    Console.WriteLine("Client disconnected");

}


