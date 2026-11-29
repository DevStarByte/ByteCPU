namespace ByteCPU.Sim;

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

        ["This is the last lesson of the basics. Finish it and the contract board opens: real clients who pay up front."] =
            "Das ist die letzte Lektion der Grundlagen. Schaffst du sie, öffnet sich die Auftragstafel: echte Kunden, die im Voraus zahlen.",

        // ---------- The processor chapters ----------
        ["Numbers on buses"] = "Zahlen auf Bussen",
        ["One wire carries one bit. A 4-bit number needs four wires, and a processor moves numbers around all the time, so wiring them one bit at a time gets tiring fast."] =
            "Eine Leitung trägt ein Bit. Eine 4-Bit-Zahl braucht vier Leitungen, und ein Prozessor schiebt ständig Zahlen herum, also wird es schnell mühsam, sie Bit für Bit zu verdrahten.",
        ["A bus is a bundle of wires drawn as one thick trace. It carries a whole number, and the board shows its value. Bus pins are drawn as tall pads and connect only to buses of the same width."] =
            "Ein Bus ist ein Bündel von Leitungen, gezeichnet als eine dicke Leiterbahn. Er trägt eine ganze Zahl, und die Platine zeigt ihren Wert. Bus-Pins sind hohe Pads und verbinden sich nur mit Bussen derselben Breite.",
        ["When you need the bits themselves, SPLIT4 unbundles a bus into its four wires, and JOIN4 bundles four wires back into a bus."] =
            "Wenn du die einzelnen Bits brauchst, teilt SPLIT4 einen Bus in seine vier Leitungen auf, und JOIN4 bündelt vier Leitungen wieder zu einem Bus.",
        ["Bit 0 of A becomes bit 1 of D, bit 1 becomes bit 2, and so on. Bit 3 falls off the top: that's C."] =
            "Bit 0 von A wird Bit 1 von D, Bit 1 wird Bit 2 und so weiter. Bit 3 fällt oben heraus: Das ist C.",
        ["Nothing goes into bit 0 of D. An unwired pin reads 0, which is exactly what doubling needs."] =
            "In Bit 0 von D kommt nichts. Ein unverbundener Pin liest 0, und genau das braucht das Verdoppeln.",
        ["Click the A terminal to count it up and watch D: 1, 2, 3 become 2, 4, 6."] =
            "Klick auf den Anschluss A, um hochzuzählen, und beobachte D: Aus 1, 2, 3 wird 2, 4, 6.",
        ["A = 6 (0110). What is D?"] = "A = 6 (0110). Was ist D?",
        ["Every bit moves up one place: 0110 becomes 1100 = 12."] = "Jedes Bit rückt eine Stelle nach oben: Aus 0110 wird 1100 = 12.",
        ["Which part turns a 4-bit bus into four separate wires?"] = "Welches Bauteil macht aus einem 4-Bit-Bus vier einzelne Leitungen?",
        ["SPLIT4 splits a bus apart; JOIN4 does the opposite."] = "SPLIT4 teilt einen Bus auf; JOIN4 macht das Gegenteil.",
        ["Adding bigger numbers"] = "Größere Zahlen addieren",
        ["One wire holds one bit, so a bigger number travels on several wires side by side. Four wires make a 4-bit number: A0 is worth 1, A1 is worth 2, A2 is worth 4 and A3 is worth 8. That gives 0 to 15."] = "Eine Leitung trägt ein Bit, also läuft eine größere Zahl auf mehreren Leitungen nebeneinander. Vier Leitungen ergeben eine 4-Bit-Zahl: A0 zählt 1, A1 zählt 2, A2 zählt 4 und A3 zählt 8. Das ergibt 0 bis 15.",
        ["You add 4-bit numbers the way you add on paper: column by column from the right, carrying into the next column. Each column is a full adder, which adds its two bits plus the carry coming in."] = "4-Bit-Zahlen addierst du wie auf Papier: Spalte für Spalte von rechts, mit Übertrag in die nächste Spalte. Jede Spalte ist ein Volladdierer, der seine zwei Bits plus den eingehenden Übertrag addiert.",
        ["Chain four full adders and the carry ripples from bit 0 up to bit 3. That's a ripple-carry adder, the simplest way computers add."] = "Verkette vier Volladdierer, und der Übertrag wandert von Bit 0 bis Bit 3. Das ist ein Ripple-Carry-Addierer, die einfachste Art, wie Computer addieren.",
        ["Wire each full adder's COUT into the CIN of the adder for the next bit up."] = "Verbinde COUT jedes Volladdierers mit CIN des Addierers für das nächsthöhere Bit.",
        ["The first adder's carry in is the level's CIN, and the last adder's carry out is COUT."] = "Der Übertrag-Eingang des ersten Addierers ist das CIN des Levels, der Übertrag-Ausgang des letzten ist COUT.",
        ["Flip a few inputs by hand: set A to 15 and B to 1, and watch the carry ripple all the way up."] = "Schalte ein paar Eingänge von Hand: Setz A auf 15 und B auf 1 und sieh zu, wie der Übertrag ganz nach oben wandert.",
        ["A3 A2 A1 A0 = 0 1 1 0. What number is A?"] = "A3 A2 A1 A0 = 0 1 1 0. Welche Zahl ist A?",
        ["A2 is worth 4 and A1 is worth 2, so A = 4 + 2 = 6."] = "A2 zählt 4 und A1 zählt 2, also A = 4 + 2 = 6.",
        ["What do you get for 9 + 9 with CIN = 0?"] = "Was ergibt 9 + 9 mit CIN = 0?",
        ["9 + 9 = 18 = 16 + 2. Four bits only hold the 2; the 16 goes out as COUT."] = "9 + 9 = 18 = 16 + 2. Vier Bits fassen nur die 2; die 16 geht als COUT hinaus.",
        ["Counting up"] = "Hochzählen",
        ["Adding 1 is so common that processors have a circuit just for it. The program counter uses one to step from one instruction to the next."] = "Plus 1 kommt so oft vor, dass Prozessoren eine eigene Schaltung dafür haben. Der Befehlszähler geht damit von einem Befehl zum nächsten.",
        ["You don't need full adders for it. The first column adds A0 + 1, and every column after that only adds its bit and the carry from below: two bits, so a half adder will do."] = "Volladdierer brauchst du dafür nicht. Die erste Spalte rechnet A0 + 1, und jede Spalte danach addiert nur ihr Bit und den Übertrag von unten: zwei Bits, also reicht ein Halbaddierer.",
        ["Adding 1 to bit 0 just flips it, and it carries when A0 was 1."] = "1 zu Bit 0 zu addieren dreht es einfach um, und es gibt einen Übertrag, wenn A0 1 war.",
        ["There's no constant 1 to wire in, and you don't need one: the new bit 0 is NOT A0, and A0 itself is the carry into bit 1."] = "Eine feste 1 zum Anschließen gibt es nicht, und du brauchst auch keine: Das neue Bit 0 ist NOT A0, und A0 selbst ist der Übertrag in Bit 1.",
        ["C is the carry out of the top bit: 15 + 1 wraps to 0 with C = 1."] = "C ist der Übertrag aus dem obersten Bit: 15 + 1 springt auf 0 mit C = 1.",
        ["A = 7 (0111). What is A + 1?"] = "A = 7 (0111). Was ist A + 1?",
        ["0111 + 1: every 1 turns into 0 and carries, until the 0 in bit 3 takes it. 8 = 1000."] = "0111 + 1: Jede 1 wird zu 0 und gibt einen Übertrag weiter, bis die 0 in Bit 3 ihn aufnimmt. 8 = 1000.",
        ["When does bit 2 of the result change?"] = "Wann ändert sich Bit 2 des Ergebnisses?",
        ["Always"] = "Immer",
        ["When A1 and A0 are both 1"] = "Wenn A1 und A0 beide 1 sind",
        ["When A2 is 1"] = "Wenn A2 1 ist",
        ["The carry reaches bit 2 only when both bits below it are 1."] = "Der Übertrag erreicht Bit 2 nur, wenn beide Bits darunter 1 sind.",
        ["Subtracting by adding"] = "Subtrahieren durch Addieren",
        ["Computers don't need a separate subtracting circuit. With 4 bits, numbers wrap around: 15 + 1 is 0. So subtracting 1 is the same as adding 15, and subtracting B is the same as adding 16 − B."] = "Computer brauchen keine eigene Schaltung zum Subtrahieren. Mit 4 Bits laufen Zahlen im Kreis: 15 + 1 ist 0. Also ist 1 abziehen dasselbe wie 15 addieren, und B abziehen dasselbe wie 16 − B addieren.",
        ["16 − B is easy to make: flip every bit of B (that gives 15 − B) and add 1. This trick is called two's complement, and it's how practically every processor subtracts."] = "16 − B ist leicht zu bekommen: Dreh jedes Bit von B um (das ergibt 15 − B) und addiere 1. Dieser Trick heißt Zweierkomplement, und so subtrahiert praktisch jeder Prozessor.",
        ["So A − B = A + NOT B + 1. Your ADD4 already has a carry input for the + 1."] = "Also ist A − B = A + NOT B + 1. Dein ADD4 hat schon einen Übertrag-Eingang für das + 1.",
        ["XOR with SUB flips each bit of B only when SUB is 1, and passes it through unchanged when SUB is 0."] = "XOR mit SUB dreht jedes Bit von B nur um, wenn SUB 1 ist, und lässt es unverändert durch, wenn SUB 0 ist.",
        ["Feed SUB into the adder's CIN too: that's the + 1 when subtracting, and + 0 when adding."] = "Führ SUB auch in CIN des Addierers: Das ist das + 1 beim Subtrahieren und + 0 beim Addieren.",
        ["How do you get 16 − 5 from 5 (0101)?"] = "Wie bekommst du 16 − 5 aus 5 (0101)?",
        ["Flip its bits and add 1"] = "Bits umdrehen und 1 addieren",
        ["Shift it left"] = "Nach links schieben",
        ["Add 5 again"] = "Noch einmal 5 addieren",
        ["Flipped, 0101 is 1010 = 10. Add 1 and you have 11 = 16 − 5."] = "Umgedreht ist 0101 gleich 1010 = 10. Plus 1 ergibt 11 = 16 − 5.",
        ["SUB = 1, A = 3, B = 5. What is S?"] = "SUB = 1, A = 3, B = 5. Was ist S?",
        ["3 − 5 = −2, which wraps around to 16 − 2 = 14."] = "3 − 5 = −2, und das läuft herum zu 16 − 2 = 14.",
        ["Is it zero?"] = "Ist es null?",
        ["After a calculation, a program often needs to know whether the result was 0. Did the countdown run out? Were the two numbers equal (is A − B zero)?"] = "Nach einer Rechnung muss ein Programm oft wissen, ob das Ergebnis 0 war. Ist der Countdown abgelaufen? Waren die zwei Zahlen gleich (ist A − B null)?",
        ["Processors keep the answer in a one-bit zero flag. Your processor will use it to decide whether to jump."] = "Prozessoren merken sich die Antwort in einem Ein-Bit-Nullflag. Dein Prozessor entscheidet damit, ob er springt.",
        ["A is 0 when no bit is 1. OR tells you if any bit is 1."] = "A ist 0, wenn kein Bit 1 ist. OR sagt dir, ob irgendein Bit 1 ist.",
        ["Three gates and a NOT do it, or fewer if you pick your gates well."] = "Drei Gatter und ein NOT reichen, oder weniger, wenn du die Gatter geschickt wählst.",
        ["Which A gives Z = 1?"] = "Welches A ergibt Z = 1?",
        ["Only 0000 is zero."] = "Nur 0000 ist null.",
        ["A − B gives Z = 1. What do you know?"] = "A − B ergibt Z = 1. Was weißt du?",
        ["A is bigger"] = "A ist größer",
        ["B is zero"] = "B ist null",
        ["The difference is zero only when the two numbers are the same."] = "Die Differenz ist nur null, wenn beide Zahlen gleich sind.",
        ["Choosing a whole number"] = "Eine ganze Zahl auswählen",
        ["A processor is full of choices: keep the adder's result or the AND result? Count up or jump? Each choice is a selector, a MUX, and for 4-bit numbers you need four of them working together."] = "Ein Prozessor steckt voller Entscheidungen: das Ergebnis des Addierers behalten oder das des AND? Hochzählen oder springen? Jede Entscheidung ist ein Wähler, ein MUX, und für 4-Bit-Zahlen brauchst du vier davon, die zusammenarbeiten.",
        ["All four share the same SEL, so the whole number switches at once."] = "Alle vier teilen sich dasselbe SEL, damit die ganze Zahl auf einmal umschaltet.",
        ["MUX picks A when SEL is 0 and B when SEL is 1. Use one per bit."] = "MUX nimmt A, wenn SEL 0 ist, und B, wenn SEL 1 ist. Nimm einen pro Bit.",
        ["Wire SEL to all four MUXes. Ctrl + drop keeps the wire for more pins."] = "Verbinde SEL mit allen vier MUX. Mit Strg beim Loslassen behältst du die Leitung für weitere Pins.",
        ["SEL = 1, A = 3, B = 12. What is O?"] = "SEL = 1, A = 3, B = 12. Was ist O?",
        ["SEL = 1 picks B."] = "SEL = 1 wählt B.",
        ["How many MUX parts does an 8-bit selector need?"] = "Wie viele MUX braucht ein 8-Bit-Wähler?",
        ["One for each bit."] = "Einen für jedes Bit.",
        ["The arithmetic logic unit"] = "Das Rechenwerk",
        ["Every processor has an ALU: one unit that can do several different sums and logic operations, picked by a few control bits. Ours knows four, chosen by F1 F0."] = "Jeder Prozessor hat eine ALU: eine Einheit, die verschiedene Rechen- und Logikoperationen kann, ausgewählt durch ein paar Steuerbits. Unsere kennt vier, gewählt durch F1 F0.",
        ["There's no cleverness in picking one: the ALU works out every answer at the same time and then selects the one F asks for. Hardware is cheap, and it's faster than deciding first."] = "Beim Auswählen steckt keine Schlauheit dahinter: Die ALU rechnet alle Antworten gleichzeitig aus und wählt dann die, nach der F fragt. Hardware ist billig, und das ist schneller, als vorher zu entscheiden.",
        ["AND and OR work bit by bit: R0 = A0 AND B0, R1 = A1 AND B1, and so on."] = "AND und OR arbeiten Bit für Bit: R0 = A0 AND B0, R1 = A1 AND B1 und so weiter.",
        ["ADDSUB4 covers both 00 and 01: F0 is exactly its SUB input."] = "ADDSUB4 deckt 00 und 01 ab: F0 ist genau sein SUB-Eingang.",
        ["F1 chooses between arithmetic (0) and logic (1). F0 chooses between AND and OR within the logic."] = "F1 wählt zwischen Rechnen (0) und Logik (1). F0 wählt innerhalb der Logik zwischen AND und OR.",
        ["C is 0 for the logic operations. Z comes from the final result, so it goes after the selectors."] = "C ist bei den Logikoperationen 0. Z kommt vom Endergebnis, also gehört es hinter die Wähler.",
        ["F1 F0 = 10, A = 6 (0110), B = 3 (0011). What is R?"] = "F1 F0 = 10, A = 6 (0110), B = 3 (0011). Was ist R?",
        ["AND bit by bit: 0110 AND 0011 = 0010 = 2."] = "AND Bit für Bit: 0110 AND 0011 = 0010 = 2.",
        ["Which F gives Z = 1 for A = 5, B = 5?"] = "Welches F ergibt Z = 1 für A = 5, B = 5?",
        ["00 (add)"] = "00 (addieren)",
        ["01 (subtract)"] = "01 (subtrahieren)",
        ["A whole number that stays"] = "Eine ganze Zahl, die bleibt",
        ["The values in a processor have to live somewhere between instructions. A register is a row of memory cells that hold one number together."] = "Die Werte in einem Prozessor müssen zwischen den Befehlen irgendwo wohnen. Ein Register ist eine Reihe von Speicherzellen, die zusammen eine Zahl halten.",
        ["Like HOLD, a register only takes a new value when told to. Otherwise it keeps what it has, tick after tick."] = "Wie HOLD übernimmt ein Register nur dann einen neuen Wert, wenn es dazu aufgefordert wird. Sonst behält es seinen Wert, Takt für Takt.",
        ["Four HOLDs side by side, all listening to the same LOAD."] = "Vier HOLDs nebeneinander, die alle auf dasselbe LOAD hören.",
        ["Run the clock with Step and watch Q change only on ticks where LOAD is 1."] = "Lass den Takt mit Schritt laufen und sieh zu, wie sich Q nur in Takten ändert, in denen LOAD 1 ist.",
        ["Q is 9. On the next tick LOAD = 0 and D = 4. What is Q after the tick?"] = "Q ist 9. Im nächsten Takt sind LOAD = 0 und D = 4. Was ist Q nach dem Takt?",
        ["With LOAD at 0, the register keeps its value."] = "Mit LOAD auf 0 behält das Register seinen Wert.",
        ["How many bits of memory does REG4 hold?"] = "Wie viele Bits Speicher hat REG4?",
        ["One bit per memory cell, four cells."] = "Ein Bit pro Speicherzelle, vier Zellen.",
        ["Where am I in the program?"] = "Wo im Programm bin ich?",
        ["A program is a list of instructions stored at addresses 0, 1, 2 and so on. The program counter, PC, holds the address of the instruction running now."] = "Ein Programm ist eine Liste von Befehlen an den Adressen 0, 1, 2 und so weiter. Der Befehlszähler PC hält die Adresse des Befehls, der gerade läuft.",
        ["Normally PC just counts up, so instructions run one after another. A jump instruction loads a new address into it, so the program can loop or skip ahead."] = "Normalerweise zählt PC einfach hoch, also laufen die Befehle nacheinander. Ein Sprungbefehl lädt eine neue Adresse hinein, damit das Programm Schleifen drehen oder etwas überspringen kann.",
        ["The register's output goes through INC4 and back into its input: that's the counting."] = "Der Ausgang des Registers geht durch INC4 und zurück in seinen Eingang: Das ist das Zählen.",
        ["MUX4 decides what goes back in: the incremented value, or A when JUMP is 1."] = "MUX4 entscheidet, was zurückgeht: der erhöhte Wert, oder A, wenn JUMP 1 ist.",
        ["Plain REGs store every tick, so you don't need a LOAD here."] = "Einfache REGs speichern in jedem Takt, also brauchst du hier kein LOAD.",
        ["PC = 6 and JUMP = 0. What is PC on the next tick?"] = "PC = 6 und JUMP = 0. Was ist PC im nächsten Takt?",
        ["Without a jump it counts up by one."] = "Ohne Sprung zählt er um eins hoch.",
        ["PC = 15 and JUMP = 0. What is PC on the next tick?"] = "PC = 15 und JUMP = 0. Was ist PC im nächsten Takt?",
        ["Four bits can't hold 16, so it wraps around to 0."] = "Vier Bits fassen keine 16, also springt er auf 0.",
        ["A running total"] = "Eine laufende Summe",
        ["Simple processors keep their working value in one special register, the accumulator. Every calculation takes the accumulator and one more number, and puts the result back into the accumulator."] = "Einfache Prozessoren halten ihren Arbeitswert in einem besonderen Register, dem Akkumulator. Jede Rechnung nimmt den Akkumulator und eine weitere Zahl und legt das Ergebnis zurück in den Akkumulator.",
        ["That's a loop: the register feeds the ALU, and the ALU feeds the register. It's allowed because the register only changes on the clock tick."] = "Das ist eine Schleife: Das Register speist die ALU, und die ALU speist das Register. Das ist erlaubt, weil sich das Register nur im Takt ändert.",
        ["REG4 holds ACC. Its output goes to the ALU's A and to the outputs."] = "REG4 hält ACC. Sein Ausgang geht an A der ALU und an die Ausgänge.",
        ["N goes to the ALU's B, and WRITE to the register's LOAD."] = "N geht an B der ALU, und WRITE an LOAD des Registers.",
        ["ACC = 5. F1 F0 = 00, N = 4, WRITE = 1. What is ACC after the tick?"] = "ACC = 5. F1 F0 = 00, N = 4, WRITE = 1. Was ist ACC nach dem Takt?",
        ["ACC = 5. F1 F0 = 01, N = 4, WRITE = 0. What is ACC after the tick?"] = "ACC = 5. F1 F0 = 01, N = 4, WRITE = 0. Was ist ACC nach dem Takt?",
        ["WRITE is 0, so nothing is stored."] = "WRITE ist 0, also wird nichts gespeichert.",
        ["Reading an instruction"] = "Einen Befehl lesen",
        ["A processor reads its program as numbers. Each instruction here is 7 bits: a 3-bit opcode that says what to do, and a 4-bit number N to do it with. LDI 5, \"load 5\", is opcode 1 with N = 5."] = "Ein Prozessor liest sein Programm als Zahlen. Jeder Befehl hier hat 7 Bits: einen 3-Bit-Opcode, der sagt, was zu tun ist, und eine 4-Bit-Zahl N, mit der es getan wird. LDI 5, „lade 5“, ist Opcode 1 mit N = 5.",
        ["The decoder turns the opcode into control lines, the wires that switch the rest of the processor: should the accumulator change? Should the ALU add or subtract? Should we jump?"] = "Der Decoder macht aus dem Opcode Steuerleitungen, die Leitungen, die den Rest des Prozessors schalten: Soll sich der Akkumulator ändern? Soll die ALU addieren oder subtrahieren? Sollen wir springen?",
        ["Good instruction sets are numbered to make decoding cheap. Here the ALU's F bits are just bits of the opcode."] = "Gute Befehlssätze sind so nummeriert, dass das Dekodieren billig ist. Hier sind die F-Bits der ALU einfach Bits des Opcodes.",
        ["WRITE is 1 for opcodes 1 to 5. PASS only for LDI (1)."] = "WRITE ist 1 für die Opcodes 1 bis 5. PASS nur für LDI (1).",
        ["F0 is OP0 and F1 is OP2, for every opcode."] = "F0 ist OP0 und F1 ist OP2, für jeden Opcode.",
        ["JUMP is 1 for JMP (6), and for JZ (7) only when Z is 1."] = "JUMP ist 1 für JMP (6), und für JZ (7) nur, wenn Z 1 ist.",
        ["Which opcode is SUB?"] = "Welcher Opcode ist SUB?",
        ["OP = 7 (JZ) and Z = 0. What is JUMP?"] = "OP = 7 (JZ) und Z = 0. Was ist JUMP?",
        ["JZ only jumps when the accumulator is zero."] = "JZ springt nur, wenn der Akkumulator null ist.",
        ["A processor that runs a program"] = "Ein Prozessor, der ein Programm ausführt",
        ["This is it: a whole processor. Each tick it fetches the instruction at address PC, decodes it, executes it, and moves PC on. Fetch, decode, execute: every CPU ever made works this way, just faster and wider."] = "Das ist es: ein ganzer Prozessor. In jedem Takt holt er den Befehl an Adresse PC, dekodiert ihn, führt ihn aus und setzt PC weiter. Holen, dekodieren, ausführen: So arbeitet jede CPU, die je gebaut wurde, nur schneller und breiter.",
        ["The test plays a real program into your processor from program memory. It uses every instruction, including a loop with a conditional jump."] = "Der Test spielt ein echtes Programm aus dem Programmspeicher in deinen Prozessor. Es benutzt jeden Befehl, einschließlich einer Schleife mit bedingtem Sprung.",
        ["If your processor goes wrong, the program goes off the rails: PC or ACC won't match on the next tick."] = "Wenn dein Prozessor sich verrechnet, gerät das Programm aus der Spur: PC oder ACC stimmen im nächsten Takt nicht.",
        ["Start with the accumulator lesson's wiring, then add DECODE to drive the ALU and WRITE."] = "Fang mit der Verdrahtung aus der Akkumulator-Lektion an und nimm dann DECODE dazu, um die ALU und WRITE zu steuern.",
        ["LDI loads N directly: put a MUX4 in front of the register, picking N when PASS is 1."] = "LDI lädt N direkt: Setz ein MUX4 vor das Register, das N wählt, wenn PASS 1 ist.",
        ["N is also the jump address: wire it to the program counter's A. Z comes from ZERO4 on ACC."] = "N ist auch die Sprungadresse: Verbinde es mit A des Befehlszählers. Z kommt von ZERO4 an ACC.",
        ["The program runs LDI 5, then ADD 3. What is ACC after both?"] = "Das Programm führt LDI 5 und dann ADD 3 aus. Was ist ACC danach?",
        ["Load 5, then add 3."] = "Lade 5, dann addiere 3.",
        ["PC = 8, the instruction is JZ 11, and ACC = 0. What is PC next?"] = "PC = 8, der Befehl ist JZ 11 und ACC = 0. Was ist PC als Nächstes?",
        ["ACC is zero, so JZ jumps to 11."] = "ACC ist null, also springt JZ zu 11.",

        // ---------- Input and output, Bitsy 2 ----------
        ["Talking to the world"] = "Mit der Welt reden",
        ["So far your processor can only change its own accumulator. Real processors read buttons, sensors and keyboards, and drive motors, lights and screens. They do it through ports: a few wires in, a few wires out."] = "Bisher kann dein Prozessor nur seinen eigenen Akkumulator ändern. Echte Prozessoren lesen Tasten, Sensoren und Tastaturen und steuern Motoren, Lichter und Bildschirme. Das geht über Ports: ein paar Leitungen hinein, ein paar hinaus.",
        ["Two instructions do the job here. IN copies what the sensors read into ACC, where the program can work with it. OUT copies ACC to the output port, which holds it for the motors until the next OUT."] = "Zwei Befehle erledigen das hier. IN kopiert, was die Sensoren lesen, in ACC, wo das Programm damit arbeiten kann. OUT kopiert ACC auf den Ausgangsport, der es für die Motoren bis zum nächsten OUT hält.",
        ["Eight opcodes need three bits; ten need four. The new bit OP3 tells the old instructions (OP3 = 0) apart from the new ones."] = "Acht Opcodes brauchen drei Bits; zehn brauchen vier. Das neue Bit OP3 unterscheidet die alten Befehle (OP3 = 0) von den neuen.",
        ["When OP3 is 0, every output is DECODE's. When it's 1, WRITE, PASS, F0, F1 and JUMP must all be 0: AND each with NOT OP3."] = "Wenn OP3 0 ist, kommt jeder Ausgang von DECODE. Wenn es 1 ist, müssen WRITE, PASS, F0, F1 und JUMP alle 0 sein: Verknüpf jeden mit NOT OP3 per AND.",
        ["IN is opcode 8 = 1000, OUT is 9 = 1001. Both have OP3 = 1 and OP2 = OP1 = 0; OP0 tells them apart."] = "IN ist Opcode 8 = 1000, OUT ist 9 = 1001. Beide haben OP3 = 1 und OP2 = OP1 = 0; OP0 unterscheidet sie.",
        ["Which opcode is OUT?"] = "Welcher Opcode ist OUT?",
        ["IN is 8 and OUT is 9."] = "IN ist 8 und OUT ist 9.",
        ["OP = 12. What does the decoder do?"] = "OP = 12. Was macht der Decoder?",
        ["The same as 4 (AND)"] = "Dasselbe wie bei 4 (AND)",
        ["Nothing: all outputs are 0"] = "Nichts: Alle Ausgänge sind 0",
        ["Opcodes 10 to 15 do nothing on this processor."] = "Die Opcodes 10 bis 15 tun auf diesem Prozessor nichts.",
        ["A processor with senses"] = "Ein Prozessor mit Sinnen",
        ["Two small changes turn your core into one that can sense and act. On an IN instruction, ACC must take the value of the IN port: one more MUX4 in front of the accumulator picks it. And ACC has to load on IN as well as on WRITE."] = "Zwei kleine Änderungen machen aus deinem Kern einen, der wahrnehmen und handeln kann. Bei einem IN-Befehl muss ACC den Wert des IN-Ports übernehmen: Ein weiterer MUX4 vor dem Akkumulator wählt ihn aus. Und ACC muss bei IN ebenso laden wie bei WRITE.",
        ["The output port is a REG4 of its own. Its D is ACC; it loads only on OUT. Whatever it holds stays on the OUT pins, so a motor keeps running while the program gets on with other things."] = "Der Ausgangsport ist ein eigenes REG4. Sein D ist ACC; es lädt nur bei OUT. Was es hält, bleibt an den OUT-Pins, sodass ein Motor weiterläuft, während das Programm anderes erledigt.",
        ["Start from your CPU core: double-click it in a contract to look inside, or rebuild it here."] = "Fang mit deinem CPU-Kern an: Doppelklick ihn in einem Auftrag, um hineinzusehen, oder bau ihn hier neu.",
        ["The test plays a program with IN and OUT while the sensors change every few ticks."] = "Der Test spielt ein Programm mit IN und OUT ab, während sich die Sensoren alle paar Takte ändern.",
        ["ACC = 5 and the instruction is OUT. What happens to ACC?"] = "ACC = 5 und der Befehl ist OUT. Was passiert mit ACC?",
        ["It becomes 0"] = "Es wird 0",
        ["It stays 5"] = "Es bleibt 5",
        ["It takes IN"] = "Es übernimmt IN",
        ["OUT only copies ACC to the port. ACC doesn't change."] = "OUT kopiert ACC nur auf den Port. ACC ändert sich nicht.",
        ["The program did OUT with ACC = 3, then LDI 7. What does the OUT port show?"] = "Das Programm hat OUT mit ACC = 3 ausgeführt, dann LDI 7. Was zeigt der OUT-Port?",
        ["The port keeps what it got on the last OUT until the next one."] = "Der Port behält, was er beim letzten OUT bekommen hat, bis zum nächsten.",
    };
}
