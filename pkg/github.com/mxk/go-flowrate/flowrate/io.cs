namespace go.github.com.mxk.go_flowrate;

using errors = errors_package;
using io = io_package;
using time = time_package;

partial class flowrate_package {

public static error ErrLimit = errors.New("flowrate: flow rate limit exceeded");

partial interface Limiter {
    int64 Done();
    Status Status();
    void SetTransferSize(int64 bytes);
    int64 /*old*/ SetLimit(int64 @new);
    bool /*old*/ SetBlocking(bool @new);
}

partial struct Reader {
    /*embed*/ public io_package.Reader ΔReader;
    /*embed*/ public ж<Monitor> Monitor;
    internal int64 limit;
    internal bool block;
}

public static ж<Reader> NewReader(io.Reader r, int64 limit) {
    return Ꮡ(new Reader(r, New(0, 0), limit, true));
}

internal static partial (nint n, error err) Read⁔(/*this*/ ж<Reader> Ꮡr, slice<byte> p) {
    nint n = default;
    error err = default;
    ref var r = ref Ꮡr.DerefOrNull();

    p = p.slice(0, Ꮡr.Limit(len(p), r.limit, r.block));
    if (len(p) > 0) {
        var (ᴛ1, ᴛ2) = r.ΔReader.Read(p);
        (n, err) = Ꮡr.IO(ᴛ1, ᴛ2);
    }
    return (n, err);
}

internal static int64 /*old*/ SetLimit⁔(/*this*/ ref Reader r, int64 @new) {
    int64 old = default;

    (old, r.limit) = (r.limit, @new);
    return old;
}

internal static bool /*old*/ SetBlocking⁔(/*this*/ ref Reader r, bool @new) {
    bool old = default;

    (old, r.block) = (r.block, @new);
    return old;
}

internal static error Close⁔(/*this*/ ж<Reader> Ꮡr) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    defer(ᴛ0 => ᴛ0.Done(), Ꮡr.Value.Monitor, ref ᒐ);
    var (c, ok) = r.ΔReader._<io.Closer>(ᐧ); if (ok) {
        return c.Close();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct Writer {
    /*embed*/ public io_package.Writer ΔWriter;
    /*embed*/ public ж<Monitor> Monitor;
    internal int64 limit;
    internal bool block;
}

public static ж<Writer> NewWriter(io.Writer w, int64 limit) {
    return Ꮡ(new Writer(w, New(0, 0), limit, true));
}

internal static (nint n, error err) Write⁔(/*this*/ ж<Writer> Ꮡw, slice<byte> p) {
    nint n = default;
    error err = default;
    ref var w = ref Ꮡw.DerefOrNull();

    nint c = default;
    while (len(p) > 0 && err == nil) {
        var s = p.slice(0, Ꮡw.Limit(len(p), w.limit, w.block));
        if (len(s) > 0) {
            var (ᴛ3, ᴛ4) = w.ΔWriter.Write(s);
            (c, err) = Ꮡw.IO(ᴛ3, ᴛ4);
        } else {
            return (n, ErrLimit);
        }
        p = p.slice(c);
        n += c;
    }
    return (n, err);
}

internal static int64 /*old*/ SetLimit⁔(/*this*/ ref Writer w, int64 @new) {
    int64 old = default;

    (old, w.limit) = (w.limit, @new);
    return old;
}

internal static bool /*old*/ SetBlocking⁔(/*this*/ ref Writer w, bool @new) {
    bool old = default;

    (old, w.block) = (w.block, @new);
    return old;
}

internal static error Close⁔(/*this*/ ж<Writer> Ꮡw) { GoFrame ᒐ = default; try {
    ref var w = ref Ꮡw.DerefOrNull();

    defer(ᴛ0 => ᴛ0.Done(), Ꮡw.Value.Monitor, ref ᒐ);
    var (c, ok) = w.ΔWriter._<io.Closer>(ᐧ); if (ok) {
        return c.Close();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end flowrate_package
