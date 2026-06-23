namespace Console.CommandLine.Features
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class CommandLineOptionAttribute : Attribute
    {
        public string Name { get; }

        public string ShortName { get; init; }

        public string HelpText { get; init; } = string.Empty;

        public bool Required { get; init; }

        public CommandLineOptionAttribute(string name)
        {
            Name = name;
        }
    }
}
