using Agenda.Application.Interfaces;
using Agenda.Domain.Interfaces;
using Agenda.Infrastructure.Authentication;
using Agenda.Infrastructure.Data;
using Agenda.Infrastructure.Data.Context;
using Agenda.Infrastructure.Data.Repositories;
using Agenda.Infrastructure.Email;
using Agenda.Infrastructure.Messaging.RabbitMQ;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Agenda.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AgendaDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IEmailService, EmailService>();

        services.AddSingleton<IJwtService, JwtService>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        services.AddHttpClient<IExternalAuthService, ExternalAuthService>();

        services.AddSingleton<IConnection>(sp =>
        {
            var rabbitSettings = configuration.GetSection("RabbitMQ");
            var factory = new ConnectionFactory
            {
                HostName = rabbitSettings["Host"] ?? "localhost",
                Port = int.Parse(rabbitSettings["Port"] ?? "5672"),
                UserName = rabbitSettings["Username"] ?? "guest",
                Password = rabbitSettings["Password"] ?? "guest",
                VirtualHost = rabbitSettings["VirtualHost"] ?? "/",
                DispatchConsumersAsync = true,
            };
            return factory.CreateConnection();
        });

        services.AddSingleton<IMessagePublisher>(sp =>
            new MessagePublisher(sp.GetRequiredService<IConnection>(), sp.GetRequiredService<ILogger<MessagePublisher>>()));

        return services;
    }
}
