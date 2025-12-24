namespace Lab5.Presentation.Http.Models;

public sealed record CreateUserSessionRequest(long AccountId, string PinCode);