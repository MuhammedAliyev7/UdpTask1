using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

class ServerProgram
{
    static async Task Main()
    {
        using UdpClient server = new UdpClient(5000);
        Console.WriteLine("Server işə düşdü. Screenshot gözlənilir...");

        while (true)
        {
            UdpReceiveResult result = await server.ReceiveAsync();
            byte[] data = result.Buffer;

            string clientFolder = $"Client_{result.RemoteEndPoint.Address}_{result.RemoteEndPoint.Port}";
            Directory.CreateDirectory(clientFolder);

            string fileName = Path.Combine(clientFolder, $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");
            await File.WriteAllBytesAsync(fileName, data);

            Console.WriteLine($"Screenshot qəbul edildi və saxlanıldı: {fileName} ({data.Length} byte)");
        }
    }
}
