

using System.Runtime.CompilerServices;

namespace Lox.Interpreters
{

    enum TokenType
    {
        //Single-character tokens
        Left_Parent, Right_Parent, Left_Brace, Right_Brace,
        Comma, Dot, Minus, Plus, Semicolon, Slash, Star,

        //One or two character tokens,
        Bang, Bang_Equal,
        Equal, Equal_Equal,
        Greater, Greater_Equal,
        Less, Less_Equal,

        //Literals
        Identifier, String, Number,

        //Keywords
        And, Class, Else, False, Fun, For, If, Nil, Or,
        Print, Return, Super, This, True, Var, While,

        EOF
    }

    record Token(TokenType TokenType, string Lexeme, object? Literal, int Line)
    {
        public override string ToString()
        {
            return TokenType + " " + Lexeme + " " + Literal;
        }
    }
    class Scanner
    {
        static readonly Dictionary<string, TokenType> s_keywords;
        static Scanner()
        {
            s_keywords = [];

            foreach (var en in System.Enum.GetValues<TokenType>())
            {
                if (en >= TokenType.And && en <= TokenType.While)
                {
                    s_keywords.Add(System.Enum.GetName(en)!.ToLower()!, en);
                }
            }

        }
        public readonly string source;
        public readonly List<Token> tokens;
        private int start = 0;
        private int current = 0;
        private int line = 1;
        public Scanner(string source, List<Token> tokens)
        {
            this.source = source;
            this.tokens = tokens;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool IsAtEnd()
        {
            return current >= source.Length;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        char Advance()
        {
            return source[current++];
        }
        private void AddToken(TokenType type)
        {
            AddToken(type, null);
        }

        private void AddToken(TokenType type, object? literal)
        {
            String text = source.Substring(start, current);
            tokens.Add(new Token(type, text, literal, line));
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private char Peek()
        {
            if (IsAtEnd()) return '\0';
            return source[current];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private char PeekNext()
        {
            var next = current + 1;
            if (next >= source.Length) return '\0';
            return source[next];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool IsMatch(char expected)
        {
            if (IsAtEnd()) return false;
            if (source[current] != expected) return false;
            current++;
            return true;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }
        void String()
        {
            while (Peek() != '"' && !IsAtEnd())
            {
                if (Peek() == '\n') line++;
                Advance();
            }
            if (IsAtEnd())
            {
                Interpreter.Error(line, "Unterminated string.");
                return;
            }
            //Closing "
            Advance();

            string value = source.Substring(start + 1, current - 1);
            AddToken(TokenType.String, value);
        }
        void Number()
        {
            while (IsDigit(Peek())) Advance();
            if (Peek() == '.' && IsDigit(PeekNext()))
            {
                //move pass '.'
                Advance();
                while (IsDigit(Peek())) Advance();
            }
            AddToken(TokenType.Number, double.Parse(source.Substring(start, current)));

        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static bool IsAlpha(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_';
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static bool IsAlphaNumeric(char c)
        {
            return IsAlpha(c) || IsDigit(c);
        }

        void Identifier()
        {
            while (IsAlphaNumeric(Peek())) Advance();
            string text = source.Substring(start, current);
            if (s_keywords.TryGetValue(text, out var type))
                AddToken(type);
            else
                AddToken(TokenType.Identifier);
        }

        void ScanToken()
        {
            char c = Advance();
            switch (c)
            {
                case '(': AddToken(TokenType.Left_Parent); break;
                case ')': AddToken(TokenType.Right_Parent); break;
                case '{': AddToken(TokenType.Left_Brace); break;
                case '}': AddToken(TokenType.Right_Brace); break;
                case ',': AddToken(TokenType.Comma); break;
                case '.': AddToken(TokenType.Dot); break;
                case '-': AddToken(TokenType.Minus); break;
                case '+': AddToken(TokenType.Plus); break;
                case ';': AddToken(TokenType.Semicolon); break;
                case '*': AddToken(TokenType.Star); break;

                case '!':
                    AddToken(IsMatch('=') ? TokenType.Bang_Equal : TokenType.Bang);
                    break;
                case '=':
                    AddToken(IsMatch('=') ? TokenType.Equal_Equal : TokenType.Equal);
                    break;
                case '<':
                    AddToken(IsMatch('=') ? TokenType.Less_Equal : TokenType.Less);
                    break;
                case '>':
                    AddToken(IsMatch('=') ? TokenType.Greater_Equal : TokenType.Greater);
                    break;
                case '/':
                    if (IsMatch('/'))
                    {
                        //Skip Comments
                        while (Peek() != '\n' && !IsAtEnd()) Advance();
                    }
                    else if (IsMatch('*'))
                    {
                        //Skip Comments
                        while (!IsAtEnd())
                        {
                            if (Peek() == '\n')
                            {
                                line++;
                            }
                            if (Peek() == '*' && PeekNext() == '/')
                            {
                                Advance();
                                Advance();
                                return;
                            }

                            Advance();
                        }

                        Interpreter.Error(line, "Unterminated comment.");

                    }
                    else
                    {
                        AddToken(TokenType.Slash);
                    }
                    break;

                case ' ':
                case '\r':
                case '\t':
                    //Ignore whitespace
                    break;
                case '\n':
                    line++;
                    break;
                case '"':
                    String();
                    break;


                default:
                    if (IsDigit(c))
                        Number();
                    else if (IsAlpha(c))
                        Identifier();
                    else
                        Interpreter.Error(line, "Unexpected character.");
                    break;
            }
        }

        public void Scan()
        {
            while (!IsAtEnd())
            {
                start = current;
                ScanToken();
            }
            tokens.Add(new Token(TokenType.EOF, string.Empty, null, line));

        }

    };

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