namespace go.gopkg.@in.inf.v0;

using fmt = fmt_package;
using io = io_package;
using big = math.big_package;
using strings = strings_package;
using math;

partial class inf_package {

partial struct Dec {
    internal big.Int unscaled;
    internal Scale scale;
}

partial struct Scale /*num:int32*/;

internal static UntypedInt scaleSize => 4;

partial interface scaler {
    Scale Scale(ж<Dec> x, ж<Dec> y);
}

internal static array<ж<big.Int>> bigInt = array<ж<big.Int>>([
    big.NewInt(0), big.NewInt(1), big.NewInt(2), big.NewInt(3), big.NewInt(4),
    big.NewInt(5), big.NewInt(6), big.NewInt(7), big.NewInt(8), big.NewInt(9),
    big.NewInt(10)
]);

internal static readonly ж<array<big.Int>> Ꮡexp10cache = new StaticBox<array<big.Int>>(func([GoFunc("init.func1")] [return: GoSigDims("func()([64])")] array<big.Int> () => {
    ref var e10 = ref heap<array<big.Int>>(out var Ꮡe10);
    e10 = new big.Int[]{}.array(64);
    var e10i = bigInt[1];
    foreach (var i in range(len(e10))) {
        Ꮡe10.at<big.Int>(i).Set(e10i);
        e10i = @new<big.Int>().Mul(e10i, bigInt[10]);
    }
    return e10.Clone();
})());
internal static ref array<big.Int> exp10cache => ref ((StaticBox<array<big.Int>>)Ꮡexp10cache).ValueSlot;

public static ж<Dec> NewDec(int64 unscaled, Scale scale) {
    return @new<Dec>().SetUnscaled(unscaled).SetScale(scale);
}

public static ж<Dec> NewDecBig(ж<big.Int> unscaled, Scale scale) {
    return @new<Dec>().SetUnscaledBig(unscaled).SetScale(scale);
}

internal static Scale Scale⁔(/*this*/ ref Dec x) {
    return x.scale;
}

internal static (int64 u, bool ok) Unscaled⁔(/*this*/ ж<Dec> Ꮡx) {
    int64 u = default;
    bool ok = default;
    ref var x = ref Ꮡx.DerefOrNull();

    u = x.unscaled.Int64();
    ref var i = ref heap(new big.Int(), out var Ꮡi);
    ok = Ꮡi.SetInt64(u).Cmp(Ꮡx.Ꮡunscaled) == 0;
    return (u, ok);
}

internal static ж<big.Int> UnscaledBig⁔(/*this*/ ж<Dec> Ꮡx) {
    return Ꮡx.Ꮡunscaled;
}

internal static ж<Dec> SetScale⁔(/*this*/ ж<Dec> Ꮡz, Scale scale) {
    ref var z = ref Ꮡz.DerefOrNull();

    z.scale = scale;
    return Ꮡz;
}

internal static ж<Dec> SetUnscaled⁔(/*this*/ ж<Dec> Ꮡz, int64 unscaled) {
    Ꮡz.Ꮡunscaled.SetInt64(unscaled);
    return Ꮡz;
}

internal static ж<Dec> SetUnscaledBig⁔(/*this*/ ж<Dec> Ꮡz, ж<big.Int> unscaled) {
    Ꮡz.Ꮡunscaled.Set(unscaled);
    return Ꮡz;
}

internal static ж<Dec> Set⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡz != Ꮡx) {
        Ꮡz.SetUnscaledBig(Ꮡx.UnscaledBig());
        Ꮡz.SetScale(x.Scale());
    }
    return Ꮡz;
}

internal static nint Sign⁔(/*this*/ ж<Dec> Ꮡx) {
    return Ꮡx.UnscaledBig().Sign();
}

internal static ж<Dec> Neg⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    Ꮡz.SetScale(x.Scale());
    Ꮡz.UnscaledBig().Neg(Ꮡx.UnscaledBig());
    return Ꮡz;
}

internal static nint Cmp⁔(/*this*/ ж<Dec> Ꮡx, ж<Dec> y) {
    var (xx, yy) = upscale(Ꮡx, y);
    return xx.UnscaledBig().Cmp(yy.UnscaledBig());
}

internal static ж<Dec> Abs⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    Ꮡz.SetScale(x.Scale());
    Ꮡz.UnscaledBig().Abs(Ꮡx.UnscaledBig());
    return Ꮡz;
}

internal static ж<Dec> Add⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> x, ж<Dec> y) {
    var (xx, yy) = upscale(x, y);
    Ꮡz.SetScale(xx.Scale());
    Ꮡz.UnscaledBig().Add(xx.UnscaledBig(), yy.UnscaledBig());
    return Ꮡz;
}

