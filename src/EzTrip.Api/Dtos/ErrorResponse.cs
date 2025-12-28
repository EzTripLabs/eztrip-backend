using Trips.Application.Abstractions;

namespace EzTrip.Api.Dtos;

public class ErrorResponse
{
	public IEnumerable<ErrorMessage> ErrorMessages { get; set; }


	public ErrorResponse(IEnumerable<ErrorMessage> errorMessages) => ErrorMessages = errorMessages;
	public ErrorResponse(ErrorMessage errorMessage) => ErrorMessages = [errorMessage];
	public ErrorResponse(string errorMessage) => ErrorMessages = [errorMessage];
	public ErrorResponse(Result result) : this(result.Errors.Select(e => new ErrorMessage(e.Message, e.MessageValues))) { }
	public ErrorResponse(IEnumerable<Error> errors) : this(errors.Select(e => new ErrorMessage(e.Message, e.MessageValues))) { }

	public static ErrorResponse FromResult<T>(Result<T> result) => new(result.Errors.Select(e => new ErrorMessage(e.Message, e.MessageValues)));
	public static ErrorResponse FromResult(Result result) => new(result.Errors.Select(e => new ErrorMessage(e.Message, e.MessageValues)));
}

public class ErrorMessage
{
	public string Message { get; set; }
	public Dictionary<string, string> MessageValues { get; set; }


	public ErrorMessage(string message, Dictionary<string, string> messageValues)
	{
		Message = message;
		MessageValues = messageValues;
	}

	public static implicit operator ErrorMessage(string errorMessage) => new ErrorMessage(errorMessage, default);
}
