using System;

namespace ConsoleAppDP;

/// <summary>
/// Konkrétní obrazovka pro nastavení teploty
/// Dědí od ScreenBase a implementuje pouze RenderContent()
/// Kroky 1 a 3 probíhají automaticky díky Template Method
/// </summary>
public class TemperatureSettingsScreen : ScreenBase
{
    private readonly double _currentTemperature;
    private readonly double _targetTemperature;

    public TemperatureSettingsScreen(double currentTemp, double targetTemp)
    {
        _currentTemperature = currentTemp;
        _targetTemperature = targetTemp;
    }

    protected override string GetScreenName() => "Nastavení teploty";

    protected override void RenderContent()
    {
        Console.WriteLine("[KROK 2] Vykresluji obsah obrazovky...");
        Console.WriteLine("  ╔════════════════════════════════════╗");
        Console.WriteLine("  ║     🌡️  NASTAVENÍ TEPLOTY          ║");
        Console.WriteLine("  ╠════════════════════════════════════╣");
        Console.WriteLine($"  ║  Aktuální teplota: {_currentTemperature,5:F1}°C        ║");
        Console.WriteLine($"  ║  Cílová teplota:   {_targetTemperature,5:F1}°C        ║");
        Console.WriteLine("  ╠════════════════════════════════════╣");
        Console.WriteLine("  ║    [−]     22.0°C     [+]          ║");
        Console.WriteLine("  ╚════════════════════════════════════╝");
    }
}
