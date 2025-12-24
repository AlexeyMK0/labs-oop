namespace Lab5.Presentation.Http.Models;

public sealed record DepositMoneyRequest(decimal Amount, Guid SessionId);