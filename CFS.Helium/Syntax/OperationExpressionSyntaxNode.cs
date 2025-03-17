using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax;

public class OperationExpressionSyntaxNode : ExpressionSyntaxNode, IParsable<OperationExpressionSyntaxNode>
{
    public Token OperationToken { get; }

    public OperationKind OperationKind { get; }

    public ExpressionSyntaxNode? Expression { get; }

    private OperationExpressionSyntaxNode(Token token, OperationKind kind, ExpressionSyntaxNode? expression)
    {
        OperationToken = token;
        OperationKind = kind;
        Expression = expression;
    }

    static OperationExpressionSyntaxNode? IParsable<OperationExpressionSyntaxNode>.Parse(Parser parser)
    {
        Token? token = parser.Lexer.GetCurrentToken();
        if(token?.Kind == TokenKind.Operator)
        {
            OperationKind kind = token.Value switch 
            {
                "+" => OperationKind.Add,
                "-" => OperationKind.Subtract,
                "*" => OperationKind.Multiply,
                "/" => OperationKind.Divide,
                ">" => OperationKind.GreaterThan,
                "<" => OperationKind.LessThan,
                ">=" => OperationKind.GreaterThanEqual,
                "<=" => OperationKind.LessThanEqual,
                "==" => OperationKind.Equal,
                "!=" => OperationKind.NotEqual,
                "|" => OperationKind.Select,
                ".." => OperationKind.Range,
                _ => throw new ParserException($"Expected operator and got \"{token}\" instead."),
            };
            ExpressionSyntaxNode? expr = parser.Parse<ExpressionSyntaxNode>();
            return new(token, kind, expr);
        }
        else
        {
            throw new ParserException($"Expected operator and got \"{token}\" instead.");
        }
    }
}