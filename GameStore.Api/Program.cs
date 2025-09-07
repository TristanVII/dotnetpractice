var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string GetHelloWorld()
{
    Console.WriteLine("Endpoint was hit");
    return "Hello World";
}

app.MapGet("/", GetHelloWorld);

app.Run();
