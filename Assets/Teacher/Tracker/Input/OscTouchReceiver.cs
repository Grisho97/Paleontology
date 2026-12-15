using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace Paleontology.Tracker
{
    // Only the HelloComposer touch messages are needed here. Contours are ignored.
    public sealed class OscTouchReceiver : IDisposable
    {
        private readonly byte[] buffer = new byte[65536];
        private readonly Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        public event Action<int, Vector2, bool> Touch;
        public int Port { get; private set; }

        public void Open(int port)
        {
            socket.ExclusiveAddressUse = true;
            socket.Blocking = false;
            socket.Bind(new IPEndPoint(IPAddress.Any, port));
            Port = port;
        }

        public void Dispose() => socket.Dispose();

        public void Poll()
        {
            // Limit network work per frame even if another program floods the port.
            for (int i = 0; i < 256 && socket.Poll(0, SelectMode.SelectRead); i++)
            {
                int size = socket.Receive(buffer);
                ReadPacket(0, size, 0);
            }
        }

        private void ReadPacket(int start, int end, int depth)
        {
            if (depth > 8 || end - start < 8 || (end - start) % 4 != 0)
                return;

            if (Matches(start, "#bundle"))
            {
                // Skip the OSC header and timetag. Each nested packet has a byte count.
                int offset = start + 16;
                while (offset <= end - 4)
                {
                    int size = ReadInt(offset);
                    offset += 4;
                    if (size <= 0 || size > end - offset)
                        return;
                    ReadPacket(offset, offset + size, depth + 1);
                    offset += size;
                }
                return;
            }

            bool deleted = Matches(start, "/delete");
            if (!deleted && !Matches(start, "/create") && !Matches(start, "/update"))
                return;

            int tags = start + 8;
            if (end - tags < 8 || buffer[tags] != ',' || buffer[tags + 1] != 'i')
                return;

            int terminator = Array.IndexOf(buffer, (byte)0, tags + 1, end - tags - 1);
            if (terminator < 0)
                return;
            int count = terminator - tags - 1;
            int data = (terminator + 4) & ~3; // OSC strings are padded to four bytes.
            if (count > 6 || end - data != count * 4)
                return;

            int id = ReadInt(data);
            if (deleted)
            {
                Touch?.Invoke(id, default, true);
                return;
            }
            if (count < 3 || buffer[tags + 2] != 'f' || buffer[tags + 3] != 'f')
                return;

            float x = BitConverter.Int32BitsToSingle(ReadInt(data + 4));
            float y = BitConverter.Int32BitsToSingle(ReadInt(data + 8));
            if (x >= 0 && x <= 1 && y >= 0 && y <= 1)
                Touch?.Invoke(id, new Vector2(x, y), false);
        }

        private bool Matches(int start, string address)
        {
            for (int i = 0; i < address.Length; i++)
                if (buffer[start + i] != address[i])
                    return false;
            return buffer[start + address.Length] == 0;
        }

        // OSC transmits both integer and floating-point values in network byte order.
        private int ReadInt(int i) =>
            buffer[i] << 24 | buffer[i + 1] << 16 | buffer[i + 2] << 8 | buffer[i + 3];
    }
}
