namespace EzTrip.Api.Dtos.Expenses;

public class UpdateExpenseRequest
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; }
    public Guid PaidByUserId { get; set; }
}
