//-----------------------------------------------------------------------
// <copyright file="Program.cs" company="Lifeprojects.de">
//     Class: Program
//     Copyright © Lifeprojects.de 2026
// </copyright>
// <Template>
// 	Version 3.0.2026.2, 15.04.2026
// </Template>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>23.06.2026 06:45:52</date>
//
// <summary>
// Konsolen Applikation dient zur demonstration des Command Line Parser 
// </summary>
//-----------------------------------------------------------------------

namespace Console.CommandLine
{
    using Console.CommandLine.Features;
    /* Imports from NET Framework */
    using System;

    public class Program
    {
        public Program()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;
        }

        private static void Main(string[] args)
        {
            try
            {
                var options = CommandLineParser.Parse<ProgramOptions>(args);

                Console.WriteLine($"Datei   : {options.Dateiname}");
                Console.WriteLine($"Wait    : {options.Wait}");
                Console.WriteLine($"Verbose : {options.Verbose}");
                Console.WriteLine($"Modus   : {options.Modus}");
                Console.WriteLine($"Dateien   : {options.Dateien}");
                Console.WriteLine($"Ids   : {options.Ids}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();

                CommandLineParser.PrintHelp<ProgramOptions>();
            }
        }
    }

    public enum Modus
    {
        Quick,
        Normal,
        Full
    }

    public class ProgramOptions
    {
        [CommandLineOption("dateiname", HelpText = "Zu verarbeitende Datei", Required = true)]
        public string? Dateiname { get; set; }

        [CommandLineOption("wait", HelpText = "Wartezeit in Sekunden")]
        public int Wait { get; set; }

        [CommandLineOption("verbose", HelpText = "Ausführliche Ausgabe")]
        public bool Verbose { get; set; }

        [CommandLineOption("modus", HelpText = "Verarbeitungsmodus")]
        public Modus Modus { get; set; }

        [CommandLineOption("dateien", HelpText = "Mehrere Dateien")]
        public List<string> Dateien { get; set; } = [];

        [CommandLineOption("ids", HelpText = "Liste von IDs")]
        public List<int> Ids { get; set; } = [];
    }
}
