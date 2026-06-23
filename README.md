# Console.CommandLine

![NET](https://img.shields.io/badge/NET-10.0-green.svg)
![License](https://img.shields.io/badge/License-MIT-blue.svg)
![VS2026](https://img.shields.io/badge/Visual%20Studio-2026-white.svg)
![Version](https://img.shields.io/badge/Version-1.0.2026.0-yellow.svg)

## Projekt 
Parsen einer typsicheren CommandLine mit Hilfe-Darstellung

## Hinweis
Der Source ist soll auch einfache Art und Weise die Funktionen eines Features zeigen. Der Source ist so geschrieben, das so wenig wie möglich zusätzliche NuGet-Pakete benötigt werden.

## Features

Die Hilfeseite ist immer vorhanden und wird aus den Helptexten der Attribute `CommandLineOption` gelesen.

|App|Command Line|Beschreibung|
|:------|:-----------|
|app.exe| /h /? -h --help |Hilfe aufrufen |

Diese Parameter sind spezifisch zur Anwendung und nur als Beispiel zu sehen
Definiert werden diese in einer CommandlnLine Option Klasse

|App|Command Line|Beschreibung|
|:------|:-----------|
|app.exe| -v --verbose|Ausführliche Ausgabe |

### Command Line Optionen

Verwendung von folgenden Datentypen

- string, int, long, double, decimal, bool, DateTime, TimeSpan
- Guid, Enum, List<T>

## Beispielsource

In der CommandlnLine Option Klasse werden die Spezifischen Typen erstellt, die in der Anwendung als Command Line Parameter verwendet werden sollen.

```csharp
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
```

Verwendung des `CommandLineParser` in einer Konsolen Anwendunt

```csharp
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
```

# Versionshistorie
![Version](https://img.shields.io/badge/Version-1.0.2026.0-yellow.svg)
- Migration auf NET 10
