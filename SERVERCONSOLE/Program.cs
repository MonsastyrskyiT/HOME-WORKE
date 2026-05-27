using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SERVERCONSOLE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using UdpClient udp = new UdpClient();

            udp.EnableBroadcast = true;

            IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, 1234);
            while (true)
            {
                Console.Write("Enter a message for all clients: ");
                string message = Console.ReadLine();
                byte[] data = Encoding.UTF8.GetBytes(message);
                udp.Send(data, data.Length, endPoint);
            }
        }
    }
}
