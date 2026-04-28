namespace Lox.Interpreters
{
    public enum TokenType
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

    public record Token(TokenType TokenType, string Lexeme, object? Literal, int Line)
    {
        public override string ToString()
        {
            return TokenType + " " + Lexeme + " " + Literal;
        }
    }

}