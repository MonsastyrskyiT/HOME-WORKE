using System.Net;
using System.Net.Sockets;
using System.Text;

namespace serverWinFroms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnsend_Click(object sender, EventArgs e)
        {
            using UdpClient udp = new UdpClient();

            udp.EnableBroadcast = true;

            IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, 1234);

            string message = txtSend.Text;
            byte[] data = Encoding.UTF8.GetBytes(message);
            udp.Send(data, data.Length, endPoint);
        }
    }
}
