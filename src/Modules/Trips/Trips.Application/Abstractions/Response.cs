namespace Trips.Application.Abstractions;

// TODO: Ainda acho que esse Response (ResultPattern) não está ideal, rever depois ...
public class Response
{
	public bool IsSuccess { get; }
	public bool IsFailure => !IsSuccess;
	public string? Error { get; }

	protected Response(bool isSuccess, string? error)
	{
		IsSuccess = isSuccess;
		Error = error;
	}

	public static Response Success() => new(true, null);
	public static Response Failure(string error) => new(false, error);
}

public class Response<T>
{
	public bool IsSuccess { get; }
	public bool IsFailure => !IsSuccess;
	public string? Error { get; }
	public T? Result { get; }

	private Response(bool isSuccess, T? value, string? error)
	{
		IsSuccess = isSuccess;
		Error = error;
		Result = value;
	}

	public static Response<T> Success(T value) => new(true, value, null);
	public static Response<T> Failure(string error) => new(false, default, error);

	public static implicit operator Response<T>(Response result)
		=> result.IsSuccess
			? Response<T>.Success(default!)
			: Response<T>.Failure(result.Error!);
}
