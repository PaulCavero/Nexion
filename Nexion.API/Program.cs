using Microsoft.EntityFrameworkCore;
using Nexion.API.Services.Bills;
using Nexion.API.Services.ClienBills;
using Nexion.API.Services.Clients;
using Nexion.Broker.Loggings;
using Nexion.Data;
using Nexion.Data.UnitOfWork;
using Nexion.Util.Configurations;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
IConfigurationRoot configuration = new ConfigurationBuilder()
           .AddJsonFile($"appsettings.{environment}.json", optional: false, reloadOnChange: true).Build();
Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.Configure<DataBaseConfiguration>(configuration.GetSection("ConnectionStrings"));
builder.Services.AddDbContext<NexionContext>();
builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
builder.Services.AddLogging();
builder.Services.AddTransient<ILoggingBroker, LoggingBroker>();
builder.Services.AddTransient<IClientService, ClientService>();
builder.Services.AddTransient<IBillService, BillService>();
builder.Services.AddTransient<IClientBillService, ClientBillService>();
builder.Services.AddSwaggerGen();

builder.Host.UseSerilog();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dataContext = scope.ServiceProvider.GetRequiredService<NexionContext>();
    dataContext.Database.EnsureCreated();
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
public partial class Program { }
