namespace SystemSoftwareLabs.Core.Lexing;

public sealed class PascalLexer
{
    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "array",
        "char",
        "do",
        "for",
        "int",
        "of",
        "type",
        "var"
    };

    private const string SingleCharacterSymbols = "(){};=<>[],+-*/";

    public IReadOnlyList<Token> Tokenize(string source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var tokens = new List<Token>();
        var offset = 0;

        while (offset < source.Length)
        {
            var current = source[offset];

            if (char.IsWhiteSpace(current))
            {
                offset++;
                continue;
            }

            if (current == '/' && Peek(source, offset + 1) == '/')
            {
                offset = SkipToNextLine(source, offset + 2);
                continue;
            }

            // The recovered labs also treated '$' as a line-comment marker.
            if (current == '$')
            {
                offset = SkipToNextLine(source, offset + 1);
                continue;
            }

            if (IsIdentifierStart(current))
            {
                var start = offset++;
                while (offset < source.Length && IsIdentifierPart(source[offset]))
                {
                    offset++;
                }

                var value = source[start..offset];
                var kind = Keywords.Contains(value) ? TokenKind.Keyword : TokenKind.Identifier;
                tokens.Add(new Token(kind, value, start));
                continue;
            }

            if (char.IsDigit(current))
            {
                var start = offset++;
                while (offset < source.Length && char.IsDigit(source[offset]))
                {
                    offset++;
                }

                tokens.Add(new Token(TokenKind.Integer, source[start..offset], start));
                continue;
            }

            if (current == ':' && Peek(source, offset + 1) == '=')
            {
                tokens.Add(new Token(TokenKind.Assignment, ":=", offset));
                offset += 2;
                continue;
            }

            if (current == ':' || SingleCharacterSymbols.Contains(current))
            {
                tokens.Add(new Token(TokenKind.Symbol, current.ToString(), offset));
                offset++;
                continue;
            }

            throw new LexicalException(current, offset);
        }

        return tokens;
    }

    private static char? Peek(string source, int offset) =>
        offset < source.Length ? source[offset] : null;

    private static int SkipToNextLine(string source, int offset)
    {
        while (offset < source.Length && source[offset] != '\n')
        {
            offset++;
        }

        return offset;
    }

    private static bool IsIdentifierStart(char character) =>
        character == '_' || char.IsLetter(character);

    private static bool IsIdentifierPart(char character) =>
        character == '_' || char.IsLetterOrDigit(character);
}
