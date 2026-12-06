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

        internal AttributedDefinitionStatementSyntaxNode(Context context, AttributedModuleSyntaxNode module, DefinitionStatementSyntaxNode inner) : base(context, module, inner)
        {
            Context = new Context(context);

            IdentifierList = inner.IdentifierList.CreateAttributed(context);

            if (IdentifierList.IdentifierCount > 1 && !Context.TryDefineMapping(IdentifierList.Identifiers[0].Name, 
                Context.GetFunctionValueType(Context.UndefinedValueType, IdentifierList.IdentifierCount - 1), Module))
            {
                throw new ParserException($"Redefinition of function value: {IdentifierList.Identifiers[0].NameToken}.");
            }

            foreach (AttributedIdentifierSyntaxNode parameterId in IdentifierList.Identifiers.Skip(1))
            {
                if (!Context.TryDefineMapping(parameterId.Name, Context.IntegerValueType, null))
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
            else if (functionId.Name == "_" && returnType is FunctionValueType) 
            {
                throw new ParserException($"Declaration of anonymous function value: {functionId.NameToken}.");
            }
        }

        public ValueType GetValueType()
        {
            if (IdentifierList.Identifiers.Length > 1)
            {
                ValueType exprValueType = Expression.GetValueType(null);
                FunctionValueType funcValueType = exprValueType as FunctionValueType;
                return Context.GetFunctionValueType(
                    funcValueType?.ReturnValueType ?? exprValueType,
                    IdentifierList.Identifiers.Length - 1 +
                    (funcValueType?.Multiplicity ?? 0));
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
                Context context = new Context(Expression.Context);
                ExpressionSyntaxNode expr = Expression.Inner;
                if (expr is CompoundExpressionSyntaxNode cExpr)
                {
                    for (int i = IdentifierList.IdentifierCount - 1; i < funcValueType.Multiplicity; i++)
                    {
                        cExpr = cExpr.AppendRight(new IdentifierSyntaxNode($"param{i + 1}", null));
                        context.TryDefineMapping($"param{i + 1}", context.IntegerValueType, null);
                    }
                    expr = cExpr;
                }

                TypeSyntax returnType = funcValueType.ReturnValueType.Transform();
                (ExpressionSyntax returnExpr, ValueType _) = expr.CreateAttributed(context).Transform(null);
                MethodDeclarationSyntax method = SyntaxFactory
                    .MethodDeclaration(returnType, IdentifierList.Identifiers[0].Name)
                    .AddModifiers(SyntaxFactory.ParseToken("public"), SyntaxFactory.ParseToken("static"))
                    .AddParameterListParameters(Enumerable.Range(1, funcValueType.Multiplicity).Select(i =>
                    {
                        if (i < IdentifierList.IdentifierCount && IdentifierList.Identifiers[i].Name != "_")
                        {
                            return SyntaxFactory.Parameter(SyntaxFactory.Identifier(IdentifierList.Identifiers[i].Name))
                                .WithType(SyntaxFactory.ParseTypeName("long"));
                        }
                        else
                        {
                            return SyntaxFactory.Parameter(SyntaxFactory.Identifier($"param{i}"))
                                .WithType(SyntaxFactory.ParseTypeName("long"));
                        }
                    }).ToArray())
                    .WithBody(SyntaxFactory.Block(
                        SyntaxFactory.ReturnStatement(returnExpr)
                        ));
                return method;
            }
            else
            {
                return SyntaxFactory.FieldDeclaration(SyntaxFactory.VariableDeclaration(valueType.Transform())
                    .AddVariables(SyntaxFactory.VariableDeclarator(IdentifierList.Identifiers[0].Name)
                        .WithInitializer(SyntaxFactory.EqualsValueClause(Expression.Transform(null).Item1))
                        ))
                    .AddModifiers(SyntaxFactory.ParseToken("public"), 
                        SyntaxFactory.ParseToken("static"), 
                        SyntaxFactory.ParseToken("readonly"));
            }
        }
    }
}
