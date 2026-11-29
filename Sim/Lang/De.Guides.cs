namespace ByteGPU.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Guides = new()
    {
        // ---- Lesson guides: not ----
        ["One gate to start from"] = "Ein Gatter als Anfang",
        ["Everything in a computer is built from tiny switches called gates. Every wire carries one bit: 0 (off) or 1 (on)."] =
            "Alles in einem Computer besteht aus winzigen Schaltern, den Gattern. Jede Leitung trägt ein Bit: 0 (aus) oder 1 (an).",
        ["You start with a single gate, NAND. Its output is 0 only when both of its inputs are 1. In every other case it outputs 1."] =
            "Du beginnst mit einem einzigen Gatter, NAND. Sein Ausgang ist nur dann 0, wenn beide Eingänge 1 sind. In allen anderen Fällen gibt es 1 aus.",
        ["A NOT gate (an inverter) flips a bit: 0 becomes 1 and 1 becomes 0. Look at the NAND table: when both inputs are the same, the output is the opposite of them."] =
            "Ein NOT-Gatter (ein Inverter) dreht ein Bit um: Aus 0 wird 1 und aus 1 wird 0. Schau dir die NAND-Tabelle an: Wenn beide Eingänge gleich sind, ist der Ausgang das Gegenteil davon.",
        ["Drag from one pin to another to draw a wire. One output can feed as many inputs as you like."] =
            "Zieh von einem Pin zu einem anderen, um eine Leitung zu legen. Ein Ausgang kann beliebig viele Eingänge versorgen.",
        ["Click an input terminal on the left to flip it between 0 and 1, and watch the signals light up."] =
            "Klick links auf einen Eingangsanschluss, um ihn zwischen 0 und 1 umzuschalten, und sieh zu, wie die Signale aufleuchten.",
        ["Feed the same signal into both of the NAND's inputs."] =
            "Führ dasselbe Signal in beide Eingänge des NAND.",
        ["A NAND gets A = 1 and B = 1. What does it output?"] = "Ein NAND bekommt A = 1 und B = 1. Was gibt es aus?",
        ["NAND outputs 0 only when both inputs are 1, and that's this case."] =
            "NAND gibt nur dann 0 aus, wenn beide Eingänge 1 sind – und genau das ist hier der Fall.",
        ["You wire A into both inputs of a NAND. What comes out when A is 0?"] =
            "Du verbindest A mit beiden Eingängen eines NAND. Was kommt heraus, wenn A 0 ist?",
        ["NAND(0, 0) = 1. So 0 in gives 1 out, and 1 in gives 0 out: that's a NOT."] =
            "NAND(0, 0) = 1. Aus 0 wird also 1 und aus 1 wird 0: Das ist ein NOT.",

        // ---- and ----
        ["Undoing the NOT in NAND"] = "Das NOT in NAND rückgängig machen",
        ["AND outputs 1 only when A and B are both 1. It's how a circuit says \"this AND that must be true\"."] =
            "AND gibt nur dann 1 aus, wenn A und B beide 1 sind. So sagt eine Schaltung „dies UND das muss wahr sein“.",
        ["NAND literally means NOT-AND: it's an AND with its answer flipped. Flip the answer back and you have AND."] =
            "NAND heißt wörtlich NOT-AND: ein AND mit umgedrehter Antwort. Dreh die Antwort zurück, und du hast AND.",
        ["NOT is in your parts bar now: it's the circuit you just built, packed into one part."] =
            "NOT ist jetzt in deiner Bauteilleiste: Es ist die Schaltung, die du gerade gebaut hast, verpackt in ein Bauteil.",
        ["Two parts are enough."] = "Zwei Bauteile reichen.",
        ["Want a challenge? Use nothing but NAND gates in every lesson for the Madness achievement."] =
            "Lust auf eine Herausforderung? Nutze in jeder Lektion nur NAND-Gatter, um den Erfolg „Wahnsinn“ zu bekommen.",
        ["A NAND outputs 0. What are its inputs?"] = "Ein NAND gibt 0 aus. Wie sind seine Eingänge?",
        ["Both 0"] = "Beide 0",
        ["Exactly one of them is 1"] = "Genau einer ist 1",
        ["Both 1"] = "Beide 1",
        ["NAND only outputs 0 when both inputs are 1."] = "NAND gibt nur 0 aus, wenn beide Eingänge 1 sind.",
        ["What do you get when you put a NOT after a NAND?"] = "Was erhältst du, wenn du ein NOT hinter ein NAND setzt?",
        ["NAND again"] = "Wieder NAND",
        ["NAND is AND flipped. Flipping it again gives AND back."] =
            "NAND ist ein umgedrehtes AND. Dreht man es noch einmal um, erhält man wieder AND.",

        // ---- or ----
        ["At least one"] = "Mindestens einer",
        ["OR outputs 1 when A is 1, when B is 1, or when both are. It's 0 only when both inputs are 0."] =
            "OR gibt 1 aus, wenn A 1 ist, wenn B 1 ist oder wenn beide 1 sind. Es ist nur 0, wenn beide Eingänge 0 sind.",
        ["A handy trick called De Morgan's law: \"A or B\" is the same as \"not (not A and not B)\". In words: the output is 0 only when A is 0 and B is 0."] =
            "Ein praktischer Trick, das De-Morgan-Gesetz: „A oder B“ ist dasselbe wie „nicht (nicht A und nicht B)“. In Worten: Der Ausgang ist nur 0, wenn A 0 und B 0 ist.",
        ["A NAND already gives you \"not (... and ...)\". So you only need to flip the inputs before they go into a NAND."] =
            "Ein NAND liefert dir schon „nicht (… und …)“. Du musst also nur die Eingänge umdrehen, bevor sie in ein NAND gehen.",
        ["Put a NOT on each input, then feed both into one NAND."] =
            "Setz ein NOT an jeden Eingang und führ dann beide in ein NAND.",
        ["Check all four input combinations with the switches before you run the tests."] =
            "Prüf alle vier Eingangskombinationen mit den Schaltern, bevor du die Tests startest.",
        ["A = 0 and B = 1. What does OR output?"] = "A = 0 und B = 1. Was gibt OR aus?",
        ["OR needs only one of its inputs to be 1."] = "Bei OR muss nur einer der Eingänge 1 sein.",
        ["Which of these is the same as A OR B?"] = "Welcher dieser Ausdrücke ist dasselbe wie A OR B?",
        ["The NAND of the flipped inputs is 0 only when both flipped inputs are 1, which means A and B were both 0. That's exactly OR."] =
            "Das NAND der umgedrehten Eingänge ist nur 0, wenn beide umgedrehten Eingänge 1 sind – also wenn A und B beide 0 waren. Das ist genau OR.",

        // ---- nor ----
        ["Not OR"] = "Nicht OR",
        ["NOR is OR with its answer flipped: it outputs 1 only when both inputs are 0."] =
            "NOR ist OR mit umgedrehter Antwort: Es gibt nur 1 aus, wenn beide Eingänge 0 sind.",
        ["Like NAND, NOR is a universal gate: you could build a whole computer from NORs alone. The computer that guided the Apollo missions to the Moon was built almost entirely from NOR gates."] =
            "Wie NAND ist NOR ein universelles Gatter: Du könntest einen ganzen Computer nur aus NORs bauen. Der Computer, der die Apollo-Missionen zum Mond steuerte, bestand fast nur aus NOR-Gattern.",
        ["You have OR and NOT now. What's the quickest way to flip OR's answer?"] =
            "Du hast jetzt OR und NOT. Wie drehst du die Antwort von OR am schnellsten um?",
        ["From NANDs only it takes four gates: three for the OR and one more to flip it."] =
            "Nur aus NANDs braucht es vier Gatter: drei für das OR und eins, um es umzudrehen.",
        ["A = 1 and B = 0. What does NOR output?"] = "A = 1 und B = 0. Was gibt NOR aus?",
        ["Any 1 on the inputs makes OR give 1, so NOR gives 0."] =
            "Jede 1 an den Eingängen lässt OR 1 ausgeben, also gibt NOR 0 aus.",
        ["For how many of the four input combinations does NOR output 1?"] =
            "Bei wie vielen der vier Eingangskombinationen gibt NOR 1 aus?",
        ["One"] = "Eine",
        ["Two"] = "Zwei",
        ["Three"] = "Drei",
        ["Only for A = 0, B = 0."] = "Nur bei A = 0, B = 0.",

        // ---- xor ----
        ["Different or the same?"] = "Verschieden oder gleich?",
        ["XOR (exclusive OR) outputs 1 when A and B are different, and 0 when they're the same."] =
            "XOR (exklusives OR) gibt 1 aus, wenn A und B verschieden sind, und 0, wenn sie gleich sind.",
        ["It's OR without the \"both\" case: (A OR B) AND NOT (A AND B)."] =
            "Es ist OR ohne den Fall „beide“: (A OR B) AND NOT (A AND B).",
        ["XOR is at the heart of adding numbers. In binary 1 + 1 = 10, so the low bit of a sum is 0 when both bits are 1: exactly XOR."] =
            "XOR ist das Herzstück beim Addieren. Binär ist 1 + 1 = 10, also ist das niedrige Bit einer Summe 0, wenn beide Bits 1 sind: genau XOR.",
        ["One way: feed A and B into an OR and into a NAND, then AND the two results together."] =
            "Ein Weg: Führ A und B in ein OR und in ein NAND und verknüpf dann beide Ergebnisse mit AND.",
        ["From NANDs only it takes just four gates: share the first NAND's output with two of the others."] =
            "Nur aus NANDs braucht es bloß vier Gatter: Teil den Ausgang des ersten NAND mit zwei der anderen.",
        ["A = 1 and B = 1. What does XOR output?"] = "A = 1 und B = 1. Was gibt XOR aus?",
        ["The inputs are the same, so XOR gives 0."] = "Die Eingänge sind gleich, also gibt XOR 0 aus.",
        ["Which of these is A XOR B?"] = "Welcher dieser Ausdrücke ist A XOR B?",
        ["OR says at least one is 1, NAND says they're not both 1. Together: exactly one is 1."] =
            "OR sagt: Mindestens einer ist 1. NAND sagt: Nicht beide sind 1. Zusammen: Genau einer ist 1.",

        // ---- xnor ----
        ["An equality check"] = "Eine Gleichheitsprüfung",
        ["XNOR is XOR flipped: it outputs 1 when A and B are the same."] =
            "XNOR ist ein umgedrehtes XOR: Es gibt 1 aus, wenn A und B gleich sind.",
        ["That makes it a comparator for single bits: XNOR answers \"are these two bits equal?\". You'll need that for EQ3 soon."] =
            "Damit ist es ein Vergleicher für einzelne Bits: XNOR beantwortet „Sind diese beiden Bits gleich?“. Das brauchst du bald für EQ3.",
        ["You have XOR and NOT."] = "Du hast XOR und NOT.",
        ["From NANDs only: the four-NAND XOR, plus one more NAND used as a NOT."] =
            "Nur aus NANDs: das XOR aus vier NANDs plus ein weiteres NAND als NOT.",
        ["A = 0 and B = 0. What does XNOR output?"] = "A = 0 und B = 0. Was gibt XNOR aus?",
        ["Both are 0, so they're equal and XNOR gives 1."] = "Beide sind 0, also gleich, und XNOR gibt 1 aus.",
        ["XNOR(A, B) is 1. What do you know?"] = "XNOR(A, B) ist 1. Was weißt du?",
        ["A and B are both 1"] = "A und B sind beide 1",
        ["A and B are equal"] = "A und B sind gleich",
        ["A and B are different"] = "A und B sind verschieden",
        ["XNOR is 1 for 0, 0 and for 1, 1: whenever the bits match."] =
            "XNOR ist 1 bei 0, 0 und bei 1, 1: immer dann, wenn die Bits übereinstimmen.",

        // ---- half ----
        ["Adding two bits"] = "Zwei Bits addieren",
        ["Binary has only two digits, 0 and 1, but adding works just like on paper: 0 + 0 = 0, 0 + 1 = 1, and 1 + 1 = 10 (that's 2 in binary)."] =
            "Binär gibt es nur zwei Ziffern, 0 und 1, aber Addieren funktioniert genau wie auf Papier: 0 + 0 = 0, 0 + 1 = 1 und 1 + 1 = 10 (das ist 2 in binär).",
        ["So adding two bits gives a two-bit answer. The low bit is SUM. The high bit is CARRY: the 1 you carry into the next column."] =
            "Zwei Bits zu addieren ergibt also eine zweistellige Antwort. Das niedrige Bit ist SUM. Das hohe Bit ist CARRY: der Übertrag, die 1, die du in die nächste Spalte mitnimmst.",
        ["Look at the table: SUM is 1 when exactly one input is 1. CARRY is 1 only when both are."] =
            "Schau dir die Tabelle an: SUM ist 1, wenn genau ein Eingang 1 ist. CARRY ist nur 1, wenn beide es sind.",
        ["This chip has two outputs, and each one gets its own gate."] =
            "Dieser Chip hat zwei Ausgänge, und jeder bekommt sein eigenes Gatter.",
        ["SUM behaves like a gate you already know. So does CARRY."] =
            "SUM verhält sich wie ein Gatter, das du schon kennst. CARRY ebenfalls.",
        ["What is 1 + 1 in binary?"] = "Was ist 1 + 1 in binär?",
        ["Binary 10 means one 2 and no 1s. So SUM is 0 and CARRY is 1."] =
            "Binär 10 bedeutet eine 2 und keine 1. Also ist SUM 0 und CARRY 1.",
        ["Which gate gives a half adder's CARRY?"] = "Welches Gatter liefert das CARRY eines Halbaddierers?",
        ["CARRY is 1 only when both bits are 1: that's AND."] = "CARRY ist nur 1, wenn beide Bits 1 sind: Das ist AND.",

        // ---- full ----
        ["Carrying the one"] = "Die Eins im Übertrag",
        ["When you add numbers with more than one bit, every column has to add three bits: A, B and the carry coming in from the column on its right (CIN)."] =
            "Wenn du Zahlen mit mehr als einem Bit addierst, muss jede Spalte drei Bits addieren: A, B und den Übertrag aus der Spalte rechts daneben (CIN).",
        ["The result is still at most 3, so two output bits are enough: SUM, the low bit, and COUT, the carry out to the next column."] =
            "Das Ergebnis ist höchstens 3, also reichen zwei Ausgangsbits: SUM, das niedrige Bit, und COUT, der Übertrag in die nächste Spalte.",
        ["Chain full adders, each COUT into the next one's CIN, and you can add numbers of any width. That's called a ripple-carry adder."] =
            "Häng Volladdierer hintereinander, jedes COUT in das CIN des nächsten, und du kannst Zahlen beliebiger Breite addieren. Das nennt man Ripple-Carry-Addierer.",
        ["First add A and B with one half adder. Then add CIN to that sum with a second half adder."] =
            "Addier zuerst A und B mit einem Halbaddierer. Dann addier CIN mit einem zweiten Halbaddierer zu dieser Summe.",
        ["There's a carry out if either half adder carried. They can never both carry, so one OR joins them."] =
            "Es gibt einen Übertrag, wenn einer der Halbaddierer einen hatte. Beide können nie gleichzeitig einen haben, also verbindet ein OR sie.",
        ["A = 1, B = 1 and CIN = 1. What are SUM and COUT?"] = "A = 1, B = 1 und CIN = 1. Was sind SUM und COUT?",
        ["SUM 1, COUT 1"] = "SUM 1, COUT 1",
        ["SUM 0, COUT 1"] = "SUM 0, COUT 1",
        ["SUM 1, COUT 0"] = "SUM 1, COUT 0",
        ["1 + 1 + 1 = 3, which is 11 in binary."] = "1 + 1 + 1 = 3, und das ist 11 in binär.",
        ["In a chain of full adders, where does COUT go?"] = "Wohin geht COUT in einer Kette von Volladdierern?",
        ["Into the next column's CIN"] = "In das CIN der nächsten Spalte",
        ["Back into its own A"] = "Zurück in sein eigenes A",
        ["Into its own SUM"] = "In sein eigenes SUM",
        ["The carry moves one column to the left, just like on paper."] =
            "Der Übertrag wandert eine Spalte nach links, genau wie auf Papier.",

        // ---- mux ----
        ["A switch for signals"] = "Eine Weiche für Signale",
        ["A multiplexer (MUX) picks one of two inputs and passes it through. SEL is the selector: SEL = 0 lets A through, SEL = 1 lets B through."] =
            "Ein Multiplexer (MUX) wählt einen von zwei Eingängen und lässt ihn durch. SEL ist der Wähler: SEL = 0 lässt A durch, SEL = 1 lässt B durch.",
        ["Processors are full of them: a MUX chooses which value goes into a register, which result an instruction returns, which colour a pixel gets."] =
            "Prozessoren sind voll davon: Ein MUX entscheidet, welcher Wert in ein Register kommt, welches Ergebnis ein Befehl liefert, welche Farbe ein Pixel bekommt.",
        ["Think of it as two gates that each let their input through only when it's chosen, and an OR that merges what comes out."] =
            "Stell es dir als zwei Gatter vor, die ihren Eingang nur durchlassen, wenn er gewählt ist, und ein OR, das zusammenführt, was herauskommt.",
        ["A AND (NOT SEL) is A when SEL is 0, and 0 otherwise."] = "A AND (NOT SEL) ist A, wenn SEL 0 ist, und sonst 0.",
        ["B AND SEL is B when SEL is 1, and 0 otherwise."] = "B AND SEL ist B, wenn SEL 1 ist, und sonst 0.",
        ["OR the two together."] = "Verknüpf die beiden mit OR.",
        ["SEL = 1, A = 0 and B = 1. What does OUT show?"] = "SEL = 1, A = 0 und B = 1. Was zeigt OUT?",
        ["SEL = 1 picks B, and B is 1."] = "SEL = 1 wählt B, und B ist 1.",
        ["What does A AND (NOT SEL) give when SEL is 1?"] = "Was ergibt A AND (NOT SEL), wenn SEL 1 ist?",
        ["Always 0"] = "Immer 0",
        ["NOT SEL is 0, and anything AND 0 is 0. That blocks A whenever B is chosen."] =
            "NOT SEL ist 0, und alles AND 0 ist 0. Das sperrt A, sobald B gewählt ist.",

        // ---- add2 ----
        ["Adding real numbers"] = "Echte Zahlen addieren",
        ["Two bits hold a number from 0 to 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 and B0 are the low bits (worth 1), A1 and B1 the high bits (worth 2)."] =
            "Zwei Bits fassen eine Zahl von 0 bis 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 und B0 sind die niedrigen Bits (Wert 1), A1 und B1 die hohen Bits (Wert 2).",
        ["Add column by column, just like on paper: the low column first, then the high column plus any carry. The last carry becomes S2."] =
            "Addier Spalte für Spalte, genau wie auf Papier: zuerst die niedrige Spalte, dann die hohe Spalte plus einen etwaigen Übertrag. Der letzte Übertrag wird zu S2.",
        ["The biggest possible sum is 3 + 3 = 6, which is 110 in binary."] =
            "Die größtmögliche Summe ist 3 + 3 = 6, und das ist 110 in binär.",
        ["Nothing carries into the low column, so a half adder is enough there."] =
            "In die niedrige Spalte kommt kein Übertrag, dort reicht also ein Halbaddierer.",
        ["The high column adds A1, B1 and the low column's carry: a job for a full adder."] =
            "Die hohe Spalte addiert A1, B1 und den Übertrag der niedrigen Spalte: ein Job für einen Volladdierer.",
        ["The high column's COUT is S2."] = "Das COUT der hohen Spalte ist S2.",
        ["What is 2 + 3 as a three-bit binary number?"] = "Was ist 2 + 3 als dreistellige Binärzahl?",
        ["2 + 3 = 5 = 4 + 1, which is 101."] = "2 + 3 = 5 = 4 + 1, also 101.",
        ["The low column carries a 1. Where does it go?"] = "Die niedrige Spalte hat einen Übertrag von 1. Wohin geht er?",
        ["Into the high column's CIN"] = "In das CIN der hohen Spalte",
        ["Straight to S2"] = "Direkt zu S2",
        ["Nowhere, it's dropped"] = "Nirgendwohin, er verfällt",
        ["It's added into the next column, just like carrying on paper."] =
            "Er wird in die nächste Spalte addiert, genau wie der Übertrag auf Papier.",

        // ---- eq3 ----
        ["Comparing numbers"] = "Zahlen vergleichen",
        ["Two numbers are equal when every one of their bits matches: A0 with B0, A1 with B1 and A2 with B2."] =
            "Zwei Zahlen sind gleich, wenn jedes ihrer Bits übereinstimmt: A0 mit B0, A1 mit B1 und A2 mit B2.",
        ["You already have a one-bit equality check: XNOR. Check each pair of bits, then make sure all three checks say yes."] =
            "Du hast schon eine Gleichheitsprüfung für ein Bit: XNOR. Prüf jedes Bitpaar und sorg dann dafür, dass alle drei Prüfungen Ja sagen.",
        ["This is the last lesson of the basics. Finish it and the contract board opens: real clients with real budgets."] =
            "Das ist die letzte Lektion der Grundlagen. Schließ sie ab, und die Auftragstafel öffnet sich: echte Kunden mit echten Budgets.",
        ["Three XNORs, one per pair of bits."] = "Drei XNORs, eins pro Bitpaar.",
        ["Two ANDs combine three results: (x AND y) AND z."] = "Zwei ANDs verknüpfen drei Ergebnisse: (x AND y) AND z.",
        ["Watch the wiring: A0 pairs with B0, not with A1."] = "Achte auf die Verdrahtung: A0 gehört zu B0, nicht zu A1.",
        ["A = 101 and B = 100. Which bit is different?"] = "A = 101 und B = 100. Welches Bit ist verschieden?",
        ["Bit 0 (the lowest)"] = "Bit 0 (das niedrigste)",
        ["Bit 1"] = "Bit 1",
        ["Bit 2"] = "Bit 2",
        ["The rightmost bits are 1 and 0. The other two pairs match."] =
            "Die Bits ganz rechts sind 1 und 0. Die anderen beiden Paare stimmen überein.",
        ["Which gate tells you whether two bits are equal?"] = "Welches Gatter sagt dir, ob zwei Bits gleich sind?",
        ["XNOR is 1 when the bits match."] = "XNOR ist 1, wenn die Bits übereinstimmen.",

        // ---- m-delay ----
        ["Circuits that remember"] = "Schaltungen, die sich erinnern",
        ["So far every output followed the inputs instantly. To count, store or animate anything, a circuit needs memory."] =
            "Bisher folgte jeder Ausgang sofort den Eingängen. Um zu zählen, etwas zu speichern oder zu animieren, braucht eine Schaltung Speicher.",
        ["Clocked boards run in ticks. On each tick the logic settles, the outputs are read, and then every memory part stores what's on its input."] =
            "Getaktete Platinen laufen in Takten. In jedem Takt stabilisiert sich die Logik, die Ausgänge werden gelesen, und dann speichert jedes Speicherbauteil, was an seinem Eingang anliegt.",
        ["A REG (register) holds one bit. Its Q output shows what its D input was on the previous tick. Use Step on the board to move the clock one tick at a time, and the timing diagram to see every tick of the test."] =
            "Ein REG (Register) hält ein Bit. Sein Ausgang Q zeigt, was im vorigen Takt an seinem Eingang D lag. Mit „Schritt“ auf der Platine rückst du den Takt einzeln vor, und im Zeitdiagramm siehst du jeden Takt des Tests.",
        ["One REG does the whole job: IN into D, Q out to OUT."] = "Ein REG erledigt alles: IN in D, Q hinaus zu OUT.",
        ["Memory starts at 0, so OUT is 0 on the very first tick."] = "Speicher startet bei 0, also ist OUT im allerersten Takt 0.",
        ["Feeling brave? Use CLK and NAND gates wired in loops instead of the REG. Double-click a REG to see how it's done."] =
            "Mutig? Nimm statt des REG den CLK und NAND-Gatter, die in Schleifen verdrahtet sind. Doppelklick auf ein REG zeigt dir, wie es geht.",
        ["IN was 1 on the last tick and is 0 now. What does a REG wired to IN show on Q right now?"] =
            "IN war im letzten Takt 1 und ist jetzt 0. Was zeigt ein mit IN verbundenes REG gerade an Q?",
        ["Q shows what D was one tick ago."] = "Q zeigt, was D vor einem Takt war.",
        ["When does a REG store a new value?"] = "Wann speichert ein REG einen neuen Wert?",
        ["Whenever its input changes"] = "Immer wenn sich sein Eingang ändert",
        ["On every clock tick"] = "Bei jedem Takt",
        ["Only when the tests start"] = "Nur wenn die Tests starten",
        ["Memory parts only store on a tick, so the logic has time to settle first."] =
            "Speicherbauteile speichern nur im Takt, damit sich die Logik vorher stabilisieren kann.",

        // ---- m-toggle ----
        ["Feedback"] = "Rückkopplung",
        ["A wire may loop from a REG's output back into the logic that feeds its own input. That's feedback: the next value can depend on the current one."] =
            "Eine Leitung darf vom Ausgang eines REG zurück in die Logik führen, die seinen eigenen Eingang speist. Das ist Rückkopplung: Der nächste Wert kann vom aktuellen abhängen.",
        ["TOGGLE flips its stored bit on every tick where T is 1, and keeps it when T is 0."] =
            "TOGGLE dreht sein gespeichertes Bit in jedem Takt um, in dem T 1 ist, und behält es, wenn T 0 ist.",
        ["Ask yourself: given the current value Q and the input T, what should the next value be?"] =
            "Frag dich: Was soll bei aktuellem Wert Q und Eingang T der nächste Wert sein?",
        ["The next Q is Q when T is 0, and NOT Q when T is 1."] = "Das nächste Q ist Q, wenn T 0 ist, und NOT Q, wenn T 1 ist.",
        ["That's a gate you know: Q XOR T."] = "Das ist ein Gatter, das du kennst: Q XOR T.",
        ["Wire the REG's own q output back into that gate."] = "Führ den eigenen q-Ausgang des REG zurück in dieses Gatter.",
        ["Q is 1 and T is 1. What is Q after the tick?"] = "Q ist 1 und T ist 1. Was ist Q nach dem Takt?",
        ["T = 1 flips it."] = "T = 1 dreht es um.",
        ["Which gate flips a bit only when its other input is 1?"] = "Welches Gatter dreht ein Bit nur um, wenn sein anderer Eingang 1 ist?",
        ["X XOR 0 = X, and X XOR 1 = NOT X."] = "X XOR 0 = X und X XOR 1 = NOT X.",

        // ---- m-hold ----
        ["Load or keep"] = "Laden oder behalten",
        ["Real registers don't take a new value on every tick. They have a LOAD (or enable) signal: only when it's 1 do they store something new."] =
            "Echte Register übernehmen nicht in jedem Takt einen neuen Wert. Sie haben ein LOAD-Signal (oder Enable): Nur wenn es 1 ist, speichern sie etwas Neues.",
        ["When LOAD is 0 the register has to keep its value, which means feeding its own output back into itself."] =
            "Wenn LOAD 0 ist, muss das Register seinen Wert behalten – also seinen eigenen Ausgang in sich zurückführen.",
        ["So on every tick there's a choice between two values: the new D or the old Q. Choosing between two values is something you've already built."] =
            "In jedem Takt gibt es also eine Wahl zwischen zwei Werten: dem neuen D oder dem alten Q. Etwas, das zwischen zwei Werten wählt, hast du schon gebaut.",
        ["A MUX with LOAD on its SEL input."] = "Ein MUX mit LOAD an seinem SEL-Eingang.",
        ["When LOAD is 0, pass the REG's own Q. When it's 1, pass D."] =
            "Wenn LOAD 0 ist, lass das eigene Q des REG durch. Wenn es 1 ist, lass D durch.",
        ["Mind the MUX's pin order: A is picked when SEL is 0."] = "Achte auf die Pin-Reihenfolge des MUX: A wird gewählt, wenn SEL 0 ist.",
        ["LOAD = 0, D = 1, and the stored value is 0. What's stored after the tick?"] =
            "LOAD = 0, D = 1, und der gespeicherte Wert ist 0. Was ist nach dem Takt gespeichert?",
        ["LOAD is 0, so it keeps the 0."] = "LOAD ist 0, also behält es die 0.",
        ["What goes into the MUX's A input (picked when SEL is 0)?"] = "Was kommt in den Eingang A des MUX (gewählt, wenn SEL 0 ist)?",
        ["The REG's own Q"] = "Das eigene Q des REG",
        ["When LOAD is 0 the register keeps its value, so its own output is fed back in."] =
            "Wenn LOAD 0 ist, behält das Register seinen Wert, also wird sein eigener Ausgang zurückgeführt.",

        // ---- m-count ----
        ["Counting ticks"] = "Takte zählen",
        ["A counter is a register that adds 1 to itself. With two bits it counts 0, 1, 2, 3 and then wraps back to 0."] =
            "Ein Zähler ist ein Register, das 1 zu sich selbst addiert. Mit zwei Bits zählt er 0, 1, 2, 3 und springt dann zurück auf 0.",
        ["On each tick the next value is the current value plus EN: 1 while counting, 0 while paused. Adding one bit to a number is what a half adder does."] =
            "In jedem Takt ist der nächste Wert der aktuelle Wert plus EN: 1 beim Zählen, 0 in der Pause. Ein Bit zu einer Zahl addieren – genau das macht ein Halbaddierer.",
        ["Q0 flips on every counted tick. Q1 flips only when Q0 rolls over from 1 back to 0."] =
            "Q0 wechselt bei jedem gezählten Takt. Q1 wechselt nur, wenn Q0 von 1 zurück auf 0 springt.",
        ["Two REGs: one for Q0 and one for Q1."] = "Zwei REGs: eins für Q0 und eins für Q1.",
        ["One half adder for bit 0: Q0 + EN. Its SUM is the next Q0, and its CARRY moves on to bit 1."] =
            "Ein Halbaddierer für Bit 0: Q0 + EN. Sein SUM ist das nächste Q0, und sein CARRY geht weiter an Bit 1.",
        ["A second half adder for bit 1: Q1 + that carry. Its own carry is dropped, and that's the wrap-around."] =
            "Ein zweiter Halbaddierer für Bit 1: Q1 + dieser Übertrag. Sein eigener Übertrag verfällt – das ist der Überlauf zurück auf 0.",
        ["The count is 3 (Q1 = 1, Q0 = 1) and EN = 1. What is it after the tick?"] =
            "Der Zählerstand ist 3 (Q1 = 1, Q0 = 1) und EN = 1. Was ist er nach dem Takt?",
        ["Two bits can't hold 4, so the count wraps around to 0."] = "Zwei Bits können keine 4 fassen, also springt der Zähler auf 0 zurück.",
        ["When does Q1 change?"] = "Wann ändert sich Q1?",
        ["On every tick"] = "In jedem Takt",
        ["When Q0 and EN are both 1"] = "Wenn Q0 und EN beide 1 sind",
        ["When EN is 0"] = "Wenn EN 0 ist",
        ["That's exactly when bit 0 carries."] = "Genau dann hat Bit 0 einen Übertrag.",

        // ---- Career ----
        ["Apprentice"] = "Lehrling",
        ["Technician"] = "Techniker",
        ["Engineer"] = "Ingenieur",
        ["Senior engineer"] = "Senior-Ingenieur",
        ["Chip architect"] = "Chiparchitekt",
        ["Finish the previous lesson first."] = "Schließ zuerst die vorige Lektion ab.",
        ["Finish the tutorial to open the contract board."] = "Schließ das Tutorial ab, um die Auftragstafel zu öffnen.",
        ["Requires the rank {0}."] = "Erfordert den Rang {0}.",
        ["Finish first: {0}."] = "Erst abschließen: {0}.",
        ["Not on offer right now."] = "Derzeit nicht im Angebot.",

        // ---- Blueprints ----
        ["Your own chip, as you built it in the workshop."] = "Dein eigener Chip, so wie du ihn in der Werkstatt gebaut hast.",
        ["NAND is where everything starts. Every other part is built from NAND gates, so there's nothing smaller inside."] =
            "Mit NAND fängt alles an. Jedes andere Bauteil besteht aus NAND-Gattern, also steckt nichts Kleineres darin.",
        ["CLK is the clock itself: it reads 0 while the logic settles, then pulses to 1 on every tick."] =
            "CLK ist der Takt selbst: Er steht auf 0, während sich die Logik stabilisiert, und springt dann in jedem Takt kurz auf 1.",
        ["You build {0} yourself in the {1} lesson. Finish it and you can look inside here."] =
            "Du baust {0} selbst in der Lektion „{1}“. Schließ sie ab, dann kannst du hier hineinschauen.",
        ["You build {0} yourself in the {1} contract. Finish it and you can look inside here."] =
            "Du baust {0} selbst im Auftrag „{1}“. Schließ ihn ab, dann kannst du hier hineinschauen.",
        ["Your build from the {0} lesson."] = "Dein Aufbau aus der Lektion „{0}“.",
        ["Your build from the {0} contract."] = "Dein Aufbau aus dem Auftrag „{0}“.",
        ["{0} came from the {1} lesson, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus der Lektion „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} came from the {1} contract, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus dem Auftrag „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} is a basic part with nothing to look inside."] = "{0} ist ein Grundbauteil, in das man nicht hineinschauen kann.",
        ["REG is a basic part, but this is how you could build one from 9 NANDs and the clock: two latches in a row, a master-slave flip-flop."] =
            "REG ist ein Grundbauteil, aber so könntest du eins aus 9 NANDs und dem Takt bauen: zwei Latches hintereinander, ein Master-Slave-Flipflop.",

        // ---- Lock reasons ----
        ["Finish the basics first."] = "Schließ zuerst die Grundlagen ab.",

        // ---- Graphics: g-top ----
        ["How a GPU draws"] = "Wie eine GPU zeichnet",
        ["A screen is a grid of pixels. This one is 8 pixels wide and 8 tall, 64 in all. A GPU, a graphics chip, draws a picture by deciding for every single pixel whether it lights up."] =
            "Ein Bildschirm ist ein Raster aus Pixeln. Dieser ist 8 Pixel breit und 8 hoch, 64 insgesamt. Eine GPU, ein Grafikchip, zeichnet ein Bild, indem sie für jedes einzelne Pixel entscheidet, ob es leuchtet.",
        ["It does that with a small circuit called a shader. The same shader runs once for every pixel, and its inputs say which pixel it's working on: X counts columns from 0 on the left to 7 on the right, Y counts rows from 0 at the top to 7 at the bottom."] =
            "Das macht sie mit einer kleinen Schaltung, dem Shader. Derselbe Shader läuft einmal für jedes Pixel, und seine Eingänge sagen ihm, um welches Pixel es gerade geht: X zählt die Spalten von 0 links bis 7 rechts, Y die Zeilen von 0 oben bis 7 unten.",
        ["X and Y are 3-bit numbers, so each arrives on three wires: X0 is worth 1, X1 is worth 2 and X2 is worth 4. The pixel at X = 5, Y = 2 gets X2 X1 X0 = 1 0 1 and Y2 Y1 Y0 = 0 1 0."] =
            "X und Y sind 3-Bit-Zahlen, jede kommt also über drei Leitungen: X0 zählt 1, X1 zählt 2 und X2 zählt 4. Das Pixel bei X = 5, Y = 2 bekommt X2 X1 X0 = 1 0 1 und Y2 Y1 Y0 = 0 1 0.",
        ["Whatever the shader puts on ON lights that pixel. Run the tests and your picture builds up pixel by pixel, next to the target."] =
            "Was der Shader auf ON legt, lässt das Pixel leuchten. Starte die Tests, und dein Bild baut sich Pixel für Pixel neben dem Zielbild auf.",
        ["Y2 is 1 on the bottom four rows (Y is 4 to 7) and 0 on the top four."] =
            "Y2 ist in den unteren vier Zeilen 1 (Y ist 4 bis 7) und in den oberen vier 0.",
        ["Flip the inputs on the board by hand and watch the screen: the outlined pixel is the one those inputs stand for."] =
            "Schalte die Eingänge auf dem Board von Hand um und schau auf den Bildschirm: Das umrandete Pixel ist das, für das diese Eingänge stehen.",
        ["One part is enough."] = "Ein Bauteil reicht.",
        ["Which pixels have X2 = 1?"] = "Welche Pixel haben X2 = 1?",
        ["The left half"] = "Die linke Hälfte",
        ["The right half"] = "Die rechte Hälfte",
        ["Every other column"] = "Jede zweite Spalte",
        ["X2 is worth 4, so it's 1 for X = 4, 5, 6 and 7: the right half."] =
            "X2 zählt 4, ist also 1 für X = 4, 5, 6 und 7: die rechte Hälfte.",
        ["How many times does the shader run to draw one picture?"] = "Wie oft läuft der Shader, um ein Bild zu zeichnen?",
        ["Once"] = "Einmal",
        ["8 times"] = "8-mal",
        ["64 times"] = "64-mal",
        ["Once for every pixel, and the screen has 8 × 8 = 64."] = "Einmal für jedes Pixel, und der Bildschirm hat 8 × 8 = 64.",

        // ---- g-corner ----
        ["Combining X and Y"] = "X und Y kombinieren",
        ["One bit of X picks out a band of columns, and one bit of Y a band of rows. Combine them with gates and you can pick out a region."] =
            "Ein Bit von X wählt einen Streifen aus Spalten aus, ein Bit von Y einen Streifen aus Zeilen. Kombinierst du sie mit Gattern, kannst du eine Fläche auswählen.",
        ["AND keeps only the pixels where both bands cross. OR lights every pixel in either band."] =
            "AND behält nur die Pixel, wo sich beide Streifen kreuzen. OR lässt jedes Pixel in einem der beiden Streifen leuchten.",
        ["The top-left square is where X is less than 4 and Y is less than 4, so X2 is 0 and Y2 is 0."] =
            "Das Quadrat oben links ist dort, wo X kleiner als 4 und Y kleiner als 4 ist, also X2 = 0 und Y2 = 0.",
        ["\"X2 is 0 and Y2 is 0\" is the same as \"neither X2 nor Y2 is 1\"."] =
            "„X2 ist 0 und Y2 ist 0“ ist dasselbe wie „weder X2 noch Y2 ist 1“.",
        ["You've built a gate for exactly that."] = "Genau dafür hast du ein Gatter gebaut.",
        ["Which pixels does X2 OR Y2 light?"] = "Welche Pixel lässt X2 OR Y2 leuchten?",
        ["Only the bottom-right square"] = "Nur das Quadrat unten rechts",
        ["Everything except the top-left square"] = "Alles außer dem Quadrat oben links",
        ["Only the top-left square"] = "Nur das Quadrat oben links",
        ["OR lights a pixel when either bit is 1. Only where both are 0, in the top-left square, does it stay dark."] =
            "OR lässt ein Pixel leuchten, wenn eines der Bits 1 ist. Nur wo beide 0 sind, im Quadrat oben links, bleibt es dunkel.",
        ["Is the pixel at X = 2, Y = 6 inside the top-left square?"] = "Liegt das Pixel bei X = 2, Y = 6 im Quadrat oben links?",
        ["Yes"] = "Ja",
        ["No"] = "Nein",
        ["Y = 6 is 4 or more, so the pixel is in the bottom half."] = "Y = 6 ist 4 oder mehr, das Pixel liegt also in der unteren Hälfte.",

        // ---- g-quads ----
        ["Patterns from bits"] = "Muster aus Bits",
        ["XOR is 1 when its inputs differ. On a screen that draws a checkerboard: X2 XOR Y2 lights the quarters where left-or-right and top-or-bottom disagree."] =
            "XOR ist 1, wenn sich seine Eingänge unterscheiden. Auf einem Bildschirm ergibt das ein Schachbrett: X2 XOR Y2 lässt die Viertel leuchten, in denen links/rechts und oben/unten nicht zusammenpassen.",
        ["The bit you pick sets the size of the squares. X2 changes every 4 pixels, X1 every 2 and X0 on every pixel."] =
            "Welches Bit du nimmst, bestimmt die Größe der Felder. X2 wechselt alle 4 Pixel, X1 alle 2 und X0 bei jedem Pixel.",
        ["One gate does it."] = "Ein Gatter reicht.",
        ["Compare your screen with the target after a run: wrong pixels get a red outline."] =
            "Vergleiche deinen Bildschirm nach einem Durchlauf mit dem Zielbild: Falsche Pixel bekommen einen roten Rahmen.",
        ["How often does X1 change, going from left to right?"] = "Wie oft wechselt X1 von links nach rechts?",
        ["Every pixel"] = "Bei jedem Pixel",
        ["Every 2 pixels"] = "Alle 2 Pixel",
        ["Every 4 pixels"] = "Alle 4 Pixel",
        ["X1 is worth 2, so across the screen it goes 0 0 1 1 0 0 1 1."] = "X1 zählt 2, über den Bildschirm geht es also 0 0 1 1 0 0 1 1.",
        ["Which shader draws a checkerboard of single pixels?"] = "Welcher Shader zeichnet ein Schachbrett aus einzelnen Pixeln?",
        ["X0 and Y0 change on every pixel, so their XOR does too."] = "X0 und Y0 wechseln bei jedem Pixel, also auch ihr XOR.",

        // ---- g-color ----
        ["Red, green and blue"] = "Rot, Grün und Blau",
        ["Every pixel on a real screen is three tiny lights: red, green and blue. Mixing them makes every other colour."] =
            "Jedes Pixel auf einem echten Bildschirm besteht aus drei winzigen Lichtern: Rot, Grün und Blau. Gemischt ergeben sie alle anderen Farben.",
        ["This shader has three outputs, R, G and B, one for each light. Here each light is simply on or off, which gives 8 colours: black, red, green, blue, their mixes and white."] =
            "Dieser Shader hat drei Ausgänge, R, G und B, einen für jedes Licht. Hier ist jedes Licht einfach an oder aus, das ergibt 8 Farben: Schwarz, Rot, Grün, Blau, ihre Mischungen und Weiß.",
        ["Red and green make yellow, red and blue make magenta, green and blue make cyan, and all three make white."] =
            "Rot und Grün ergeben Gelb, Rot und Blau Magenta, Grün und Blau Cyan, und alle drei zusammen Weiß.",
        ["Each output is its own little shader. Wire them up one at a time and watch the picture change."] =
            "Jeder Ausgang ist ein eigener kleiner Shader. Verdrahte sie nacheinander und sieh zu, wie sich das Bild verändert.",
        ["You've built all three in this chapter already."] = "Alle drei hast du in diesem Kapitel schon gebaut.",
        ["R = 1, G = 1 and B = 0. What colour is the pixel?"] = "R = 1, G = 1 und B = 0. Welche Farbe hat das Pixel?",
        ["Yellow"] = "Gelb",
        ["White"] = "Weiß",
        ["Magenta"] = "Magenta",
        ["Red"] = "Rot",
        ["Green"] = "Grün",
        ["Red and green light together look yellow."] = "Rotes und grünes Licht zusammen sehen gelb aus.",
        ["What colour does the top-right quarter get in this lesson?"] = "Welche Farbe bekommt das obere rechte Viertel in dieser Lektion?",
        ["It's in the top half (R) and the right half (G), but not in the corner square (B). Red and green make yellow."] =
            "Es liegt in der oberen Hälfte (R) und in der rechten Hälfte (G), aber nicht im Eckquadrat (B). Rot und Grün ergeben Gelb.",

        // ---- checker (splash screen) ----
        ["Your first real picture"] = "Dein erstes echtes Bild",
        ["Lumen Games is building a game console and needs a graphics chip. Before they hire anyone, they ask for a test piece: the boot screen, a checkerboard of 2×2 squares."] =
            "Lumen Games baut eine Spielkonsole und braucht einen Grafikchip. Bevor sie jemanden einstellen, wollen sie ein Probestück: den Startbildschirm, ein Schachbrett aus 2×2-Feldern.",
        ["It's the quarters pattern again, only smaller. Pick the bits that change every 2 pixels."] =
            "Das ist wieder das Viertel-Muster, nur kleiner. Nimm die Bits, die alle 2 Pixel wechseln.",
        ["Finish it and your shader becomes a part, CHECKER. Lumen Games will send you more graphics work once you're a senior engineer."] =
            "Schaffst du es, wird dein Shader zum Bauteil CHECKER. Lumen Games schickt dir weitere Grafikaufträge, sobald du Senior-Ingenieur bist.",
        ["X1 and Y1 change every 2 pixels."] = "X1 und Y1 wechseln alle 2 Pixel.",
        ["One gate, just like the quarters."] = "Ein Gatter, genau wie bei den Vierteln.",
        ["Which bits make 2×2 squares?"] = "Welche Bits ergeben 2×2-Felder?",
        ["X0 and Y0"] = "X0 und Y0",
        ["X1 and Y1"] = "X1 und Y1",
        ["X2 and Y2"] = "X2 und Y2",
        ["Bit 1 is worth 2, so it flips every 2 pixels."] = "Bit 1 zählt 2, wechselt also alle 2 Pixel.",
        ["Is the pixel at X = 2, Y = 0 lit in the target?"] = "Leuchtet das Pixel bei X = 2, Y = 0 im Zielbild?",
        ["X = 2 has X1 = 1 and Y = 0 has Y1 = 0. They differ, so XOR gives 1."] =
            "X = 2 hat X1 = 1 und Y = 0 hat Y1 = 0. Sie unterscheiden sich, also ergibt XOR 1.",
    };
}
