using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using ByteGPU.Sim;

namespace ByteGPU.UI;

/// <summary>
/// A card shown above the current screen, plus what should get keyboard focus when it opens.
/// <paramref name="Escape"/> replaces the usual "Esc closes the card".
/// </summary>
public sealed record Overlay(Control Card, Action Focus, Action? Escape = null);

/// <summary>Builders for the pause menu, settings, controls, how-to-play and level-complete cards.</summary>
public static class Overlays
{
    static CyberPanel Card(double width, params Control[] children)
    {
        var stack = new StackPanel { Margin = new Thickness(28, 24, 28, 26), Spacing = 14 };
        foreach (var c in children) stack.Children.Add(c);
        var card = new CyberPanel
        {
            Cut = 14,
            Width = width,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = stack,
        };
        card.Classes.Add("key");
        return card;
    }

    static TextBlock Title(string text)
    {
        var t = new TextBlock { Text = text };
        t.Classes.Add("title");
        return t;
    }

    static TextBlock Body(string text)
    {
        var t = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, LineHeight = 20 };
        t.Classes.Add("subtitle");
        return t;
    }

    // ---------- pause ----------

    public static Overlay Pause(Level level, Action resume, Action restart, Action howTo, Action controls, Action settings, Action mainMenu, Action quit)
    {
        var menu = new MenuList(compact: true);
        menu.Add("Resume", resume, "Esc");
        menu.Add("Restart level", restart);
        menu.Add("How to play", howTo);
        menu.Add("Controls", controls, "F1");
        menu.Add("Settings", settings);
        menu.Add("Main menu", mainMenu);
        menu.Add("Quit game", quit);
        var card = Card(380,
            new StackPanel { Spacing = 2, Children = { GameScreen.Meta(level.IsSandbox ? "Free build" : level.Title), Title("Paused") } },
            menu);
        return new Overlay(card, menu.FocusFirst);
    }

    // ---------- settings ----------

    public static Overlay Settings(GameSettings s, Action changed, Action done)
    {
        Control Row(string label, string? hint, Control control)
        {
            var text = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
            text.Children.Add(new TextBlock { Text = label, FontSize = 14, FontWeight = FontWeight.Medium });
            if (hint is not null)
            {
                var h = new TextBlock { Text = hint, TextWrapping = TextWrapping.Wrap };
                h.Classes.Add("muted");
                h.Classes.Add("small");
                text.Children.Add(h);
            }
            control.VerticalAlignment = VerticalAlignment.Center;
            var row = GameScreen.Row(text, control);
            row.MinHeight = 44;
            return row;
        }

        ToggleSwitch Toggle(bool value, Action<bool> set)
        {
            var t = new ToggleSwitch { IsChecked = value, OnContent = "", OffContent = "", MinWidth = 0 };
            t.IsCheckedChanged += (_, _) =>
            {
                set(t.IsChecked == true);
                Sound.Play(Sfx.UiMove);
                changed();
            };
            return t;
        }

        var sound = Toggle(s.SoundOn, v => s.SoundOn = v);

        var volumeValue = GameScreen.Mono($"{s.Volume:0}");
        volumeValue.Width = 28;
        volumeValue.TextAlignment = TextAlignment.Right;
        var volume = new Slider { Minimum = 0, Maximum = 100, Value = s.Volume, Width = 170 };
        volume.ValueChanged += (_, e) =>
        {
            s.Volume = Math.Round(e.NewValue);
            volumeValue.Text = $"{s.Volume:0}";
            changed();
            Sound.Play(Sfx.UiMove, 60); // preview at the new level
        };
        var volumeRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Children = { volume, volumeValue } };

        var flow = Toggle(s.SignalFlow, v => s.SignalFlow = v);
        var straight = Toggle(s.StraightWires, v => s.StraightWires = v);

        var speed = new ListBox
        {
            ItemsSource = new[] { "Slow", "Normal", "Fast", "Instant" },
            SelectedIndex = Math.Max(0, Array.IndexOf(GameSettings.RunSpeedOrder, s.RunSpeed)),
        };
        speed.Classes.Add("segmented");
        speed.SelectionChanged += (_, _) =>
        {
            if (speed.SelectedIndex < 0) return;
            s.RunSpeed = GameSettings.RunSpeedOrder[speed.SelectedIndex];
            Sound.Play(Sfx.UiMove);
            changed();
        };

        var fullscreen = Toggle(s.Fullscreen, v => s.Fullscreen = v);
        var autoUpdate = Toggle(s.AutoUpdate, v => s.AutoUpdate = v);

        var updateStatus = new TextBlock { TextWrapping = TextWrapping.Wrap, Text = Updater.Status.Length > 0 ? Updater.Status : $"You're on version {Updater.CurrentVersion}." };
        updateStatus.Classes.Add("muted");
        updateStatus.Classes.Add("small");
        var checkNow = new Button { Content = "Check now" };
        checkNow.Click += async (_, _) =>
        {
            checkNow.IsEnabled = false;
            await Updater.CheckAsync();
            checkNow.IsEnabled = true;
        };
        void OnUpdate() => Dispatcher.UIThread.Post(() => updateStatus.Text = Updater.Status);
        Updater.Changed += OnUpdate;
        updateStatus.DetachedFromVisualTree += (_, _) => Updater.Changed -= OnUpdate;

        var doneButton = new Button { Content = "Done", HorizontalAlignment = HorizontalAlignment.Right };
        doneButton.Classes.Add("primary");
        doneButton.Click += (_, _) => done();

        var card = Card(480,
            Title("Settings"),
            Row("Sound effects", null, sound),
            Row("Volume", null, volumeRow),
            Row("Signal animation", "Dots flowing along live wires", flow),
            Row("Straight wires", "Pin to pin in a straight line instead of routed traces", straight),
            Row("Test playback", "How fast a test run steps through cases", speed),
            Row("Fullscreen", "F11 also toggles it", fullscreen),
            Row("Updates", "Download new versions in the background", autoUpdate),
            Row($"Version {Updater.CurrentVersion}", null, checkNow),
            updateStatus,
            doneButton);
        return new Overlay(card, () => sound.Focus());
    }

    // ---------- controls ----------

    /// <summary>Every mouse and keyboard control, shown in the Controls card and in How to play.</summary>
    static readonly (string Keys, string Action)[] ControlList =
    [
        ("Pin to pin", "Drag to connect a wire"),
        ("Ctrl + drop on a pin", "Connect and keep the wire for more pins"),
        ("Click input", "Flip it between 0 and 1"),
        ("Right-click", "Remove a part or wire"),
        ("Drag empty space", "Select parts (Shift adds to the selection)"),
        ("Right-drag", "Pan the board"),
        ("Ctrl + Z / Shift + Z", "Undo / redo"),
        ("Ctrl + C / X / V", "Copy, cut and paste parts"),
        ("Ctrl + D", "Duplicate the selection"),
        ("Delete", "Remove the selected parts"),
        ("C over a wire / part", "Cycle its color (over a selected part: all selected)"),
        ("Share buttons", "Copy a board as a code, or import one"),
        ("Double-click a part", "Look inside it: see how it's built"),
        ("Pencil button", "Add a note; double-click a note to edit it"),
        ("Shift + click", "Place several of the same part"),
        ("Scroll / Home", "Zoom the board / fit it to the view"),
        ("Esc", "Pause menu"),
        ("F1", "Show these controls"),
        ("F11", "Fullscreen"),
    ];

    static Control KeyList()
    {
        // One grid for all rows so the action column lines up behind the widest key.
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), RowSpacing = 6 };
        for (var i = 0; i < ControlList.Length; i++)
        {
            var (keys, action) = ControlList[i];
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var kbd = new Border { Child = new TextBlock { Text = keys } };
            kbd.Classes.Add("kbd");
            var t = new TextBlock { Text = action, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(14, 0, 0, 0) };
            t.Classes.Add("subtitle");
            Grid.SetRow(kbd, i);
            Grid.SetRow(t, i);
            Grid.SetColumn(t, 1);
            grid.Children.Add(kbd);
            grid.Children.Add(t);
        }
        return grid;
    }

    public static Overlay Controls(Action close)
    {
        var done = new Button { Content = "Got it", HorizontalAlignment = HorizontalAlignment.Right };
        done.Classes.Add("primary");
        done.Click += (_, _) => close();

        var content = new StackPanel { Spacing = 16, Children = { Title("Controls"), KeyList(), done } };
        var scroll = new ScrollViewer { Content = new Border { Padding = new Thickness(28, 24, 28, 26), Child = content } };
        var card = new CyberPanel
        {
            Cut = 14,
            Width = 520,
            MaxHeight = 760,
            Margin = new Thickness(0, 32),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = scroll,
        };
        card.Classes.Add("key");
        return new Overlay(card, () => done.Focus());
    }

    // ---------- how to play ----------

    public static Overlay HowTo(Action close)
    {
        Control Section(string icon, string heading, string text)
        {
            var h = new TextBlock { Text = heading };
            h.Classes.Add("heading");
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            g.Children.Add(new Icon { Kind = icon, Size = 16, Foreground = Tokens.Accent, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 3, 14, 0) });
            var col = new StackPanel { Spacing = 3, Children = { h, Body(text) } };
            Grid.SetColumn(col, 1);
            g.Children.Add(col);
            return g;
        }

        var close1 = new Button { Content = "Got it", HorizontalAlignment = HorizontalAlignment.Right };
        close1.Classes.Add("primary");
        close1.Click += (_, _) => close();

        var content = new StackPanel
        {
            Spacing = 16,
            Children =
            {
                Title("How to play"),
                Section("target", "The goal", "Each level asks for a circuit. Wire parts between the inputs on the left and the outputs on the right so every input combination gives the wanted output."),
                Section("boxes", "Building", "Pick a part from the bar above the board and click to drop it. Drag from one pin to another to wire them. An input pin takes one wire; an output can feed as many as you like."),
                Section("play", "Testing", "Run tests plays every input combination through your circuit. Results only show once the run has finished."),
                Section("layers", "Unlocking", "Each tutorial lesson turns the circuit you built into a chip in your parts bar, so you build on your own earlier work."),
                Section("clock", "Memory and the clock", "After the basics, the Memory chapter adds REG, a part that remembers. Clocked boards run in ticks: each tick the logic settles, then every memory part stores its input. Use Step and Play on the board to run the clock, and the timing diagram to check every tick. For the brave: CLK gives you the bare clock signal, so you can build memory yourself from NAND gates wired in loops."),
                Section("boxes", "Chip workshop", "After the tutorial you can design your own parts: name a chip, pick its pins, build what's inside and save it. Your chips show up in the parts bar for contracts and the sandbox, priced at what their insides cost. Chips can hold memory too, up to 6 bits."),
                Section("crown", "Achievements", "Milestones for your progress and for clever or frugal builds, a few of them secret. See them all from the main menu."),
                Section("image", "Shaders", "For shader jobs your circuit runs once for every pixel of an 8×8 screen, given that pixel's X and Y. That is exactly what a GPU does, millions of times per frame."),
                Section("briefcase", "Contracts", "Once the tutorial is done, clients post jobs on the contract board: fridges, coffee machines, lifts, game consoles. Delivered contracts pay credits, and credits raise your rank so bigger clients will hire you."),
                Section("command", "Controls", "Press F1 at any time to see every mouse and keyboard control."),
                KeyList(),
                close1,
            },
        };

        var scroll = new ScrollViewer { Content = new Border { Padding = new Thickness(28, 24, 28, 26), Child = content } };
        var card = new CyberPanel
        {
            Cut = 14,
            Width = 600,
            MaxHeight = 760,
            Margin = new Thickness(0, 32),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = scroll,
        };
        card.Classes.Add("key");
        // Focus the button for Enter/Esc, but keep the card scrolled to its title.
        return new Overlay(card, () =>
        {
            close1.Focus();
            Dispatcher.UIThread.Post(scroll.ScrollToHome, DispatcherPriority.Background);
        });
    }

    // ---------- chip workshop ----------

    public static Overlay NewChip(SaveGame save, Action<string, string[], string[]> create, Action cancel)
    {
        TextBox Field(string watermark, string text = "")
        {
            var t = new TextBox { PlaceholderText = watermark, Text = text };
            t.Classes.Add("mono");
            return t;
        }
        Control Labeled(string label, string? hint, Control field)
        {
            var l = new TextBlock { Text = label };
            l.Classes.Add("label");
            var stack = new StackPanel { Spacing = 0, Children = { l, field } };
            if (hint is not null)
            {
                var h = new TextBlock { Text = hint, Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap };
                h.Classes.Add("muted");
                h.Classes.Add("small");
                stack.Children.Add(h);
            }
            return stack;
        }

        var name = Field("e.g. MAJORITY");
        name.MaxLength = Workshop.MaxNameLength;
        var inputs = Field("e.g. A, B, C", "A, B");
        var outputs = Field("e.g. OUT", "OUT");
        var error = new TextBlock { IsVisible = false };
        error.Classes.Add("error");

        void Submit()
        {
            string n = (name.Text ?? "").Trim().ToUpperInvariant();
            var ins = Workshop.ParsePins(inputs.Text ?? "");
            var outs = Workshop.ParsePins(outputs.Text ?? "");
            if (Workshop.Validate(save, n, ins, outs) is { } problem)
            {
                error.Text = problem;
                error.IsVisible = true;
                Sound.Play(Sfx.CaseFail);
                return;
            }
            Sound.Play(Sfx.UiSelect);
            create(n, ins, outs);
        }
        foreach (var t in new[] { name, inputs, outputs })
            t.KeyDown += (_, e) =>
            {
                if (e.Key == Avalonia.Input.Key.Enter)
                {
                    Submit();
                    e.Handled = true;
                }
            };

        var createButton = new Button { Content = "Create chip" };
        createButton.Classes.Add("primary");
        createButton.Click += (_, _) => Submit();
        var cancelButton = new Button { Content = "Cancel" };
        cancelButton.Classes.Add("ghost");
        cancelButton.Click += (_, _) => cancel();

        var card = Card(480,
            Title("New chip"),
            Body("Name your part and list its pins. You'll build what's inside on the next screen."),
            Labeled("Name", $"Up to {Workshop.MaxNameLength} characters. It's shown on the part.", name),
            Labeled("Inputs", $"Pin names separated by commas, up to {Workshop.MaxPins}.", inputs),
            Labeled("Outputs", null, outputs),
            error,
            new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { cancelButton, createButton } });
        return new Overlay(card, () => name.Focus());
    }

    public static Overlay ChipActions(SaveGame save, CustomChip chip, Action edit, Action delete, Action back)
    {
        var usedBy = save.CustomChips.Where(c => c.Uses.Contains(chip.Name)).Select(c => c.Name).ToList();
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        header.Children.Add(new Border
        {
            Background = Tokens.BgInput, BorderBrush = Tokens.BorderDefault, BorderThickness = new Thickness(1),
            Padding = new Thickness(10), Margin = new Thickness(0, 0, 14, 0),
            Child = new SymbolGlyph(chip.Name) { Width = 54, Height = 40 },
        });
        var info = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 2,
            Children =
            {
                Title(chip.Name),
                GameScreen.Meta($"{chip.Cost} cr per part"),
            },
        };
        Grid.SetColumn(info, 1);
        header.Children.Add(info);

        var pins = new StackPanel
        {
            Spacing = 4,
            Children =
            {
                Body($"Inputs: {string.Join(", ", chip.Inputs)}"),
                Body($"Outputs: {string.Join(", ", chip.Outputs)}"),
            },
        };
        if (chip.Uses.Count > 0) pins.Children.Add(Body($"Built from: {string.Join(", ", chip.Uses)}"));
        if (usedBy.Count > 0) pins.Children.Add(Body($"Used inside: {string.Join(", ", usedBy)}"));

        var menu = new MenuList(compact: true) { Margin = new Thickness(-18, 2, -18, 0) };
        menu.Add("Edit chip", edit, "Enter");
        var del = menu.Add("Delete chip", delete, enabled: usedBy.Count == 0);
        if (usedBy.Count > 0)
        {
            ToolTip.SetTip(del, $"{string.Join(", ", usedBy)} uses this chip. Delete that first.");
            ToolTip.SetShowOnDisabled(del, true);
        }
        menu.Add("Back", back, "Esc");

        var card = Card(460, header, pins, menu);
        return new Overlay(card, menu.FocusFirst);
    }

    // ---------- inside a part ----------

    /// <summary>
    /// The board a part was built on, read-only but live: inputs flip, clocked boards step, and double-clicking
    /// a part inside opens that one too. <paramref name="trail"/> is the path of parts opened so far.
    /// </summary>
    public static Overlay Inside(SaveGame save, IReadOnlyList<string> trail, Action<string> open, Action back)
    {
        string type = trail[^1];
        var bp = Blueprints.For(save, type);

        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        header.Children.Add(new Border
        {
            Background = Tokens.BgInput, BorderBrush = Tokens.BorderDefault, BorderThickness = new Thickness(1),
            Padding = new Thickness(10), Margin = new Thickness(0, 0, 14, 0),
            Child = new SymbolGlyph(type) { Width = 54, Height = 40 },
        });
        var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 2, Children = { Title($"Inside {type}") } };
        if (trail.Count > 1) info.Children.Add(GameScreen.Meta(string.Join("  >  ", trail)));
        Grid.SetColumn(info, 1);
        header.Children.Add(info);

        var done = new Button { Content = trail.Count > 1 ? "Back" : "Close", HorizontalAlignment = HorizontalAlignment.Right };
        done.Classes.Add("primary");
        done.Click += (_, _) => back();

        var top = new StackPanel { Spacing = 14, Margin = new Thickness(0, 0, 0, 14), Children = { header, Body(bp.Note) } };
        // Header on top, buttons at the bottom; the board takes whatever height is left.
        var layout = new DockPanel();
        DockPanel.SetDock(top, Dock.Top);
        layout.Children.Add(top);
        double width = 460;
        bool hasBoard = false;
        if (bp is { Level: { } level, Board: { } board })
        {
            width = 1000;
            hasBoard = true;
            var canvas = new CircuitCanvas { Locked = true, ViewOnly = true, ShowHints = false, MinHeight = 200 };
            canvas.Load(level, board);
            canvas.PartOpened += t => open(t);
            var boardBox = new Border
            {
                BorderBrush = Tokens.BorderDefault, BorderThickness = new Thickness(1), ClipToBounds = true, Child = canvas,
            };

            var footer = new DockPanel { Margin = new Thickness(0, 14, 0, 0) };
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
            if (level.IsSequential || canvas.HasMemory)
            {
                var step = new Button { Content = "Step clock" };
                step.Classes.Add("ghost");
                ToolTip.SetTip(step, "Advance the clock by one tick");
                step.Click += (_, _) =>
                {
                    canvas.Tick();
                    Sound.Play(Sfx.Clock);
                };
                var reset = new Button { Content = "Reset" };
                reset.Classes.Add("ghost");
                ToolTip.SetTip(reset, "Clear all memory");
                reset.Click += (_, _) => canvas.ResetState();
                actions.Children.Add(reset);
                actions.Children.Add(step);
            }
            actions.Children.Add(done);
            DockPanel.SetDock(actions, Dock.Right);
            footer.Children.Add(actions);
            footer.Children.Add(new TextBlock
            {
                Text = "Click an input to flip it. Double-click a part to look inside that one too. Scroll to zoom, right-drag to pan.",
                TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Foreground = Tokens.TextMuted,
                Margin = new Thickness(0, 0, 14, 0),
            });
            DockPanel.SetDock(footer, Dock.Bottom);
            layout.Children.Add(footer);
            layout.Children.Add(boardBox);
        }
        else
        {
            DockPanel.SetDock(done, Dock.Bottom);
            layout.Children.Add(done);
        }

        var card = new CyberPanel
        {
            Cut = 14,
            Width = width,
            MaxHeight = hasBoard ? 780 : double.PositiveInfinity,
            Margin = new Thickness(24),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = hasBoard ? VerticalAlignment.Stretch : VerticalAlignment.Center,
            Child = new Border { Padding = new Thickness(28, 24, 28, 26), Child = layout },
        };
        card.Classes.Add("key");
        return new Overlay(card, () => done.Focus());
    }

    public static Overlay ConfirmDelete(string chip, Action delete, Action keep)
    {
        var menu = new MenuList(compact: true) { Margin = new Thickness(-18, 2, -18, 0) };
        menu.Add("Keep it", keep, "Esc");
        menu.Add($"Delete {chip}", delete);
        var card = Card(420,
            Title($"Delete {chip}?"),
            Body("Boards that use this chip lose those parts the next time you open them. This can't be undone."),
            menu);
        return new Overlay(card, menu.FocusFirst);
    }

    // ---------- contract brief ----------

    public static Overlay Brief(Level c, SaveGame save, Action accept, Action? decline, Action back)
    {
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        header.Children.Add(new Border { Margin = new Thickness(0, 0, 14, 0), Child = CareerScreen.Monogram(c.Client!, 44) });
        var who = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 2,
            Children = { new TextBlock { Text = c.Client, FontSize = 14, FontWeight = FontWeight.Medium }, GameScreen.Meta($"From {c.Contact}") },
        };
        Grid.SetColumn(who, 1);
        header.Children.Add(who);

        Control Pins(string label, string[] names)
        {
            var wrap = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var n in names)
            {
                var chip = new Border { Child = new TextBlock { Text = n }, Margin = new Thickness(0, 0, 6, 6) };
                chip.Classes.Add("kbd");
                wrap.Children.Add(chip);
            }
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("72,*") };
            g.Children.Add(GameScreen.Meta(label));
            Grid.SetColumn(wrap, 1);
            g.Children.Add(wrap);
            return g;
        }

        Control Money(string label, string value, IBrush brush) => new StackPanel
        {
            Spacing = 0,
            Children =
            {
                GameScreen.Meta(label),
                new TextBlock { Text = value, FontFamily = Tokens.Mono, FontSize = 22, FontWeight = FontWeight.Bold, Foreground = brush },
            },
        };
        var pay = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 36,
            Children = { Money("Fee", $"{c.Payout} cr", Tokens.Accent), Money("Parts budget", $"{c.Budget} cr", Tokens.TextPrimary) },
        };
        if (save.Earnings.TryGetValue(c.Id, out var best)) pay.Children.Add(Money("Your best profit", $"{best} cr", Tokens.TextSecondary));

        bool delivered = save.Completed.Contains(c.Id);
        var menu = new MenuList(compact: true) { Margin = new Thickness(-18, 2, -18, 0) };
        menu.Add(delivered ? "Rebuild it cheaper" : "Accept contract", accept, "Enter");
        if (decline is not null) menu.Add("Decline offer", decline);
        menu.Add("Back to the board", back, "Esc");

        var title = Title(c.Title);
        var card = Card(540,
            header,
            title,
            Body(c.Description),
            new StackPanel { Spacing = 4, Children = { Pins("Inputs", c.Inputs), Pins("Outputs", c.Outputs) } },
            pay,
            Body("You're paid the fee minus what your parts cost. Prices are on the part buttons."),
            menu);
        return new Overlay(card, menu.FocusFirst);
    }

    // ---------- lesson complete ----------

    public static Overlay LessonComplete(LevelPassed r, bool tutorialJustFinished, Action next, Action stay, Action contracts)
    {
        var content = new List<Control>
        {
            new StackPanel { Spacing = 2, Children = { GameScreen.Meta(r.Level.Title), Title(tutorialJustFinished ? "Tutorial complete" : "Lesson complete") } },
        };

        if (r.Level.Unlocks is { } unlock && r.FirstClear)
            content.Add(NewPart(unlock));

        content.Add(Body(tutorialJustFinished
            ? "You've built every basic chip from a single NAND gate. Clients have noticed: the contract board is open."
            : $"Built with {r.Parts} parts."));

        var menu = new MenuList(compact: true) { Margin = new Thickness(-18, 4, -18, 0) };
        if (tutorialJustFinished) menu.Add("Open the contract board", contracts, "Enter");
        else menu.Add("Next lesson", next, "Enter");
        menu.Add("Keep building", stay);
        content.Add(menu);

        var card = Card(480, content.ToArray());
        return new Overlay(card, menu.FocusFirst);
    }

    static Control NewPart(string unlock)
    {
        var glyph = new SymbolGlyph(unlock) { Width = 54, Height = 40 };
        var heading = new TextBlock { Text = $"New part: {unlock}" };
        heading.Classes.Add("heading");
        var hint = new TextBlock { Text = "It's in your parts bar from now on.", TextWrapping = TextWrapping.Wrap };
        hint.Classes.Add("muted");
        hint.Classes.Add("small");
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        row.Children.Add(new Border
        {
            Background = Tokens.BgInput, BorderBrush = Tokens.BorderDefault, BorderThickness = new Thickness(1),
            Padding = new Thickness(10), Margin = new Thickness(0, 0, 14, 0), Child = glyph,
        });
        var txt = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Children = { heading, hint } };
        Grid.SetColumn(txt, 1);
        row.Children.Add(txt);
        return row;
    }

    /// <summary>Fee, parts and profit as a small receipt.</summary>
    static Control Breakdown(LevelPassed r)
    {
        Control Line(string label, string value, IBrush brush, bool bold = false)
        {
            var v = new TextBlock { Text = value, FontFamily = Tokens.Mono, FontSize = 13, Foreground = brush, FontWeight = bold ? FontWeight.Bold : FontWeight.Normal };
            var l = new TextBlock { Text = label, FontSize = 13 };
            l.Classes.Add("subtitle");
            return GameScreen.Row(l, v);
        }
        var rule = new Border { Margin = new Thickness(0, 2) };
        rule.Classes.Add("hairline");
        return new Border
        {
            Background = Tokens.BgInput, BorderBrush = Tokens.BorderDefault, BorderThickness = new Thickness(1),
            Padding = new Thickness(14, 10),
            Child = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    Line("Fee", $"{r.Level.Payout} cr", Tokens.TextPrimary),
                    Line($"Parts ({r.Parts})", $"-{r.Cost} cr", Tokens.TextSecondary),
                    rule,
                    Line("Profit", $"{r.Profit} cr", Tokens.Accent, bold: true),
                },
            },
        };
    }

    // ---------- contract complete ----------

    public static Overlay ContractComplete(LevelPassed r, Action board, Action stay)
    {
        bool finale = r.Level.Id == "final";
        int earned = r.CreditsAfter - r.CreditsBefore;

        // The credits you actually gain count up with coin ticks, then the new balance settles.
        var payout = new TextBlock
        {
            Text = earned > 0 ? "+0 cr" : "No change",
            FontFamily = Tokens.Mono, FontSize = 34, FontWeight = FontWeight.Bold,
            Foreground = earned > 0 ? Tokens.Accent : Tokens.TextMuted,
        };
        var balance = GameScreen.Meta(earned > 0 ? "" : $"Balance {r.CreditsAfter} cr");
        if (earned > 0)
        {
            var started = DateTime.UtcNow;
            const double duration = 900;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
            timer.Tick += (_, _) =>
            {
                double t = Math.Min(1, (DateTime.UtcNow - started).TotalMilliseconds / duration);
                double eased = 1 - Math.Pow(1 - t, 3);
                payout.Text = $"+{(int)Math.Round(earned * eased)} cr";
                Sound.Play(Sfx.Coin, 1f + (float)eased * 0.5f, 70);
                if (t >= 1)
                {
                    timer.Stop();
                    balance.Text = $"Balance {r.CreditsAfter} cr";
                }
            };
            DispatcherTimer.RunOnce(timer.Start, TimeSpan.FromMilliseconds(500));
        }

        var content = new List<Control>
        {
            new StackPanel
            {
                Spacing = 2,
                Children = { GameScreen.Meta(r.Level.Client ?? ""), Title(finale ? "Your GPU is complete" : "Contract delivered") },
            },
            Breakdown(r),
            new StackPanel
            {
                Spacing = 0,
                Children = { GameScreen.Meta(r.PreviousProfit is null ? "Credits earned" : "Credits gained over your last build"), payout, balance },
            },
        };
        if (r.PreviousProfit is { } prev && r.Profit <= prev)
            content.Add(Body($"Your best build for this job made {prev} cr. Beat that with cheaper parts to earn more."));

        var before = Career.RankFor(r.CreditsBefore);
        var after = Career.RankFor(r.CreditsAfter);
        if (after != before)
        {
            var heading = new TextBlock { Text = $"Promoted to {after.Title}", Foreground = Tokens.Accent };
            heading.Classes.Add("heading");
            var hint = new TextBlock { Text = "New clients will hire you now. Check the contract board.", TextWrapping = TextWrapping.Wrap };
            hint.Classes.Add("muted");
            hint.Classes.Add("small");
            var promo = new Border
            {
                Background = Tokens.AccentMuted, BorderBrush = Tokens.AccentDim, BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 10),
                Child = new StackPanel { Spacing = 2, Children = { heading, hint } },
            };
            content.Add(promo);
            DispatcherTimer.RunOnce(() => Sound.Play(Sfx.Pass, 1.19f), TimeSpan.FromMilliseconds(1500));
        }

        if (r.Level.Unlocks is { } unlock && r.FirstClear) content.Add(NewPart(unlock));

        content.Add(Body(finale
            ? $"{r.Level.Contact?.Split(',')[0]} writes: \"It works. Our own chip, rendering our own frame. Welcome to the team.\""
            : $"{r.Level.Contact?.Split(',')[0]} signed off on it."));

        var menu = new MenuList(compact: true) { Margin = new Thickness(-18, 4, -18, 0) };
        menu.Add("Back to the contract board", board, "Enter");
        menu.Add("Keep building", stay);
        content.Add(menu);

        var card = Card(480, content.ToArray());
        return new Overlay(card, menu.FocusFirst);
    }
}
