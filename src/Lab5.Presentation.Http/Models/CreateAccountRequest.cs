namespace Lab5.Presentation.Http.Models;

public sealed record CreateAccountRequest(string PinCode, Guid SessionId);