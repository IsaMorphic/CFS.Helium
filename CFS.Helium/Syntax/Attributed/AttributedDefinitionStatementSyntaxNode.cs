using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedDefinitionStatementSyntaxNode : AttributedStatementSyntaxNode
    {
        public new Context Context { get; }

        public AttributedIdentifierListSyntaxNode IdentifierList { get; }

        public AttributedExpressionSyntaxNode Expression { get; }

        public new DefinitionStatementSyntaxNode Inner =>
            (DefinitionStatementSyntaxNode)base.Inner;

        internal AttributedDefinitionStatementSyntaxNode(Context context, DefinitionStatementSyntaxNode inner) : base(context, inner)
        {
            Context = new Context(context);

            IdentifierList = inner.IdentifierList.CreateAttributed(context);

            if (IdentifierList.IdentifierCount > 1 && !Context.TryDefineMapping(IdentifierList.Identifiers[0].Name, Context.UndefinedValueType, Module))
            {
                throw new ParserException($"Redefinition of function value: {IdentifierList.Identifiers[0].NameToken}.");
            }

            foreach (AttributedIdentifierSyntaxNode parameterId in IdentifierList.Identifiers.Skip(1))
            {
                if (!Context.TryDefineMapping(parameterId.Name, Context.IntegerValueType, Module))
                {
                    throw new ParserException($"Redefinition of function parameter: {parameterId.NameToken}.");
                }
            }

            Expression = inner.Expression.CreateAttributed(Context);
            ValueType returnType = GetValueType();
            if (returnType is UndefinedValueType)
            {
                throw new ParserException($"Recursively defined function has undefined return value: {IdentifierList.Identifiers[0].NameToken}.");
            }

            AttributedIdentifierSyntaxNode functionId = IdentifierList.Identifiers[0];
            if (functionId.Name != "_" && !context.TryDefineMapping(functionId.Name, returnType, Module))
            {
                throw new ParserException($"Redefinition of named value: {functionId.NameToken}.");
            }
        }

        public ValueType GetValueType()
        {
            if (IdentifierList.Identifiers.Length > 1)
            {
                return Context.GetFunctionValueType(
                    Expression.GetValueType(null),
                    IdentifierList.Identifiers.Length - 1
                    );
            }
            else
            {
                return Expression.GetValueType(null);
            }
        }

        public MemberDeclarationSyntax Transform()
        {
            ValueType valueType = GetValueType();
            if (valueType is FunctionValueType funcValueType)
            {
                TypeSyntax returnType = funcValueType.ReturnValueType.Transform();
                MethodDeclarationSyntax method = SyntaxFactory
                    .MethodDeclaration(returnType, IdentifierList.Identifiers[0].Name)
                    .AddModifiers(SyntaxFactory.ParseToken("public"), SyntaxFactory.ParseToken("static"))
                    .AddParameterListParameters(IdentifierList.Identifiers
                        .Skip(1).Select(x =>
                            SyntaxFactory.Parameter(SyntaxFactory.ParseToken(x.Name))
                            .WithType(SyntaxFactory.ParseTypeName("int")))
                        .ToArray())
                    .WithBody(SyntaxFactory.Block(
                        SyntaxFactory.ReturnStatement(Expression.Transform(null))
                        ));
                return method;
            }
            else
            {
                // TODO: Create static readonly fields for non-function values
            }
        }
    }
}
