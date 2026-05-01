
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
            Parser parser = new Parser(tokens);
            var expression = parser.Parse();
            if (s_isHadError) return;
            Console.WriteLine(new AstPrinter().Print(expression));
        }

        public static void Error(int line, string msg)
        {
            Report(line, string.Empty, msg);
        }
        public static void Report(int line, string where, string msg)
        {
            Console.WriteLine($"[line {line}] Error {where}: {msg}");
            s_isHadError = true;
        }

    }

}