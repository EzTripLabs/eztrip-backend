using System.Collections.Concurrent;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Email.Configuration;

namespace Trips.Infrastructure.Email;

public sealed class SmtpConnectionPool : IDisposable
{
    private readonly SmtpSettings settings;
    private readonly ILogger<SmtpConnectionPool> logger;
    private readonly ConcurrentBag<SmtpClient> pool = [];
    private readonly SemaphoreSlim semaphore;
    private int disposed;

    public SmtpConnectionPool(EmailOptions emailOptions, ILogger<SmtpConnectionPool> logger)
    {
        this.settings = emailOptions.Smtp;
        this.logger = logger;
        semaphore = new SemaphoreSlim(settings.MaxConnectionPoolSize);
    }

    public async Task<SmtpClient> AcquireAsync(CancellationToken ct)
    {
        await semaphore.WaitAsync(ct);

        if (pool.TryTake(out var client) && client.IsConnected)
            return client;

        client = await CreateConnectionAsync(ct);
        return client;
    }

    public async Task ReleaseAsync(SmtpClient client)
    {
        try
        {
            if (client.IsConnected)
            {
                pool.Add(client);
            }
            else
            {
                client.Dispose();
            }
        }
        finally
        {
            semaphore.Release();
        }
    }

    private async Task<SmtpClient> CreateConnectionAsync(CancellationToken ct)
    {
        var client = new SmtpClient();

        try
        {
            var secureOption = settings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : settings.UseStartTls
                    ? SecureSocketOptions.StartTls
                    : SecureSocketOptions.None;

            await client.ConnectAsync(
                settings.Host,
                settings.Port,
                secureOption,
                ct);

            client.Timeout = settings.SmtpTimeoutSeconds * 1000;

            if (!string.IsNullOrWhiteSpace(settings.Username))
            {
                await client.AuthenticateAsync(
                    settings.Username,
                    settings.Password,
                    ct);
            }

            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) == 1)
            return;

        foreach (var client in pool)
            client.Dispose();

        pool.Clear();
        semaphore.Dispose();
    }
}
