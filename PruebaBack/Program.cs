using Application.Context;
using Application.Core.Services;
using Application.Core.Services.Interfaces;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using PruebaBack.Middlewares;
using Infraestructure.Contexts;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

var logger = new LoggerConfiguration()
    .WriteTo.Console(LogEventLevel.Information)
    .WriteTo.File(".." + Path.DirectorySeparatorChar + "logapi.log",
    LogEventLevel.Warning,
    rollingInterval: RollingInterval.Day
    )
    .CreateLogger();

builder.Logging.AddSerilog(logger);

builder.Services.AddControllers();

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.addInfrastructureServices(builder.Configuration);

builder.Services.AddHttpClient<ICoreMethodService, CoreMethodService>();
builder.Services.AddApplicationServices();
builder.Services.AddMemoryCache();
//Autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(options =>
    {
        options.RegisterModule(new InfrastructureAutofacModule());
        options.RegisterModule(new ApplicationAutofacModule());
    });

//API
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ExceptionMiddleware>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(options =>
{
    options.AllowAnyHeader()
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .Build();
});

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
