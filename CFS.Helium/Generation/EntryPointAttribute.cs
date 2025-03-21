using System;

namespace CFS.Helium.Generation
{
    [AttributeUsage(AttributeTargets.Method)]
    public class EntryPointAttribute : Attribute
    {
        public string ModuleName { get; }

        public EntryPointAttribute(string moduleName)
        {
            ModuleName = moduleName;
        }
    }
}
