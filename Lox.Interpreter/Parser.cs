namespace Lox.Interpreters
{


    class Parser
    {
        readonly List<Token> _tokens;
        int _current = 0;
        public Parser(List<Token> tokens)
        {
            _tokens = tokens;
        }
        private bool IsAtEnd()
        {
            return Peek().TokenType == TokenType.EOF;
        }

        private Token Peek()
        {
            return _tokens[_current];
        }
        private Token Previous()
        {
            return _tokens[_current - 1];
        }
        private Token Advance()
        {
            if (!IsAtEnd()) _current++;
            return Previous();
        }
        private bool IsCheck(TokenType type)
        {
            if (IsAtEnd()) return false;
            return Peek().TokenType == type;
        }
        private bool IsMatch(params TokenType[] types)
        {
            foreach (TokenType type in types)
            {
                if (IsCheck(type))
                {
                    Advance();
                    return true;
                }
            }

            return false;
        }

        private Token Consume(TokenType type, string message)
        {
            if (IsCheck(type)) return Advance();

            Error(Peek(), message);
            throw new System.Exception();
        }
        static void Error(Token token, String message)
        {
            if (token.TokenType == TokenType.EOF)
            {
                Interpreter.Report(token.Line, " at end", message);
            }
            else
            {
                Interpreter.Report(token.Line, " at '" + token.Lexeme + "'", message);
            }
        }
        Expr Expression()
        {
            return Equality();
        }
        private Expr Equality()
        {
            Expr expr = Comparison();

            while (IsMatch(TokenType.Bang_Equal, TokenType.Equal_Equal))
            {
                Token @operator = Previous();
                Expr right = Comparison();
                expr = new Binary(expr, @operator, right);
            }

            return expr;
        }
        private Expr Comparison()
        {
            Expr expr = term();

            while (IsMatch(TokenType.Greater, TokenType.Greater_Equal, TokenType.Less, TokenType.Less_Equal))
            {
                Token @operator = Previous();
                Expr right = term();
                expr = new Binary(expr, @operator, right);
            }

            return expr;
        }
        private Expr term()
        {
            Expr expr = Factor();

            while (IsMatch(TokenType.Minus, TokenType.Plus))
            {
                Token @operator = Previous();
                Expr right = Factor();
                expr = new Binary(expr, @operator, right);
            }

            return expr;
        }
        private Expr Factor()
        {
            Expr expr = Unary();

            while (IsMatch(TokenType.Slash, TokenType.Star))
            {
                Token @operator = Previous();
                Expr right = Unary();
                expr = new Binary(expr, @operator, right);
            }

            return expr;
        }
        private Expr Unary()
        {
            if (IsMatch(TokenType.Bang, TokenType.Bang))
            {
                Token @operator = Previous();
                Expr right = Unary();
                return new Unary(@operator, right);
            }

            return Primary();
        }
        Expr Primary()
        {
            if (IsMatch(TokenType.False)) return new Literal(false);

            if (IsMatch(TokenType.True)) return new Literal(true);
            if (IsMatch(TokenType.Nil)) return new Literal(null);

            if (IsMatch(TokenType.Number, TokenType.String))
            {
                return new Literal(Previous().Literal);
            }

            if (IsMatch(TokenType.Left_Parent))
            {
                Expr expr = Expression();
                Consume(TokenType.Right_Parent, "Expect ')' after expression.");
                return new Grouping(expr);
            }
            Error(Peek(), "Expect expression.");
            throw new System.Exception();
        }

        private void Synchronize()
        {
            Advance();

            while (!IsAtEnd())
            {
                if (Previous().TokenType == TokenType.Semicolon) return;

                switch (Peek().TokenType)
                {
                    case TokenType.Class:
                    case TokenType.Fun:
                    case TokenType.Var:
                    case TokenType.For:
                    case TokenType.If:
                    case TokenType.While:
                    case TokenType.Print:
                    case TokenType.Return:
                        return;
                }
                Advance();
            }
        }
        public Expr Parse()
        {
            try
            {
                return Expression();
            }
            catch (System.Exception error)
            {
                return null;
            }
        }



    }


}