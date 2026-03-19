using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LYTest.CtrlCmd
{
    public class CtrlClient
    {
        public static Func<string, string> Start;
        public static Func<string> Stop;

        public static string StationID { get; private set; }

        public static bool Registered { get; private set; }

        public static string serverIp;

        public static bool Connected
        {
            get
            {
                if (net == null)
                    return false;
                else
                    return net.Connected;
            }
        }

        private static TcpClient net;
        private static NetworkStream stream;
        private static Thread t;

        private static int cmdId = 0;//1-999
        private static int CmdId
        {
            get
            {
                if (cmdId >= 999) cmdId = 0;
                return ++cmdId;
            }
        }

        public static void InitNet(string ip,  string stationId)
        {
            StationID = stationId;
            Registered = false;
            serverIp = ip;

            t = new Thread(new ThreadStart(() =>
            {
                while (true)
                {

                    Task.Delay(100).Wait();

                    DataReceived();
                }
            }))
            {
                IsBackground = true
            };

            t.Start();

        }

        public static void Connect()
        {
            CreateClient();

            Send(MsgType.心跳包, "");
        }

        private static void CreateClient()
        {
            try
            {
                stream?.Dispose();
                net?.Close();
                net?.Dispose();

                net = new TcpClient(serverIp, 12345);
                stream = net.GetStream();
            }
            catch
            {
                net?.Close();
                stream = null;
                Registered = false;
            }
        }

        public static void Send(MsgType msgtype, string msg)
        {
            if (net == null) return;

            try
            {
                if (net.Connected && stream != null)
                {
                    string json = $"{{\"Initiator\":\"{StationID}\",\"Receiver\":\"Main\",\"Time\":\"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\",\"CommandIndex\":\"{CmdId}\",\"CommandName\":\"{msgtype}\",\"CommandContent\":\"{msg}\"}}";
                    Trace.WriteLine($"工位 -> 主控[{DateTime.Now:HH:mm:ss}] {json}");

                    byte[] arr = Encoding.UTF8.GetBytes(json);
                    stream.Write(arr, 0, arr.Length);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"工位 -> 主控[{DateTime.Now:HH:mm:ss}] 异常：{ex.Message}");
                Registered = false;
            }
        }


        private static void DataReceived()
        {
            if (net == null) return;
            if (!net.Connected || stream == null)
                return;

            byte[] buf;
            try
            {
                byte[] arr = new byte[1024];
                int bytes = stream.Read(arr, 0, arr.Length);
                buf = new byte[bytes];
                Array.Copy(arr, 0, buf, 0, bytes);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.Message);
                Registered = false;
                return;
            }

            if (!net.Connected || !buf.Any())
            {
                Registered = false;
                return;
            }

            try
            {
                string str = BitConverter.ToString(buf).Replace("-", " ");
                string data = Encoding.UTF8.GetString(buf);
                Trace.WriteLine($"主控 -> 工位[{DateTime.Now:HH:mm:ss}] {data}");

                JObject jo = JObject.Parse(data);
                string id = jo["Receiver"]?.ToString();

                if (StationID == id)
                {
                    string cmd = jo["CommandName"]?.ToString();
                    string cmddata = jo["CommandContent"]?.ToString();
                    switch (cmd)
                    {
                        case "Connected":
                        case "请求结果":
                            if (!string.IsNullOrWhiteSpace(cmddata) && cmddata.Contains("成功"))
                            {
                                Registered = true;
                            }
                            break;
                        case "Start":
                        case "开始检定":
                            string msg = Start?.Invoke(cmddata);
                            break;
                        case "继续检定":
                            break;
                        case "Stop":
                        case "停止检定":
                            msg = Stop?.Invoke();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex);
                Send(MsgType.故障, ex.ToString());
            }
        }

    }

}
