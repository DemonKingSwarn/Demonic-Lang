
public static class Lexer
{
    public enum TokenType
    {
        Number,
        Identifier,
        Equals,
        OpenParen,
        CloseParen,
        BinaryOperator,
        Let,
    }

    static readonly Dictionary<string, TokenType> KEYWORDS = new Dictionary<string, TokenType>()
    {
        ["let"] = TokenType.Let,
    };

    public interface Token
    {
        string value { get; }
        TokenType type { get; }
    }

    static Token TokenMaker(string value, TokenType type)
    {
        return new SimpleToken(value, type);
    }

    static bool IsAlpha(string src)
    {
        bool alphabet = (src.ToUpper() != src.ToLower());
        return alphabet;
    }

    static bool IsInt(string str)
    {
        int c = Convert.ToUInt16(str[0]);
        int[] bounds = { Convert.ToUInt16('0'), Convert.ToUInt16('9') };
        bool itIsInt = (c >= bounds[0] && c <= bounds[1]);
        return itIsInt;
    }

    static bool IsSkippable(string str)
    {
        bool skippable = (str == " " || str == "\n" || str == "\t");
        return skippable;
    }

    public static List<Token> Tokenize(string sourceCode)
    {
        List<Token> tokens = new List<Token>();
        List<char> src = new List<char>(sourceCode.ToCharArray());

        // build each token till EOF
        while (src.Count > 0)
        {
            if (src[0] == '(')
            {
                tokens.Add(TokenMaker(src[0].ToString(), TokenType.OpenParen));
                src.RemoveAt(0);
            }
            else if (src[0] == ')')
            {
                tokens.Add(TokenMaker(src[0].ToString(), TokenType.CloseParen));
                src.RemoveAt(0);
            }
            else if (src[0] == '+' || src[0] == '-' || src[0] == '*' || src[0] == '/')
            {
                tokens.Add(TokenMaker(src[0].ToString(), TokenType.BinaryOperator));
                src.RemoveAt(0);
            }
            else if (src[0] == '=')
            {
                tokens.Add(TokenMaker(src[0].ToString(), TokenType.Equals));
                src.RemoveAt(0);
            }
            else
            {
                // Handle multicharacter tokens
                
                // Build number token
                if (IsInt(src[0].ToString()))
                {
                    string num = "";
                    while (src.Count > 0 && IsInt(src[0].ToString()))
                    {
                        num += src[0];
                        src.RemoveAt(0);
                    }
                    
                    tokens.Add(TokenMaker(num, TokenType.Number));
                }
                // Build identifier token
                else if (IsAlpha(src[0].ToString()))
                {
                    string ident = "";
                    while (src.Count > 0 && IsAlpha(src[0].ToString()))
                    {
                        ident += src[0];
                        src.RemoveAt(0);
                    }
                    
                    // check for reserved keywords
                    if (KEYWORDS.TryGetValue(ident, out var reserved))
                    {
                        tokens.Add(TokenMaker(ident, reserved));
                    }
                    else
                    {
                        tokens.Add(TokenMaker(ident, TokenType.Identifier));
                    }
                    
                }
                else if (IsSkippable((src[0].ToString())))
                {
                    src.RemoveAt(0);
                }
                else
                {
                    Console.WriteLine($"Unrecognized character found in source: {src[0]}");
                    Environment.Exit(1);
                }
            }
        }

        return tokens;
    }
}

public class SimpleToken : Lexer.Token
{
    public string value { get; private set; }
    public Lexer.TokenType type { get; private set; }

    public SimpleToken(string value, Lexer.TokenType type)
    {
        this.value = value;
        this.type = type;
    }

    public override string ToString()
    {
        return $"{{ value: \"{value}\", type: {type} }}";
    }
}
