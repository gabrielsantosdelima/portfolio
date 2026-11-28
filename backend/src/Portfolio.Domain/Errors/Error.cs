namespace Portfolio.Domain.Errors;

public sealed record Error(string Code, string Description, ErrorCategory Category);
