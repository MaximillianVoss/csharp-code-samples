namespace SystemSoftwareLabs.Core.Lexing;

public sealed class LexicalException : FormatException
{
    public LexicalException(char character, int offset)
        : base($"Unsupported character '{character}' at offset {offset}.")
    {
        Character = character;
        Offset = offset;
    }

    public char Character { get; }

    public int Offset { get; }
}
