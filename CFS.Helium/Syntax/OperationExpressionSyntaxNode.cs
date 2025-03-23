using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class OperationExpressionSyntaxNode : ExpressionSyntaxNode,
        IAttributed<AttributedOperationExpressionSyntaxNode>
    {
        public Token OperationToken { get; }

        public OperationKind OperationKind { get; }

        public ExpressionSyntaxNode Expression { get; }

        internal OperationExpressionSyntaxNode(Token token, OperationKind kind, ExpressionSyntaxNode expression)
        {
            OperationToken = token;
            OperationKind = kind;
            Expression = expression;
        }

        protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedOperationExpressionSyntaxNode CreateAttributed(Context context) =>
            new AttributedOperationExpressionSyntaxNode(context, this);

        internal new static OperationExpressionSyntaxNode Parse(Parser parser)
        {
            Token token = parser.Lexer.GetCurrentToken();
            if (token?.Kind == TokenKind.Operator)
            {
                OperationKind kind;
                switch (token.Value)
                {
                    case "+":
                        kind = OperationKind.Add;
                        break;
                    case "-":
                        kind = OperationKind.Subtract;
                        break;
                    case "*":
                        kind = OperationKind.Multiply;
                        break;
                    case "/":
                        kind = OperationKind.Divide;
                        break;
                    case ">":
                        kind = OperationKind.GreaterThan;
                        break;
                    case "<":
                        kind = OperationKind.LessThan;
                        break;
                    case ">=":
                        kind = OperationKind.GreaterThanEqual;
                        break;
                    case "<=":
                        kind = OperationKind.LessThanEqual;
                        break;
                    case "==":
                        kind = OperationKind.Equal;
                        break;
                    case "!=":
                        kind = OperationKind.NotEqual;
                        break;
                    case "|":
                        kind = OperationKind.Select;
                        break;
                    case "..":
                        kind = OperationKind.Range;
                        break;
                    default:
                        throw new ParserException($"Expected operator and got \"{token}\" instead.");
                }
                ExpressionSyntaxNode expr = ExpressionSyntaxNode.Parse(parser);
                return new OperationExpressionSyntaxNode(token, kind, expr);
            }
            else
            {
                throw new ParserException($"Expected operator and got \"{token}\" instead.");
            }
        }
    }
}