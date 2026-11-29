using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using ByteGPU.Sim;

namespace ByteGPU.UI;

/// <summary>
/// Title screen: wordmark and main menu on the left; on the right an attract-mode board where a
/// full adder built from gates cycles through its inputs with signals flowing.
/// </summary>
public sealed class TitleScreen : UserControl
{
    readonly SaveGame save;
    readonly MenuList menu = new();
    readonly CircuitCanvas demo = new() { Locked = true, ShowHints = false, IsHitTestVisible = false, Focusable = false };
    readonly DispatcherTimer demoTimer = new() { Interval = TimeSpan.FromMilliseconds(1100) };
    readonly TextBlock progress = GameScreen.Mono("");
    readonly TextBlock careerText = GameScreen.Mono("");
    readonly StackPanel content;
    int demoStep;

    public event Action? UpdateChosen;
    public event Action? ContinueChosen, TutorialChosen, ContractsChosen, WorkshopChosen, AchievementsChosen, SandboxChosen, HowToChosen, ControlsChosen, SettingsChosen, QuitChosen;

    public TitleScreen(SaveGame save)
    {
        this.save = save;
        Background = Tokens.BgBase;

        var full = Library.Levels.First(l => l.Id == "full");
        demo.Load(full, DemoCircuit());
        demoTimer.Tick += (_, _) => demo.SetInputs(Evaluator.Row(++demoStep % 8, 3));

        // Fade the board into the background behind the menu column.
        var fade = new Border
        {
            IsHitTestVisible = false,
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Tokens.GetColor("BgBaseColor"), 0.30),
                    new GradientStop(Color.FromArgb(0xB0, 0x08, 0x0B, 0x10), 0.55),
                    new GradientStop(Color.FromArgb(0x00, 0x08, 0x0B, 0x10), 0.85),
                },
            },
        };

        var wordmark = new TextBlock
        {
            Text = "BYTEGPU", FontFamily = Tokens.Display, FontWeight = FontWeight.Bold,
            FontSize = 84, LetterSpacing = 14, Margin = new Thickness(-4, 0, 0, 0),
        };
        var tagline = new TextBlock { Text = Loc.T("Build a graphics chip from a single NAND gate."), FontSize = 17, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 30) };
        tagline.Classes.Add("subtitle");

        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 34, 0, 0),
            Children =
            {
                new Icon { Kind = "layers", Size = 12, Foreground = Tokens.TextMuted, Margin = new Thickness(0, 0, 6, 0) },
                progress,
                new Border { Width = 1, Height = 12, Margin = new Thickness(14, 0), Background = Tokens.BorderStrong, VerticalAlignment = VerticalAlignment.Center },
                new Icon { Kind = "briefcase", Size = 12, Foreground = Tokens.TextMuted, Margin = new Thickness(0, 0, 6, 0) },
                careerText,
            },
        };

        content = new StackPanel
        {
            Width = 440,
            Margin = new Thickness(96, 0, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Opacity = 0,
            Transitions = [new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(600) }],
            Children =
            {
                new LogoMark { Width = 56, Height = 56, Margin = new Thickness(0, 0, 0, 22), HorizontalAlignment = HorizontalAlignment.Left,
                               Effect = (IEffect?)Application.Current!.FindResource("GlowAccent") },
                wordmark,
                tagline,
                WithMarginLeft(menu, -20),
                footer,
            },
        };

        var demoHost = new Panel { Margin = new Thickness(470, 40, 40, 40), Children = { demo } };
        Content = new Panel { Children = { demoHost, fade, content } };
    }

    static Control WithMarginLeft(Control c, double left)
    {
        c.Margin = new Thickness(left, 0, 0, 0);
        return c;
    }

    /// <summary>Rebuild the menu for the current save and play the entrance.</summary>
    public void Show()
    {
        menu.Children.Clear();
        if (Updater.ReadyVersion is { } ready)
            menu.Add(Loc.T("Restart to update"), () => UpdateChosen?.Invoke(), Loc.F("version {0}", ready));
        var done = save.Completed;
        var next = Career.NextUp(save);
        bool tutorialDone = Career.TutorialDone(done);
        int lessonsDone = Career.Lessons.Count(l => done.Contains(l.Id));
        int lessonCount = Career.Lessons.Count();
        int credits = Career.Credits(save);

        if (lessonsDone == 0)
            menu.Add(Loc.T("Start the tutorial"), () => ContinueChosen?.Invoke(), Loc.F("Lesson {0:00}", 1));
        else
            menu.Add(Loc.T("Continue"), () => ContinueChosen?.Invoke(), next.Kind switch
            {
                LevelKind.Lesson => Loc.F("Lesson {0:00} {1}", Career.Lessons.ToList().IndexOf(next) + 1, Loc.T(next.Title)),
                LevelKind.Contract => Loc.T(next.Title),
                _ => Loc.T("Free build"),
            });
        menu.Add(Loc.T("Tutorial"), () => TutorialChosen?.Invoke(), $"{lessonsDone}/{lessonCount}");
        var contracts = menu.Add(Loc.T("Contracts"), () => ContractsChosen?.Invoke(),
            tutorialDone ? $"{credits} cr" : Loc.T("Finish the tutorial"), enabled: tutorialDone);
        if (!tutorialDone)
        {
            ToolTip.SetTip(contracts, Loc.T("Clients only hire engineers who finished the tutorial."));
            ToolTip.SetShowOnDisabled(contracts, true);
        }
        var workshop = menu.Add(Loc.T("Chip workshop"), () => WorkshopChosen?.Invoke(),
            tutorialDone ? Loc.F("{0} chips", save.CustomChips.Count) : Loc.T("Finish the tutorial"), enabled: tutorialDone);
        if (!tutorialDone)
        {
            ToolTip.SetTip(workshop, Loc.T("Learn the basic chips in the tutorial first, then design your own."));
            ToolTip.SetShowOnDisabled(workshop, true);
        }
        menu.Add(Loc.T("Sandbox"), () => SandboxChosen?.Invoke());
        menu.Add(Loc.T("Achievements"), () => AchievementsChosen?.Invoke(), $"{save.Achievements.Count}/{Achievements.All.Length}");
        menu.Add(Loc.T("How to play"), () => HowToChosen?.Invoke());
        menu.Add(Loc.T("Controls"), () => ControlsChosen?.Invoke(), "F1");
        menu.Add(Loc.T("Settings"), () => SettingsChosen?.Invoke());
        menu.Add(Loc.T("Quit"), () => QuitChosen?.Invoke());

        progress.Text = Loc.F("{0}/{1} lessons", lessonsDone, lessonCount);
        careerText.Text = $"{Loc.T(Career.RankFor(credits).Title)}, {credits} cr    v{Updater.CurrentVersion}";

        demoTimer.Start();
        content.Opacity = 0;
        Dispatcher.UIThread.Post(() =>
        {
            content.Opacity = 1;
            menu.FocusFirst();
        }, DispatcherPriority.Background);
    }

    public void Hide() => demoTimer.Stop();

    /// <summary>A full adder from basic gates: SUM = A⊕B⊕C, COUT = AB + C(A⊕B).</summary>
    static CircuitData DemoCircuit()
    {
        var c = new CircuitData();
        var a = c.Add("IN", 0, 48, 0);
        var b = c.Add("IN", 0, 168, 1);
        var cin = c.Add("IN", 0, 288, 2);
        var x1 = c.Add("XOR", 192, 36);
        var x2 = c.Add("XOR", 408, 132);
        var a1 = c.Add("AND", 408, 276);
        var a2 = c.Add("AND", 192, 336);
        var or = c.Add("OR", 624, 300);
        var sum = c.Add("OUT", 840, 168, 0);
        var cout = c.Add("OUT", 840, 336, 1);
        void W(Node f, int fp, Node t, int tp) => c.Wires.Add(new Wire { FromNode = f.Id, FromPin = fp, ToNode = t.Id, ToPin = tp });
        W(a, 0, x1, 0); W(b, 0, x1, 1);
        W(x1, 0, x2, 0); W(cin, 0, x2, 1);
        W(x1, 0, a1, 0); W(cin, 0, a1, 1);
        W(a, 0, a2, 0); W(b, 0, a2, 1);
        W(a1, 0, or, 0); W(a2, 0, or, 1);
        W(x2, 0, sum, 0); W(or, 0, cout, 0);
        return c;
    }
}
