using System;
using System.Collections.Generic;
using System.Linq;

namespace Trips.Domain.Entities.Trip.Expense;

public class Expense
{
    public Guid Id { get; private set; }
    public Guid TripId { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string Category { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; }
    public Guid PaidByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public List<ExpenseAssignment> Assignments { get; private set; } = new();

    public Expense() { }

    public static Expense Create(
        Guid tripId,
        string title,
        string? description,
        string category,
        decimal totalAmount,
        string currency,
        Guid paidByUserId,
        List<Guid> participantIds
    )
    {
        var expense = new Expense
        {
            Id = Guid.CreateVersion7(),
            TripId = tripId,
            Title = title,
            Description = description ?? string.Empty,
            Category = category,
            TotalAmount = totalAmount,
            Currency = currency,
            PaidByUserId = paidByUserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        if (participantIds is null || participantIds.Count == 0)
            return expense;

        var count = participantIds.Count;
        var share = Math.Round(totalAmount / count, 2);

        for (var i = 0; i < participantIds.Count; i++)
        {
            var userId = participantIds[i];
            var owed = (i == participantIds.Count - 1) ? totalAmount - share * (count - 1) : share;

            expense.Assignments.Add(ExpenseAssignment.Create(expense.Id, userId, owed));
        }

        return expense;
    }

    public void Update(
        string title,
        string? description,
        string category,
        decimal totalAmount,
        string currency,
        Guid paidByUserId
    )
    {
        Title = title;
        Description = description ?? string.Empty;
        Category = category;
        TotalAmount = totalAmount;
        Currency = currency;
        PaidByUserId = paidByUserId;
        UpdatedAt = DateTime.UtcNow;
    }
}
