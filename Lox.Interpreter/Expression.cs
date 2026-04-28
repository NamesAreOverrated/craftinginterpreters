using System.Runtime.CompilerServices;
using System.Text;

namespace Lox.Interpreters
{
    public record AstPrinter : Expression.IVisitor<string>
    {
        private string Parenthesize(string name, params Expression[] expressions)
        {
            StringBuilder builder = new();
            builder.Append('(').Append(name);
            foreach (var expr in expressions)
            {
                builder.Append(' ');
                builder.Append(expr.Accept(this));
            }
            builder.Append(')');

            return builder.ToString();
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string Print(Expression expr)
        {
            return expr.Accept(this);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string VisitBinary(Binary binary)
        {
            return Parenthesize(binary.Operator.Lexeme, binary.Left, binary.Right);

        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string VisitGrouping(Grouping grouping)
        {
            return Parenthesize("group", grouping.Expression);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string VisitLiteral(Literal literal)
        {
            if (literal.Value == null) return "nill";
            return literal.Value.ToString()!;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string VisitUnary(Unary unary)
        {
            return Parenthesize(unary.Operator.Lexeme, unary.Expression);
        }
    }
    public abstract record Expression()
    {
        public interface IVisitor<T>
        {
            public T VisitBinary(Binary binary);
            public T VisitLiteral(Literal literal);
            public T VisitUnary(Unary unary);
            public T VisitGrouping(Grouping grouping);
        }
        public abstract T Accept<T>(IVisitor<T> visitor);
    }
    public record Literal(object Value) : Expression()
    {
        public override T Accept<T>(IVisitor<T> visitor)
        {
            return visitor.VisitLiteral(this);
        }
    }

    public record Unary(Token Operator, Expression Expression) : Expression()
    {
        public override T Accept<T>(IVisitor<T> visitor)
        {
            return visitor.VisitUnary(this);
        }
    }
    public record Binary(Expression Left, Token Operator, Expression Right) : Expression()
    {
        public override T Accept<T>(IVisitor<T> visitor)
        {
            return visitor.VisitBinary(this);

        }
    }

    public record Grouping(Expression Expression) : Expression()
    {
        public override T Accept<T>(IVisitor<T> visitor)
        {
            return visitor.VisitGrouping(this);
        }
    }





}