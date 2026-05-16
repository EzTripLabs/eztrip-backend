using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Shared.Kernel.Email;
using Shared.Kernel.Email.Abstractions;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Localization;
using Trips.Infrastructure.Email.Tracking;

namespace Trips.Infrastructure.Email;

public static class EmailServiceExtensions
{
    public static IServiceCollection AddEzTripEmail(
        this IServiceCollection services,
        IConfiguration config,
        string connectionString)
    {
        var smtpSettings = config.GetSection("SmtpSettings").Get<SmtpSettings>()
            ?? new SmtpSettings();

        var retrySettings = config.GetSection("EmailRetrySettings").Get<EmailRetrySettings>()
            ?? new EmailRetrySettings();

        var templateSettings = config.GetSection("EmailTemplateSettings").Get<EmailTemplateSettings>()
            ?? new EmailTemplateSettings();

        services.AddSingleton(smtpSettings);
        services.AddSingleton(retrySettings);
        services.AddSingleton(templateSettings);
        services.AddSingleton(new EmailOptions
        {
            Smtp = smtpSettings,
            Retry = retrySettings,
            Templates = templateSettings
        });

        services.AddSingleton<IEmailLocalizer>(_ =>
            new JsonEmailLocalizer(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources")));

        services.AddSingleton<ITemplateRenderer, FileTemplateRenderer>();
        services.AddSingleton<SmtpConnectionPool>();
        services.AddScoped<IEmailSender, MailKitEmailSender>();
        services.AddScoped<IEmailQueue, HangfireEmailQueue>();
        services.AddScoped<IEmailTrackingRepository, EmailTrackingRepository>();

        services.AddHangfire(hangfireConfig => hangfireConfig
            .UsePostgreSqlStorage(connectionString, new PostgreSqlStorageOptions
            {
                SchemaName = "hangfire"
            }));

        services.AddHangfireServer(serverOptions =>
        {
            serverOptions.Queues = ["emails", "default"];
            serverOptions.WorkerCount = 3;
        });

        return services;
    }
}
