using System.IO.Ports;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace UnionType004
{
    /// <summary>
    /// 這個範例展示使用 Union Type 模擬簡易型的 Adapter Pattern
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            UniverseCommunication serial = new SerialPort("COM1");
            UniverseCommunication tcp = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            
        }
    }

    [Union]
    public struct UniverseCommunication : IUnion
    {
        public UniverseCommunication(SerialPort serialPort) => Value = serialPort;
        public UniverseCommunication(Socket socket) => Value = socket;
        public object Value { get; }

        public bool Connected(string target) => this switch
        {
            SerialPort serialPort => serialPort.IsOpen && serialPort.PortName == target,
            Socket socket => socket.Connected && socket.RemoteEndPoint?.ToString() == target,
            null => throw new ArgumentException("Unknown communication type", nameof(Value))
        };

        public void Connect(string target)
        {
            switch (Value)
            {
                case SerialPort serialPort:
                    if (!serialPort.IsOpen)
                    {
                        serialPort.PortName = target;
                        serialPort.Open();
                    }
                    break;
                case Socket socket:
                    if (!socket.Connected)
                    {
                        var parts = target.Split(':');
                        if (parts.Length != 2 || !int.TryParse(parts[1], out int port))
                        {
                            throw new ArgumentException("Invalid target format for socket. Expected format: 'hostname:port'", nameof(target));
                        }
                        socket.Connect(parts[0], port);
                    }
                    break;
                default:
                    throw new ArgumentException("Unknown communication type", nameof(Value));
            }
        }

        public void Disconnect()
        {
            switch (Value)
            {
                case SerialPort serialPort:
                    if (serialPort.IsOpen)
                    {
                        serialPort.Close();
                    }
                    break;
                case Socket socket:
                    if (socket.Connected)
                    {
                        socket.Shutdown(SocketShutdown.Both);
                        socket.Close();
                    }
                    break;
                default:
                    throw new ArgumentException("Unknown communication type", nameof(Value));
            }
        }

        public void Send(byte[] data)
        {
            switch (Value)
            {
                case SerialPort serialPort:
                    if (serialPort.IsOpen)
                    {
                        serialPort.Write(data, 0, data.Length);
                    }
                    else
                    {
                        throw new InvalidOperationException("Serial port is not open.");
                    }
                    break;
                case Socket socket:
                    if (socket.Connected)
                    {
                        socket.Send(data);
                    }
                    else
                    {
                        throw new InvalidOperationException("Socket is not connected.");
                    }
                    break;
                default:
                    throw new ArgumentException("Unknown communication type", nameof(Value));
            }
        }

        public byte[] Receive(int bufferSize)
        {
            switch (Value)
            {
                case SerialPort serialPort:
                    if (serialPort.IsOpen)
                    {
                        byte[] buffer = new byte[bufferSize];
                        int bytesRead = serialPort.Read(buffer, 0, bufferSize);
                        Array.Resize(ref buffer, bytesRead);
                        return buffer;
                    }
                    else
                    {
                        throw new InvalidOperationException("Serial port is not open.");
                    }
                case Socket socket:
                    if (socket.Connected)
                    {
                        byte[] buffer = new byte[bufferSize];
                        int bytesRead = socket.Receive(buffer);
                        Array.Resize(ref buffer, bytesRead);
                        return buffer;
                    }
                    else
                    {
                        throw new InvalidOperationException("Socket is not connected.");
                    }
                default:
                    throw new ArgumentException("Unknown communication type", nameof(Value));
            }
        }

    }
}
