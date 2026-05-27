using System.Net;
using System.Net.Sockets;

namespace consoleclient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int port = 1234;

            using var udpClient = new UdpClient(port);
            IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, port);

            while (true)
            {
                byte[] bufer = udpClient.Receive(ref iPEndPoint);
                string message = System.Text.Encoding.UTF8.GetString(bufer);
                Console.WriteLine($"Number one has been seen: {message}");
            }
        }
    }
}
