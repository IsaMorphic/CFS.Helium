using CFS.Helium.Analysis;
using CFS.Helium.Parsing;
using CFS.Helium.Syntax;
using CFS.Helium.Syntax.Attributed;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CFS.Helium.Generation
{
    public class Compiler
    {
        private readonly Dictionary<string, ModuleSyntaxNode> moduleMapping;

        public Compiler()
        {
            moduleMapping = new Dictionary<string, ModuleSyntaxNode>();
        }

        public bool TryAddModule(TextReader reader, string fileName)
        {
            try
            {
                ModuleSyntaxNode module = Parser.ParseModule(reader, fileName);
                moduleMapping.Add(module.Name, module);
                return true;
            }
            catch (ArgumentException) 
            {
                return false;
            }
        }

        public IReadOnlyDictionary<string, AttributedModuleSyntaxNode> VerifyAll()
        {
            Dictionary<string, AttributedModuleSyntaxNode> attrModuleMapping = 
                new Dictionary<string, AttributedModuleSyntaxNode>();
            foreach (KeyValuePair<string, ModuleSyntaxNode> kv in moduleMapping)
            {
                string moduleName = kv.Key;
                ModuleSyntaxNode module = kv.Value;

                Context context = new Context();
                foreach (IdentifierSyntaxNode importModuleId in module.Statements
                    .TakeWhile(x => !(x is ModuleStatementSyntaxNode))
                    .Select(x => x as ImportStatementSyntaxNode)
                    .Where(x => x != null)
                    .Select(x => x.Identifier))
                {
                    if (importModuleId.Name != moduleName && moduleMapping.TryGetValue(importModuleId.Name, out ModuleSyntaxNode importModule))
                    {
                        AttributedModuleSyntaxNode attrImportModule = importModule.CreateAttributed(context);
                        if (!attrModuleMapping.ContainsKey(importModuleId.Name))
                        {
                            attrModuleMapping.Add(importModuleId.Name, attrImportModule);
                        }
                    }
                    else
                    {
                        throw new ParserException($"Undefined module name: {importModuleId.NameToken}");
                    }
                }

                AttributedModuleSyntaxNode attrModule = module.CreateAttributed(context);
                if (!attrModuleMapping.ContainsKey(moduleName))
                {
                    attrModuleMapping.Add(moduleName, attrModule);
                }
            }
            return attrModuleMapping;
        }
    }
}
