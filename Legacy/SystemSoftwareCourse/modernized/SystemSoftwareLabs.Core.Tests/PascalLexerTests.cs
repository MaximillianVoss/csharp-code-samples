using SystemSoftwareLabs.Core.Lexing;

namespace SystemSoftwareLabs.Core.Tests;

public sealed class PascalLexerTests
{
    private readonly PascalLexer _lexer = new();

    [Fact]
    public void TokenizesOriginalDeclarationShape()
    {
        const string source = "type M1 = int; var items: array[6,8] of char;";

        var tokens = _lexer.Tokenize(source);

        Assert.Equal(
            ["type", "M1", "=", "int", ";", "var", "items", ":", "array", "[", "6", ",", "8", "]", "of", "char", ";"],
            tokens.Select(token => token.Value));
        Assert.Equal(
            [
                TokenKind.Keyword,
                TokenKind.Identifier,
                TokenKind.Symbol,
                TokenKind.Keyword,
                TokenKind.Symbol,
                TokenKind.Keyword,
                TokenKind.Identifier,
                TokenKind.Symbol,
                TokenKind.Keyword,
                TokenKind.Symbol,
                TokenKind.Integer,
                TokenKind.Symbol,
                TokenKind.Integer,
                TokenKind.Symbol,
                TokenKind.Keyword,
                TokenKind.Keyword,
                TokenKind.Symbol
            ],
            tokens.Select(token => token.Kind));
    }

    [Theory]
    [InlineData("TYPE")]
    [InlineData("Type")]
    [InlineData("type")]
    public void RecognizesKeywordsCaseInsensitively(string source)
    {
        var token = Assert.Single(_lexer.Tokenize(source));

        Assert.Equal(TokenKind.Keyword, token.Kind);
    }

    [Fact]
    public void SkipsBothRecoveredLineCommentStyles()
    {
        const string source = "var a:int; // standard comment\n$ legacy comment\na := 12 / 3;";

        var tokens = _lexer.Tokenize(source);

        Assert.Equal(
            ["var", "a", ":", "int", ";", "a", ":=", "12", "/", "3", ";"],
            tokens.Select(token => token.Value));
    }

    [Fact]
    public void RecognizesAssignmentAsOneToken()
    {
        var assignment = _lexer.Tokenize("a := 42;")[1];

        Assert.Equal(TokenKind.Assignment, assignment.Kind);
        Assert.Equal(2, assignment.Offset);
    }

    [Fact]
    public void ReportsUnsupportedCharacterAndOffset()
    {
        var exception = Assert.Throws<LexicalException>(() => _lexer.Tokenize("var @"));

        Assert.Equal('@', exception.Character);
        Assert.Equal(4, exception.Offset);
    }

    [Fact]
    public void RejectsNullInput()
    {
        Assert.Throws<ArgumentNullException>(() => _lexer.Tokenize(null!));
    }
}
