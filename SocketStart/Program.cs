using System.Net;
using System.Net.Sockets;
using System.Text;

Console.WriteLine("Client");


var port = 5000; // Порт, на якому сервер слухає з'єднання
var ipAddress = "192.168.56.1"; // IP-адреса сервера


Socket clientSocket = new Socket(
    AddressFamily.InterNetwork,  // IPv4
    SocketType.Stream,
    ProtocolType.Tcp
    );

var remoteEndPoint = new IPEndPoint(IPAddress.Parse(ipAddress), port);


clientSocket.Connect(remoteEndPoint);

Console.WriteLine($"Connected to server: {clientSocket.RemoteEndPoint}");
Console.WriteLine("Local endpoint: " + clientSocket.LocalEndPoint);

var isRunning = true;
while (isRunning)
{
    // client відправить PING серверу
    var message = Console.ReadLine()!;
    byte[] messageBytes = Encoding.UTF8.GetBytes(message);
    clientSocket.Send(messageBytes);


    // приймаємо дані від сервера 

    byte[] buffer = new byte[1024];
    int bytesRead = clientSocket.Receive(buffer);
    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
    Console.WriteLine($"Received from server: {response}");

    if (response == "EXIT")
    {
        Console.WriteLine("Exiting...");
        clientSocket.Close();
        isRunning = false;
    }
}