internal static ж<Dec> Sub⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> x, ж<Dec> y) {
    var (xx, yy) = upscale(x, y);
    Ꮡz.SetScale(xx.Scale());
    Ꮡz.UnscaledBig().Sub(xx.UnscaledBig(), yy.UnscaledBig());
    return Ꮡz;
}

internal static ж<Dec> Mul⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy) {
    ref var x = ref Ꮡx.DerefOrNull();
    ref var y = ref Ꮡy.DerefOrNull();

    Ꮡz.SetScale(x.Scale() + y.Scale());
    Ꮡz.UnscaledBig().Mul(Ꮡx.UnscaledBig(), Ꮡy.UnscaledBig());
    return Ꮡz;
}

internal static partial ж<Dec> Round⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> x, Scale s, Rounder r) {
    return Ꮡz.QuoRound(x, NewDec(1, 0), s, r);
}

internal static partial ж<Dec> QuoRound⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> x, ж<Dec> y, Scale s, Rounder r) {
    return Ꮡz.quo(x, y, new sclr(s), r);
}

internal static partial ж<Dec> quo⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> x, ж<Dec> y, scaler s, Rounder r) {
    var scl = s.Scale(x, y);
    ж<Dec> zzz = default;
    if (r.UseRemainder()) {
        var (zz, rA, rB) = @new<Dec>().quoRem(x, y, scl, true, @new<big.Int>(), @new<big.Int>());
        zzz = r.Round(@new<Dec>(), zz, rA, rB);
    } else {
        var (zz, _, _) = @new<Dec>().quoRem(x, y, scl, false, nil, nil);
        zzz = r.Round(@new<Dec>(), zz, nil, nil);
    }
    if (zzz == nil) {
        return default;
    }
    return Ꮡz.Set(zzz);
}

internal static partial ж<Dec> QuoExact⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> x, ж<Dec> y) {
    return Ꮡz.quo(x, y, new scaleQuoExact(), RoundExact);
}

internal static (ж<Dec>, ж<big.Int>, ж<big.Int>) quoRem⁔(/*this*/ ж<Dec> Ꮡz, ж<Dec> Ꮡx, ж<Dec> Ꮡy, Scale s, bool useRem, ж<big.Int> remNum, ж<big.Int> remDen) {
    ref var x = ref Ꮡx.DerefOrNull();
    ref var y = ref Ꮡy.DerefOrNull();

    var shift = s - (x.Scale() - y.Scale());
    ж<big.Int> ix = default, iy = default;
    switch (ᐧ) {
    case {} when shift > 0: {
        ix = @new<big.Int>().Mul(Ꮡx.UnscaledBig(), exp10(shift));
        iy = Ꮡy.UnscaledBig();
        break;
    }
    case {} when shift < 0: {
        ix = Ꮡx.UnscaledBig();
        iy = @new<big.Int>().Mul(Ꮡy.UnscaledBig(), exp10(-shift));
        break;
    }
    default: {
        ix = Ꮡx.UnscaledBig();
        iy = Ꮡy.UnscaledBig();
        break;
    }}

    var iy2 = iy;
    if (iy == Ꮡz.UnscaledBig()) {
        iy2 = @new<big.Int>().Set(iy);
    }
    Ꮡz.SetScale(s);
    if (useRem) {
        var (_, intr) = Ꮡz.UnscaledBig().QuoRem(ix, iy, @new<big.Int>());
        remNum.Set(intr);
        remDen.Set(iy2);
    } else {
        Ꮡz.UnscaledBig().Quo(ix, iy);
    }
    return (Ꮡz, remNum, remDen);
}

partial struct sclr {
    internal Scale s;
}

internal static Scale Scale⁔(/*this*/ sclr s, ж<Dec> x, ж<Dec> y) {
    return s.s;
}

partial struct scaleQuoExact {
}

internal static Scale Scale⁔(/*this*/ scaleQuoExact sqe, ж<Dec> Ꮡx, ж<Dec> Ꮡy) {
    ref var x = ref Ꮡx.DerefOrNull();
    ref var y = ref Ꮡy.DerefOrNull();

    var rem = @new<big.Rat>().SetFrac(Ꮡx.UnscaledBig(), Ꮡy.UnscaledBig());
    nint f2 = factor2(rem.Denom());
    nint f5 = factor(rem.Denom(), bigInt[5]);
    Scale f10 = default;
    if (f2 > f5) {
        f10 = (Scale)(int32)f2;
    } else {
        f10 = (Scale)(int32)f5;
    }
    return x.Scale() - y.Scale() + f10;
}

