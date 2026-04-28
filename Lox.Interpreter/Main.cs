
namespace Lox.Interpreters
{
    public static class Interpreter
    {
        static bool s_isHadError = false;
        static void Main(string[] args)
        {
            int i = 0;
            foreach (var item in args)
            {
                Console.WriteLine($"{i++}: {args[i]}");
            }
            if (args.Length > 1)

            {
                Console.WriteLine("Usage: cslox [script]. Press enter to exit.");
                Console.ReadKey();
            }
            else if (args.Length == 1)
            {
                RunFile(args[0]);
            }
            else
            {
                RunPrompt();
            }

            var expression = new Binary(
                new Unary(
                    new Token(TokenType.Minus, "-", null, 1),
                    new Literal(123)
                    ),

                new Token(TokenType.Star, "*", null, 1),

                new Grouping(
                    new Literal(45.67))
                    );

            Console.WriteLine(new AstPrinter().Print(expression));
        }

        static void RunFile(string filePath)
        {
            Run(File.ReadAllText(filePath));
            if (s_isHadError) Environment.Exit(65);
        }
        static void RunPrompt()
        {
            for (; ; )
            {
                Console.Write(">");
                if (Console.ReadLine() is not { } line || line != "exit")
                    break;
                Run(line);
            }

        }

        static void Run(string code)
        {
            Scanner scanner = new(code, new());
            scanner.Scan();
            var tokens = scanner.tokens;
            foreach (var token in tokens)
            {
                Console.WriteLine(token.Lexeme);
                s_isHadError = false;
            }
        }

        public static void Error(int line, string msg)
        {
            Report(line, string.Empty, msg);
        }
        static void Report(int line, string where, string msg)
        {
            Console.WriteLine($"[line {line}] Error {where}: {msg}");
            s_isHadError = true;
        }

    }

}