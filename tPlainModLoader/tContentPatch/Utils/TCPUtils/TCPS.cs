using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace tContentPatch.Utils.TCPUtils
{
    /// <summary>
    /// 服务端
    /// </summary>
    public class TCPS
    {
        /// <summary>
        /// 远程客户端
        /// </summary>
        public class RemoteClient
        {
            /// <summary/>
            public delegate void OnResetEvent(TcpClient oldTcp = null, TcpClient newTcp = null);

            /// <summary/>
            public Action<RemoteClient, string> OnGot = null;
            /// <summary/>
            public OnResetEvent OnReset = null;
            /// <summary/>
            public TcpClient Client { get; protected set; } = null;
            /// <summary/>
            public bool Connected => Client?.Connected == true;
            /// <summary/>
            public BinaryWriter writer { get; protected set; } = null;
            private Task task = null;

            /// <summary>
            /// 重置连接
            /// </summary>
            public void Reset(TcpClient c = null)
            {
                try
                {
                    try
                    {
                        OnReset?.Invoke(Client, c);
                    }
                    catch { }

                    task?.Dispose();
                    writer = null;
                    Client?.Close();

                    Client = c;

                    if (Connected == false) return;

                    writer = new BinaryWriter(Client.GetStream());

                    if (task == null) StartGot();
                }
                catch
                {
                    Client?.Close();
                    Client = null;
                }
            }

            private void StartGot()
            {
                task?.Dispose();

                task = Task.Run(() =>
                {
                    try
                    {
                        BinaryReader br = new BinaryReader(Client.GetStream());

                        while (true)
                        {
                            string msg = br.ReadString();
                            OnGot?.Invoke(this, msg);
                        }
                    }
                    catch
                    {
                        task = null;
                    }
                });
            }

            /// <exception cref="Exception"/>
            public void SendToClient(string msg)
            {
                writer.Write(msg);
            }
        }

        /// <summary/>
        public Action<RemoteClient, string> OnGotClient = null;
        /// <summary/>
        public RemoteClient.OnResetEvent OnResetClient = null;
        /// <summary/>
        public Func<string, int, bool> OnCanJoin = null;
        /// <summary/>
        public Action OnListenerStart = null;
        /// <summary/>
        public TcpListener Listener { get; protected set; } = null;
        /// <summary/>
        public RemoteClient[] Clients { get; private set; } = null;

        /// <summary/>
        public TCPS(int count = 0)
        {
            Clients = new RemoteClient[count];
            for (int i = 0; i < Clients.Length; ++i)
            {
                RemoteClient client = new RemoteClient();
                Clients[i] = client;
                client.OnGot += (c, s) => OnGotClient?.Invoke(c, s);
                client.OnReset += (o, n) => OnResetClient?.Invoke(o, n);
            }
        }

        /// <exception cref="SocketException"/>
        public void Start(int port = 0)
        {
            Listener?.Stop();

            try
            {
                Listener = new TcpListener(IPAddress.Any, port);
                Listener.Start();

                OnListenerStart?.Invoke();

                StartListener(Listener);
            }
            catch (Exception ex)
            {
                Listener?.Stop();
                throw ex;
            }
        }

        /// <summary>
        /// 添加连接的客户端, 失败返回<see langword="false"/>
        /// </summary>
        public bool AddConnectedClient(TcpClient client)
        {
            if (Listener == null) return false;
            if (Listener.Server.Connected) return false;
            if (client == null) return false;
            if (client.Connected == false) return false;

            foreach (RemoteClient c in Clients)
            {
                if (c.Connected) continue;

                c.Reset(client);
                return true;
            }

            return false;
        }

        private void StartListener(TcpListener listener)
        {
            while (listener == this.Listener)
            {
                TcpClient client = null;

                try
                {
                    client = listener.AcceptTcpClient();
                    IPEndPoint ipp = (IPEndPoint)client.Client.RemoteEndPoint;
                    string ip = ipp.Address.ToString();
                    int port = ipp.Port;

                    if (OnCanJoin?.Invoke(ip, port) == false)
                    {
                        client.Close();
                        continue;
                    }

                    bool add = AddConnectedClient(client);
                    if (add == false)
                    {
                        client.Close();
                        continue;
                    }
                }
                catch
                {
                    client?.Close();
                    System.Threading.Thread.Sleep(1);
                }
            }
        }

        /// <summary/>
        public bool HasClient(RemoteClient client)
        {
            foreach (RemoteClient i in Clients)
            {
                if (i == client) return true;
            }

            return false;
        }

        /// <summary/>
        public void SendToClient(string msg, RemoteClient client)
        {
            if (msg == null) return;

            if (HasClient(client) != true) return;
            if (client.Connected == false) return;

            try
            {
                client.SendToClient(msg);
            }
            catch
            {
                client.Reset();
            }
        }

        /// <summary/>
        public void SendToClient(string msg)
        {
            if (msg == null) return;

            foreach (RemoteClient client in Clients)
            {
                if (client.Connected == false) continue;

                try
                {
                    client.SendToClient(msg);
                }
                catch
                {
                    client.Reset();
                }
            }
        }
    }
}
