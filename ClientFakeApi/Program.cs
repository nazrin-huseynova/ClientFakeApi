using System.Net;
using System.Net.Sockets;
using System.Security.AccessControl;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClientFakeApi;

public class FakeHttpClient
{
    private readonly string _host;
    private readonly int _port;

    public FakeHttpClient(string host, int port)
    {
        _host = host;
        _port = port;
    }

    public async Task<FakeHttpResponse> SendAsync(string method, string path, object? body = null)
    {
        var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Parse(_host), _port);
        await using var stream = client.GetStream();
        var requestText = $"{method} {path}";
        if (body != null)
        {
            var json = JsonSerializer.Serialize(body);
            requestText += "\n" + json;

        }
        var requestBytes = System.Text.Encoding.UTF8.GetBytes(requestText);
        Console.WriteLine("REQUESTBYTES");
        Console.WriteLine(requestBytes);

        await stream.WriteAsync(requestBytes);

        var buffer = new byte[8192];
        var count = await stream.ReadAsync(buffer);

        var responseText = Encoding.UTF8.GetString(buffer, 0, count);

        return new FakeHttpResponse
        {
            Raw = responseText

        };
    }
}
public class FakeHttpResponse
{
    public string Raw { get; set; }
}
public class Program
{
    static FakeHttpClient client = new FakeHttpClient("192.168.1.72", 27001);
    static async Task Main(string[] args)
    {
      

        while (true)
        {
            Console.WriteLine("MINI FAKE POSTMAN CLIENT");
            Console.WriteLine();
            Console.WriteLine("MINI Fake Postman Client");
            Console.WriteLine("1. GET /products");
            Console.WriteLine("2. GET /products/{id}");
            Console.WriteLine("3. POST /products");
            Console.WriteLine("4. PUT /products");
            Console.WriteLine("2. DELETE /products/{id}");
            Console.WriteLine("0. Exit");

            Console.WriteLine("Choose:");
            var choice = Console.ReadLine();
            if (choice == "0")
            {
                break;
            }

            try
            {
                switch (choice)
                {
                    case"1":
                        {
                            await SendAsync("GET", "products");
                            break;

                        }
                    case "2":
                                {
                                    Console.WriteLine("Enter product id:");
                                    var id = Console.ReadLine();
                                    await SendAsync("GET", $"/products/{id}");
                                    break;
                                }
                      case "3":
                        {
                            Console.WriteLine("Enter product name:");
                            string name = Console.ReadLine();
                            Console.WriteLine("Enter product price:");
                            decimal price = decimal.Parse(Console.ReadLine());
                            await SendAsync("POST", "/products", new { Name = name, Price = price });
                            break;

                        }
                        case "4":
                        {
                            Console.WriteLine("Enter product id:");
                            string id = Console.ReadLine();
                            Console.WriteLine("Enter product name:");
                            string name = Console.ReadLine();
                           
                            await SendAsync("PUT", $"/products/{id}", new { Name = name});
                            break;
                        }
                    case "5":
                        {
                            Console.WriteLine("Enter product id:");
                            string id = Console.ReadLine();

                            Console.WriteLine("What do you want to update?");
                            Console.WriteLine("1. Name");
                            Console.WriteLine("2. Price");
                            Console.WriteLine("3. Both");

                            var updateChoice = Console.ReadLine();

                            object body = null;

                            if (updateChoice == "1")
                            {
                                Console.WriteLine("Enter new name:");
                                var name = Console.ReadLine();

                                body = new { Name = name };
                            }
                            else if (updateChoice == "2")
                            {
                                Console.WriteLine("Enter new price:");
                                var price = decimal.Parse(Console.ReadLine());

                                body = new { Price = price };
                            }
                            else if (updateChoice == "3")
                            {
                                Console.WriteLine("Enter new name:");
                                var name = Console.ReadLine();

                                Console.WriteLine("Enter new price:");
                                var price = decimal.Parse(Console.ReadLine());

                                body = new { Name = name, Price = price };
                            }

                            await SendAsync("PATCH", $"/products/{id}", body);
                            break;
                        }
                        case "6":
                        {
                            Console.WriteLine("Enter product id:");
                            string id = Console.ReadLine();
                            await SendAsync("DELETE", $"/products/{id}");
                            break;
                        }
                    default:
                        break;
                }
                
                

                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static async Task SendAsync(string method, string path, object? body = null)
    {
       var response = await client.SendAsync(method, path, body);
        Console.WriteLine("RESPONSE:");
        Console.WriteLine(response.Raw);
    }
}
