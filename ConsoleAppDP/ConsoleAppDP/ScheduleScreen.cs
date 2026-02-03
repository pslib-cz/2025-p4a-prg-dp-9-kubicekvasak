using System;

namespace ConsoleAppDP;

/// <summary>
/// Konkrétní obrazovka pro rozvrh vytápění
/// Další příklad implementace Template Method
/// </summary>
public class ScheduleScreen : ScreenBase
{
    protected override string GetScreenName() => "Rozvrh vytápění";

    protected override void RenderContent()
    {
        Console.WriteLine("[KROK 2] Vykresluji obsah obrazovky...");
        Console.WriteLine("  ╔════════════════════════════════════╗");
        Console.WriteLine("  ║     📅  ROZVRH VYTÁPĚNÍ            ║");
        Console.WriteLine("  ╠════════════════════════════════════╣");
        Console.WriteLine("  ║  Po-Pá  06:00-08:00  →  22°C       ║");
        Console.WriteLine("  ║  Po-Pá  08:00-17:00  →  18°C       ║");
        Console.WriteLine("  ║  Po-Pá  17:00-22:00  →  21°C       ║");
        Console.WriteLine("  ║  So-Ne  08:00-23:00  →  20°C       ║");
        Console.WriteLine("  ╠════════════════════════════════════╣");
        Console.WriteLine("  ║         [ UPRAVIT ROZVRH ]         ║");
        Console.WriteLine("  ╚════════════════════════════════════╝");
    }
}
