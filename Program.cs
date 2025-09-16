using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string sourceFilePath = args[0];
        string source = File.ReadAllText(sourceFilePath);
        List<Lexer.Token> tokens = Lexer.Tokenize(source);
        
        foreach (var token in tokens)
        {
            Console.WriteLine(token);
        }
    }
}