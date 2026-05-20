using System.Data;
using Dapper;
using Shared.Kernel.Email.Abstractions;

namespace Trips.Infrastructure.Email.Unsubscribe;

public sealed class EmailUnsubscribeRepository : IEmailUnsubscribeRepository
{
    private readonly IDbConnection connection;

    public EmailUnsubscribeRepository(IDbConnection connection)
    {
        this.connection = connection;
    }

    public async Task InsertUnsubscribeAsync(string email, string? reason = null, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO email.email_unsubscribe (id, email, reason)
            VALUES (@Id, @Email, @Reason)
            ON CONFLICT (email) DO UPDATE
                SET reason = COALESCE(@Reason, email_unsubscribe.reason),
                    unsubscribed_at = NOW() AT TIME ZONE 'UTC'
            """;

        await connection.ExecuteAsync(sql, new
        {
            Id = Guid.CreateVersion7(),
            Email = email,
            Reason = reason
        }, commandTimeout: 5);
    }

    public async Task<bool> IsUnsubscribedAsync(string email, CancellationToken ct = default)
    {
        const string sql = """
            SELECT 1 FROM email.email_unsubscribe
            WHERE email = @Email
            """;

        var count = await connection.ExecuteScalarAsync<int>(sql, new
        {
            Email = email
        }, commandTimeout: 5);

        return count > 0;
    }
}
