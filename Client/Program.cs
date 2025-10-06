using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

class ClientProgram
{
    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);
    private const int SM_CXSCREEN = 0;
    private const int SM_CYSCREEN = 1;

    static int ScreenWidth() => GetSystemMetrics(SM_CXSCREEN);
    static int ScreenHeight() => GetSystemMetrics(SM_CYSCREEN);

    static async Task Main()
    {
        using UdpClient udp = new UdpClient();
        IPEndPoint serverEndpoint = new IPEndPoint(IPAddress.Loopback, 5000);

        Console.WriteLine("Client hazırdır. Enter basanda screenshot serverə göndəriləcək...");

        while (true)
        {
            Console.ReadLine();

            int w = ScreenWidth();
            int h = ScreenHeight();
            using Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
                g.CopyFromScreen(0, 0, 0, 0, bmp.Size);

            
            int targetWidth = 1280;
            if (w > targetWidth)
            {
                int newHeight = (int)(h * (targetWidth / (double)w));
                using Bitmap resized = new Bitmap(bmp, new Size(targetWidth, newHeight));
                SendImage(resized, udp, serverEndpoint);
            }
            else
            {
                SendImage(bmp, udp, serverEndpoint);
            }
        }
    }

    static void SendImage(Bitmap img, UdpClient udp, IPEndPoint ep)
    {
        using MemoryStream ms = new MemoryStream();
        var qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 60L); 
        var codec = GetEncoder(ImageFormat.Jpeg);
        var encParams = new EncoderParameters(1);
        encParams.Param[0] = qualityParam;
        img.Save(ms, codec, encParams);

        byte[] data = ms.ToArray();

        if (data.Length > 60000)
        {
            Console.WriteLine($"⚠ Fayl {data.Length} byte oldu, UDP üçün risklidir.");
        }

        udp.Send(data, data.Length, ep);
        Console.WriteLine($"Screenshot göndərildi. Ölçü: {data.Length} byte");
    }

    static ImageCodecInfo GetEncoder(ImageFormat format)
    {
        foreach (var c in ImageCodecInfo.GetImageDecoders())
            if (c.FormatID == format.Guid) return c;
        return null;
    }
}
