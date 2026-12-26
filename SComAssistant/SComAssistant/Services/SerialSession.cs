using System;
using System.Collections.Concurrent;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace SComAssistant.Services
{
    public sealed class SerialConnectionOptions
    {
        public string PortName { get; set; }
        public int BaudRate { get; set; }
        public int DataBits { get; set; }
        public StopBits StopBits { get; set; }
        public Parity Parity { get; set; }
        public Handshake Handshake { get; set; }
        public bool DtrEnable { get; set; }
        public bool RtsEnable { get; set; }
    }

    public sealed class SerialDataChunk
    {
        public DateTime Timestamp { get; set; }
        public byte[] Data { get; set; }
    }

    public sealed class SerialSession : IDisposable
    {
        private readonly object stateSync = new object();
        private readonly object writeSync = new object();
        private readonly ConcurrentQueue<SerialDataChunk> receiveQueue = new ConcurrentQueue<SerialDataChunk>();
        private SerialPort port;
        private volatile bool isClosing;
        private int connectionLostNotified;
        private long rxBytes;
        private long txBytes;
        private bool dtrEnable;
        private bool rtsEnable;
        private bool disposed;

        public event Action<byte[]> RawDataReceived;
        public event Action<string> ConnectionLost;

        public bool IsOpen
        {
            get
            {
                var p = port;
                return p != null && p.IsOpen;
            }
        }

        public string CurrentPortName
        {
            get
            {
                var p = port;
                return p != null ? p.PortName : string.Empty;
            }
        }

        public long RxBytes
        {
            get { return Interlocked.Read(ref rxBytes); }
        }

        public long TxBytes
        {
            get { return Interlocked.Read(ref txBytes); }
        }

        public bool DtrEnable
        {
            get { return dtrEnable; }
            set
            {
                dtrEnable = value;
                lock (writeSync)
                {
                    if (port != null && port.IsOpen)
                    {
                        try { port.DtrEnable = value; } catch { }
                    }
                }
            }
        }

        public bool RtsEnable
        {
            get { return rtsEnable; }
            set
            {
                rtsEnable = value;
                lock (writeSync)
                {
                    if (port != null && port.IsOpen && port.Handshake != Handshake.RequestToSend)
                    {
                        try { port.RtsEnable = value; } catch { }
                    }
                }
            }
        }

        public void Open(SerialConnectionOptions options)
        {
            if (options == null)
                throw new ArgumentNullException("options");

            Close();

            lock (stateSync)
            {
                var nextPort = new SerialPort
                {
                    PortName = options.PortName,
                    BaudRate = options.BaudRate,
                    DataBits = options.DataBits,
                    StopBits = options.StopBits,
                    Parity = options.Parity,
                    Handshake = options.Handshake,
                    DtrEnable = options.DtrEnable,
                    ReadTimeout = 500,
                    WriteTimeout = 1000
                };

                if (options.Handshake != Handshake.RequestToSend)
                    nextPort.RtsEnable = options.RtsEnable;

                dtrEnable = options.DtrEnable;
                rtsEnable = options.RtsEnable;
                isClosing = false;
                Interlocked.Exchange(ref connectionLostNotified, 0);

                nextPort.DataReceived += OnDataReceived;
                nextPort.Open();
                port = nextPort;
            }
        }

        public void Close()
        {
            SerialPort toClose;
            lock (stateSync)
            {
                isClosing = true;
                toClose = port;
                port = null;
            }

            if (toClose == null)
                return;

            toClose.DataReceived -= OnDataReceived;
            lock (writeSync)
            {
                try
                {
                    if (toClose.IsOpen)
                        toClose.Close();
                }
                catch
                {
                }
                finally
                {
                    try { toClose.Dispose(); } catch { }
                }
            }
        }

        public void Write(byte[] data)
        {
            if (data == null || data.Length == 0)
                return;

            lock (writeSync)
            {
                var active = port;
                if (active == null || !active.IsOpen)
                    throw new InvalidOperationException("串口未打开。");

                active.Write(data, 0, data.Length);
                Interlocked.Add(ref txBytes, data.Length);
            }
        }

        public bool TryDequeueReceived(out SerialDataChunk chunk)
        {
            return receiveQueue.TryDequeue(out chunk);
        }

        public void ClearReceiveQueue()
        {
            SerialDataChunk discarded;
            while (receiveQueue.TryDequeue(out discarded))
            {
            }
        }

        public void ResetCounters()
        {
            Interlocked.Exchange(ref rxBytes, 0);
            Interlocked.Exchange(ref txBytes, 0);
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (isClosing)
                return;

            var active = sender as SerialPort;
            if (active == null)
                return;

            try
            {
                if (!active.IsOpen)
                    return;

                var count = active.BytesToRead;
                if (count <= 0)
                    return;

                var buffer = new byte[count];
                var read = active.Read(buffer, 0, count);
                if (read <= 0)
                    return;

                if (read < buffer.Length)
                {
                    var trimmed = new byte[read];
                    Buffer.BlockCopy(buffer, 0, trimmed, 0, read);
                    buffer = trimmed;
                }

                Interlocked.Add(ref rxBytes, buffer.Length);
                receiveQueue.Enqueue(new SerialDataChunk
                {
                    Timestamp = DateTime.Now,
                    Data = buffer
                });

                var handler = RawDataReceived;
                if (handler != null)
                    handler(buffer);
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidOperationException || ex is UnauthorizedAccessException || ex is ObjectDisposedException)
            {
                if (isClosing)
                    return;

                if (Interlocked.Exchange(ref connectionLostNotified, 1) == 0)
                {
                    var portName = active.PortName;
                    Close();
                    var lostHandler = ConnectionLost;
                    if (lostHandler != null)
                        lostHandler("串口 " + portName + " 连接异常断开：" + ex.Message);
                }
            }
            catch
            {
                // Ignore transient errors during shutdown
            }
        }

        public void Dispose()
        {
            if (disposed)
                return;
            disposed = true;
            Close();
            ClearReceiveQueue();
        }
    }
}
