
using DotNetEnv;
using FlashBank.Infrastructure.Transfer;
using FlashBank.Application.Transfer;

var builder = WebApplication.CreateBuilder(args);

Env.Load();
builder.Configuration.AddEnvironmentVariables()
 .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);
string urlCriptoActivo = builder.Configuration["DB_CONNECTION_STRING"];





// --- Redis Configuration desde appsettings.json ---
var redisConfig = builder.Configuration.GetSection("Redis");
//var options = new ConfigurationOptions
//{
//    EndPoints = { $"{redisConfig["Host"]}:{redisConfig["Port"]}" },
//    Password = redisConfig["Password"],
//    Ssl = bool.Parse(redisConfig["Ssl"] ?? "true"),
//    AbortOnConnectFail = false
//};




//builder.Services.AddIOC(builder.Configuration);

//builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();

builder.Services.AddControllers();
//var logger = new LoggerConfiguration() // NOSONAR
//    .ReadFrom.Configuration(builder.Configuration)
//    .Enrich.FromLogContext()
//    .Filter.ByExcluding(e => e.Properties.ContainsKey("SensitiveData")).CreateLogger();
//builder.Logging.AddSerilog(logger);

// --- Configuración Redis (opcional, puedes dejar en appsettings.json) ---


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("CustomCorsPolicy");
//app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

// Middleware
//app.UseMiddleware<BasicAuthMiddleware>();
app.UseAuthorization();
app.Run();