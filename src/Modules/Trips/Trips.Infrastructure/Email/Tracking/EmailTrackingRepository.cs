using System.Data;
using Dapper;
using Npgsql;
using Shared.Kernel.Email.Abstractions;
using Shared.Kernel.Email.Models;

namespace Trips.Infrastructure.Email.Tracking;

public sealed class EmailTrackingRepository : IEmailTrackingRepository
{
	private readonly IDbConnection connection;

	public EmailTrackingRepository(IDbConnection connection)
	{
		this.connection = connection;
	}

	public async Task InsertAsync(EmailMessage message, CancellationToken ct = default)
	{
		const string sql = """
            INSERT INTO eztrip_email.email_tracking (
                id, message_id, email_type, recipient_email, recipient_language,
                status, subject, retry_count, max_retries
            ) VALUES (
                @Id, @MessageId, @EmailType, @RecipientEmail, @RecipientLanguage,
                'Queued', @Subject, 0, 5
            )
            ON CONFLICT (message_id) DO NOTHING
            """;

		await connection.ExecuteAsync(sql, new
		{
			Id = Guid.CreateVersion7(),
			MessageId = message.MessageId,
			EmailType = message.Type.ToString(),
			RecipientEmail = message.To,
			RecipientLanguage = message.Language,
			Subject = message.Subject
		}, commandTimeout: 5);
	}

	public async Task UpdateStatusAsync(
		Guid messageId,
		EmailTrackingStatus status,
		string? error = null,
		int? retryCount = null,
		CancellationToken ct = default)
	{
		var sql = status switch
		{
			EmailTrackingStatus.Sent => """
                UPDATE eztrip_email.email_tracking
                SET status = 'Sent', sent_at = NOW()
                WHERE message_id = @MessageId
                """,
			EmailTrackingStatus.Failed => """
                UPDATE eztrip_email.email_tracking
                SET status = 'Failed', failed_at = NOW(),
                    last_error = @Error, retry_count = @RetryCount
                WHERE message_id = @MessageId
                """,
			_ => """
                UPDATE eztrip_email.email_tracking
                SET status = @Status
                WHERE message_id = @MessageId
                """
		};

		await connection.ExecuteAsync(sql, new
		{
			MessageId = messageId,
			Status = status.ToString(),
			Error = error,
			RetryCount = retryCount
		}, commandTimeout: 5);
	}

	public async Task InsertDeadLetterAsync(Guid messageId, string finalError, CancellationToken ct = default)
	{
		const string sql = """
            INSERT INTO eztrip_email.email_dead_letter (id, message_id, final_error)
            VALUES (@Id, @MessageId, @FinalError)
            """;

		await connection.ExecuteAsync(sql, new
		{
			Id = Guid.CreateVersion7(),
			MessageId = messageId,
			FinalError = finalError
		}, commandTimeout: 5);
	}

	public async Task<bool> ExistsAsync(Guid messageId, CancellationToken ct = default)
	{
		const string sql = """
            SELECT COUNT(1) FROM eztrip_email.email_tracking
            WHERE message_id = @MessageId
            """;

		var count = await connection.ExecuteScalarAsync<int>(sql, new
		{
			MessageId = messageId
		}, commandTimeout: 5);

		return count > 0;
	}
}
