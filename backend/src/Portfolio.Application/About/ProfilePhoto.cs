namespace Portfolio.Application.About;

public sealed record ProfilePhoto(Stream Content, string ContentType, DateTimeOffset ModifiedAt);
