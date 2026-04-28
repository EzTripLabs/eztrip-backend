using System.Linq;
using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos.Expenses;
using EzTrip.Api.Extensions;
using MediatR;
using Trips.Application.Expenses.Queries.GetExpenseById;
using Trips.Application.Expenses.Queries.GetExpenses;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Expenses.Commands.AddExpense;
using Trips.Application.Expenses.Commands.AddExpenseFromEvent;
using Trips.Application.Expenses.Commands.DeleteExpense;
using Trips.Application.Expenses.Commands.UpdateExpense;
using Trips.Domain.ValueObjects;
using EzTrip.Api.Dtos;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/expenses")]
public class ExpensesController : ControllerBase
{
	private readonly IMediator mediator;

	public ExpensesController(IMediator mediator) => this.mediator = mediator;

	[HttpPost]
	[ParticipantPermission(PermissionModule.Expenses.Add)]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddExpenseResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Add([FromRoute] Guid tripId, [FromBody] AddExpenseRequest request)
	{
		var userId = User.GetId();

		var command = new AddExpenseCommand(
			TripId: tripId,
			Title: request.Title,
			Description: request.Description,
			Category: request.Category,
			TotalAmount: request.TotalAmount,
			Currency: request.Currency,
			PaidByUserId: userId,
			ParticipantIds: request.ParticipantIds?.ToList() ?? []
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddExpenseResponse(result.Data));
	}

	[HttpPost("from-event")]
	[ParticipantPermission(PermissionModule.Expenses.Add)]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddExpenseResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> AddFromEvent([FromRoute] Guid tripId, [FromBody] AddExpenseFromEventRequest request)
	{
		var userId = User.GetId();

		var command = new AddExpenseFromEventCommand(
			TripId: tripId,
			EventId: request.EventId,
			Title: request.Title,
			Description: request.Description,
			Category: request.Category,
			TotalAmount: request.TotalAmount,
			Currency: request.Currency,
			PaidByUserId: userId
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddExpenseResponse(result.Data));
	}

	[HttpGet]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ExpenseDto>))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Get([FromRoute] Guid tripId)
	{
		var query = new GetExpensesQuery(TripId: tripId);

		var expenses = await mediator.Send(query).ConfigureAwait(false);

		return Ok(expenses.Select(ExpenseDto.FromEntity));
	}

	[HttpGet("{expenseId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseDto))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetById([FromRoute] Guid tripId, [FromRoute] Guid expenseId)
	{
		var query = new GetExpenseByIdQuery(TripId: tripId, ExpenseId: expenseId);

		var expense = await mediator.Send(query).ConfigureAwait(false);

		if (expense is null)
			return NotFound("Expense not found");

		return Ok(ExpenseDto.FromEntity(expense));
	}

	[HttpDelete("{expenseId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Delete([FromRoute] Guid tripId, [FromRoute] Guid expenseId)
	{
		var userId = User.GetId();

		var command = new DeleteExpenseCommand(
			TripId: tripId,
			ExpenseId: expenseId,
			RequesterUserId: userId
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPut("{expenseId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Update([FromRoute] Guid tripId, [FromRoute] Guid expenseId, [FromBody] UpdateExpenseRequest request)
	{
		var userId = User.GetId();

		var command = new UpdateExpenseCommand(
			TripId: tripId,
			ExpenseId: expenseId,
			RequesterUserId: userId,
			Title: request.Title,
			Description: request.Description,
			Category: request.Category,
			TotalAmount: request.TotalAmount,
			Currency: request.Currency,
			ParticipantIds: request.ParticipantIds?.ToList() ?? []
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}
}
