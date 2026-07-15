namespace SystemSoftwareLabs.Core.Lexing;

public sealed record Token(TokenKind Kind, string Value, int Offset);
