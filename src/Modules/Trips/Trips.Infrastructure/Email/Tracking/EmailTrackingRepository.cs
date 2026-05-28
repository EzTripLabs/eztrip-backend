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
            INSERT INTO email.email_tracking (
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
                UPDATE email.email_tracking
                SET status = 'Sent', sent_at = NOW() AT TIME ZONE 'UTC'
                WHERE message_id = @MessageId
                """,
			EmailTrackingStatus.Failed => """
                UPDATE email.email_tracking
                SET status = 'Failed', failed_at = NOW() AT TIME ZONE 'UTC',
                    last_error = @Error, retry_count = @RetryCount
                WHERE message_id = @MessageId
                """,
			_ => """
                UPDATE email.email_tracking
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

	public async Task DeadLetterAsync(Guid messageId, string finalError, int retryCount, CancellationToken ct = default)
	{
		connection.Open();

		using (var tx = connection.BeginTransaction())
		{
			try
			{
				const string updateSql = """
                UPDATE email.email_tracking
                SET status = 'DeadLettered', failed_at = NOW() AT TIME ZONE 'UTC',
                    last_error = @Error, retry_count = @RetryCount
                WHERE message_id = @MessageId
                """;

				await connection.ExecuteAsync(updateSql, new
				{
					MessageId = messageId,
					Error = finalError,
					RetryCount = retryCount
				}, tx, commandTimeout: 5);

				const string insertSql = """
                INSERT INTO email.email_dead_letter (id, message_id, final_error)
                VALUES (@Id, @MessageId, @FinalError)
                """;

				await connection.ExecuteAsync(insertSql, new
				{
					Id = Guid.CreateVersion7(),
					MessageId = messageId,
					FinalError = finalError
				}, tx, commandTimeout: 5);

				tx.Commit();
			}
			catch
			{
				tx.Rollback();
				throw;
			}
			finally
			{
				connection.Close();
			}
		}
	}

	public async Task<bool> ExistsAsync(Guid messageId, CancellationToken ct = default)
	{
		const string sql = """
            SELECT COUNT(1) FROM email.email_tracking
            WHERE message_id = @MessageId
            """;

		var count = await connection.ExecuteScalarAsync<int>(sql, new
		{
			MessageId = messageId
		}, commandTimeout: 5);

		return count > 0;
	}
}
