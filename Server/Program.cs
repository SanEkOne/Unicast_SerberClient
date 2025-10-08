using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var ipAddress = IPAddress.Parse("127.0.0.1");
        int port = 8000;
        Console.Title = "СЕРВЕРНА СТОРОНА";

        var server = new TcpListener(ipAddress, port); //Создаётся объект TCP-сервера, который будет принимать подключения по указанным адресу и порту.

        try
        {
            server.Start(); //Запускаем сервер
            Console.WriteLine("сервер запущено. очікування підключень...");

            while (true)
            {
                var client = server.AcceptTcpClient();  //блокирующий вызов, который ждёт, пока клиент подключится.
                // Unicast: сервер приймає з'єднання від одного конкретного клієнта
                Console.WriteLine("клієнт підключено!");

                var stream = client.GetStream(); //Сообщаем, что клиент подключился. Получаем сетевой поток для обмена данными.

                var buffer = new byte[1024];
                var bytesRead = stream.Read(buffer, 0, buffer.Length);
                var message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine($"отримано повідомлення: {message}");

                var response = "повідомлення отримано сервером!";
                var responseBytes = Encoding.UTF8.GetBytes(response);
                // Unicast: сервер надсилає відповідь лише цьому клієнту
                stream.Write(responseBytes, 0, responseBytes.Length);
                Console.WriteLine("відповідь надіслано клієнту.");

                stream.Close();  //Закрываем поток и соединение с клиентом.
                client.Close();  //После этого сервер снова переходит к AcceptTcpClient() и ждёт следующего клиента.
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"помилка: {ex.Message}");
        }
        finally
        {
            server.Stop();
            Console.WriteLine("сервер зупинено.");
        }
    }
}