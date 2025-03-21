using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Syntax
{
    public class DefinitionStatementSyntaxNode : StatementSyntaxNode,
        IAttributed<AttributedDefinitionStatementSyntaxNode>
    {
        public IdentifierListSyntaxNode IdentifierList { get; }

        public ExpressionSyntaxNode Expression { get; }

        private DefinitionStatementSyntaxNode(IdentifierListSyntaxNode identifierList, ExpressionSyntaxNode expression)
        {
            IdentifierList = identifierList;
            Expression = expression;
        }

        protected override AttributedStatementSyntaxNode CreateAttributedCore(Context context) =>
            CreateAttributed(context);

        public new AttributedDefinitionStatementSyntaxNode CreateAttributed(Context context) =>
            new AttributedDefinitionStatementSyntaxNode(context, this);

        internal new static DefinitionStatementSyntaxNode Parse(Parser parser)
        {
            IdentifierListSyntaxNode list = IdentifierListSyntaxNode.Parse(parser);
            ExpressionSyntaxNode expr = ExpressionSyntaxNode.Parse(parser);
            if (expr != null)
            {
                return new DefinitionStatementSyntaxNode(list, expr);
            }
            else
            {
                throw new ParserException("Unexpected end of input: definition statement should always contain an expression.");
            }
        }
    }
}
