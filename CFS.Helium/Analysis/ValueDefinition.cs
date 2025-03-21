using CFS.Helium.Syntax.Attributed;

namespace CFS.Helium.Analysis
{
    public class ValueDefinition
    {
        public string Name { get; }

        public ValueType Type { get; }

        public AttributedModuleSyntaxNode Module { get; }

        public ValueDefinition(string name, ValueType type, AttributedModuleSyntaxNode module) 
        {
            Name = name;
            Type = type;
            Module = module;
        }
    }
}