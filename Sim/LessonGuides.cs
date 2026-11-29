namespace ByteGPU.Sim;

/// <summary>A multiple-choice question; <see cref="Why"/> is shown once it's answered correctly.</summary>
public sealed record QuizQuestion(string Question, string[] Answers, int Correct, string Why);

/// <summary>
/// The guide shown before a tutorial lesson: how the idea works, some tips, then a short quiz.
/// </summary>
/// <param name="Heading">The idea in a few words.</param>
/// <param name="Explain">Paragraphs explaining how it works.</param>
/// <param name="Reference">A part whose truth table helps, shown next to the lesson's own table.</param>
public sealed record LessonGuide(string Heading, string[] Explain, string[] Tips, QuizQuestion[] Quiz, string? Reference = null);

public static class LessonGuides
{
    public static LessonGuide? For(string levelId) => All.TryGetValue(levelId, out var g) ? g : null;

    static QuizQuestion Q(string question, string[] answers, int correct, string why) => new(question, answers, correct, why);

    static readonly Dictionary<string, LessonGuide> All = new()
    {
        ["not"] = new("One gate to start from",
            [
                "Everything in a computer is built from tiny switches called gates. Every wire carries one bit: 0 (off) or 1 (on).",
                "You start with a single gate, NAND. Its output is 0 only when both of its inputs are 1. In every other case it outputs 1.",
                "A NOT gate (an inverter) flips a bit: 0 becomes 1 and 1 becomes 0. Look at the NAND table: when both inputs are the same, the output is the opposite of them.",
            ],
            [
                "Drag from one pin to another to draw a wire. One output can feed as many inputs as you like.",
                "Click an input terminal on the left to flip it between 0 and 1, and watch the signals light up.",
                "Feed the same signal into both of the NAND's inputs.",
            ],
            [
                Q("A NAND gets A = 1 and B = 1. What does it output?", ["0", "1"], 0,
                    "NAND outputs 0 only when both inputs are 1, and that's this case."),
                Q("You wire A into both inputs of a NAND. What comes out when A is 0?", ["0", "1"], 1,
                    "NAND(0, 0) = 1. So 0 in gives 1 out, and 1 in gives 0 out: that's a NOT."),
            ],
            Reference: "NAND"),

        ["and"] = new("Undoing the NOT in NAND",
            [
                "AND outputs 1 only when A and B are both 1. It's how a circuit says \"this AND that must be true\".",
                "NAND literally means NOT-AND: it's an AND with its answer flipped. Flip the answer back and you have AND.",
            ],
            [
                "NOT is in your parts bar now: it's the circuit you just built, packed into one part.",
                "Two parts are enough.",
                "Want a challenge? Use nothing but NAND gates in every lesson for the Madness achievement.",
            ],
            [
                Q("A NAND outputs 0. What are its inputs?", ["Both 0", "Exactly one of them is 1", "Both 1"], 2,
                    "NAND only outputs 0 when both inputs are 1."),
                Q("What do you get when you put a NOT after a NAND?", ["OR", "AND", "NAND again"], 1,
                    "NAND is AND flipped. Flipping it again gives AND back."),
            ],
            Reference: "NAND"),

        ["or"] = new("At least one",
            [
                "OR outputs 1 when A is 1, when B is 1, or when both are. It's 0 only when both inputs are 0.",
                "A handy trick called De Morgan's law: \"A or B\" is the same as \"not (not A and not B)\". In words: the output is 0 only when A is 0 and B is 0.",
                "A NAND already gives you \"not (... and ...)\". So you only need to flip the inputs before they go into a NAND.",
            ],
            [
                "Put a NOT on each input, then feed both into one NAND.",
                "Check all four input combinations with the switches before you run the tests.",
            ],
            [
                Q("A = 0 and B = 1. What does OR output?", ["0", "1"], 1,
                    "OR needs only one of its inputs to be 1."),
                Q("Which of these is the same as A OR B?", ["NAND(NOT A, NOT B)", "NOT(NAND(A, B))", "NAND(A, B)"], 0,
                    "The NAND of the flipped inputs is 0 only when both flipped inputs are 1, which means A and B were both 0. That's exactly OR."),
            ]),

        ["nor"] = new("Not OR",
            [
                "NOR is OR with its answer flipped: it outputs 1 only when both inputs are 0.",
                "Like NAND, NOR is a universal gate: you could build a whole computer from NORs alone. The computer that guided the Apollo missions to the Moon was built almost entirely from NOR gates.",
            ],
            [
                "You have OR and NOT now. What's the quickest way to flip OR's answer?",
                "From NANDs only it takes four gates: three for the OR and one more to flip it.",
            ],
            [
                Q("A = 1 and B = 0. What does NOR output?", ["0", "1"], 0,
                    "Any 1 on the inputs makes OR give 1, so NOR gives 0."),
                Q("For how many of the four input combinations does NOR output 1?", ["One", "Two", "Three"], 0,
                    "Only for A = 0, B = 0."),
            ]),

        ["xor"] = new("Different or the same?",
            [
                "XOR (exclusive OR) outputs 1 when A and B are different, and 0 when they're the same.",
                "It's OR without the \"both\" case: (A OR B) AND NOT (A AND B).",
                "XOR is at the heart of adding numbers. In binary 1 + 1 = 10, so the low bit of a sum is 0 when both bits are 1: exactly XOR.",
            ],
            [
                "One way: feed A and B into an OR and into a NAND, then AND the two results together.",
                "From NANDs only it takes just four gates: share the first NAND's output with two of the others.",
            ],
            [
                Q("A = 1 and B = 1. What does XOR output?", ["0", "1"], 0,
                    "The inputs are the same, so XOR gives 0."),
                Q("Which of these is A XOR B?", ["(A OR B) AND (A NAND B)", "(A AND B) OR (A NAND B)", "NOT (A OR B)"], 0,
                    "OR says at least one is 1, NAND says they're not both 1. Together: exactly one is 1."),
            ]),

        ["xnor"] = new("An equality check",
            [
                "XNOR is XOR flipped: it outputs 1 when A and B are the same.",
                "That makes it a comparator for single bits: XNOR answers \"are these two bits equal?\". You'll need that for EQ3 soon.",
            ],
            [
                "You have XOR and NOT.",
                "From NANDs only: the four-NAND XOR, plus one more NAND used as a NOT.",
            ],
            [
                Q("A = 0 and B = 0. What does XNOR output?", ["0", "1"], 1,
                    "Both are 0, so they're equal and XNOR gives 1."),
                Q("XNOR(A, B) is 1. What do you know?", ["A and B are both 1", "A and B are equal", "A and B are different"], 1,
                    "XNOR is 1 for 0, 0 and for 1, 1: whenever the bits match."),
            ]),

        ["half"] = new("Adding two bits",
            [
                "Binary has only two digits, 0 and 1, but adding works just like on paper: 0 + 0 = 0, 0 + 1 = 1, and 1 + 1 = 10 (that's 2 in binary).",
                "So adding two bits gives a two-bit answer. The low bit is SUM. The high bit is CARRY: the 1 you carry into the next column.",
                "Look at the table: SUM is 1 when exactly one input is 1. CARRY is 1 only when both are.",
            ],
            [
                "This chip has two outputs, and each one gets its own gate.",
                "SUM behaves like a gate you already know. So does CARRY.",
            ],
            [
                Q("What is 1 + 1 in binary?", ["2", "10", "11"], 1,
                    "Binary 10 means one 2 and no 1s. So SUM is 0 and CARRY is 1."),
                Q("Which gate gives a half adder's CARRY?", ["XOR", "AND", "OR"], 1,
                    "CARRY is 1 only when both bits are 1: that's AND."),
            ]),

        ["full"] = new("Carrying the one",
            [
                "When you add numbers with more than one bit, every column has to add three bits: A, B and the carry coming in from the column on its right (CIN).",
                "The result is still at most 3, so two output bits are enough: SUM, the low bit, and COUT, the carry out to the next column.",
                "Chain full adders, each COUT into the next one's CIN, and you can add numbers of any width. That's called a ripple-carry adder.",
            ],
            [
                "First add A and B with one half adder. Then add CIN to that sum with a second half adder.",
                "There's a carry out if either half adder carried. They can never both carry, so one OR joins them.",
            ],
            [
                Q("A = 1, B = 1 and CIN = 1. What are SUM and COUT?", ["SUM 1, COUT 1", "SUM 0, COUT 1", "SUM 1, COUT 0"], 0,
                    "1 + 1 + 1 = 3, which is 11 in binary."),
                Q("In a chain of full adders, where does COUT go?", ["Into the next column's CIN", "Back into its own A", "Into its own SUM"], 0,
                    "The carry moves one column to the left, just like on paper."),
            ]),

        ["mux"] = new("A switch for signals",
            [
                "A multiplexer (MUX) picks one of two inputs and passes it through. SEL is the selector: SEL = 0 lets A through, SEL = 1 lets B through.",
                "Processors are full of them: a MUX chooses which value goes into a register, which result an instruction returns, which colour a pixel gets.",
                "Think of it as two gates that each let their input through only when it's chosen, and an OR that merges what comes out.",
            ],
            [
                "A AND (NOT SEL) is A when SEL is 0, and 0 otherwise.",
                "B AND SEL is B when SEL is 1, and 0 otherwise.",
                "OR the two together.",
            ],
            [
                Q("SEL = 1, A = 0 and B = 1. What does OUT show?", ["0", "1"], 1,
                    "SEL = 1 picks B, and B is 1."),
                Q("What does A AND (NOT SEL) give when SEL is 1?", ["Always 0", "A", "NOT A"], 0,
                    "NOT SEL is 0, and anything AND 0 is 0. That blocks A whenever B is chosen."),
            ]),

        ["add2"] = new("Adding real numbers",
            [
                "Two bits hold a number from 0 to 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 and B0 are the low bits (worth 1), A1 and B1 the high bits (worth 2).",
                "Add column by column, just like on paper: the low column first, then the high column plus any carry. The last carry becomes S2.",
                "The biggest possible sum is 3 + 3 = 6, which is 110 in binary.",
            ],
            [
                "Nothing carries into the low column, so a half adder is enough there.",
                "The high column adds A1, B1 and the low column's carry: a job for a full adder.",
                "The high column's COUT is S2.",
            ],
            [
                Q("What is 2 + 3 as a three-bit binary number?", ["101", "110", "011"], 0,
                    "2 + 3 = 5 = 4 + 1, which is 101."),
                Q("The low column carries a 1. Where does it go?", ["Into the high column's CIN", "Straight to S2", "Nowhere, it's dropped"], 0,
                    "It's added into the next column, just like carrying on paper."),
            ]),

        ["eq3"] = new("Comparing numbers",
            [
                "Two numbers are equal when every one of their bits matches: A0 with B0, A1 with B1 and A2 with B2.",
                "You already have a one-bit equality check: XNOR. Check each pair of bits, then make sure all three checks say yes.",
                "This is the last lesson of the basics. Finish it and the contract board opens: real clients with real budgets.",
            ],
            [
                "Three XNORs, one per pair of bits.",
                "Two ANDs combine three results: (x AND y) AND z.",
                "Watch the wiring: A0 pairs with B0, not with A1.",
            ],
            [
                Q("A = 101 and B = 100. Which bit is different?", ["Bit 0 (the lowest)", "Bit 1", "Bit 2"], 0,
                    "The rightmost bits are 1 and 0. The other two pairs match."),
                Q("Which gate tells you whether two bits are equal?", ["XOR", "XNOR", "NAND"], 1,
                    "XNOR is 1 when the bits match."),
            ]),

        ["m-delay"] = new("Circuits that remember",
            [
                "So far every output followed the inputs instantly. To count, store or animate anything, a circuit needs memory.",
                "Clocked boards run in ticks. On each tick the logic settles, the outputs are read, and then every memory part stores what's on its input.",
                "A REG (register) holds one bit. Its Q output shows what its D input was on the previous tick. Use Step on the board to move the clock one tick at a time, and the timing diagram to see every tick of the test.",
            ],
            [
                "One REG does the whole job: IN into D, Q out to OUT.",
                "Memory starts at 0, so OUT is 0 on the very first tick.",
                "Feeling brave? Use CLK and NAND gates wired in loops instead of the REG. Double-click a REG to see how it's done.",
            ],
            [
                Q("IN was 1 on the last tick and is 0 now. What does a REG wired to IN show on Q right now?", ["0", "1"], 1,
                    "Q shows what D was one tick ago."),
                Q("When does a REG store a new value?", ["Whenever its input changes", "On every clock tick", "Only when the tests start"], 1,
                    "Memory parts only store on a tick, so the logic has time to settle first."),
            ]),

        ["m-toggle"] = new("Feedback",
            [
                "A wire may loop from a REG's output back into the logic that feeds its own input. That's feedback: the next value can depend on the current one.",
                "TOGGLE flips its stored bit on every tick where T is 1, and keeps it when T is 0.",
                "Ask yourself: given the current value Q and the input T, what should the next value be?",
            ],
            [
                "The next Q is Q when T is 0, and NOT Q when T is 1.",
                "That's a gate you know: Q XOR T.",
                "Wire the REG's own q output back into that gate.",
            ],
            [
                Q("Q is 1 and T is 1. What is Q after the tick?", ["0", "1"], 0,
                    "T = 1 flips it."),
                Q("Which gate flips a bit only when its other input is 1?", ["AND", "XOR", "OR"], 1,
                    "X XOR 0 = X, and X XOR 1 = NOT X."),
            ]),

        ["m-hold"] = new("Load or keep",
            [
                "Real registers don't take a new value on every tick. They have a LOAD (or enable) signal: only when it's 1 do they store something new.",
                "When LOAD is 0 the register has to keep its value, which means feeding its own output back into itself.",
                "So on every tick there's a choice between two values: the new D or the old Q. Choosing between two values is something you've already built.",
            ],
            [
                "A MUX with LOAD on its SEL input.",
                "When LOAD is 0, pass the REG's own Q. When it's 1, pass D.",
                "Mind the MUX's pin order: A is picked when SEL is 0.",
            ],
            [
                Q("LOAD = 0, D = 1, and the stored value is 0. What's stored after the tick?", ["0", "1"], 0,
                    "LOAD is 0, so it keeps the 0."),
                Q("What goes into the MUX's A input (picked when SEL is 0)?", ["D", "The REG's own Q", "LOAD"], 1,
                    "When LOAD is 0 the register keeps its value, so its own output is fed back in."),
            ]),

        ["m-count"] = new("Counting ticks",
            [
                "A counter is a register that adds 1 to itself. With two bits it counts 0, 1, 2, 3 and then wraps back to 0.",
                "On each tick the next value is the current value plus EN: 1 while counting, 0 while paused. Adding one bit to a number is what a half adder does.",
                "Q0 flips on every counted tick. Q1 flips only when Q0 rolls over from 1 back to 0.",
            ],
            [
                "Two REGs: one for Q0 and one for Q1.",
                "One half adder for bit 0: Q0 + EN. Its SUM is the next Q0, and its CARRY moves on to bit 1.",
                "A second half adder for bit 1: Q1 + that carry. Its own carry is dropped, and that's the wrap-around.",
            ],
            [
                Q("The count is 3 (Q1 = 1, Q0 = 1) and EN = 1. What is it after the tick?", ["0", "4", "3"], 0,
                    "Two bits can't hold 4, so the count wraps around to 0."),
                Q("When does Q1 change?", ["On every tick", "When Q0 and EN are both 1", "When EN is 0"], 1,
                    "That's exactly when bit 0 carries."),
            ]),

        // ---------- Graphics: how a GPU draws ----------
        ["g-top"] = new("How a GPU draws",
            [
                "A screen is a grid of pixels. This one is 8 pixels wide and 8 tall, 64 in all. A GPU, a graphics chip, draws a picture by deciding for every single pixel whether it lights up.",
                "It does that with a small circuit called a shader. The same shader runs once for every pixel, and its inputs say which pixel it's working on: X counts columns from 0 on the left to 7 on the right, Y counts rows from 0 at the top to 7 at the bottom.",
                "X and Y are 3-bit numbers, so each arrives on three wires: X0 is worth 1, X1 is worth 2 and X2 is worth 4. The pixel at X = 5, Y = 2 gets X2 X1 X0 = 1 0 1 and Y2 Y1 Y0 = 0 1 0.",
                "Whatever the shader puts on ON lights that pixel. Run the tests and your picture builds up pixel by pixel, next to the target.",
            ],
            [
                "Y2 is 1 on the bottom four rows (Y is 4 to 7) and 0 on the top four.",
                "Flip the inputs on the board by hand and watch the screen: the outlined pixel is the one those inputs stand for.",
                "One part is enough.",
            ],
            [
                Q("Which pixels have X2 = 1?", ["The left half", "The right half", "Every other column"], 1,
                    "X2 is worth 4, so it's 1 for X = 4, 5, 6 and 7: the right half."),
                Q("How many times does the shader run to draw one picture?", ["Once", "8 times", "64 times"], 2,
                    "Once for every pixel, and the screen has 8 × 8 = 64."),
            ],
            Reference: "NOT"),

        ["g-corner"] = new("Combining X and Y",
            [
                "One bit of X picks out a band of columns, and one bit of Y a band of rows. Combine them with gates and you can pick out a region.",
                "AND keeps only the pixels where both bands cross. OR lights every pixel in either band.",
                "The top-left square is where X is less than 4 and Y is less than 4, so X2 is 0 and Y2 is 0.",
            ],
            [
                "\"X2 is 0 and Y2 is 0\" is the same as \"neither X2 nor Y2 is 1\".",
                "You've built a gate for exactly that.",
            ],
            [
                Q("Which pixels does X2 OR Y2 light?", ["Only the bottom-right square", "Everything except the top-left square", "Only the top-left square"], 1,
                    "OR lights a pixel when either bit is 1. Only where both are 0, in the top-left square, does it stay dark."),
                Q("Is the pixel at X = 2, Y = 6 inside the top-left square?", ["Yes", "No"], 1,
                    "Y = 6 is 4 or more, so the pixel is in the bottom half."),
            ],
            Reference: "NOR"),

        ["g-quads"] = new("Patterns from bits",
            [
                "XOR is 1 when its inputs differ. On a screen that draws a checkerboard: X2 XOR Y2 lights the quarters where left-or-right and top-or-bottom disagree.",
                "The bit you pick sets the size of the squares. X2 changes every 4 pixels, X1 every 2 and X0 on every pixel.",
            ],
            [
                "One gate does it.",
                "Compare your screen with the target after a run: wrong pixels get a red outline.",
            ],
            [
                Q("How often does X1 change, going from left to right?", ["Every pixel", "Every 2 pixels", "Every 4 pixels"], 1,
                    "X1 is worth 2, so across the screen it goes 0 0 1 1 0 0 1 1."),
                Q("Which shader draws a checkerboard of single pixels?", ["X0 XOR Y0", "X2 XOR Y2", "X0 AND Y0"], 0,
                    "X0 and Y0 change on every pixel, so their XOR does too."),
            ],
            Reference: "XOR"),

        ["g-color"] = new("Red, green and blue",
            [
                "Every pixel on a real screen is three tiny lights: red, green and blue. Mixing them makes every other colour.",
                "This shader has three outputs, R, G and B, one for each light. Here each light is simply on or off, which gives 8 colours: black, red, green, blue, their mixes and white.",
                "Red and green make yellow, red and blue make magenta, green and blue make cyan, and all three make white.",
            ],
            [
                "Each output is its own little shader. Wire them up one at a time and watch the picture change.",
                "You've built all three in this chapter already.",
            ],
            [
                Q("R = 1, G = 1 and B = 0. What colour is the pixel?", ["Yellow", "White", "Magenta"], 0,
                    "Red and green light together look yellow."),
                Q("What colour does the top-right quarter get in this lesson?", ["Red", "Yellow", "Green"], 1,
                    "It's in the top half (R) and the right half (G), but not in the corner square (B). Red and green make yellow."),
            ]),

        ["checker"] = new("Your first real picture",
            [
                "Lumen Games is building a game console and needs a graphics chip. Before they hire anyone, they ask for a test piece: the boot screen, a checkerboard of 2×2 squares.",
                "It's the quarters pattern again, only smaller. Pick the bits that change every 2 pixels.",
                "Finish it and your shader becomes a part, CHECKER. Lumen Games will send you more graphics work once you're a senior engineer.",
            ],
            [
                "X1 and Y1 change every 2 pixels.",
                "One gate, just like the quarters.",
            ],
            [
                Q("Which bits make 2×2 squares?", ["X0 and Y0", "X1 and Y1", "X2 and Y2"], 1,
                    "Bit 1 is worth 2, so it flips every 2 pixels."),
                Q("Is the pixel at X = 2, Y = 0 lit in the target?", ["Yes", "No"], 0,
                    "X = 2 has X1 = 1 and Y = 0 has Y1 = 0. They differ, so XOR gives 1."),
            ],
            Reference: "XOR"),
    };
}
