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
// Konsolen Applikation dient zur Demonstration des Command Line Parser 
// </summary>
// <Remark>
// app.exe --Hilfe
// app.exe --verbose
// app.exe -f=test.txt oder -f test.txt oder app.exe --dateiname=test.txt
// app.exe --verbose --dateiname=test.txt --wait=10
// </Remark>
//-----------------------------------------------------------------------

namespace Console.CommandLine
{
    using Console.CommandLine.Features;
    /* Imports from NET Framework */
    using System;
    using System.ComponentModel.DataAnnotations;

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

                var resultDump = Console.ToDump(options);

                foreach (var (name, type, value) in resultDump)
                {
                    Console.WriteText($"{name} [{type.Name}] = {value}");
                }

                Console.Wait();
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
        None,
        Quick,
        Normal,
        Full
    }

    public sealed class ProgramOptions
    {
        [CommandLineOption("dateiname", ShortName = "f", HelpText = "Datei zur Verarbeitung")]

        [Required]
        public string Dateiname { get; set; }

        [CommandLineOption("wait", ShortName = "w", HelpText = "Wartezeit in Sekunden")]
        [Range(1, 3600)]
        public int Wait { get; set; }

        [CommandLineOption("modus", ShortName = "m", HelpText = "Verarbeitungsmodus")]
        public Modus Modus { get; set; }

        [CommandLineOption("verbose", ShortName = "v", HelpText = "Ausführliche Ausgabe")]
        public bool Verbose { get; set; }

        [CommandLineOption("dateien", HelpText = "Liste von Dateien")]
        public List<string> Dateien { get; set; } = [];

        [CommandLineOption("ids", HelpText = "Liste von IDs")]
        public List<int> Ids { get; set; } = [];
    }
}
