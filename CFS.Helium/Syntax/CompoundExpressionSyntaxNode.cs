using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;
using System;

namespace CFS.Helium.Syntax
{
    public class CompoundExpressionSyntaxNode : ExpressionSyntaxNode,
        IAttributed<AttributedCompoundExpressionSyntaxNode>
    {
        public ValueExpressionSyntaxNode Value { get; }

        public ExpressionSyntaxNode Expression { get; }

        internal CompoundExpressionSyntaxNode(ValueExpressionSyntaxNode value, ExpressionSyntaxNode expression)
        {
            Value = value;
            Expression = expression;
        }

        protected override AttributedExpressionSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedCompoundExpressionSyntaxNode CreateAttributed(Context context) =>
            new AttributedCompoundExpressionSyntaxNode(context, this);

        internal new static CompoundExpressionSyntaxNode Parse(Parser parser)
        {
            return new CompoundExpressionSyntaxNode(ValueExpressionSyntaxNode.Parse(parser), ExpressionSyntaxNode.Parse(parser));
        }

        internal CompoundExpressionSyntaxNode AppendRight(ExpressionSyntaxNode rightExpr)
        {
            if (Expression is CompoundExpressionSyntaxNode cExpr)
            {
                return new CompoundExpressionSyntaxNode(Value, cExpr.AppendRight(rightExpr));
            }
            else if (Expression is ValueExpressionSyntaxNode vExpr)
            {
                return new CompoundExpressionSyntaxNode(Value, new CompoundExpressionSyntaxNode(vExpr, rightExpr));
            }
            else if (Expression is OperationExpressionSyntaxNode opExpr)
            {
                if (opExpr.Expression is CompoundExpressionSyntaxNode _cExpr)
                {
                    return new CompoundExpressionSyntaxNode(Value, new OperationExpressionSyntaxNode(opExpr.OperationToken, opExpr.OperationKind, _cExpr.AppendRight(rightExpr)));
                }
                else if (opExpr.Expression is ValueExpressionSyntaxNode _vExpr)
                {
                    return new CompoundExpressionSyntaxNode(Value, new OperationExpressionSyntaxNode(opExpr.OperationToken, opExpr.OperationKind, new CompoundExpressionSyntaxNode(_vExpr, rightExpr)));
                }
            }
            else if (Expression is null)
            {
                return new CompoundExpressionSyntaxNode(Value, rightExpr);
            }

            throw new ArgumentException($"Cannot {nameof(AppendRight)} on this instance of {nameof(CompoundExpressionSyntaxNode)}.");
        }
    }
}
