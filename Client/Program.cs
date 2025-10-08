using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var serverIp = "127.0.0.1";
        var port = 8000;
        Console.Title = "КЛІЄНТСЬКА СТОРОНА";

        try
        {
            var client = new TcpClient(serverIp, port);
            Console.WriteLine("підключено до сервера!");

            var stream = client.GetStream();

            var message = "привіт, сервер!";
            var messageBytes = Encoding.UTF8.GetBytes(message);
            // Unicast: клієнт надсилає повідомлення одному конкретному серверу
            stream.Write(messageBytes, 0, messageBytes.Length);
            Console.WriteLine($"надіслано повідомлення: {message}");

            var buffer = new byte[1024];
            var bytesRead = stream.Read(buffer, 0, buffer.Length);
            var response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"отримано відповідь: {response}");

            stream.Close();
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"помилка: {ex.Message}");
        }

        Console.WriteLine("клієнт завершив роботу.");
    }
}