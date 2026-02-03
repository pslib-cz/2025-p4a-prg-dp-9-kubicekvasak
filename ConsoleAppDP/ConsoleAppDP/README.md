Reseni - Chytry termostat s bezpecnostnim protokolem

Pouzity navrhovy vzor: Template Method (Sablonova metoda)

Proc jsme zvolili tento pristup:
Zadani vyzaduje, aby kazda obrazovka dodrzovala presny trifazovy protokol: (1) Inicializace HW, (2) Vykresleni obsahu, (3) Uvolneni pameti. Problem je, ze programatori casto zapominaji na krok 1 nebo 3, coz zpusobuje pady systemu. Potrebujeme zpusob, jak tento protokol napevno vynutit.

Template Method pattern je pro toto idealni:
- Zakladni trida (ScreenBase) definuje "sablonu" algoritmu v metode Display().
- Metoda Display() vola tri kroky v presnem poradi: InitializeHardware(), RenderContent(), ReleaseMemory().
- Kroky 1 a 3 jsou implementovany v zakladni tride a potomci je NEMOHOU prepsat (jsou private).
- Krok 2 (RenderContent) je abstraktni a MUSI byt implementovan kazdym potomkem.
- Programator obrazovky se stara POUZE o vzhled (krok 2), technicke kroky probihaji automaticky.

Struktura:
- ScreenBase = abstraktni trida s template metodou Display().
- TemperatureSettingsScreen = konkretni obrazovka pro nastaveni teploty.
- EcoModeScreen = konkretni obrazovka pro usporny rezim.
- ScheduleScreen = konkretni obrazovka pro rozvrh vytapeni.

Alternativni navrhy:
- Bez vzoru: Kazdy programator by musel rucne volat InitializeHardware() a ReleaseMemory(). Pri zapomenuti dojde k padu.
- S Template Method: Protokol je vynuteny automaticky, programator NEMUZE udelat chybu v poradi kroku.
