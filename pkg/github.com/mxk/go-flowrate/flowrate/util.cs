namespace go.github.com.mxk.go_flowrate;

using math = math_package;
using strconv = strconv_package;
using time = time_package;

partial class flowrate_package {

internal static time.Duration clockRate => /* 20 * time.Millisecond */ 20000000;

internal static time.Duration czero = ((time.Duration)time.Now().UnixNano()) / clockRate * clockRate;

internal static time.Duration clock() {
    return ((time.Duration)time.Now().UnixNano()) / clockRate * clockRate - czero;
}

internal static time.Time clockToTime(time.Duration c) {
    return time.Unix(0, (int64)(czero + c));
}

internal static time.Duration clockRound(time.Duration d) {
    return (d + (clockRate >> 1)) / clockRate * clockRate;
}

internal static int64 round(float64 x) {
    var (_, frac) = math.Modf(x); if (frac >= 0.5D) {
        return trunc<int64>(math.Ceil(x));
    }
    return trunc<int64>(math.Floor(x));
}

partial struct Percent /*num:uint32*/;

internal static Percent percentOf(float64 x, float64 total) {
    if (x < 0D || total <= 0D) {
        return 0;
    } else if (round(x / total * 1e5D) is var p && p <= math.MaxUint32) {
        return (Percent)(uint32)p;
    }
    return (Percent)math.MaxUint32;
}

internal static float64 Float⁔(/*this*/ Percent p) {
    return (float64)p * 1e-3D;
}

internal static @string String⁔(/*this*/ Percent p) {
    array<byte> buf = new(12);
    var b = strconv.AppendUint(buf[..0], (uint64)p / 1000, 10);
    nint n = len(b);
    b = strconv.AppendUint(b, 1000 + (uint64)p % 1000, 10);
    b[n] = (byte)'.';
    return (@string)append(b, (byte)'%');
}

} // end flowrate_package
