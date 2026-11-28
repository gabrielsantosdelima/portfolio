namespace Portfolio.Application.Contact;

public sealed record ContactMessageRequest(string? Name, string? Email, string? Message, string? Website);
