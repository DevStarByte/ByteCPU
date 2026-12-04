namespace ByteCPU.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Library = new()
    {
        // ---------- Chapter names (Level.Chapter; compare in English, show via Loc.T) ----------
        ["Basics"] = "Grundlagen",
        ["Memory"] = "Speicher",
        ["Memory (after the basics)"] = "Speicher (nach den Grundlagen)",
        ["{0} (after the basics)"] = "{0} (nach den Grundlagen)",

        // ---------- Chip summaries ----------
        ["Y is 0 only when A and B are both 1, otherwise 1. \"Not AND\": every other gate can be built from NANDs."] =
            "Y ist nur dann 0, wenn A und B beide 1 sind, sonst 1. „Nicht UND“: Jedes andere Gatter lässt sich aus NANDs bauen.",
        ["Flips the signal: Y is 1 when A is 0, and 0 when A is 1."] =
            "Kehrt das Signal um: Y ist 1, wenn A 0 ist, und 0, wenn A 1 ist.",
        ["Y is 1 only when A and B are both 1."] =
            "Y ist nur dann 1, wenn A und B beide 1 sind.",
        ["Y is 1 when A or B (or both) is 1."] =
            "Y ist 1, wenn A oder B (oder beide) 1 ist.",
        ["Y is 1 only when A and B are both 0. \"Not OR\": like NAND, every other gate can be built from NORs."] =
            "Y ist nur dann 1, wenn A und B beide 0 sind. „Nicht ODER“: Wie bei NAND lässt sich jedes andere Gatter aus NORs bauen.",
        ["Y is 1 when A and B differ, 0 when they are the same."] =
            "Y ist 1, wenn sich A und B unterscheiden, und 0, wenn sie gleich sind.",
        ["Y is 1 when A and B are the same, 0 when they differ. An equality check for one bit."] =
            "Y ist 1, wenn A und B gleich sind, und 0, wenn sie sich unterscheiden. Ein Gleichheitstest für ein Bit.",
        ["Adds two bits. SUM is the low bit of A + B, CARRY is 1 when both are 1 (1 + 1 = 10 in binary)."] =
            "Addiert zwei Bits. SUM ist das niedrige Bit von A + B, CARRY ist 1, wenn beide 1 sind (1 + 1 = 10 im Binärsystem).",
        ["Adds three bits: A + B + CIN. SUM is the low bit, COUT the carry into the next column."] =
            "Addiert drei Bits: A + B + CIN. SUM ist das niedrige Bit, COUT der Übertrag in die nächste Stelle.",
        ["A switch: OUT follows A when SEL is 0, and B when SEL is 1."] =
            "Ein Umschalter: OUT folgt A, wenn SEL 0 ist, und B, wenn SEL 1 ist.",
        ["Adds two 2-bit numbers (0 to 3 each). A0 and B0 are the low bits; S2 S1 S0 is the sum (0 to 6)."] =
            "Addiert zwei 2-Bit-Zahlen (jeweils 0 bis 3). A0 und B0 sind die niedrigen Bits; S2 S1 S0 ist die Summe (0 bis 6).",
        ["EQ is 1 when the 3-bit numbers A and B are equal."] =
            "EQ ist 1, wenn die 3-Bit-Zahlen A und B gleich sind.",
        ["Memory: on each clock tick, stores D. Q shows what D was one tick ago."] =
            "Speicher: Speichert bei jedem Takt D. Q zeigt, was D einen Takt zuvor war.",
        ["Memory: on each clock tick where T is 1, Q flips. When T is 0, Q stays."] =
            "Speicher: Bei jedem Takt, in dem T 1 ist, kippt Q. Ist T 0, bleibt Q, wie es ist.",
        ["Memory: on a tick where LOAD is 1, stores D. Otherwise Q keeps its value."] =
            "Speicher: Speichert D in einem Takt, in dem LOAD 1 ist. Sonst behält Q seinen Wert.",
        ["Memory: a 2-bit counter. On each tick where EN is 1, Q1 Q0 counts up by one (0, 1, 2, 3, then back to 0)."] =
            "Speicher: ein 2-Bit-Zähler. Bei jedem Takt, in dem EN 1 ist, zählt Q1 Q0 um eins hoch (0, 1, 2, 3, dann wieder 0).",
        ["The clock signal: 0 while the logic settles, then a short pulse of 1 on every tick. With it, NAND gates wired in loops can remember, just like a REG."] =
            "Das Taktsignal: 0, während sich die Logik einschwingt, dann bei jedem Takt ein kurzer 1-Impuls. Damit können NAND-Gatter, die in Schleifen verschaltet sind, sich etwas merken – genau wie ein REG.",

        // ---------- Level titles ----------
        ["Delay line"] = "Verzögerungsleitung",
        ["Fridge door module"] = "Kühlschranktür-Modul",
        ["Espresso interlock"] = "Espresso-Verriegelung",
        ["Compressor control"] = "Kompressorsteuerung",
        ["Garage door safety"] = "Garagentor-Sicherung",
        ["Keypad lock"] = "Tastenschloss",
        ["Floor arrival"] = "Stockwerk erreicht",
        ["Ice dispenser"] = "Eisspender",
        ["Coin counter"] = "Münzzähler",
        ["Pedestrian crossing"] = "Fußgängerampel",
        ["Seatbelt chime"] = "Gurtwarner",
        ["Two-way stair light"] = "Treppenhaus-Wechselschaltung",
        ["Smart doorbell"] = "Smarte Türklingel",
        ["Garden sprinkler"] = "Rasensprenger",
        ["Washer door lock"] = "Waschmaschinen-Türsperre",
        ["Microwave interlock"] = "Mikrowellen-Verriegelung",
        ["Battery charger"] = "Akku-Ladegerät",
        ["Return-to-home"] = "Rückkehr nach Hause",
        ["Pool gate alarm"] = "Pooltor-Alarm",
        ["Triple-redundant sensor"] = "Dreifach redundanter Sensor",
        ["Parity bit"] = "Paritätsbit",
        ["Sign segment decoder"] = "Schilder-Decoder",
        ["Greenhouse climate"] = "Gewächshausklima",
        ["4-way data selector"] = "4-fach-Datenwähler",
        ["Score adder"] = "Punkte-Addierer",
        ["Two-person vault"] = "Vier-Augen-Tresor",
        ["Press detector"] = "Tastendruck-Erkennung",
        ["Turn signal"] = "Blinker",
        ["Metro turnstile"] = "U-Bahn-Drehkreuz",
        ["Traffic light cycle"] = "Ampelzyklus",
        ["Coin credit"] = "Münzguthaben",
        ["Sandbox"] = "Sandbox",

        // ---------- Contract contacts (names stay, roles translated) ----------
        ["Mara Lind, product lead"] = "Mara Lind, Produktleitung",
        ["Teo Vance, hardware"] = "Teo Vance, Hardware",
        ["Ruth Okafor, safety engineer"] = "Ruth Okafor, Sicherheitsingenieurin",
        ["Ines Duarte, field ops"] = "Ines Duarte, Außendienst",
        ["Jun Park, controls"] = "Jun Park, Steuerungstechnik",
        ["Sal Moreno, owner"] = "Sal Moreno, Inhaber",
        ["Dana Wiik, traffic systems"] = "Dana Wiik, Verkehrstechnik",
        ["Ola Brandt, cabin electronics"] = "Ola Brandt, Innenraumelektronik",
        ["Pia Romero, installer"] = "Pia Romero, Elektroinstallation",
        ["Eli Hart, firmware"] = "Eli Hart, Firmware",
        ["Noor Aziz, irrigation"] = "Noor Aziz, Bewässerung",
        ["Lena Voss, appliance safety"] = "Lena Voss, Gerätesicherheit",
        ["Omar Said, product safety"] = "Omar Said, Produktsicherheit",
        ["Tariq Lund, power systems"] = "Tariq Lund, Energietechnik",
        ["Mei Tan, flight software"] = "Mei Tan, Flugsoftware",
        ["Ivo Petrov, safety"] = "Ivo Petrov, Sicherheit",
        ["Freya Holm, avionics"] = "Freya Holm, Avionik",
        ["Sana Iqbal, protocols"] = "Sana Iqbal, Protokolle",
        ["Rafael Cruz, LED signs"] = "Rafael Cruz, LED-Schilder",
        ["Bea Lindqvist, cabinet hardware"] = "Bea Lindqvist, Gehäuse-Hardware",
        ["Victor Hale, security"] = "Victor Hale, Sicherheitsdienst",

        // ---------- Lesson descriptions ----------
        ["Every chip starts with a single gate. A NAND outputs 0 only when both of its inputs are 1.\n\nBuild a NOT: OUT must always be the opposite of A. The coach on the board will walk you through it."] =
            "Jeder Chip beginnt mit einem einzigen Gatter. Ein NAND gibt nur dann 0 aus, wenn beide Eingänge 1 sind.\n\nBau ein NOT: OUT muss immer das Gegenteil von A sein. Der Coach auf der Platine führt dich Schritt für Schritt durch.",
        ["OUT is 1 only when A and B are both 1.\n\nYou now have NOT. NAND means \"not AND\"..."] =
            "OUT ist nur dann 1, wenn A und B beide 1 sind.\n\nDu hast jetzt NOT. NAND bedeutet „nicht UND“ …",
        ["OUT is 1 when A or B (or both) is 1.\n\nHint: A OR B is the same as NOT(NOT A AND NOT B)."] =
            "OUT ist 1, wenn A oder B (oder beide) 1 ist.\n\nTipp: A OR B ist dasselbe wie NOT(NOT A AND NOT B).",
        ["OUT is 1 only when A and B are both 0.\n\nNOR means \"not OR\", just as NAND means \"not AND\"."] =
            "OUT ist nur dann 1, wenn A und B beide 0 sind.\n\nNOR bedeutet „nicht ODER“, so wie NAND „nicht UND“ bedeutet.",
        ["OUT is 1 when A and B differ.\n\nXOR is the heart of binary addition."] =
            "OUT ist 1, wenn sich A und B unterscheiden.\n\nXOR ist das Herzstück der binären Addition.",
        ["OUT is 1 when A and B are the same.\n\nXNOR is the opposite of XOR: a one-bit equality check."] =
            "OUT ist 1, wenn A und B gleich sind.\n\nXNOR ist das Gegenteil von XOR: ein Gleichheitstest für ein Bit.",
        ["Add two 1-bit numbers. 1 + 1 = 10 in binary: SUM is the low bit, CARRY the high bit."] =
            "Addiere zwei 1-Bit-Zahlen. 1 + 1 = 10 im Binärsystem: SUM ist das niedrige Bit, CARRY das hohe Bit.",
        ["Add three bits: A + B + CIN. Chain these and you can add numbers of any width.\n\nHint: two half adders and one more gate."] =
            "Addiere drei Bits: A + B + CIN. Schaltest du mehrere davon hintereinander, kannst du Zahlen beliebiger Breite addieren.\n\nTipp: zwei Halbaddierer und ein weiteres Gatter.",
        ["A multiplexer routes data. When SEL is 0, OUT = A. When SEL is 1, OUT = B."] =
            "Ein Multiplexer leitet Daten weiter. Ist SEL 0, gilt OUT = A. Ist SEL 1, gilt OUT = B.",
        ["Add two 2-bit numbers (0 to 3). A0 and B0 are the low bits. The result S2 S1 S0 goes up to 6."] =
            "Addiere zwei 2-Bit-Zahlen (0 bis 3). A0 und B0 sind die niedrigen Bits. Das Ergebnis S2 S1 S0 geht bis 6.",
        ["EQ is 1 when the 3-bit numbers A and B are equal.\n\nTwo bits are equal when they are NOT different. Finish this and the contract board opens."] =
            "EQ ist 1, wenn die 3-Bit-Zahlen A und B gleich sind.\n\nZwei Bits sind gleich, wenn sie NICHT verschieden sind. Schließ diese Lektion ab, und die Auftragstafel öffnet sich.",
        ["Until now every circuit answered instantly. Real chips also remember.\n\nThis board runs on a clock. On every tick the logic settles, then each REG stores what's on its D input and shows it on Q until the next tick.\n\nMake OUT show what IN was one tick ago.\n\nFeeling brave? Skip the REG: the CLK part hands you the clock signal, and NAND gates wired in loops can hold a bit. Two latches in a row, one open while CLK is 0 and one while it is 1, make a flip-flop."] =
            "Bisher hat jede Schaltung sofort geantwortet. Echte Chips können sich aber auch etwas merken.\n\nDiese Platine läuft mit einem Takt. Bei jedem Takt schwingt sich die Logik ein, dann speichert jedes REG, was an seinem Eingang D anliegt, und zeigt es bis zum nächsten Takt an Q.\n\nSorge dafür, dass OUT zeigt, was IN einen Takt zuvor war.\n\nMutig? Lass das REG weg: Das Bauteil CLK liefert dir das Taktsignal, und NAND-Gatter, die in Schleifen verschaltet sind, können ein Bit halten. Zwei Latches hintereinander, eines offen, solange CLK 0 ist, und eines, solange es 1 ist, ergeben ein Flipflop.",
        ["Q starts at 0. On every tick where T is 1, Q flips for the next tick. When T is 0 it keeps its value.\n\nHint: feed the REG's own output back into it, through a gate that flips it only when T is 1."] =
            "Q startet bei 0. Bei jedem Takt, in dem T 1 ist, kippt Q für den nächsten Takt. Ist T 0, behält Q seinen Wert.\n\nTipp: Führe den Ausgang des REG auf seinen eigenen Eingang zurück, über ein Gatter, das den Wert nur umkehrt, wenn T 1 ist.",
        ["A register that only listens when told to.\n\nOn a tick where LOAD is 1, store D. Otherwise keep the old value. Q shows what's stored.\n\nHint: a selector can choose between the old value and the new one."] =
            "Ein Register, das nur auf Befehl zuhört.\n\nIn einem Takt, in dem LOAD 1 ist, speichere D. Sonst behalte den alten Wert. Q zeigt, was gespeichert ist.\n\nTipp: Ein Umschalter kann zwischen dem alten und dem neuen Wert wählen.",
        ["Count clock ticks. Q1 Q0 is a 2-bit number that goes up by one on every tick where EN is 1, wrapping from 3 back to 0.\n\nHint: two REGs hold the count. Adding 1 is a job for a half adder."] =
            "Zähle Takte. Q1 Q0 ist eine 2-Bit-Zahl, die bei jedem Takt, in dem EN 1 ist, um eins steigt und von 3 wieder auf 0 springt.\n\nTipp: Zwei REGs halten den Zählerstand. 1 addieren ist ein Job für einen Halbaddierer.",

        // ---------- Contract descriptions ----------
        ["Our new smart fridge needs its door logic.\n\nWhen the DOOR is open (1), the LIGHT comes on. TIMER goes to 1 once the door has been open for 30 seconds: if the door is open and the timer has run out, sound the ALARM."] =
            "Unser neuer smarter Kühlschrank braucht seine Türlogik.\n\nWenn die Tür offen ist (DOOR = 1), geht das Licht an (LIGHT). TIMER wird 1, sobald die Tür 30 Sekunden offen steht: Ist die Tür offen und der Timer abgelaufen, löse den Alarm aus (ALARM).",
        ["Customers keep brewing onto the drip tray.\n\nOnly BREW when there is WATER, there are BEANS, a CUP is in place and the BUTTON is pressed. Light the REFILL lamp whenever the water or the beans run out."] =
            "Unsere Kunden brühen ständig direkt auf die Abtropfschale.\n\nBrühe nur (BREW), wenn Wasser da ist (WATER), Bohnen da sind (BEANS), eine Tasse steht (CUP) und die Taste gedrückt ist (BUTTON). Lass die Nachfüll-Lampe (REFILL) leuchten, sobald Wasser oder Bohnen ausgehen.",
        ["The door module was perfect. Now the cooling.\n\nRun the compressor (COOL) when the temperature is too high (TEMP_HI), but never during a DEFROST cycle. The FAN runs whenever the compressor does, and also while the DOOR is open so cold air keeps circulating."] =
            "Das Türmodul war perfekt. Jetzt die Kühlung.\n\nLass den Kompressor laufen (COOL), wenn die Temperatur zu hoch ist (TEMP_HI), aber nie während eines Abtauzyklus (DEFROST). Der Lüfter (FAN) läuft immer, wenn der Kompressor läuft, und auch, solange die Tür offen ist (DOOR), damit die kalte Luft weiter zirkuliert.",
        ["Safety first. The door has two buttons and a light beam that reports BLOCKED when something is under it.\n\nDrive the motor UP when OPEN is pressed, or when CLOSE is pressed but the path is blocked (back off!). Drive it DOWN only when CLOSE is pressed, nothing is blocking, and OPEN is not pressed."] =
            "Sicherheit geht vor. Das Tor hat zwei Tasten und eine Lichtschranke, die BLOCKED meldet, wenn etwas darunter ist.\n\nFahre den Motor hoch (UP), wenn OPEN gedrückt ist oder wenn CLOSE gedrückt ist, der Weg aber blockiert ist (zurück!). Fahre ihn nur runter (DOWN), wenn CLOSE gedrückt ist, nichts im Weg ist und OPEN nicht gedrückt ist.",
        ["Our warehouse keypad sends a 3-bit code on K0 (low bit) to K2. The secret code is 5, which is 101 in binary.\n\nUNLOCK when the code is exactly 5. If the system is ARMED and the code is wrong, raise the ALARM."] =
            "Das Tastenfeld unseres Lagers sendet einen 3-Bit-Code auf K0 (niedriges Bit) bis K2. Der Geheimcode ist 5, also 101 im Binärsystem.\n\nEntriegle (UNLOCK), wenn der Code genau 5 ist. Ist die Anlage scharf geschaltet (ARMED) und der Code falsch, löse den Alarm aus (ALARM).",
        ["Our lifts serve 8 floors. The car reports its current floor on CUR (3 bits, CUR0 is the low bit) and the passenger's destination on DST.\n\nSignal STOP when the car has arrived at the destination floor."] =
            "Unsere Aufzüge fahren 8 Stockwerke an. Die Kabine meldet ihr aktuelles Stockwerk auf CUR (3 Bits, CUR0 ist das niedrige Bit) und das Ziel des Fahrgasts auf DST.\n\nMelde STOP, wenn die Kabine das Zielstockwerk erreicht hat.",
        ["Premium models dispense two kinds of ice.\n\nMODE picks the type: 0 means cubed, 1 means crushed. Open the CHUTE when the selected type is requested (CUBED or CRUSHED), unless the child LOCK is on."] =
            "Unsere Premium-Modelle geben zwei Sorten Eis aus.\n\nMODE wählt die Sorte: 0 heißt Würfel, 1 heißt Crushed Ice. Öffne den Schacht (CHUTE), wenn die gewählte Sorte angefordert wird (CUBED oder CRUSHED), außer die Kindersicherung (LOCK) ist an.",
        ["Our machines take coins in two slots. Each slot reports how many coins it holds, 0 to 3, as a 2-bit number (A1 A0 and B1 B0).\n\nShow the TOTAL on T2 T1 T0 and VEND once the total reaches 3 coins, the price of a snack."] =
            "Unsere Automaten nehmen Münzen in zwei Schlitzen an. Jeder Schlitz meldet als 2-Bit-Zahl, wie viele Münzen er enthält, 0 bis 3 (A1 A0 und B1 B0).\n\nZeige die Gesamtzahl auf T2 T1 T0 an und gib aus (VEND), sobald die Summe 3 Münzen erreicht – der Preis eines Snacks.",
        ["A crossing for a busy street.\n\nPedestrians get WALK_GO when someone pressed WALK, except at NIGHT (the crossing is closed) and whenever an emergency SIREN is near. Cars get CAR_GO whenever pedestrians don't, except during a siren: then every light shows ALL_RED."] =
            "Eine Fußgängerampel für eine belebte Straße.\n\nFußgänger bekommen WALK_GO, wenn jemand WALK gedrückt hat – außer nachts (NIGHT, dann ist der Übergang geschlossen) und immer dann, wenn eine Einsatzsirene (SIREN) in der Nähe ist. Autos bekommen CAR_GO, wann immer die Fußgänger es nicht bekommen, außer bei einer Sirene: Dann zeigen alle Ampeln ALL_RED.",
        ["Every car needs one.\n\nSound the CHIME when the IGNITION is on and someone is in the SEAT, but their BELT isn't buckled."] =
            "Jedes Auto braucht einen.\n\nLass den Warnton (CHIME) ertönen, wenn die Zündung an ist (IGNITION) und jemand auf dem Sitz sitzt (SEAT), aber nicht angeschnallt ist (BELT).",
        ["A light switch at the bottom of the stairs and one at the top. Flipping either one must toggle the LIGHT.\n\nThe house also has a MASTER off switch: when it's on, the light stays off whatever the stair switches say."] =
            "Ein Lichtschalter unten an der Treppe und einer oben. Jeder der beiden muss das Licht (LIGHT) umschalten.\n\nDas Haus hat außerdem einen Hauptschalter (MASTER): Ist er an, bleibt das Licht aus, egal was die Treppenschalter sagen.",
        ["Our doorbell does three things.\n\nCHIME when the button is PRESSed. Turn the CAMERA on when the button is pressed or there is MOTION on the porch. Switch the porch LAMP on for motion, but only at NIGHT."] =
            "Unsere Türklingel kann drei Dinge.\n\nKlingle (CHIME), wenn der Knopf gedrückt wird (PRESS). Schalte die Kamera (CAMERA) ein, wenn der Knopf gedrückt wird oder sich vor der Tür etwas bewegt (MOTION). Schalte bei Bewegung die Außenlampe (LAMP) ein, aber nur nachts (NIGHT).",
        ["Water the lawn only when it needs it.\n\nOpen the valve (WATER) when the soil is DRY, it isn't RAINing, and it isn't DAYtime (watering at night wastes less)."] =
            "Bewässere den Rasen nur, wenn er es braucht.\n\nÖffne das Ventil (WATER), wenn der Boden trocken ist (DRY), es nicht regnet (RAIN) und es nicht Tag ist (DAY) – nachts zu gießen verschwendet weniger.",
        ["Nobody wants a flooded laundry room.\n\nKeep the door LOCKED while the drum is RUNNING or there is still WATER inside. When the HANDLE is pulled and the door isn't locked, OPEN it."] =
            "Niemand will eine überflutete Waschküche.\n\nHalte die Tür verriegelt (LOCKED), solange die Trommel läuft (RUNNING) oder noch Wasser drin ist (WATER). Wird am Griff gezogen (HANDLE) und die Tür ist nicht verriegelt, öffne sie (OPEN).",
        ["The magnetron must never run with the door open.\n\nHEAT only when the door is SHUT, START was pressed and there is TIME_LEFT on the timer. The inside LAMP is on while the door is open, and while heating."] =
            "Das Magnetron darf niemals bei offener Tür laufen.\n\nHeize nur (HEAT), wenn die Tür geschlossen ist (SHUT), START gedrückt wurde und noch Zeit auf dem Timer ist (TIME_LEFT). Die Innenlampe (LAMP) ist an, solange die Tür offen ist, und während geheizt wird.",
        ["A charger for our power banks.\n\nCHARGE while PLUGGED in, unless the battery is already FULL or running HOT. Light the GREEN lamp when it's plugged in and full. Light the RED lamp whenever it's too hot."] =
            "Ein Ladegerät für unsere Powerbanks.\n\nLade (CHARGE), solange eingesteckt (PLUGGED), außer der Akku ist schon voll (FULL) oder wird zu heiß (HOT). Lass die grüne Lampe (GREEN) leuchten, wenn eingesteckt und voll. Lass die rote Lampe (RED) leuchten, wann immer es zu heiß ist.",
        ["Our drones keep flying away.\n\nFly home (RETURN) when the battery is low (BATT_LOW) or the controller signal is lost (NO_SIG), unless the pilot has taken MANUAL control. BEEP whenever the battery is low."] =
            "Unsere Drohnen fliegen ständig davon.\n\nFliege nach Hause (RETURN), wenn der Akku schwach ist (BATT_LOW) oder das Signal der Fernsteuerung verloren geht (NO_SIG), außer der Pilot hat die manuelle Steuerung übernommen (MANUAL). Piepe (BEEP), wann immer der Akku schwach ist.",
        ["Kids and pools don't mix.\n\nSound the ALARM when the pool GATE opens and no ADULT is nearby. At NIGHT the alarm sounds for any open gate, adult or not."] =
            "Kinder und Pools passen nicht zusammen.\n\nLöse den Alarm aus (ALARM), wenn das Pooltor aufgeht (GATE) und kein Erwachsener in der Nähe ist (ADULT). Nachts (NIGHT) ertönt der Alarm bei jedem offenen Tor, ob mit Erwachsenem oder ohne.",
        ["Aircraft carry three copies of every critical sensor.\n\nVOTE is whatever at least two of A, B and C agree on. Raise FAULT when the three sensors don't all agree.\n\nHint: count the ones. You have a chip that counts three bits."] =
            "Flugzeuge haben jeden kritischen Sensor dreifach an Bord.\n\nVOTE ist der Wert, bei dem mindestens zwei von A, B und C übereinstimmen. Melde FAULT, wenn die drei Sensoren nicht alle übereinstimmen.\n\nTipp: Zähle die Einsen. Du hast einen Chip, der drei Bits zusammenzählt.",
        ["We add a check bit to every packet so we can spot flipped bits.\n\nPARITY must be 1 when an odd number of D0 to D3 are 1, so the total count of ones (data plus parity) is always even."] =
            "Wir hängen an jedes Paket ein Prüfbit an, damit wir gekippte Bits erkennen.\n\nPARITY muss 1 sein, wenn eine ungerade Anzahl von D0 bis D3 auf 1 steht, damit die Gesamtzahl der Einsen (Daten plus Parität) immer gerade ist.",
        ["Our shop sign has four lamps. The controller sends a lamp number on S1 S0 (0 to 3).\n\nLight exactly that lamp (L0 to L3) while the sign is ENabled, and none of them when it isn't."] =
            "Unser Ladenschild hat vier Lampen. Die Steuerung sendet eine Lampennummer auf S1 S0 (0 bis 3).\n\nLass genau diese Lampe (L0 bis L3) leuchten, solange das Schild aktiviert ist (EN), und keine, wenn nicht.",
        ["The sprinklers worked out. Now the greenhouse.\n\nThe thermometer reports a temperature level from 0 (cold) to 3 (hot) on T1 T0. Open the VENT at level 2 or above, but never in strong WIND. Run the HEATER at level 0."] =
            "Die Rasensprenger haben funktioniert. Jetzt das Gewächshaus.\n\nDas Thermometer meldet eine Temperaturstufe von 0 (kalt) bis 3 (heiß) auf T1 T0. Öffne die Lüftungsklappe (VENT) ab Stufe 2, aber nie bei starkem Wind (WIND). Lass die Heizung (HEATER) bei Stufe 0 laufen.",
        ["Our router picks one of four data lines.\n\nSEL1 SEL0 is a line number from 0 to 3. Pass that data line (D0 to D3) through to OUT."] =
            "Unser Router wählt eine von vier Datenleitungen.\n\nSEL1 SEL0 ist eine Leitungsnummer von 0 bis 3. Leite diese Datenleitung (D0 bis D3) an OUT durch.",
        ["Our score counter is built from 2-bit slices chained together.\n\nAdd A (A1 A0) and B (B1 B0) plus the carry coming in from the slice below (CIN). Output the 2-bit sum on S1 S0 and the carry out to the next slice on COUT."] =
            "Unser Punktezähler besteht aus hintereinandergeschalteten 2-Bit-Scheiben.\n\nAddiere A (A1 A0) und B (B1 B0) plus den Übertrag aus der Scheibe darunter (CIN). Gib die 2-Bit-Summe auf S1 S0 aus und den Übertrag zur nächsten Scheibe auf COUT.",
        ["Our vault needs two managers turning their keys at the same time.\n\nOPEN only when KEY_A and KEY_B are both turned and the TIMELOCK isn't active. If anyone turns a key while the time lock is active, send an ALERT to the security desk."] =
            "Unser Tresor braucht zwei Manager, die gleichzeitig ihre Schlüssel drehen.\n\nÖffne (OPEN) nur, wenn KEY_A und KEY_B beide gedreht sind und das Zeitschloss (TIMELOCK) nicht aktiv ist. Dreht jemand einen Schlüssel, während das Zeitschloss aktiv ist, schicke einen Alarm (ALERT) an den Sicherheitsdienst.",
        ["Holding the doorbell button rings it over and over. We only want one ring per press.\n\nSend a PULSE on the tick the button goes from released to PRESSed, and only on that tick."] =
            "Wer den Klingelknopf gedrückt hält, lässt es immer wieder klingeln. Wir wollen nur ein Klingeln pro Druck.\n\nSende einen Impuls (PULSE) in dem Takt, in dem der Knopf von losgelassen zu gedrückt (PRESS) wechselt, und nur in diesem Takt.",
        ["The seatbelt chime was spot on. Now the indicator.\n\nWhile the TURN stalk is on, the LAMP blinks: on one tick, off the next, starting with off. When the stalk goes back, the lamp turns off and the next blink starts from off again."] =
            "Der Gurtwarner war ein Volltreffer. Jetzt der Blinker.\n\nSolange der Blinkerhebel an ist (TURN), blinkt die Lampe (LAMP): einen Takt an, den nächsten aus, beginnend mit aus. Geht der Hebel zurück, geht die Lampe aus, und das nächste Blinken beginnt wieder mit aus.",
        ["The classic.\n\nThe turnstile starts locked. A COIN unlocks it (OPEN from the next tick). Pushing through (PUSH) while it's open locks it again. Pushing a locked turnstile does nothing, and a coin always wins if both happen at once."] =
            "Der Klassiker.\n\nDas Drehkreuz startet verriegelt. Eine Münze (COIN) entriegelt es (OPEN ab dem nächsten Takt). Wer hindurchgeht (PUSH), während es offen ist, verriegelt es wieder. Drücken gegen ein verriegeltes Drehkreuz bewirkt nichts, und passiert beides gleichzeitig, gewinnt immer die Münze.",
        ["A four-phase traffic light: GREEN, then AMBER, then RED, then RED and AMBER together, then back to GREEN.\n\nThe light moves to the next phase on every tick while RUN is on, and stays put while it's off. It starts on GREEN."] =
            "Eine Ampel mit vier Phasen: Grün (GREEN), dann Gelb (AMBER), dann Rot (RED), dann Rot und Gelb zusammen, dann wieder Grün.\n\nDie Ampel wechselt bei jedem Takt in die nächste Phase, solange RUN an ist, und bleibt stehen, solange es aus ist. Sie startet auf Grün.",
        ["The coin counter was a hit. The new machines take one coin at a time.\n\nCount the coins as they come in. On the tick the third coin arrives, VEND, and start counting from zero again."] =
            "Der Münzzähler war ein Erfolg. Die neuen Automaten nehmen eine Münze nach der anderen.\n\nZähle die Münzen, während sie eingeworfen werden. In dem Takt, in dem die dritte Münze ankommt, gib aus (VEND) und fang wieder bei null an zu zählen.",
        ["Free build with every chip you've unlocked. No tests: click inputs to toggle them and watch the signals flow."] =
            "Freies Bauen mit allen Chips, die du freigeschaltet hast. Keine Tests: Klick auf Eingänge, um sie umzuschalten, und sieh zu, wie die Signale fließen.",

        // ---------- More board jobs ----------
        ["Bike light"] = "Fahrradlicht",
        ["Hand dryer"] = "Händetrockner",
        ["Rotary encoder"] = "Drehgeber",
        ["Button debouncer"] = "Tasten-Entpreller",
        ["Finn Ekberg, e-bikes"] = "Finn Ekberg, E-Bikes",
        ["Kim Sandoval, product design"] = "Kim Sandoval, Produktdesign",
        ["Hugo Feld, sensors"] = "Hugo Feld, Sensorik",
        ["Our e-bike headlight should look after itself.\n\nSwitch the LIGHT on when it's DARK and the bike is MOVING. The rider can also force it on with the BUTTON at any time."] =
            "Unser E-Bike-Scheinwerfer soll sich selbst kümmern.\n\nSchalte das LIGHT ein, wenn es DARK ist und das Rad MOVING, also in Fahrt ist. Mit dem BUTTON kann die fahrende Person es außerdem jederzeit einschalten.",
        ["A dryer for public washrooms.\n\nRun the FAN while HANDS are under it. The HEATER runs too, except when the element is already too HOT."] =
            "Ein Trockner für öffentliche Waschräume.\n\nLass den FAN laufen, solange HANDS darunter sind. Der HEATER läuft mit, außer wenn das Heizelement schon zu HOT ist.",
        ["Our volume knob reports its position as a 3-bit number on B2 B1 B0. When two bits flip at once, the reader sometimes catches one before the other and the volume jumps.\n\nConvert the position to Gray code, where only one bit changes per step: G2 = B2, G1 = B2 XOR B1 and G0 = B1 XOR B0."] =
            "Unser Lautstärkeregler meldet seine Stellung als 3-Bit-Zahl auf B2 B1 B0. Wenn zwei Bits gleichzeitig kippen, erwischt der Leser manchmal eins vor dem anderen, und die Lautstärke springt.\n\nWandle die Stellung in Gray-Code um, bei dem sich pro Schritt nur ein Bit ändert: G2 = B2, G1 = B2 XOR B1 und G0 = B1 XOR B0.",
        ["Our flipper buttons chatter: one press flickers on and off for a moment before it settles.\n\nOnly pass a press through when it's real: OUT is 1 on a tick where IN is 1 and was also 1 on the tick before."] =
            "Unsere Flippertasten prellen: Ein Druck flackert kurz an und aus, bevor er sich beruhigt.\n\nLass einen Druck nur durch, wenn er echt ist: OUT ist in einem Takt 1, in dem IN 1 ist und auch im Takt davor 1 war.",

        // ---------- Bitsy Robotics story ----------
        ["Bumpers"] = "Stoßfänger",
        ["Line follower"] = "Linienfolger",
        ["Battery check"] = "Akkuprüfung",
        ["Safe distance"] = "Sicherheitsabstand",
        ["Bump memory"] = "Rempler-Speicher",
        ["Parcel slots"] = "Paketfächer",
        ["Juno Reyes, founder"] = "Juno Reyes, Gründerin",
        ["We're two people in a garage building Bitsy, a little robot that carries parcels around offices. Our prototype keeps driving into walls.\n\nBitsy has a bumper on each side. STOP whenever either one is pressed. If only the left bumper (BUMP_L) hits, TURN_R away from it; if only the right one hits, TURN_L. If both hit, just stop."] =
            "Wir sind zu zweit in einer Garage und bauen Bitsy, einen kleinen Roboter, der Pakete durch Büros trägt. Unser Prototyp fährt ständig gegen Wände.\n\nBitsy hat auf jeder Seite einen Stoßfänger. STOP, sobald einer davon gedrückt wird. Trifft nur der linke (BUMP_L), dreh mit TURN_R von ihm weg; trifft nur der rechte, TURN_L. Treffen beide, einfach anhalten.",
        ["No more dents in the walls, thank you! Next, Bitsy should follow the tape lines we stuck on the office floor.\n\nThree sensors look down: SEN_L, SEN_C and SEN_R are 1 when they see the line. Run the left motor (MOTOR_L) when the centre or right sensor sees it, and the right motor (MOTOR_R) when the centre or left one does. That steers Bitsy back onto the line. If no sensor sees it, Bitsy is LOST."] =
            "Keine Dellen mehr in den Wänden, danke! Als Nächstes soll Bitsy den Klebebandlinien folgen, die wir auf den Büroboden geklebt haben.\n\nDrei Sensoren schauen nach unten: SEN_L, SEN_C und SEN_R sind 1, wenn sie die Linie sehen. Lass den linken Motor (MOTOR_L) laufen, wenn der mittlere oder rechte Sensor sie sieht, und den rechten Motor (MOTOR_R), wenn der mittlere oder linke sie sieht. So lenkt Bitsy zurück auf die Linie. Sieht kein Sensor sie, ist Bitsy LOST.",
        ["We showed Bitsy to our first real customer, and it ran out of power halfway across their office. Embarrassing.\n\nThe battery reports its level from 0 (empty) to 3 (full) on B1 B0. At level 1 or below, GO_HOME unless Bitsy is already DOCKED. While docked, CHARGE until the level reaches 3. Light the LOW lamp at level 0."] =
            "Wir haben Bitsy unserem ersten echten Kunden gezeigt, und mitten im Büro ging ihm der Strom aus. Peinlich.\n\nDer Akku meldet seinen Stand von 0 (leer) bis 3 (voll) auf B1 B0. Bei Stand 1 oder weniger: GO_HOME, außer Bitsy ist schon DOCKED. In der Ladestation: CHARGE, bis der Stand 3 erreicht. Bei Stand 0 leuchtet die LOW-Lampe.",
        ["Good news: we signed our first customer, and Bitsy now drives between real people with real coffee.\n\nThe front sensor reports the distance to whatever is ahead on D1 D0 (0 to 3), and the wheels report the speed on S1 S0 (0 to 3). BRAKE when the distance is less than the speed."] =
            "Gute Nachrichten: Wir haben unseren ersten Kunden, und Bitsy fährt jetzt zwischen echten Menschen mit echtem Kaffee herum.\n\nDer Frontsensor meldet den Abstand zum nächsten Hindernis auf D1 D0 (0 bis 3), die Räder melden die Geschwindigkeit auf S1 S0 (0 bis 3). BRAKE, wenn der Abstand kleiner ist als die Geschwindigkeit.",
        ["A customer says Bitsy nudged their desk while nobody was watching. They want to know when it happens.\n\nWhen HIT is 1, turn the WARN lamp on from the next tick and keep it on, even after the bump is over, until someone presses RESET. If both happen on the same tick, RESET wins."] =
            "Ein Kunde sagt, Bitsy habe seinen Schreibtisch angerempelt, als niemand hingeschaut hat. Er will wissen, wann so etwas passiert.\n\nWenn HIT 1 ist, schalte die WARN-Lampe ab dem nächsten Takt ein und lass sie an, auch wenn der Rempler vorbei ist, bis jemand RESET drückt. Passiert beides im selben Takt, gewinnt RESET.",
        ["Bitsy is going into production! One last job before the first hundred roll off the line.\n\nBitsy carries up to 3 parcels. Keep count: LOAD adds one and DROP takes one away. The count can't go above 3 or below 0, and if both happen on the same tick it stays the same. Light FULL at 3 parcels and EMPTY at 0. The count starts at 0."] =
            "Bitsy geht in Serie! Ein letzter Auftrag, bevor die ersten hundert vom Band rollen.\n\nBitsy trägt bis zu 3 Pakete. Zähl mit: LOAD fügt eins hinzu, DROP nimmt eins weg. Der Zähler geht nicht über 3 und nicht unter 0, und passiert beides im selben Takt, bleibt er gleich. Bei 3 Paketen leuchtet FULL, bei 0 EMPTY. Der Zähler startet bei 0.",

        // ---------- The processor chapters ----------
        ["Buses"] = "Busse",
        ["From here on, numbers travel on buses: one thick wire carrying all 4 bits at once. Click a bus input to count it up, Ctrl + click to count down.\n\nSPLIT4 splits a bus into its four wires, B0 (worth 1) to B3 (worth 8). JOIN4 joins four wires into a bus. Both are free.\n\nDouble A: D = A × 2, wrapping past 15, and C is 1 when the doubled number needs a fifth bit.\n\nHint: doubling moves every bit one place up. You need no gates, only wires. A pin with nothing wired to it reads 0."] =
            "Ab jetzt reisen Zahlen auf Bussen: einer dicken Leitung, die alle 4 Bits auf einmal trägt. Klick auf einen Bus-Eingang, um hochzuzählen, mit Strg + Klick zählst du herunter.\n\nSPLIT4 teilt einen Bus in seine vier Leitungen auf, B0 (zählt 1) bis B3 (zählt 8). JOIN4 bündelt vier Leitungen zu einem Bus. Beide sind kostenlos.\n\nVerdopple A: D = A × 2, über 15 hinaus läuft es herum, und C ist 1, wenn die verdoppelte Zahl ein fünftes Bit braucht.\n\nTipp: Verdoppeln schiebt jedes Bit eine Stelle nach oben. Du brauchst keine Gatter, nur Leitungen. Ein Pin, an dem nichts hängt, liest 0.",
        ["Splits a 4-bit bus into its four wires: B0 is the low bit (worth 1), B3 the high bit (worth 8)."] =
            "Teilt einen 4-Bit-Bus in seine vier Leitungen auf: B0 ist das niedrigste Bit (zählt 1), B3 das höchste (zählt 8).",
        ["Joins four wires into a 4-bit bus: B0 is the low bit (worth 1), B3 the high bit (worth 8)."] =
            "Bündelt vier Leitungen zu einem 4-Bit-Bus: B0 ist das niedrigste Bit (zählt 1), B3 das höchste (zählt 8).",
        ["Arithmetic"] = "Arithmetik",
        ["Registers"] = "Register",
        ["Processor"] = "Prozessor",
        ["Adds two 4-bit numbers plus a carry in: S is the low four bits of A + B + CIN, COUT the carry out."] = "Addiert zwei 4-Bit-Zahlen plus einen Übertrag: S hat die unteren vier Bits von A + B + CIN, COUT ist der Übertrag nach außen.",
        ["Adds 1 to a 4-bit number. C is 1 when it wraps from 15 back to 0."] = "Addiert 1 zu einer 4-Bit-Zahl. C ist 1, wenn sie von 15 zurück auf 0 springt.",
        ["Adds B to A when SUB is 0 and subtracts it when SUB is 1 (results wrap around). C is the adder's carry: when subtracting, 1 means A was at least B."] = "Addiert B zu A, wenn SUB 0 ist, und zieht es ab, wenn SUB 1 ist (Ergebnisse laufen herum). C ist der Übertrag des Addierers: Beim Subtrahieren heißt 1, dass A mindestens B war.",
        ["Z is 1 when all four bits of A are 0."] = "Z ist 1, wenn alle vier Bits von A 0 sind.",
        ["A 4-bit switch: O follows A when SEL is 0, and B when SEL is 1."] = "Ein 4-Bit-Schalter: O folgt A, wenn SEL 0 ist, und B, wenn SEL 1 ist.",
        ["The arithmetic logic unit. F1 F0 picks the operation: 00 A + B, 01 A − B, 10 A AND B, 11 A OR B. C is the carry, Z is 1 when the result is 0."] = "Das Rechenwerk. F1 F0 wählt die Operation: 00 A + B, 01 A − B, 10 A AND B, 11 A OR B. C ist der Übertrag, Z ist 1, wenn das Ergebnis 0 ist.",
        ["The instruction decoder: turns the 3-bit opcode (and the zero flag Z) into the control lines that steer the processor."] = "Der Befehlsdecoder: macht aus dem 3-Bit-Opcode (und dem Nullflag Z) die Steuerleitungen, die den Prozessor lenken.",
        ["Memory: a 4-bit register. On a tick where LOAD is 1, stores D. Q shows what's stored."] = "Speicher: ein 4-Bit-Register. In einem Takt, in dem LOAD 1 ist, speichert es D. Q zeigt den gespeicherten Wert.",
        ["Memory: the program counter. Each tick it counts up by one, or jumps to A when JUMP is 1. PC is the address of the current instruction."] = "Speicher: der Befehlszähler. In jedem Takt zählt er um eins hoch oder springt zu A, wenn JUMP 1 ist. PC ist die Adresse des aktuellen Befehls.",
        ["A processor works on numbers several bits wide. Ours uses 4 bits: 0 to 15.\n\nAdd A and B plus the carry CIN. S is the 4-bit sum and COUT the carry out of the top bit.\n\nHint: split A and B into their bits, add them with one full adder per bit, each passing its carry to the next (a ripple-carry adder), and join the sums into S."] = "Ein Prozessor rechnet mit Zahlen aus mehreren Bits. Unserer nimmt 4 Bits: 0 bis 15.\n\nAddiere A und B plus den Übertrag CIN. S ist die 4-Bit-Summe und COUT der Übertrag aus dem obersten Bit.\n\nTipp: Teile A und B in ihre Bits auf, addiere sie mit einem Volladdierer pro Bit, der seinen Übertrag an den nächsten weitergibt (ein Ripple-Carry-Addierer), und füge die Summen zu S zusammen.",
        ["Add 1 to A. C is 1 when the count wraps from 15 back to 0.\n\nA processor does this all the time: it's how it moves on to the next instruction.\n\nHint: adding 1 is a chain of half adders, the first one adding the 1."] = "Addiere 1 zu A. C ist 1, wenn der Zähler von 15 zurück auf 0 springt.\n\nEin Prozessor macht das ständig: So kommt er zum nächsten Befehl.\n\nTipp: Plus 1 ist eine Kette von Halbaddierern, wobei der erste die 1 addiert.",
        ["When SUB is 0, add: S = A + B. When SUB is 1, subtract: S = A − B. Results wrap around, so 0 − 1 gives 15.\n\nC is the adder's carry out. When subtracting it's 1 if A was at least B.\n\nHint: A − B is the same as A + (NOT B) + 1. XOR flips a bit only when its other input is 1."] = "Wenn SUB 0 ist, addiere: S = A + B. Wenn SUB 1 ist, subtrahiere: S = A − B. Ergebnisse laufen herum, also ergibt 0 − 1 die 15.\n\nC ist der Übertrag aus dem Addierer. Beim Subtrahieren ist er 1, wenn A mindestens B war.\n\nTipp: A − B ist dasselbe wie A + (NOT B) + 1. XOR dreht ein Bit nur um, wenn sein anderer Eingang 1 ist.",
        ["Z is 1 when the number A is 0, that is when all four bits are 0.\n\nProcessors keep this as the zero flag, so a program can ask \"did that come out as 0?\" and act on the answer."] = "Z ist 1, wenn die Zahl A 0 ist, also alle vier Bits 0 sind.\n\nProzessoren merken sich das als Nullflag, damit ein Programm fragen kann: „Kam da 0 heraus?“, und danach handeln kann.",
        ["A selector for whole numbers: when SEL is 0, O is A. When SEL is 1, it's B.\n\nInside a processor, selectors pick which value goes where: which result to keep, which address to jump to.\n\nHint: split A and B, use one MUX per bit, all sharing the same SEL, and join the results into O."] = "Ein Wähler für ganze Zahlen: Wenn SEL 0 ist, ist O gleich A. Wenn SEL 1 ist, ist es B.\n\nIn einem Prozessor entscheiden Wähler, welcher Wert wohin geht: welches Ergebnis behalten wird, zu welcher Adresse gesprungen wird.\n\nTipp: Teile A und B auf, nimm einen MUX pro Bit, alle mit demselben SEL, und füge die Ergebnisse zu O zusammen.",
        ["The heart of every processor: the arithmetic logic unit. F1 F0 picks what it does with A and B:\n\n00  R = A + B\n01  R = A − B\n10  R = A AND B (bit by bit)\n11  R = A OR B (bit by bit)\n\nC is the adder's carry for 00 and 01, and 0 for the logic operations. Z is 1 when R is 0.\n\nHint: work out every answer at once, then let selectors pick the one F asks for."] = "Das Herz jedes Prozessors: das Rechenwerk, die ALU. F1 F0 wählt, was es mit A und B macht:\n\n00  R = A + B\n01  R = A − B\n10  R = A AND B (Bit für Bit)\n11  R = A OR B (Bit für Bit)\n\nC ist der Übertrag des Addierers bei 00 und 01 und 0 bei den Logikoperationen. Z ist 1, wenn R 0 ist.\n\nTipp: Rechne alle Antworten auf einmal aus und lass dann Wähler die nehmen, nach der F fragt.",
        ["A register holds a whole number. On a tick where LOAD is 1, store D. Otherwise keep what's there. Q shows the stored number.\n\nHint: it's four of the HOLD you built in the Memory chapter, side by side."] = "Ein Register hält eine ganze Zahl. In einem Takt, in dem LOAD 1 ist, speichere D. Sonst behalte den Wert. Q zeigt die gespeicherte Zahl.\n\nTipp: Das sind vier der HOLDs aus dem Speicher-Kapitel, nebeneinander.",
        ["Program counter"] = "Befehlszähler",
        ["A program is a list of instructions in memory, numbered 0, 1, 2 and so on. The program counter remembers the number of the one running now.\n\nPC starts at 0. On every tick it moves on by one (from 15 back to 0). On a tick where JUMP is 1 it jumps to A instead.\n\nHint: a register for PC, INC4 for the next number, and MUX4 to pick between counting and jumping."] = "Ein Programm ist eine Liste von Befehlen im Speicher, nummeriert mit 0, 1, 2 und so weiter. Der Befehlszähler merkt sich die Nummer des Befehls, der gerade läuft.\n\nPC beginnt bei 0. In jedem Takt geht er um eins weiter (von 15 zurück auf 0). In einem Takt, in dem JUMP 1 ist, springt er stattdessen zu A.\n\nTipp: ein Register für PC, INC4 für die nächste Zahl und MUX4, um zwischen Zählen und Springen zu wählen.",
        ["Accumulator"] = "Akkumulator",
        ["Join the ALU to a register and you get an accumulator: a register that keeps a running result.\n\nACC starts at 0. On a tick where WRITE is 1, ACC becomes ACC (op) N, with F1 F0 choosing the operation as in the ALU. When WRITE is 0, ACC stays.\n\nHint: the register's own output goes back into the ALU as A."] = "Verbinde die ALU mit einem Register und du bekommst einen Akkumulator: ein Register, das ein laufendes Ergebnis hält.\n\nACC beginnt bei 0. In einem Takt, in dem WRITE 1 ist, wird ACC zu ACC (op) N, wobei F1 F0 die Operation wie bei der ALU wählt. Wenn WRITE 0 ist, bleibt ACC.\n\nTipp: Der eigene Ausgang des Registers geht als A zurück in die ALU.",
        ["Decoder"] = "Decoder",
        ["Our processor understands 8 instructions. Each has a 3-bit opcode OP and a 4-bit number N:\n\n0 NOP  do nothing\n1 LDI  ACC = N\n2 ADD  ACC = ACC + N\n3 SUB  ACC = ACC − N\n4 AND  ACC = ACC AND N\n5 OR   ACC = ACC OR N\n6 JMP  jump to N\n7 JZ   jump to N if ACC is 0 (Z = 1)\n\nThe decoder turns OP into control lines: WRITE (ACC changes: opcodes 1 to 5), PASS (ACC takes N as it is: LDI), F1 F0 (the ALU operation: they're just OP2 and OP0) and JUMP."] = "Unser Prozessor versteht 8 Befehle. Jeder hat einen 3-Bit-Opcode OP und eine 4-Bit-Zahl N:\n\n0 NOP  nichts tun\n1 LDI  ACC = N\n2 ADD  ACC = ACC + N\n3 SUB  ACC = ACC − N\n4 AND  ACC = ACC AND N\n5 OR   ACC = ACC OR N\n6 JMP  springe zu N\n7 JZ   springe zu N, wenn ACC 0 ist (Z = 1)\n\nDer Decoder macht aus OP Steuerleitungen: WRITE (ACC ändert sich: Opcodes 1 bis 5), PASS (ACC übernimmt N unverändert: LDI), F1 F0 (die ALU-Operation: einfach OP2 und OP0) und JUMP.",
        ["CPU core"] = "CPU-Kern",
        ["Put it all together: a processor that runs a program.\n\nOn every tick the program memory hands you the instruction at address PC, as OP and N. Run it: the decoder sets the control lines, the ALU works out ACC (op) N, and the program counter moves on or jumps.\n\nPC and ACC both start at 0 and must show the values before each instruction runs. Z is whether ACC is 0 right now.\n\nParts: PC4, REG4 for ACC, DECODE, ALU4, ZERO4, and MUX4 to load N directly for LDI."] = "Setz alles zusammen: ein Prozessor, der ein Programm ausführt.\n\nIn jedem Takt reicht dir der Programmspeicher den Befehl an Adresse PC, als OP und N. Führ ihn aus: Der Decoder setzt die Steuerleitungen, die ALU rechnet ACC (op) N, und der Befehlszähler geht weiter oder springt.\n\nPC und ACC beginnen beide bei 0 und müssen die Werte zeigen, bevor jeder Befehl läuft. Z gibt an, ob ACC gerade 0 ist.\n\nBauteile: PC4, REG4 für ACC, DECODE, ALU4, ZERO4 und MUX4, um N bei LDI direkt zu laden.",

        // ---------- Programming jobs ----------
        ["Hello, brain"] = "Hallo, Gehirn",
        ["It's been a year. Bitsy sells, but every new trick means a new board, and we're out of room. Then we saw your processor: one board, and the behaviour lives in a program. Let's try it.\n\nBitsy's status light shows ACC. As a first test, make it show 5, then 9, and stay on 9.\n\nWrite one instruction per line, like LDI 5. Line 0 runs first, then line 1 and so on; after line 15 the processor wraps round to line 0. To stop, end with a JMP to its own line."] = "Ein Jahr ist vergangen. Bitsy verkauft sich, aber jeder neue Trick braucht eine neue Platine, und uns geht der Platz aus. Dann haben wir deinen Prozessor gesehen: eine Platine, und das Verhalten steckt in einem Programm. Probieren wir es.\n\nBitsys Statuslicht zeigt ACC. Als ersten Test soll es 5 zeigen, dann 9, und auf 9 bleiben.\n\nSchreib einen Befehl pro Zeile, etwa LDI 5. Zeile 0 läuft zuerst, dann Zeile 1 und so weiter; nach Zeile 15 springt der Prozessor zurück zu Zeile 0. Zum Anhalten endest du mit einem JMP auf seine eigene Zeile.",
        ["Countdown"] = "Countdown",
        ["It works! Now something a board can't easily do: Bitsy counts down before it sets off, so people can step aside.\n\nCount ACC down from 9 to 0, then stop at 0.\n\nHint: a loop. SUB 1, then jump back, until JZ sees zero. A JMP to its own line stops the program."] = "Es funktioniert! Jetzt etwas, das eine Platine nicht so leicht kann: Bitsy zählt herunter, bevor es losfährt, damit Leute zur Seite gehen können.\n\nZähl ACC von 9 auf 0 herunter und bleib dann bei 0.\n\nTipp: eine Schleife. SUB 1, dann zurückspringen, bis JZ null sieht. Ein JMP auf seine eigene Zeile hält das Programm an.",
        ["Hazard lights"] = "Warnblinker",
        ["When Bitsy is stuck, its lights should flash: all on (15), all off (0), on, off, for as long as it runs.\n\nA program that never ends is fine here. It's what most programs in machines do."] = "Wenn Bitsy feststeckt, sollen seine Lichter blinken: alle an (15), alle aus (0), an, aus, solange es läuft.\n\nEin Programm, das nie endet, ist hier in Ordnung. Das tun die meisten Programme in Maschinen.",
        ["Odometer"] = "Kilometerzähler",
        ["The wheel sensor ticks every 10 cm, and the display counts in twos: 0, 2, 4 up to 14, then back to 0 and on again.\n\nYou'll be surprised how short this can be. What happens when you add 2 to 14 on 4 bits?"] = "Der Radsensor tickt alle 10 cm, und die Anzeige zählt in Zweierschritten: 0, 2, 4 bis 14, dann zurück auf 0 und weiter.\n\nDu wirst staunen, wie kurz das geht. Was passiert, wenn du auf 4 Bits 2 zu 14 addierst?",
        ["Patrol lights"] = "Lauflicht",
        ["Bitsy 2 is nearly ready, with your processor inside. Next up: the light bar. One light runs from end to end and back, like a scanner: 1, 2, 4, 8, 4, 2, then 1 again, forever.\n\nThe four lights are the four bits of ACC."] = "Bitsy 2 ist fast fertig, mit deinem Prozessor im Inneren. Als Nächstes: die Lichtleiste. Ein Licht läuft von einem Ende zum anderen und zurück, wie ein Scanner: 1, 2, 4, 8, 4, 2, dann wieder 1, für immer.\n\nDie vier Lichter sind die vier Bits von ACC.",

        // ---------- Input and output, Bitsy 2 ----------
        ["Input and output"] = "Ein- und Ausgabe",
        ["The decoder for CPU core 2: a 4-bit opcode with IN (8) and OUT (9) on top of the first eight. IN loads ACC from the sensors, OUT copies ACC to the output port."] = "Der Decoder für CPU-Kern 2: ein 4-Bit-Opcode mit IN (8) und OUT (9) zusätzlich zu den ersten acht. IN lädt ACC von den Sensoren, OUT kopiert ACC auf den Ausgangsport.",
        ["I/O decoder"] = "I/O-Decoder",
        ["A processor that only talks to itself isn't much use. Two new instructions connect it to the world:\n\n8 IN   ACC = the sensors on the IN port\n9 OUT  the OUT port = ACC\n\nThat needs a fourth opcode bit, OP3. Opcodes 0 to 7 work as before. For 8 and up, every old control line is 0, IN is 1 only for opcode 8, and OUT only for opcode 9. 10 to 15 do nothing.\n\nHint: your DECODE does the first eight. Switch its outputs off when OP3 is 1."] = "Ein Prozessor, der nur mit sich selbst redet, nützt wenig. Zwei neue Befehle verbinden ihn mit der Welt:\n\n8 IN   ACC = die Sensoren am IN-Port\n9 OUT  der OUT-Port = ACC\n\nDafür braucht es ein viertes Opcode-Bit, OP3. Die Opcodes 0 bis 7 funktionieren wie bisher. Ab 8 ist jede alte Steuerleitung 0, IN ist nur bei Opcode 8 gleich 1 und OUT nur bei Opcode 9. 10 bis 15 tun nichts.\n\nTipp: Dein DECODE erledigt die ersten acht. Schalte seine Ausgänge ab, wenn OP3 1 ist.",
        ["CPU core 2"] = "CPU-Kern 2",
        ["Your CPU core, with a way in and a way out.\n\nIN brings 4 bits from the sensors. On an IN instruction, ACC takes the value of IN instead of N or the ALU's result. OUT is the output port: a register that takes ACC on an OUT instruction and keeps it until the next one. Motors and lights hang off it.\n\nPC, ACC and OUT all start at 0. The test runs a program that reads the sensors while they change.\n\nParts: rebuild your CPU core with DECODE2, add a MUX4 so IN can reach ACC, and a REG4 for the OUT port."] = "Dein CPU-Kern, mit einem Weg hinein und einem hinaus.\n\nIN bringt 4 Bits von den Sensoren. Bei einem IN-Befehl übernimmt ACC den Wert von IN statt N oder dem Ergebnis der ALU. OUT ist der Ausgangsport: ein Register, das bei einem OUT-Befehl ACC übernimmt und bis zum nächsten behält. Daran hängen Motoren und Lichter.\n\nPC, ACC und OUT beginnen alle bei 0. Der Test lässt ein Programm laufen, das die Sensoren liest, während sie sich ändern.\n\nBauteile: Bau deinen CPU-Kern mit DECODE2 neu, nimm einen MUX4 dazu, damit IN zu ACC gelangt, und ein REG4 für den OUT-Port.",
        ["Remote control"] = "Fernsteuerung",
        ["Bitsy 2 has your new core inside, wired to the robot: the radio receiver on IN, the four motor and light outputs on OUT.\n\nFirst, plain remote control: whatever comes in on IN goes straight out on OUT. The radio changes its value every 24 ticks, and by the end of each stretch OUT must show it."] = "In Bitsy 2 steckt dein neuer Kern, verdrahtet mit dem Roboter: der Funkempfänger an IN, die vier Motor- und Lichtausgänge an OUT.\n\nZuerst einfache Fernsteuerung: Was an IN ankommt, geht direkt an OUT hinaus. Der Funk ändert seinen Wert alle 24 Takte, und am Ende jedes Abschnitts muss OUT ihn zeigen.",
        ["Bumper reflex"] = "Stoßstangen-Reflex",
        ["Remember the bumper board you built for the first Bitsy? Now it's a few lines of code.\n\nIN: bit 0 is the left bumper, bit 1 the right one. OUT: bits 0 and 1 drive the two motors.\n\nWhile no bumper is pressed, drive (OUT = 3). As soon as either one is, stop (OUT = 0)."] = "Erinnerst du dich an die Stoßstangen-Platine für den ersten Bitsy? Jetzt sind es ein paar Zeilen Code.\n\nIN: Bit 0 ist die linke Stoßstange, Bit 1 die rechte. OUT: Bit 0 und 1 steuern die beiden Motoren.\n\nSolange keine Stoßstange gedrückt ist, fahr (OUT = 3). Sobald eine gedrückt ist, halt an (OUT = 0).",
        ["Battery saver"] = "Akkusparer",
        ["IN now carries the battery level, 0 (empty) to 15 (full).\n\nAbove 3, keep driving: OUT = 3. At 3 or below, head for the charger: OUT = 8 (bit 3 is the go-home signal).\n\nHint: there's no compare instruction. Which bits does a number below 4 have?"] = "IN liefert jetzt den Akkustand, 0 (leer) bis 15 (voll).\n\nÜber 3 weiterfahren: OUT = 3. Bei 3 oder darunter ab zum Ladegerät: OUT = 8 (Bit 3 ist das Signal für die Heimfahrt).\n\nTipp: Es gibt keinen Vergleichsbefehl. Welche Bits hat eine Zahl unter 4?",
        ["Line follower 2"] = "Linienfolger 2",
        ["The job that started it all, back as a program: follow the tape on the floor. This is the last one before Bitsy 2 ships.\n\nIN: bit 0 is the left sensor, bit 1 the centre, bit 2 the right. One of them sees the line, or none.\n\nOUT: centre → 3 (straight ahead), left → 2 (turn left), right → 1 (turn right), no line → 0 (stop).\n\nYour program has 16 lines and 24 ticks to answer each reading. Keep it tight."] = "Der Auftrag, mit dem alles anfing, jetzt als Programm: Folge dem Klebeband auf dem Boden. Das ist der letzte, bevor Bitsy 2 ausgeliefert wird.\n\nIN: Bit 0 ist der linke Sensor, Bit 1 der mittlere, Bit 2 der rechte. Einer davon sieht die Linie, oder keiner.\n\nOUT: Mitte → 3 (geradeaus), links → 2 (links abbiegen), rechts → 1 (rechts abbiegen), keine Linie → 0 (anhalten).\n\nDein Programm hat 16 Zeilen und 24 Takte, um auf jede Messung zu antworten. Halte es knapp.",

        // ---------- Board jobs for the processor era ----------
        ["Packet checksum"] = "Paket-Prüfsumme",
        ["Bit counter"] = "Bitzähler",
        ["Scrolling ticker"] = "Laufschrift",
        ["High-score keeper"] = "Highscore-Wächter",
        ["Distance meter"] = "Abstandsmesser",
        ["Coin totaliser"] = "Münzsummierer",
        ["Amir Haddad, firmware"] = "Amir Haddad, Firmware",
        ["Our routers check every packet. The checksum of two 4-bit words is A XOR B, bit by bit: C0 = A0 XOR B0, and so on.\n\nA and B come in on buses; C goes out on one."] = "Unsere Router prüfen jedes Paket. Die Prüfsumme zweier 4-Bit-Wörter ist A XOR B, Bit für Bit: C0 = A0 XOR B0 und so weiter.\n\nA und B kommen auf Bussen herein; C geht auf einem hinaus.",
        ["Our error checker needs to know how many bits of a word are 1.\n\nN (0 to 4) is the number of 1s in A.\n\nHint: a full adder adds three single bits. Add up the bits, then add the partial sums."] = "Unser Fehlerprüfer muss wissen, wie viele Bits eines Worts 1 sind.\n\nN (0 bis 4) ist die Zahl der Einsen in A.\n\nTipp: Ein Volladdierer addiert drei einzelne Bits. Zähl die Bits zusammen, dann addiere die Teilsummen.",
        ["Our ticker scrolls text one column per tick. Every tick, shift the 4 stored bits up by one: the new bit from IN goes into Q0, Q0 moves to Q1, and so on. Q3 falls off the end.\n\nQ starts at 0. This is a shift register."] = "Unsere Laufschrift rückt pro Takt eine Spalte weiter. Schiebe in jedem Takt die 4 gespeicherten Bits um eins nach oben: Das neue Bit von IN kommt in Q0, Q0 rückt nach Q1 und so weiter. Q3 fällt hinten heraus.\n\nQ beginnt bei 0. Das ist ein Schieberegister.",
        ["The table shows the higher of two scores. MAX is the bigger of A and B (either one when they're equal).\n\nHint: subtract and look at the carry. When subtracting, it's 1 exactly when A is at least B. HIGH gives a steady 1."] = "Der Tisch zeigt den höheren von zwei Punkteständen. MAX ist der größere von A und B (bei Gleichstand einer von beiden).\n\nTipp: Subtrahiere und sieh dir den Übertrag an. Beim Subtrahieren ist er genau dann 1, wenn A mindestens B ist. HIGH liefert eine dauerhafte 1.",
        ["Two position sensors, A and B. We need how far apart they are: D = A − B or B − A, whichever isn't negative.\n\nHint: work out both, then let the carry decide. HIGH gives a steady 1."] = "Zwei Positionssensoren, A und B. Wir brauchen ihren Abstand: D = A − B oder B − A, je nachdem, was nicht negativ ist.\n\nTipp: Rechne beides aus und lass dann den Übertrag entscheiden. HIGH liefert eine dauerhafte 1.",
        ["The new machines take coins worth 0 to 15 and keep a running total.\n\nOn every tick, add COIN to TOTAL (wrapping past 15, the display only has one digit). On a tick where CLEAR is 1, set TOTAL back to 0 instead.\n\nTOTAL starts at 0.\n\nHint: a REG4 whose LOAD is held at 1 stores every tick. HIGH gives a steady 1."] = "Die neuen Automaten nehmen Münzen im Wert von 0 bis 15 und führen eine laufende Summe.\n\nAddiere in jedem Takt COIN zu TOTAL (über 15 läuft es herum, die Anzeige hat nur eine Stelle). In einem Takt, in dem CLEAR 1 ist, setz TOTAL stattdessen auf 0 zurück.\n\nTOTAL beginnt bei 0.\n\nTipp: Ein REG4, dessen LOAD auf 1 gehalten wird, speichert in jedem Takt. HIGH liefert eine dauerhafte 1.",
        ["Always 1. Wire it to an input that should stay on, like a LOAD that stores on every tick. An input with nothing wired to it reads 0."] =
            "Immer 1. Verbinde es mit einem Eingang, der immer an sein soll, etwa einem LOAD, das in jedem Takt speichert. Ein Eingang, an dem nichts hängt, liest 0.",
    };
}
