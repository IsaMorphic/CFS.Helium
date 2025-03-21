using Microsoft.CodeAnalysis;
using System.IO;

namespace CFS.Helium.Generation
{
    [Generator]
    public class EntryPointSourceGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            var moduleValuesProvider = context.AdditionalTextsProvider.Collect()
                .SelectMany((x, ct) =>
                {
                    Compiler compiler = new Compiler();
                    foreach (AdditionalText additionalText in x)
                    {
                        using (StringReader reader = new StringReader(additionalText.GetText().ToString()))
                        {
                            if (!compiler.TryAddModule(reader))
                            {
                                throw new CompilerException($"Duplicate input module found in file: \"{additionalText.Path}\"");
                            }
                        }
                    }
                    return compiler.VerifyAll().Values;
                });

            context.RegisterSourceOutput(moduleValuesProvider, (ctx, mod) =>
            {
                ctx.AddSource($"{mod.Name}.cs", string.Empty);
            });
        }
    }
}
