using System;

namespace ConsoleAppDP;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Chytrý termostat - Systém obrazovek (Template Method Pattern Demo)");
        Console.WriteLine("=".PadRight(60, '='));

        // Vytvoření různých obrazovek
        ScreenBase temperatureScreen = new TemperatureSettingsScreen(19.5, 22.0);
        ScreenBase ecoScreen = new EcoModeScreen(true, 23.5);
        ScreenBase scheduleScreen = new ScheduleScreen();

        // Simulace přepínání mezi obrazovkami
        // Každá obrazovka automaticky provede: 
        // 1. Inicializaci HW -> 2. Vlastní obsah -> 3. Uvolnění paměti

        Console.WriteLine("\n*** Uživatel vybírá: Nastavení teploty ***");
        temperatureScreen.Display();

        Console.WriteLine("\n\n*** Uživatel vybírá: Úsporný režim ***");
        ecoScreen.Display();

        Console.WriteLine("\n\n*** Uživatel vybírá: Rozvrh vytápění ***");
        scheduleScreen.Display();

        Console.WriteLine("\n" + "=".PadRight(60, '='));
        Console.WriteLine("Konec demonstrace.");
        Console.WriteLine("\nKlíčové pozorování:");
        Console.WriteLine("- Každá obrazovka AUTOMATICKY prochází třífázovým protokolem.");
        Console.WriteLine("- Programátor obrazovky NEMŮŽE zapomenout na krok 1 nebo 3.");
        Console.WriteLine("- Programátor definuje POUZE krok 2 (RenderContent).");
    }
}
