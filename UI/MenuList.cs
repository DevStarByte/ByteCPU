using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace ByteGPU.UI;

/// <summary>
/// Vertical game menu: arrow keys move, Enter/Space choose, hovering focuses the entry,
/// so mouse and keyboard always agree on what is selected.
/// </summary>
public sealed class MenuList : StackPanel
{
    readonly bool compact;

    public MenuList(bool compact = false)
    {
        this.compact = compact;
        Spacing = 2;
    }

    public Button Add(string label, Action action, string? meta = null, bool enabled = true)
    {
        var text = GameScreen.Follow(new TextBlock
        {
            Text = label,
            FontFamily = Tokens.Display,
            FontWeight = FontWeight.SemiBold,
            FontSize = compact ? 17 : 21,
            VerticalAlignment = VerticalAlignment.Center,
        }, typeof(ContentPresenter));

        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        row.Children.Add(text);
        if (meta is not null)
        {
            var m = GameScreen.Mono(meta);
            m.Foreground = Tokens.TextMuted;
            m.Margin = new Avalonia.Thickness(16, 0, 0, 0);
            Grid.SetColumn(m, 1);
            row.Children.Add(m);
        }

        var b = new Button { Content = row, IsEnabled = enabled };
        b.Classes.Add("menu");
        if (compact) b.Classes.Add("compact");
        b.PointerEntered += (_, _) =>
        {
            if (b.IsEnabled && !b.IsFocused) b.Focus();
        };
        b.GotFocus += (_, _) => Sound.Play(Sfx.UiMove, 30);
        b.Click += (_, _) =>
        {
            Sound.Play(Sfx.UiSelect);
            action();
        };
        Children.Add(b);
        return b;
    }

    IEnumerable<Button> Entries => Children.OfType<Button>().Where(b => b.IsEnabled && b.IsVisible);

    public void FocusFirst() => Entries.FirstOrDefault()?.Focus(NavigationMethod.Directional);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is Key.Up or Key.Down)
        {
            var list = Entries.ToList();
            if (list.Count > 0)
            {
                int i = list.FindIndex(b => b.IsFocused);
                i = e.Key == Key.Down ? (i + 1) % list.Count : (i <= 0 ? list.Count - 1 : i - 1);
                list[i].Focus(NavigationMethod.Directional);
                e.Handled = true;
            }
        }
        base.OnKeyDown(e);
    }
}
