using Silk.NET.OpenAL;

namespace ByteGPU.UI;

public enum Sfx { FlipUp, FlipDown, OutputUp, OutputDown, CasePass, CaseFail, Pass, Fail, Place, Connect, Remove, UiMove, UiSelect, UiBack, Coin, Clock, Achievement }

/// <summary>
/// Tiny synthesiser + OpenAL player. Every effect is generated in code at startup (no audio files).
/// If no audio device is available the game simply runs silent.
/// </summary>
public static unsafe class Sound
{
    const int Rate = 44100;
    const float MasterGain = 0.35f;

    static AL? al;
    static ALContext? alc;
    static readonly Dictionary<Sfx, uint> buffers = [];
    static readonly uint[] sources = new uint[12];
    static int nextSource;
    static readonly Dictionary<Sfx, long> lastPlayed = [];

    public static bool Muted { get; set; }

    /// <summary>Effects volume, 0..1.</summary>
    public static double Volume
    {
        get => volume;
        set
        {
            volume = Math.Clamp(value, 0, 1);
            al?.SetListenerProperty(ListenerFloat.Gain, (float)volume);
        }
    }
    static double volume = 0.8;
    public static bool Available => al is not null;

    public static void Init()
    {
        try
        {
            alc = ALContext.GetApi(true);
            al = AL.GetApi(true);
            var device = alc.OpenDevice("");
            if (device == null) throw new InvalidOperationException("no audio device");
            var context = alc.CreateContext(device, null);
            alc.MakeContextCurrent(context);

            foreach (var (sfx, samples) in Build())
            {
                uint b = al.GenBuffer();
                fixed (short* p = samples) al.BufferData(b, BufferFormat.Mono16, p, samples.Length * sizeof(short), Rate);
                buffers[sfx] = b;
            }
            for (int i = 0; i < sources.Length; i++)
            {
                sources[i] = al.GenSource();
                al.SetSourceProperty(sources[i], SourceFloat.Gain, MasterGain);
            }
            al.SetListenerProperty(ListenerFloat.Gain, (float)volume);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Sound disabled: {e.Message}");
            al = null;
        }
    }

    /// <param name="minGapMs">Drops the sound if the same effect played more recently than this (keeps bursts tidy).</param>
    public static void Play(Sfx sfx, int minGapMs = 0) => Play(sfx, 1f, minGapMs);

    /// <param name="pitch">Playback rate; 1 is the recorded pitch.</param>
    public static void Play(Sfx sfx, float pitch, int minGapMs = 0)
    {
        if (al is null || Muted || !buffers.TryGetValue(sfx, out var buffer)) return;
        long now = Environment.TickCount64;
        if (minGapMs > 0 && lastPlayed.TryGetValue(sfx, out var last) && now - last < minGapMs) return;
        lastPlayed[sfx] = now;

        uint src = sources[nextSource];
        nextSource = (nextSource + 1) % sources.Length;
        al.SourceStop(src);
        al.SetSourceProperty(src, SourceInteger.Buffer, (int)buffer);
        al.SetSourceProperty(src, SourceFloat.Pitch, pitch);
        al.SourcePlay(src);
    }

    // ---------- synthesis ----------

