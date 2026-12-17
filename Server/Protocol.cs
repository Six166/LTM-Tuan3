using System;
using System.Net.Sockets;
using System.Text;

namespace RemoteControl
{
    /// <summary>
    /// Cac loai goi tin duoc trao doi giua Client va Server.
    /// </summary>
    public static class MsgType
    {
        public const byte Command = 1; // text: lenh dieu khien
        public const byte Log = 2;     // text: nhat ky / thong bao
        public const byte KeyLog = 3;  // text: du lieu keylog
        public const byte Screen = 4;  // binary: mot khung hinh JPEG
        public const byte Info = 5;    // text: "WxH" do phan giai man hinh server
        public const byte KeyLogFull = 6; // text: toan bo du lieu keylog hien co
        public const byte Chat = 7;       // text: "sender|message"
        public const byte UserList = 8;   // text: danh sach ten online, moi ten 1 dong
        public const byte File = 9;       // binary: noi dung file
        public const byte Calc = 10;      // text: ket qua tinh toan
        public const byte PrivateChat = 11; // text: "sender|message" tin nhan rieng
    }

    /// <summary>
    /// Giao thuc dong goi: [4 byte do dai lon-endian][1 byte loai][du lieu].
    /// </summary>
    public static class NetProtocol
    {
        public static void Send(Socket socket, byte type, byte[] data)
        {
            if (data == null) data = Array.Empty<byte>();

            int len = data.Length;
            byte[] packet = new byte[5 + len];
            packet[0] = (byte)(len >> 24);
            packet[1] = (byte)(len >> 16);
            packet[2] = (byte)(len >> 8);
            packet[3] = (byte)len;
            packet[4] = type;
            if (len > 0) Buffer.BlockCopy(data, 0, packet, 5, len);

            int offset = 0;
            while (offset < packet.Length)
            {
                int sent = socket.Send(packet, offset, packet.Length - offset, SocketFlags.None);
                if (sent <= 0)
                {
                    throw new SocketException((int)SocketError.ConnectionReset);
                }
                offset += sent;
            }
        }

        public static void SendText(Socket socket, byte type, string text)
        {
            Send(socket, type, Encoding.UTF8.GetBytes(text ?? string.Empty));
        }

        /// <summary>
        /// Nhan mot goi tin day du (blocking). Tra ve false khi mat ket noi.
        /// </summary>
        public static bool Receive(Socket socket, out byte type, out byte[] data)
        {
            type = 0;
            data = Array.Empty<byte>();

            byte[] header = new byte[5];
            if (!ReadExact(socket, header, 5)) return false;

            int len = (header[0] << 24) | (header[1] << 16) | (header[2] << 8) | header[3];
            type = header[4];

            if (len < 0) return false;

            if (len > 0)
            {
                data = new byte[len];
                if (!ReadExact(socket, data, len)) return false;
            }

            return true;
        }

        private static bool ReadExact(Socket socket, byte[] buffer, int count)
        {
            int offset = 0;
            while (offset < count)
            {
                int read;
                try
                {
                    read = socket.Receive(buffer, offset, count - offset, SocketFlags.None);
                }
                catch
                {
                    return false;
                }

                if (read <= 0) return false;
                offset += read;
            }

            return true;
        }
    }
}
