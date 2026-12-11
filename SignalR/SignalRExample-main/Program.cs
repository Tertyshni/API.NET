
using SignalRExample.Hubs;

namespace SignalRExample;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddSignalR();

        // Наступний етап налаштовуємо CORS(Cross-Origin Resource Sharing)
        // це механізм захисту сервера від запитів з невідомої адреси.
        // тобто будь-який клієнт не зможе надсилати запити до цього апі, вони усі будуть скасовані
        // Це політика у яку ми додаємо хости які можуть надсилати запити на цей сервер

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("SignalRCorsPolicy", policy =>
            {
                policy.WithOrigins(
                    "http://localhost:3000",
                    "http://127.0.0.1:3000",
                    "http://localhost:5500",
                    "http://127.0.0.1:5500")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseCors("SignalRCorsPolicy");
        // app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.MapHub<NotificationHub>("/hubs/notifications");
        app.Run();
    }
}
