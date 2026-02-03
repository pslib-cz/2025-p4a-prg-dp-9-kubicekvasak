using System;

namespace ConsoleAppDP;

/// <summary>
/// Abstraktní základní třída pro obrazovku termostatu
/// 
/// TEMPLATE METHOD PATTERN:
/// - Definuje kostru algoritmu v metodě Display() (template method)
/// - Kroky InitializeHardware() a ReleaseMemory() jsou vynucené a neměnné
/// - Krok RenderContent() je abstraktní a musí být implementován potomky
/// - Zajišťuje správné pořadí kroků a nelze je vynechat
/// </summary>
public abstract class ScreenBase
{
    /// <summary>
    /// Template Method - definuje přesnou sekvenci kroků
    /// Tato metoda je "sealed" - potomci ji nemohou přepsat
    /// </summary>
    public void Display()
    {
        Console.WriteLine($"\n--- Přepínám na obrazovku: {GetScreenName()} ---\n");

        // Krok 1: Inicializace hardwaru (povinný, neměnný)
        InitializeHardware();

        // Krok 2: Vykreslení obsahu (definováno potomkem)
        RenderContent();

        // Krok 3: Uvolnění paměti (povinný, neměnný)
        ReleaseMemory();

        Console.WriteLine($"\n--- Obrazovka {GetScreenName()} dokončena ---");
    }

    /// <summary>
    /// Krok 1: Inicializace hardwaru - připojení k senzorům
    /// Implementováno v základní třídě, nelze přepsat
    /// </summary>
    private void InitializeHardware()
    {
        Console.WriteLine("[KROK 1] Inicializace hardwaru...");
        Console.WriteLine("  -> Připojuji se k teplotnímu senzoru...");
        Console.WriteLine("  -> Připojuji se k senzoru vlhkosti...");
        Console.WriteLine("  -> Hardware úspěšně inicializován.");
    }

    /// <summary>
    /// Krok 2: Vykreslení obsahu - ABSTRAKTNÍ metoda
    /// Každá konkrétní obrazovka musí implementovat vlastní vzhled
    /// </summary>
    protected abstract void RenderContent();

    /// <summary>
    /// Krok 3: Uvolnění paměti - odpojení senzorů
    /// Implementováno v základní třídě, nelze přepsat
    /// </summary>
    private void ReleaseMemory()
    {
        Console.WriteLine("[KROK 3] Uvolňování paměti...");
        Console.WriteLine("  -> Odpojuji teplotní senzor...");
        Console.WriteLine("  -> Odpojuji senzor vlhkosti...");
        Console.WriteLine("  -> Paměť úspěšně uvolněna.");
    }

    /// <summary>
    /// Vrací název obrazovky pro výpisy
    /// </summary>
    protected abstract string GetScreenName();
}
