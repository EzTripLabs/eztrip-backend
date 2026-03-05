using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos.Expenses;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Expenses.Command.AddExpense;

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

        return Ok();
    }
}
