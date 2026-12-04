# ByteCPU

A logic-circuit puzzle game: start with a single NAND gate, build your own chips, then take contracts wiring up smart fridges, drones and robots, on the way to building your own processor.

Built with C#, .NET 11 and [Avalonia](https://avaloniaui.net).

## The game

- **Tutorial.** Eleven basics lessons take you from a lone NAND gate to inverters, every two-input gate, adders, a selector and a comparator. Every chip you build is added to your parts, and an on-board coach walks you through the first steps.
- **Contracts.** After the tutorial, clients post jobs on a contract board: fridge door logic, an espresso machine interlock, garage door safety, a drone that flies home, a bank vault, and once you've built the processor's parts, a packet checksum, a bit counter, a scrolling ticker, a high-score keeper, a distance meter and a coin totaliser. Offers are drawn at random from what your rank allows.
- **Company money.** Your company starts with 100 cr. Clients pay the fee as soon as you accept a job, and the parts you build with are paid when you deliver, so cheaper builds keep more. There are no budgets: any working build is accepted. Give a job back unfinished and you repay the fee. Rebuild a delivered job more cheaply to raise your best profit, which counts toward your rank.
- **Memory.** A second tutorial chapter adds a clock and the REG memory part. Build delay lines, toggles, registers and counters, then take clocked jobs like a metro turnstile, a car's turn signal and a four-phase traffic light. Clocked tests are shown as a timing diagram, tick by tick.
- **Buses.** From the Arithmetic chapter on, numbers travel on buses: one thick wire carrying 4 bits, with its value shown on the board. Click a bus input to count it up (Ctrl + click counts down). SPLIT4 and JOIN4 turn a bus into wires and back, HIGH gives a steady 1, and your own chips can have bus pins too (write `A:4` when you name the pins).
- **The processor.** Five more chapters build a 4-bit CPU from your own parts. Arithmetic: a first look at buses, a 4-bit adder, counting up, subtracting with two's complement and the zero flag. ALU: a 4-bit selector and an arithmetic logic unit that adds, subtracts, ANDs and ORs. Registers: a 4-bit register, the program counter and an accumulator. Processor: an instruction decoder for an 8-instruction set (load, add, subtract, AND, OR, jump, jump if zero), then the CPU core, tested by running a real program on it with a loop and a conditional jump. Input and output: a 4-bit opcode adds IN and OUT, and CPU core 2 reads sensors and drives an output port.
- **Chip workshop.** Design your own parts: name a chip, choose its pins, build what's inside and save it. Custom chips appear in your parts bar for contracts and the sandbox, cost what their insides cost, can be built from other custom chips, and can hold up to 6 bits of memory.
- **Look inside.** Double-click any part to open the board it was built from: your lesson or contract build, your own chip, or a NAND flip-flop for REG. Next to it are your results for that build: its truth table or timing diagram, how many parts you used and whether it was NAND only.
- **Debugger.** In the sandbox and the chip workshop, press Debug (or F10) to step through your circuit: the signal moves one layer of parts per step, parts it hasn't reached yet are greyed out, and the ones it just reached are outlined. On boards with memory, stepping past the end ticks the clock. Run all inputs plays every input combination through the board like a test run, fills in the truth table row by row and sums up what each output did, with no pass or fail.
- **Achievements.** 36 local achievements for progress, frugal or clever builds and using the tools, a couple of them secret.
- **Ranks.** Profits raise your rank from Apprentice to Chip architect, and higher ranks unlock bigger clients.
- **Your company.** When the contract board opens you found your own company: clients hire it by name, and you can rename it in Settings.
- **Bitsy Robotics.** A storyline that starts right after the tutorial: a two-person garage startup hires you to wire up their parcel robot, from bumpers and line following to brakes, bump memory and a parcel counter, until it goes into production. A year later they come back: Bitsy 2 runs on the processor you built, first with programs that drive its lights, then, on CPU core 2, programs that read its sensors and drive its motors, ending with a line follower.
- **Programming.** Bitsy's second act is programming jobs. You write short programs (LDI, ADD, SUB, AND, OR, JMP, JZ) in a program editor, and they run tick by tick on your own CPU core from the tutorial: a countdown, hazard lights, an odometer and a scanner light bar, then remote control, a bumper reflex, a battery saver and a line follower that react to the robot's sensors while they run. The fewer instructions, the better; if your processor has a bug, the program shows it.

Test results only appear once you run the tests. The run plays every input combination through your board while signals flow along the wires.

## Install

Download the latest version from [Releases](https://github.com/DevStarByte/ByteCPU/releases/latest):

| System | File |
| --- | --- |
| Windows | `ByteCPU-win-x64-Setup.exe` |
| macOS (Apple Silicon) | `ByteCPU-osx-arm64-Setup.pkg` |
| macOS (Intel) | `ByteCPU-osx-x64-Setup.pkg` |
| Linux | `ByteCPU-linux-x64.AppImage` |

### Arch Linux

ByteCPU is in the signed `[devstarbyte]` pacman repo. Add it to `/etc/pacman.conf`:

```ini
[devstarbyte]
SigLevel = Required
Server = https://raw.githubusercontent.com/DevStarByte/arch-repo/master/$arch
```

trust its signing key once:

```sh
curl -sL https://raw.githubusercontent.com/DevStarByte/arch-repo/master/devstarbyte.asc | sudo pacman-key --add -
sudo pacman-key --lsign-key 2F59DCCF36A08B6C4BB5556DF8E225736ED216F0
```

then install it (or `bytecpu-beta` for pre-releases):

```sh
sudo pacman -Sy bytecpu
```

pacman keeps it up to date with `sudo pacman -Syu`.

### Updates

Installed copies update themselves: new versions download in the background and install when you choose **Restart to update** on the main menu. You can turn this off in Settings.

The installers aren't code-signed yet. On macOS, right-click the installer and choose **Open** the first time; on Windows, choose **More info → Run anyway** if SmartScreen warns you.

## Build and run

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run
```

Check that every lesson and job can still be solved (the release workflow runs this too):

```sh
dotnet run --project Tests/Checks
```

Progress is saved to your local app data folder (`~/.local/share/ByteCPU/save.json` on Linux).

## Controls

| Input | Action |
| --- | --- |
| Drag from pin to pin | Connect a wire |
| Ctrl + drop on a pin | Connect and keep the wire for more pins |
| Click an input | Flip it between 0 and 1, or count a bus input up (Ctrl + click counts down) |
| Right-click | Remove a part or wire |
| Drag empty space | Select parts (Shift adds to the selection) |
| Right-drag | Pan the board |
| Ctrl + Z / Ctrl + Shift + Z | Undo / redo |
| Ctrl + C / X / V | Copy, cut and paste parts |
| Ctrl + D | Duplicate the selection |
| Delete | Remove the selected parts |
| C over a wire | Cycle the wire's color (all wires from that output change together) |
| C over a part | Cycle the part's color (over a selected part, every selected part changes together) |
| Share / import buttons | Copy the board as a code, or import a code from the clipboard |
| Pencil button / double-click a note | Add a note to the board / edit it |
| Shift + click | Place several of the same part |
| Scroll / Home | Zoom / fit the board to the view |
| Esc | Pause menu |
| F1 | Show the controls in-game (also in the pause and title menus) |
| F11 | Fullscreen |

## License

Copyright (c) 2026 DevStarByte

ByteCPU is source-available under the [PolyForm Strict License 1.0.0](LICENSE.md): you may use it for noncommercial purposes, but not distribute it, modify it or build on it.

Bundled fonts, icons and libraries keep their own licenses. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