internal static nint factor(ж<big.Int> n, ж<big.Int> p) {
    var d = n;
    nint f = 0;
    for (;;) {
        var (dd, dm) = @new<big.Int>().DivMod(d, p, @new<big.Int>());
        if (dm.Sign() == 0) {
            f++;
            d = dd;
        } else {
            break;
        }
    }
    return f;
}

internal static nint factor2(ж<big.Int> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    nint f = 0;
    for (; n.Bit(f) == 0; f++) {
    }
    return f;
}

internal static (ж<Dec>, ж<Dec>) upscale(ж<Dec> Ꮡa, ж<Dec> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (a.Scale() == b.Scale()) {
        return (Ꮡa, Ꮡb);
    }
    if (a.Scale() > b.Scale()) {
        var bb = Ꮡb.rescale(a.Scale());
        return (Ꮡa, bb);
    }
    var aa = Ꮡa.rescale(b.Scale());
    return (aa, Ꮡb);
}

internal static ж<big.Int> exp10(Scale x) {
    if ((nint)x < len(exp10cache)) {
        return Ꮡexp10cache.at<big.Int>((nint)x);
    }
    var evalᴛ1 = big.NewInt((int64)x);
    return @new<big.Int>().Exp(bigInt[10], evalᴛ1, nil);
}

internal static ж<Dec> rescale⁔(/*this*/ ж<Dec> Ꮡx, Scale newScale) {
    ref var x = ref Ꮡx.DerefOrNull();

    var shift = newScale - x.Scale();
    switch (ᐧ) {
    case {} when shift < 0: {
        var e = exp10(-shift);
        return NewDecBig(@new<big.Int>().Quo(Ꮡx.UnscaledBig(), e), newScale);
    }
    case {} when shift > 0: {
        var e = exp10(shift);
        return NewDecBig(@new<big.Int>().Mul(Ꮡx.UnscaledBig(), e), newScale);
    }}

    return Ꮡx;
}

internal static slice<byte> zeros = slice<byte>((@string)("00000000000000000000000000000000"u8 + "00000000000000000000000000000000"u8));
internal static Scale lzeros = ((Scale)(int32)len(zeros));

internal static slice<byte> appendZeros(slice<byte> s, Scale n) {
    for (var i = (Scale)0; i < n; i += lzeros) {
        if (n > i + lzeros) {
            s = appendꓸꓸꓸ(s, zeros);
        } else {
            s = appendꓸꓸꓸ(s, zeros.slice(0, n - i));
        }
    }
    return s;
}

internal static @string String⁔(/*this*/ ж<Dec> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    if (Ꮡx == nil) {
        return "<nil>";
    }
    var scale = x.Scale();
    var s = slice<byte>(Ꮡx.UnscaledBig().String());
    if (scale <= 0) {
        if (scale != 0 && x.unscaled.Sign() != 0) {
            s = appendZeros(s, -scale);
        }
        return (@string)s;
    }
    var negbit = (Scale)(int32)(-((Ꮡx.Sign() - 1) / 2));
    var lens = (Scale)(int32)len(s);
    if (lens - negbit <= scale) {
        var ssΔ1 = new slice<byte>(0, scale + 2);
        if (negbit == 1) {
            ssΔ1 = append(ssΔ1, (byte)'-');
        }
        ssΔ1 = append(ssΔ1, (byte)'0', (byte)'.');
        ssΔ1 = appendZeros(ssΔ1, scale - lens + negbit);
        ssΔ1 = appendꓸꓸꓸ(ssΔ1, s.slice(negbit));
        return (@string)ssΔ1;
    }
    var ss = new slice<byte>(0, lens + 1);
    ss = appendꓸꓸꓸ(ss, s.slice(0, lens - scale));
    ss = append(ss, (byte)'.');
    ss = appendꓸꓸꓸ(ss, s.slice(lens - scale));
    return (@string)ss;
}

internal static void Format⁔(/*this*/ ж<Dec> Ꮡx, fmt.State s, rune ch) {
    if (ch != 'd' && ch != 'f' && ch != 'v' && ch != 's') {
        fmt.Fprintf(fmt_StateᴠWriter.ᐧFrom(s), "%%!%c(dec.Dec=%s)"u8, ch, Ꮡx.String());
        return;
    }
    fmt.Fprintf(fmt_StateᴠWriter.ᐧFrom(s), Ꮡx.String());
}

