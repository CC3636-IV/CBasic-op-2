using System;
using Spectre.Console;

namespace CBasic_op_2;

class Program
{
    static void Main(string[] args)
    {
        var now = DateTime.Now;
        var hour = now.Hour;

        string greeting = hour switch
        {
            >= 5 and < 12 => "Good morning",
            >= 12 and < 18 => "Good afternoon",
            >= 18 and < 22 => "Good evening",
            _ => "Good night",
        };

        var name = AnsiConsole.Ask<string>("What's your name?");
        var safeName = Markup.Escape(name ?? string.Empty).Trim();

        var greetingText = string.IsNullOrWhiteSpace(safeName)
            ? $"[bold italic purple]{greeting}![/]"
            : $"[bold italic purple]{greeting},[/] [lightgoldenrod3]{safeName}![/]";

        AnsiConsole.MarkupLine(
            $"{greetingText} [springgreen1]The time is[/] [cyan]{now:HH:mm}.[/]"
        );
    }
}
