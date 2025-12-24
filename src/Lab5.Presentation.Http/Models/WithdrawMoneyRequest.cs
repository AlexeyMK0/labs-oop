namespace Lab5.Presentation.Http.Models;

public sealed record WithdrawMoneyRequest(decimal Amount, Guid SessionId);