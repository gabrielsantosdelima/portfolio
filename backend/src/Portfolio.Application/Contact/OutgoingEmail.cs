namespace Portfolio.Application.Contact;

public sealed record OutgoingEmail(string ReplyToName, string ReplyToAddress, string Subject, string TextBody);
