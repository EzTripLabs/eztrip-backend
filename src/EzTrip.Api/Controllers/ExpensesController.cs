using System.Linq;
using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos.Expenses;
using EzTrip.Api.Extensions;
using MediatR;
using Trips.Application.Expenses.Queries.GetExpenseById;
using Trips.Application.Expenses.Queries.GetExpenses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Expenses.Commands.AddExpense;
using Trips.Application.Expenses.Commands.DeleteExpense;
using Trips.Application.Expenses.Commands.UpdateExpense;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/expenses")]
public class ExpensesController : ControllerBase
{
	private readonly IMediator mediator;

	public ExpensesController(IMediator mediator) => this.mediator = mediator;

	[HttpPost]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateExpenseResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(Dtos.ErrorResponse))]
	public async Task<IActionResult> Add([FromRoute] Guid tripId, [FromBody] AddExpenseRequest request)
	{
		var userId = User.GetId();

		var command = new AddExpenseCommand(
			tripId,
			request.Title,
			request.Description,
			request.Category,
			request.TotalAmount,
			request.Currency,
			userId,
			request.ParticipantIds ?? new List<Guid>()
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(Dtos.ErrorResponse.FromResult(result));

		return Ok(new CreateExpenseResponse(result.Data));
	}

	[HttpGet]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ExpenseDto>))]
	public async Task<IActionResult> Get([FromRoute] Guid tripId)
	{
		var query = new GetExpensesQuery(tripId);

		var expenses = await mediator.Send(query).ConfigureAwait(false);

		return Ok(expenses.Select(ExpenseDto.FromEntity));
	}

	[HttpGet("{expenseId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExpenseDto))]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetById([FromRoute] Guid tripId, [FromRoute] Guid expenseId)
	{
		var query = new GetExpenseByIdQuery(tripId, expenseId);

		var expense = await mediator.Send(query).ConfigureAwait(false);

		if (expense is null)
			return NotFound();

		return Ok(ExpenseDto.FromEntity(expense));
	}

	[HttpDelete("{expenseId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(Dtos.ErrorResponse))]
	public async Task<IActionResult> Delete([FromRoute] Guid tripId, [FromRoute] Guid expenseId)
	{
		var command = new DeleteExpenseCommand(tripId, expenseId);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(Dtos.ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPut("{expenseId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(Dtos.ErrorResponse))]
	public async Task<IActionResult> Update([FromRoute] Guid tripId, [FromRoute] Guid expenseId, [FromBody] UpdateExpenseRequest request)
	{
		var command = new UpdateExpenseCommand(
			tripId,
			expenseId,
			request.Title,
			request.Description,
			request.Category,
			request.TotalAmount,
			request.Currency,
			request.PaidByUserId,
			request.ParticipantIds ?? new List<Guid>()
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(Dtos.ErrorResponse.FromResult(result));

		return Ok();
	}
}
