using Dapr.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddDaprClient();
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseCloudEvents();
app.MapSubscribeHandler();   

app.MapControllers();        

app.Run();