internal static (ж<Dec>, error) scan⁔(/*this*/ ж<Dec> Ꮡz, io.RuneScanner r) {
    var unscaled = new slice<byte>(0, 256);
    nint dp = -1;
    nint dg = -1;
loop:
    for (;;) {
        var (ch, _, err) = r.ReadRune();
        if (AreEqual(err, io.EOF)) {
            goto break_loop;
        }
        if (err != nil) {
            return (default, err);
        }
        switch (ᐧ) {
        case {} when ch == '+' || ch == '-': {
            if (len(unscaled) > 0 || dp >= 0) {
                r.UnreadRune();
                goto break_loop;
            }
            break;
        }
        case {} when ch is '.': {
            if (dp >= 0) {
                r.UnreadRune();
                goto break_loop;
            }
            dp = len(unscaled);
            continue;
            break;
        }
        case {} when ch >= '0' && ch <= '9': {
            if (dg == -1) {
                dg = len(unscaled);
            }
            break;
        }
        default: {
            r.UnreadRune();
            goto break_loop;
            break;
        }}

        unscaled = append(unscaled, (byte)ch);
continue_loop:;
    }
break_loop:;
    if (dg == -1) {
        return (default, fmt.Errorf("no digits read"u8));
    }
    if (dp >= 0) {
        Ꮡz.SetScale((Scale)(int32)(len(unscaled) - dp));
    } else {
        Ꮡz.SetScale(0);
    }
    var (_, ok) = Ꮡz.UnscaledBig().SetString((@string)unscaled, 10);
    if (!ok) {
        return (default, fmt.Errorf("invalid decimal: %s"u8, (@string)unscaled));
    }
    return (Ꮡz, default);
}

internal static (ж<Dec>, bool) SetString⁔(/*this*/ ж<Dec> Ꮡz, @string s) {
    var r = strings.NewReader(s);
    var (_, err) = Ꮡz.scan(new strings_ReaderжRuneScanner(r));
    if (err != nil) {
        return (default, false);
    }
    (_, _, err) = r.ReadRune();
    if (!AreEqual(err, io.EOF)) {
        return (default, false);
    }
    return (Ꮡz, true);
}

internal static partial error Scan⁔(/*this*/ ж<Dec> Ꮡz, fmt.ScanState s, rune ch) {
    if (ch != 'd' && ch != 'f' && ch != 's' && ch != 'v') {
        return fmt.Errorf("Dec.Scan: invalid verb '%c'"u8, ch);
    }
    s.SkipSpace();
    var (_, err) = Ꮡz.scan(fmt_ScanStateᴠRuneScanner.ᐧFrom(s));
    return err;
}

internal const byte decGobVersion = 1;

internal static slice<byte> scaleBytes(Scale s) {
    var buf = new slice<byte>(scaleSize);
    nint i = scaleSize;
    for (nint j = 0; j < scaleSize; j++) {
        i--;
        buf[i] = (byte)s;
        s >>= 8;
    }
    return buf;
}

internal static Scale /*s*/ scale(slice<byte> b) {
    Scale s = default;

    for (nint j = 0; j < scaleSize; j++) {
        s <<= 8;
        s |= (Scale)(((Scale)(int32)b[j]));
    }
    return s;
}

internal static (slice<byte>, error) GobEncode⁔(/*this*/ ж<Dec> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    var (buf, err) = Ꮡx.UnscaledBig().GobEncode();
    if (err != nil) {
        return (default, err);
    }
    buf = append(appendꓸꓸꓸ(buf, scaleBytes(x.Scale())), decGobVersion);
    return (buf, default);
}

internal static error GobDecode⁔(/*this*/ ж<Dec> Ꮡz, slice<byte> buf) {
    if (len(buf) == 0) {
        return fmt.Errorf("Dec.GobDecode: no data"u8);
    }
    var b = buf[len(buf) - 1];
    if (b != decGobVersion) {
        return fmt.Errorf("Dec.GobDecode: encoding version %d not supported"u8, b);
    }
    nint l = len(buf) - (nint)scaleSize - 1;
    var err = Ꮡz.UnscaledBig().GobDecode(buf.slice(0, l));
    if (err != nil) {
        return err;
    }
    Ꮡz.SetScale(scale(buf.slice(l, l + (nint)scaleSize)));
    return default;
}

internal static (slice<byte>, error) MarshalText⁔(/*this*/ ж<Dec> Ꮡx) {
    return (slice<byte>(Ꮡx.String()), default);
}

internal static error UnmarshalText⁔(/*this*/ ж<Dec> Ꮡz, slice<byte> data) {
    var (_, ok) = Ꮡz.SetString((@string)data);
    if (!ok) {
        return fmt.Errorf("invalid inf.Dec"u8);
    }
    return default;
}

} // end inf_package
