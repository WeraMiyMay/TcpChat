using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Server
{
    static async Task Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("Server started.");

        while (true)
        {
            var client = await server.AcceptTcpClientAsync();
            _ = HandleClient(client);
        }
    }

    static async Task HandleClient(TcpClient client)
    {
        var stream = client.GetStream();
        byte[] buffer = new byte[1024];

        while (true)
        {
            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytes == 0) break;

            string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
            Console.WriteLine(msg);
        }
    }
}