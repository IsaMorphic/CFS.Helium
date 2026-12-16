using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedIdentifierSyntaxNode : AttributedValueExpressionSyntaxNode
    {
        private static readonly IReadOnlyDictionary<string, string> _words =
            new Dictionary<string, string>
            {
                { "print", "Runtime.IO.Print" },
                { "println", "Runtime.IO.PrintLn" },
                { "read", "Runtime.IO.Read" },
                { "readn", "Runtime.IO.ReadN" },
                { "readall", "Runtime.IO.ReadAll" },
                { "args", "Runtime.IO.GetArgs" },
                { "create", "Runtime.Stack.Create" },
                { "delete", "Runtime.Stack.Delete" },
                { "pop", "Runtime.Stack.Pop" },
                { "get", "Runtime.Stack.Get" },
                { "peek", "Runtime.Stack.Peek" },
                { "push", "Runtime.Stack.Push" },
                { "rm", "Runtime.Stack.Remove" },
                { "ins", "Runtime.Stack.Insert" },
                { "set", "Runtime.Stack.Set" },
                { "clear", "Runtime.Stack.Clear" },
                { "count", "Runtime.Stack.Count" },
                { "iterate", "Runtime.Stack.Iterate" },
            };

        public string Name => Inner.Name;

        public Token NameToken => Inner.NameToken;

        public new IdentifierSyntaxNode Inner => (IdentifierSyntaxNode)base.Inner;

        internal AttributedIdentifierSyntaxNode(Context context, IdentifierSyntaxNode inner) : base(context, inner)
        {
        }

        protected override (ValueType, Token) GetValueTypeCore()
        {
            if (Context.TryGetMapping(Name, out ValueDefinition valueDefinition))
            {
                return (valueDefinition.Type, NameToken);
            }
            else
            {
                throw new ParserException($"Found use of undefined identifier: {NameToken}");
            }
        }

        protected override (ExpressionSyntax, ValueType) TransformCore()
        {
            bool foundSymbol = Context.TryGetMapping(Name, out ValueDefinition def);
            if (foundSymbol && def.Module != null)
            {
                return (SyntaxFactory.ParseExpression($"{def.Module.Name}.{Name}"), def.Type);
            }
            else if (foundSymbol)
            {
                if (_words.TryGetValue(def.Name, out string fullName))
                {
                    return (SyntaxFactory.ParseExpression(fullName), def.Type);
                }
                else
                {
                    return (SyntaxFactory.IdentifierName(Name), def.Type);
                }
            }
            else
            {
                throw new System.ArgumentException($"Attempt to call {nameof(TransformCore)} on undefined symbol: \"{Name}\"");
            }
        }
    }
}