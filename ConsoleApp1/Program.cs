using System.Net;
using System.Text;
using System.Text.Json;
namespace ConsoleApp1;

class Program
{
    static async Task Main(string[] args)
    {
        using HttpListener listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:8080/");
        listener.Start();

        Console.WriteLine("Server is running on....");
        Console.WriteLine("Open in browser:");
        Console.WriteLine("http://localhost:8080/");

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };
        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                var context = await listener.GetContextAsync();
                _ = Task.Run(()=> HandleRequest(context));
            }
        }
        catch (HttpListenerException)
        {
            
        }
        finally
        {
            listener.Stop();
            Console.WriteLine("Server stopped.");
        }
    }

        private static async Task HandleRequest(HttpListenerContext context)
        {
        try
        {
            string path = context.Request.Url.AbsolutePath;
            Console.WriteLine($"Request: {path}");
            if (path == "/pc_data")
            {
                await SendPcDataAsync(context);
                return;
            }
            string responseString = path switch
            {
                "/" =>  GetHomePage(),
                "/autobiography" => GetAutobiographyPage(),
                "/fav_countries" => GetFavCountriesPage(),
                _ => "Not Found"
            };
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
            context.Response.ContentType = "text/html";
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer);
            context.Response.Close();
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error occurred: {ex.Message}");
        }
        }
        private static async Task SendPcDataAsync(HttpListenerContext context)
        {
            var pcData = new
            {
                MachineName = Environment.MachineName,
                OSVersion = Environment.OSVersion.ToString(),
                ProcessorCount = Environment.ProcessorCount,
                SystemDirectory = Environment.SystemDirectory,
                UserName = Environment.UserName,
                CurrentDirectory = Environment.CurrentDirectory,
                DotNetVersion = Environment.Version.ToString()
            };
            string json = System.Text.Json.JsonSerializer.Serialize(
                pcData,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(json);
            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer);
            context.Response.Close();    
        }
        private static string GetHomePage()
        {
            return @"
                <html>
                    <head><title>Home Page</title></head>
                    <body>
                        <h1>Welcome to My Personal Web Server</h1>
                        <nav>
                            <ul>
                                <li><a href=""/autobiography"">Autobiography</a></li>
                                <li><a href=""/fav_countries"">Favorite Countries</a></li>
                                <li><a href=""/pc_data"">PC Data (JSON)</a></li>
                            </ul>
                        </nav>
                    </body>
                </html>";
        }
        private static string GetAutobiographyPage(){
            return @"
                <html>
                    <head><title>Autobiography</title></head>
                    <body>
                        <h1>My Autobiography</h1>
                        <p>Hello! My name is Thang.</p>
                        <a href=""/"">Back to Home</a>
                    </body>
                </html>";
        }
        private static string GetFavCountriesPage(){
            return @"
                <html>
                    <head><title>Favorite Countries</title></head>
                    <body>
                        <h1>My Favorite Countries</h1>
                        <ul>
                            <li>Japan</li>
                            <li>Italy</li>
                            <li>New Zealand</li>
                        </ul>
                        <a href=""/"">Back to Home</a>
                    </body>
                </html>";
        } 
}
