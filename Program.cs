using FastApi;

using Serilog;

var builder = WebApplication.CreateBuilder(args); 
// Add services to the container. 

// 1.CoreMVC/API
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// 2.add Swagger
builder.Services.AddEndpointsApiExplorer(); //. endpoint exploration
builder.Services.AddSwaggerGen(); // register swagger
                                  // 3.DI 
builder.Services.AddTransient<ITransientGuidService, MyService>();
builder.Services.AddScoped<IScopedGuidService, MyScopedService>();
builder.Services.AddSingleton<ISingletonGuidService, MySingletonService>();

// 4.Logging

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .WriteTo.Seq("http://localhost:5341") // Seq server URL
    .CreateLogger();

builder.Host.UseSerilog(); // replace default logging 

var app = builder.Build();

//Configure the Global Exception Handler
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Json provider
    app.UseSwaggerUI(); // UI provider
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
