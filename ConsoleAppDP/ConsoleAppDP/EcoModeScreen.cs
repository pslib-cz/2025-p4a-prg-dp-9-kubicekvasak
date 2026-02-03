using System;

namespace ConsoleAppDP;

/// <summary>
/// Konkrétní obrazovka pro úsporný režim
/// Dědí od ScreenBase a implementuje pouze RenderContent()
/// </summary>
public class EcoModeScreen : ScreenBase
{
    private readonly bool _isEcoModeActive;
    private readonly double _savings;

    public EcoModeScreen(bool isActive, double savings)
    {
        _isEcoModeActive = isActive;
        _savings = savings;
    }

    protected override string GetScreenName() => "Úsporný režim";

    protected override void RenderContent()
    {
        Console.WriteLine("[KROK 2] Vykresluji obsah obrazovky...");
        string status = _isEcoModeActive ? "AKTIVNÍ ✓" : "NEAKTIVNÍ ✗";
        Console.WriteLine("  ╔════════════════════════════════════╗");
        Console.WriteLine("  ║     🌿  ÚSPORNÝ REŽIM              ║");
        Console.WriteLine("  ╠════════════════════════════════════╣");
        Console.WriteLine($"  ║  Stav: {status,-20}      ║");
        Console.WriteLine($"  ║  Úspora energie: {_savings,5:F1}%           ║");
        Console.WriteLine("  ╠════════════════════════════════════╣");
        Console.WriteLine("  ║       [ ZAPNOUT / VYPNOUT ]        ║");
        Console.WriteLine("  ╚════════════════════════════════════╝");
    }
}
