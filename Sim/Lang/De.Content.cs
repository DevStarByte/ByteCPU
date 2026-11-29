namespace ByteCPU.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Content = new()
    {
        // Achievements (titles and descriptions; rank titles come from the Career table)
        ["Reach the rank Technician."] = "Erreiche den Rang Techniker.",
        ["Reach the rank Engineer."] = "Erreiche den Rang Ingenieur.",
        ["Reach the rank Senior engineer."] = "Erreiche den Rang Senior-Ingenieur.",
        ["Reach the rank Chip architect."] = "Erreiche den Rang Chiparchitekt.",
        ["First light"] = "Erstes Licht",
        ["Build your first gate: finish the Inverter lesson."] = "Bau dein erstes Gatter: Schließe die Lektion „Inverter“ ab.",
        ["Graduate"] = "Absolvent",
        ["Finish the basics tutorial."] = "Schließe das Grundlagen-Tutorial ab.",
        ["Elephant"] = "Elefantengedächtnis",
        ["Finish the Memory chapter."] = "Schließe das Kapitel „Speicher“ ab.",
        ["On the payroll"] = "Auf der Gehaltsliste",
        ["Deliver your first contract."] = "Liefere deinen ersten Auftrag ab.",
        ["Contractor"] = "Auftragnehmer",
        ["Deliver 10 contracts."] = "Liefere 10 Aufträge ab.",
        ["Completionist"] = "Komplettierer",
        ["Deliver every contract."] = "Liefere jeden Auftrag ab.",
        ["Thrifty"] = "Sparfuchs",
        ["Back for more"] = "Nachschlag",
        ["Rebuild a delivered contract more cheaply and earn the difference."] = "Bau einen abgelieferten Auftrag günstiger nach und kassiere die Differenz.",
        ["NAND purist"] = "NAND-Purist",
        ["Deliver a contract built from nothing but NAND gates."] = "Liefere einen Auftrag ab, der nur aus NAND-Gattern besteht.",
        ["Madness"] = "Wahnsinn",
        ["Finish every tutorial lesson using nothing but NAND gates (plus the clock: a REG or a CLK)."] = "Schließe jede Tutorial-Lektion nur mit NAND-Gattern ab (plus Takt: ein REG oder ein CLK).",
        ["Measure twice"] = "Zweimal messen",
        ["Deliver a contract on your first test run."] = "Liefere einen Auftrag gleich beim ersten Testlauf ab.",
        ["Refactor"] = "Refactoring",
        ["Beat your own best part count on a level you've already solved."] = "Unterbiete deine beste Bauteilzahl in einem Level, das du schon gelöst hast.",
        ["Night shift"] = "Nachtschicht",
        ["Deliver a contract between midnight and 5 a.m."] = "Liefere einen Auftrag zwischen Mitternacht und 5 Uhr morgens ab.",
        ["Inventor"] = "Erfinder",
        ["Save your first custom chip."] = "Speichere deinen ersten eigenen Chip.",
        ["Chip collector"] = "Chipsammler",
        ["Save 5 custom chips."] = "Speichere 5 eigene Chips.",
        ["Chip off the old block"] = "Ganz der Papa",
        ["Save a custom chip that contains another custom chip."] = "Speichere einen eigenen Chip, der einen anderen eigenen Chip enthält.",
        ["Total recall"] = "Totale Erinnerung",
        ["Save a custom chip with memory inside."] = "Speichere einen eigenen Chip mit Speicher darin.",
        ["Pass it on"] = "Weitersagen",
        ["Copy a board as a share code."] = "Kopiere eine Platine als Teilen-Code.",
        ["Borrowed brilliance"] = "Geliehenes Genie",
        ["Import a board from a share code."] = "Importiere eine Platine aus einem Teilen-Code.",
        ["Margin notes"] = "Randnotizen",
        ["Write a note on a board."] = "Schreib eine Notiz auf eine Platine.",
        ["Clockwork"] = "Uhrwerk",
        ["Run the clock for 100 ticks."] = "Lass den Takt 100 Taktschritte laufen.",
        ["Overclocked"] = "Übertaktet",
        ["Run the clock for 1,000 ticks."] = "Lass den Takt 1.000 Taktschritte laufen.",
        ["Second thoughts"] = "Bedenken",
        ["Undo 25 times."] = "Mach 25-mal etwas rückgängig.",

        // Workshop
        ["Build the inside of your chip. The terminals on the left and right become its pins. When it does what you want, save it: it turns into a part you can use in contracts and the sandbox, priced at what its parts cost."]
            = "Bau das Innere deines Chips. Die Anschlüsse links und rechts werden zu seinen Pins. Wenn er tut, was du willst, speichere ihn: Er wird zu einem Bauteil, das du in Aufträgen und in der Sandbox nutzen kannst, zum Preis seiner Bauteile.",
        ["Your own chip, built in the workshop."] = "Dein eigener Chip, gebaut in der Werkstatt.",
        ["This chip holds {0} bits of memory. A chip can hold at most {1} (for example 6 REGs or 3 COUNT2s)."] = "Dieser Chip enthält {0} Bit Speicher. Ein Chip darf höchstens {1} enthalten (zum Beispiel 6 REGs oder 3 COUNT2s).",
        ["Too many inputs for this much memory: inputs plus memory bits can be at most {0}."] = "Zu viele Eingänge für so viel Speicher: Eingänge plus Speicherbits dürfen höchstens {0} sein.",
        ["A trace loops back into its own chain without passing through memory. Remove it before saving."] = "Eine Leitung führt in ihre eigene Kette zurück, ohne durch Speicher zu gehen. Entferne sie vor dem Speichern.",
        ["Give the chip a name."] = "Gib dem Chip einen Namen.",
        ["Keep the name to {0} characters."] = "Der Name darf höchstens {0} Zeichen haben.",
        ["Use letters, digits, spaces, - or _ in the name."] = "Verwende im Namen Buchstaben, Ziffern, Leerzeichen, - oder _.",
        ["There's already a part called {0}."] = "Es gibt schon ein Bauteil namens {0}.",
        ["A chip needs 1 to {0} inputs."] = "Ein Chip braucht 1 bis {0} Eingänge.",
        ["A chip needs 1 to {0} outputs."] = "Ein Chip braucht 1 bis {0} Ausgänge.",
        ["Pin names need 1 to {0} characters."] = "Pin-Namen brauchen 1 bis {0} Zeichen.",
        ["Use letters, digits or _ in pin names."] = "Verwende in Pin-Namen Buchstaben, Ziffern oder _.",
        ["Every pin needs its own name."] = "Jeder Pin braucht einen eigenen Namen.",

        // Share codes
        ["That doesn't look like a ByteCPU code. Codes start with BCPU1:"] = "Das sieht nicht nach einem ByteCPU-Code aus. Codes beginnen mit BCPU1:",
        ["That code is damaged or incomplete. Try copying it again."] = "Der Code ist beschädigt oder unvollständig. Versuch, ihn noch einmal zu kopieren.",

        // Updater
        ["Installed with pacman: updates come with sudo pacman -Syu."] = "Mit pacman installiert: Updates kommen mit sudo pacman -Syu.",
        ["Updates work in copies installed with the ByteCPU installer."] = "Updates funktionieren nur mit dem ByteCPU-Installer.",
        ["Checking for updates…"] = "Suche nach Updates …",
        ["You have the latest version."] = "Du hast die neueste Version.",
        ["Downloading version {0}…"] = "Lade Version {0} herunter …",
        ["Version {0} is ready. Restart to update."] = "Version {0} ist bereit. Starte neu, um zu aktualisieren.",
        ["Couldn't check for updates ({0}). Try again later."] = "Konnte nicht nach Updates suchen ({0}). Versuch es später noch einmal.",

        // Coach
        ["Click NAND in the parts bar above the board."] = "Klick in der Bauteilleiste über der Platine auf NAND.",
        ["Click on the board to drop the NAND."] = "Klick auf die Platine, um das NAND abzulegen.",
        ["Drag from the pin on A to the NAND's a input. Then drag from A again to its b input."] = "Zieh vom Pin an A zum Eingang a des NAND. Zieh dann noch einmal von A zu seinem Eingang b.",
        ["Drag from the NAND's output pin on its right edge to OUT."] = "Zieh vom Ausgangspin des NAND an seiner rechten Kante zu OUT.",
        ["Click A to flip it between 0 and 1. OUT should always show the opposite."] = "Klick auf A, um zwischen 0 und 1 zu wechseln. OUT sollte immer das Gegenteil zeigen.",
        ["Press Run tests in the panel on the right to check every case."] = "Drück rechts im Panel auf „Tests starten“, um jeden Fall zu prüfen.",
        ["New part: NOT. A NAND followed by a NOT gives you AND. Place one of each."] = "Neues Bauteil: NOT. Ein NAND mit einem NOT dahinter ergibt AND. Platziere je eins.",
        ["Wire A and B into the NAND, the NAND into the NOT, and the NOT into OUT."] = "Verbinde A und B mit dem NAND, das NAND mit dem NOT und das NOT mit OUT.",
        ["Run tests when you're ready."] = "Starte die Tests, wenn du bereit bist.",
        ["New part: REG, a 1-bit memory. Place one from the parts bar."] = "Neues Bauteil: REG, ein 1-Bit-Speicher. Platziere eins aus der Bauteilleiste.",
        ["Wire IN to the REG's d input, and its q output to OUT."] = "Verbinde IN mit dem Eingang d des REG und seinen Ausgang q mit OUT.",
        ["Use the clock controls on the board: flip IN, then press Step. OUT catches up one tick later."] = "Nutze die Taktsteuerung auf der Platine: Schalte IN um und drück dann „Schritt“. OUT zieht einen Takt später nach.",
        ["Run tests. The timing diagram on the right shows every tick."] = "Starte die Tests. Das Zeitdiagramm rechts zeigt jeden Takt.",
        ["Your first contract. The client's brief is on the right. Build what it asks for."] = "Dein erster Auftrag. Das Briefing des Kunden steht rechts. Bau, was verlangt wird.",
        ["An input can be wired straight to an output when the logic is that simple."] = "Ein Eingang darf direkt mit einem Ausgang verbunden werden, wenn die Logik so einfach ist.",
        ["Run tests to deliver. The client pays when every case passes."] = "Starte die Tests, um abzuliefern. Der Kunde zahlt, wenn jeder Fall besteht.",

        // Truth table
        ["Inputs"] = "Eingänge",
        ["Outputs"] = "Ausgänge",
        ["Wanted"] = "Soll",
        ["Yours"] = "Ist",

        // Board
        ["Click more pins to connect this wire to them. Let go of Ctrl to finish."] = "Klick weitere Pins an, um diese Leitung mit ihnen zu verbinden. Lass Strg los, um fertig zu werden.",
        ["Release to drop {0}."] = "Loslassen, um {0} abzulegen.",
        ["Click to place {0}. Hold Shift to place several. Right-click or Esc cancels."] = "Klick, um {0} zu platzieren. Halte Umschalt, um mehrere zu platzieren. Rechtsklick oder Esc bricht ab.",
        ["Drag pin to pin to wire (hold Ctrl to keep wiring). Drag empty space to select. Right-click removes, right-drag pans. C over a wire or part colors it. Ctrl+Z undo, Ctrl+C / Ctrl+V copy and paste. Double-click a part to look inside, or a note to edit it."]
            = "Zieh von Pin zu Pin für eine Leitung (Strg halten, um weiterzuverbinden). Zieh auf freier Fläche, um auszuwählen. Rechtsklick entfernt, Rechtsziehen verschiebt. C über einer Leitung oder einem Bauteil färbt es. Strg+Z Rückgängig, Strg+C / Strg+V Kopieren und Einfügen. Doppelklick auf ein Bauteil zeigt sein Inneres, auf eine Notiz bearbeitet sie.",
        ["A loop keeps flipping and never settles. Check how the gates in it are wired."] = "Eine Schleife kippt ständig hin und her und kommt nie zur Ruhe. Prüf, wie die Gatter darin verbunden sind.",
        ["A trace loops back into its own chain. Remove it to get a stable signal."] = "Eine Leitung führt in ihre eigene Kette zurück. Entferne sie für ein stabiles Signal.",
        ["want {0}"] = "soll {0}",

        // Shader screens
        ["Target"] = "Ziel",
        ["Target  frame {0}"] = "Ziel  Frame {0}",
        ["Yours"] = "Deins",

        // Lesson guide card
        ["Back"] = "Zurück",
        ["Back to lessons"] = "Zurück zu den Lektionen",
        ["Skip to the board"] = "Direkt zur Platine",
        ["How it works"] = "So funktioniert's",
        ["{0}: what you'll build"] = "{0}: das baust du",
        ["Tips"] = "Tipps",
        ["Before you start"] = "Bevor du loslegst",
        ["Quiz"] = "Quiz",
        ["Question {0} of {1}"] = "Frage {0} von {1}",
        ["Check yourself"] = "Teste dich",
        ["Correct!"] = "Richtig!",
        ["Not quite. Have another look and try again."] = "Nicht ganz. Schau noch mal genau hin und versuch es erneut.",
        ["Start building"] = "Losbauen",
        ["Next question"] = "Nächste Frage",
        ["Production run"] = "Serienstart",
        ["Finish every job for Bitsy Robotics."] = "Erledige jeden Auftrag für Bitsy Robotics.",
        ["Deliver a contract with parts costing at most a tenth of its fee."] = "Liefere einen Auftrag, dessen Bauteile höchstens ein Zehntel des Honorars kosten.",

        // ---------- The processor chapters ----------
        ["Number cruncher"] = "Zahlenknacker",
        ["Finish the Arithmetic chapter."] = "Schließe das Kapitel „Arithmetik“ ab.",
        ["Logic unit"] = "Rechenwerk",
        ["Build the ALU."] = "Baue die ALU.",
        ["Register file"] = "Registersatz",
        ["Finish the Registers chapter."] = "Schließe das Kapitel „Register“ ab.",
        ["It's alive!"] = "Es lebt!",
        ["Run a program on the processor you built."] = "Lass ein Programm auf dem Prozessor laufen, den du gebaut hast.",

        // ---------- Programming jobs ----------
        ["Hello, world"] = "Hallo, Welt",
        ["Tight loop"] = "Enge Schleife",
        ["Deliver your first program."] = "Liefere dein erstes Programm ab.",
        ["Deliver the odometer in 2 instructions."] = "Liefere den Kilometerzähler mit 2 Befehlen ab.",

        // ---------- Input and output, Bitsy 2 ----------
        ["Self-driving"] = "Selbstfahrend",
        ["Deliver the line follower program for Bitsy 2."] = "Liefere das Linienfolger-Programm für Bitsy 2 ab.",
        ["Senses"] = "Sinne",
        ["Finish the Input and output chapter."] = "Schließe das Kapitel „Ein- und Ausgabe“ ab.",
    };
}
