namespace Trips.Application.Abstractions;

public class Result
{
	public bool IsSuccess { get; }
	public Error[] Errors { get; }

	private Result(bool isSuccess, Error[]? errors)
	{
		IsSuccess = isSuccess;
		Errors = errors ?? [];
	}

	public static Result Success() => new(true, null);
	public static Result Failure(Error error) => new(false, [error]);
	public static Result Failure(string errorMessage) => new(false, [new Error(errorMessage)]);
	public static Result Failure(string errorMessage, Dictionary<string, string> errorMessageValues) => new(false, [new Error(errorMessage, errorMessageValues)]);

	public static implicit operator Result(string errorMessage) => Result.Failure(errorMessage);
}

public class Result<TData>
{
	public bool IsSuccess { get; }
	public Error[] Errors { get; }
	public TData? Data { get; }

	private Result(bool isSuccess, TData? data, Error[]? errors)
	{
		IsSuccess = isSuccess;
		Errors = errors ?? [];
		Data = data;
	}

	public static Result<TData> Success(TData data) => new(true, data, null);
	public static Result<TData> Failure(Error error) => new(false, default, [error]);
	public static Result<TData> Failure(Error[] errors) => new(false, default, errors);

	public static implicit operator Result<TData>(Result result) => result.IsSuccess
		? Result<TData>.Success(default)
		: Result<TData>.Failure(result.Errors);

	public static implicit operator Result<TData>(string errorMessage) => Result<TData>.Failure(new Error(errorMessage));
}

public class Error
{
	public string Message { get; }
	public Dictionary<string, string> MessageValues { get; }

	public Error(string message, Dictionary<string, string> messageValues)
	{
		Message = message;
		MessageValues = messageValues;
	}

	public Error(string message) : this(message, null) { }
}
