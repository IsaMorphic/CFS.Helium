using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedModuleSyntaxNode
    {
        public Context Context { get; }

        public ModuleSyntaxNode Inner { get; }

        public string Name => Inner.Name;

        public AttributedStatementSyntaxNode[] Statements { get; }

        internal AttributedModuleSyntaxNode(Context context, ModuleSyntaxNode inner)
        {
            Context = context;
            Inner = inner;

            foreach (DefinitionStatementSyntaxNode def in Inner.Statements
                .Select(x => x as DefinitionStatementSyntaxNode)
                .Where(x => x?.IdentifierList.IdentifierCount > 1)) 
            {
                IdentifierSyntaxNode functionId = def.IdentifierList.Identifiers[0];
                ValueType returnType = Context.GetFunctionValueType(Context.UndefinedValueType, def.IdentifierList.IdentifierCount - 1);
                if (functionId.Name != "_" && !Context.TryDefineMapping(functionId.Name, returnType, this))
                {
                    throw new ParserException($"Redefinition of named value: {functionId.NameToken}.");
                }
                else if (functionId.Name == "_")
                {
                    throw new ParserException($"Declaration of anonymous function value: {functionId.NameToken}.");
                }
            }

            Statements = inner.Statements
                .Select(x => x.CreateAttributed(context, this))
                .ToArray();

            if (Statements.TakeWhile(x => !(x is AttributedModuleStatementSyntaxNode))
                .Any(x => x is AttributedDefinitionStatementSyntaxNode))
            {
                throw new ParserException($"Definition statements can only appear after the module declaration.");
            }

            if (Statements.SkipWhile(x => !(x is AttributedModuleStatementSyntaxNode))
                .Skip(1).Any(x => x is AttributedImportStatementSyntaxNode))
            {
                throw new ParserException($"Import statements can only appear before the module declaration.");
            }
        }

        public ClassDeclarationSyntax Transform()
        {
            ClassDeclarationSyntax @class =
                SyntaxFactory.ClassDeclaration(Name)
                .AddModifiers(
                    SyntaxFactory.ParseToken("public"),
                    SyntaxFactory.ParseToken("static")
                    );

            MemberDeclarationSyntax[] members = Statements
                .Where(x => x is AttributedDefinitionStatementSyntaxNode)
                .Cast<AttributedDefinitionStatementSyntaxNode>()
                .Where(x => x.IdentifierList.Identifiers[0].Name != "_")
                .Select(x => x.Transform())
                .ToArray();

            return @class.AddMembers(members);
        }
    }
}