    static IEnumerable<(Sfx, short[])> Build()
    {
        // Logic-probe blips: bright for 0→1, an octave lower for 1→0.
        yield return (Sfx.FlipUp, Render(0.07, t => Blip(t, 1568, 0.016) + Click(t) * 0.25));
        yield return (Sfx.FlipDown, Render(0.07, t => Blip(t, 784, 0.018) + Click(t) * 0.25));
        // An output terminal changing: a softer, higher ping so it reads as "the result moved".
        yield return (Sfx.OutputUp, Render(0.12, t => 0.55 * Blip(t, 2349, 0.03)));
        yield return (Sfx.OutputDown, Render(0.12, t => 0.55 * Blip(t, 1175, 0.03)));
        // Placing a part: a soft low thunk, like seating a chip in its socket.
        yield return (Sfx.Place, Render(0.12, t =>
        {
            double hz = 150 + 120 * Math.Exp(-t / 0.012); // quick downward pitch drop
            double body = Math.Sin(2 * Math.PI * hz * t) * Env(t, 0.001, 0.035);
            return 0.7 * body + 0.35 * Click(t) + 0.15 * Blip(t, 1200, 0.006);
        }));
        // Connecting a wire: a bright two-note snap, rising, so it reads as "joined".
        yield return (Sfx.Connect, Render(0.11, t =>
        {
            double s = 0.45 * Blip(t, 1318.5, 0.012) + 0.3 * Click(t);
            double t2 = t - 0.035;
            if (t2 > 0) s += 0.5 * Blip(t2, 1975.5, 0.02);
            return s;
        }));
        // Removing a part or wire: a short falling sweep.
        yield return (Sfx.Remove, Render(0.1, t =>
        {
            double phase = 2 * Math.PI * (700 * t - 1600 * t * t); // 700 Hz falling to ~380 Hz
            return 0.45 * Math.Sin(phase) * Env(t, 0.002, 0.03);
        }));
        // Menus: a soft tick when moving, a rising pair to confirm, a falling pair to go back.
        yield return (Sfx.UiMove, Render(0.04, t => 0.3 * Blip(t, 1760, 0.006)));
        yield return (Sfx.UiSelect, Render(0.12, t =>
        {
            double s = 0.4 * Blip(t, 880, 0.02);
            double t2 = t - 0.045;
            if (t2 > 0) s += 0.45 * Blip(t2, 1318.5, 0.03);
            return s;
        }));
        yield return (Sfx.UiBack, Render(0.12, t =>
        {
            double s = 0.4 * Blip(t, 1318.5, 0.02);
            double t2 = t - 0.045;
            if (t2 > 0) s += 0.4 * Blip(t2, 880, 0.03);
            return s;
        }));
        // Credits counting up on the contract-complete screen: a bright coin tick.
        yield return (Sfx.Coin, Render(0.09, t =>
            0.35 * Math.Sin(2 * Math.PI * 2093 * t) * Env(t, 0.001, 0.025)
            + 0.2 * Math.Sin(2 * Math.PI * 3136 * t) * Env(t, 0.001, 0.015)));
        // Achievement unlocked: a quick, bright two-note sparkle.
        yield return (Sfx.Achievement, Render(0.6, t =>
        {
            double s = 0.3 * Triangle(t, 1046.5) * Env(t, 0.003, 0.08);
            double t2 = t - 0.09;
            if (t2 > 0) s += 0.32 * Triangle(t2, 1567.98) * Env(t2, 0.003, 0.25) + 0.1 * Math.Sin(2 * Math.PI * 3135.96 * t2) * Env(t2, 0.003, 0.12);
            return s;
        }));
        // A clock tick on the board: a short, low woodblock click.
        yield return (Sfx.Clock, Render(0.05, t => 0.4 * Blip(t, 660, 0.008) + 0.15 * Click(t)));
        // Per-case ticks while a test run plays back.
        yield return (Sfx.CasePass, Render(0.03, t => 0.35 * Blip(t, 2637, 0.006)));
        yield return (Sfx.CaseFail, Render(0.09, t => 0.4 * Square(t, 196) * Env(t, 0.002, 0.03)));
        // All tests pass: rising C-major arpeggio with a held top note.
        yield return (Sfx.Pass, Render(1.1, t =>
        {
            double[] notes = [523.25, 659.25, 783.99, 1046.5];
            double s = 0;
            for (int i = 0; i < notes.Length; i++)
            {
                double start = i * 0.085, tt = t - start;
                if (tt < 0) continue;
                double tau = i == notes.Length - 1 ? 0.35 : 0.12;
                s += 0.42 * Triangle(tt, notes[i]) * Env(tt, 0.004, tau);
                s += 0.12 * Math.Sin(2 * Math.PI * notes[i] * 2 * tt) * Env(tt, 0.004, tau * 0.6);
            }
            return s;
        }));
        // Tests fail: two falling notes.
        yield return (Sfx.Fail, Render(0.45, t =>
        {
            double s = 0.35 * Triangle(t, 392) * Env(t, 0.004, 0.07);
            double t2 = t - 0.13;
            if (t2 > 0) s += 0.4 * Triangle(t2, 277.18) * Env(t2, 0.004, 0.12);
            return s;
        }));
    }

    static short[] Render(double seconds, Func<double, double> f)
    {
        var data = new short[(int)(seconds * Rate)];
        for (int i = 0; i < data.Length; i++)
        {
            double t = (double)i / Rate;
            double fade = Math.Min(1, (data.Length - i) / (Rate * 0.004)); // avoid end clicks
            data[i] = (short)(Math.Clamp(f(t) * fade, -1, 1) * short.MaxValue * 0.9);
        }
        return data;
    }

    static double Env(double t, double attack, double tau) =>
        t < attack ? t / attack : Math.Exp(-(t - attack) / tau);

    static double Blip(double t, double hz, double tau) =>
        (Math.Sin(2 * Math.PI * hz * t) + 0.25 * Math.Sin(2 * Math.PI * hz * 2 * t)) * Env(t, 0.0015, tau);

    static double Click(double t) => t < 0.002 ? (1 - t / 0.002) * (Random.Shared.NextDouble() * 2 - 1) : 0;

    static double Triangle(double t, double hz)
    {
        double p = t * hz % 1;
        return 4 * Math.Abs(p - 0.5) - 1;
    }

    static double Square(double t, double hz) => t * hz % 1 < 0.5 ? 0.6 : -0.6;
}
