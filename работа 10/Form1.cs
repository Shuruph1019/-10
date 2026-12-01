using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace работа_10
{
    public partial class Form1 : Form
    {
        [DllImport("wininet.dll")]
        private static extern bool InternetGetConnectedState(out int dwfla, int dwReserved);

        [DllImport("wininet.dll")]
        private static extern bool IsNetworkAlive(out int lpdwFla);

        const int NETWORK_ALIVE_LAN = 1;
        const int NETWORK_ALIVE_WAN = 2;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UriBuilder ub = new UriBuilder(textBox1.Text);
            richTextBox1.AppendText("Схема:   " + ub.Scheme + "\n");
            richTextBox1.AppendText("Хост:   " + ub.Host + "\n");
            richTextBox1.AppendText("Порт:   " + ub.Port + "\n");
            richTextBox1.AppendText("Путь:   " + ub.Path + "\n");
            richTextBox1.AppendText("Запрос:   " + ub.Query + "\n");
            richTextBox1.AppendText("Фрагмент:   " + ub.Fragment + "\n");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UriBuilder ub = new UriBuilder();
            ub.Scheme = "http";
            ub.Host = "rusproject.narod.ru";
            ub.Path = "index.htm";
            ub.Fragment = "main";
            richTextBox1.AppendText("Собранный URI:   " + ub.Uri.AbsoluteUri + "\n");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                IPHostEntry host = Dns.GetHostEntry(textBox1.Text);
                richTextBox1.AppendText("Хост:   " + host.HostName + "\n");
                foreach (IPAddress ip in host.AddressList)
                    richTextBox1.AppendText("IP:   " + ip.ToString() + "\n");
            }
            catch (SocketException ex)
            {
                richTextBox1.AppendText("Ошибка DNS:   " + ex.Message + "\n");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("Имя машины:   " + Environment.MachineName + "\n");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            IPHostEntry host = Dns.GetHostEntry("");
            foreach (IPAddress ip in host.AddressList)
                richTextBox1.AppendText("Локальный IP:   " + ip + "\n");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Ping ping = new Ping();
            try
            {
                PingReply reply = ping.Send(textBox1.Text);
                if (reply.Status == IPStatus.Success)
                    richTextBox1.AppendText(
                        "Ping   " + reply.Address + ": OK, время " +
                        reply.RoundtripTime + " mc, TTL " + reply.Options.Ttl + "\n");
                else
                    richTextBox1.AppendText("Ping: недоступен (" + reply.Status + ")\n");
            }
            catch (PingException ex)
            {
                richTextBox1.AppendText("Ping: ошибка - " + ex.Message + "\n");
            }
        }

        private bool CheckURL(string url)
        {
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                url = "http://" + url;

            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = 5000;
                req.Method = "";
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    return resp.StatusCode == HttpStatusCode.OK;
            }
            catch
            {
                return false;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText(CheckURL(textBox1.Text)
                ? "Адрес " + textBox1.Text + " доступен.\n"
                : "Адрес " + textBox1.Text + " недоступен.\n");
        }


        private void button8_Click(object sender, EventArgs e)
        {
            int fla;
            if (InternetGetConnectedState(out fla, 0))
                richTextBox1.AppendText("Интернет: подключение есть.\n");
            else
                richTextBox1.AppendText("Интернет: подключения нет.\n");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("Пользователь (Environment): " +
                Environment.UserDomainName + "\\" + Environment.UserName + "\n");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            int fla;
            if (IsNetworkAlive(out fla))
            {
                richTextBox1.AppendText("Локальная система подключена к сети.\n");
                if ((fla & NETWORK_ALIVE_LAN) != 0)
                    richTextBox1.AppendText("Тип соединения: LAN.\n");
                if ((fla & NETWORK_ALIVE_WAN) != 0)
                    richTextBox1.AppendText("Тип соединения: WAN.\n");
            }
            else
                richTextBox1.AppendText("Система не подключена к сети.\n");
        }
    }
}
