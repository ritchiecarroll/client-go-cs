global using Rounder = go.gopkg.@in.inf.v0.inf_package.rounder;

namespace go.gopkg.@in.inf.v0;

using big = math.big_package;
using math;

partial class inf_package {

public static Rounder RoundDown;
public static Rounder RoundUp;
public static Rounder RoundFloor;
public static Rounder RoundCeil;
public static Rounder RoundHalfDown;
public static Rounder RoundHalfUp;
public static Rounder RoundHalfEven;

public static Rounder RoundExact;

public partial interface rounder {
    bool UseRemainder();
    ж<Dec> Round(ж<Dec> z, ж<Dec> quo, ж<big.Int> remNum, ж<big.Int> remDen);
}

partial struct rndr {
    internal bool useRem;
    internal Func<ж<Dec>, ж<Dec>, ж<big.Int>, ж<big.Int>, ж<Dec>> round;
}

internal static bool UseRemainder⁔(/*this*/ rndr r) {
    return r.useRem;
}

internal static partial ж<Dec> Round⁔(/*this*/ rndr r, ж<Dec> z, ж<Dec> quo, ж<big.Int> remNum, ж<big.Int> remDen) {
    return r.round(z, quo, remNum, remDen);
}

internal static slice<ж<big.Int>> intSign;
internal static void initᴛintSign() { intSign = slice<ж<big.Int>>([big.NewInt(-1), big.NewInt(0), big.NewInt(1)]); }

internal static Func<ж<Dec>, ж<Dec>, ж<big.Int>, ж<big.Int>, ж<Dec>> roundHalf(Func<nint, nuint, bool> f) {
    return [GoFunc("roundHalf.func1")] (ж<Dec> z, ж<Dec> q, ж<big.Int> rA, ж<big.Int> rB) => {
        z.Set(q);
        nint brA = rA.BitLen();
        nint brB = rB.BitLen();
        if (brA < brB - 1) {
            return z;
        }
        var roundUp = false;
        nint srA = rA.Sign();
        nint srB = rB.Sign();
        nint s = srA * srB;
        if (brA == brB - 1) {
            var rA2 = @new<big.Int>().Lsh(rA, 1);
            if (s < 0) {
                rA2.Neg(rA2);
            }
            roundUp = f(rA2.Cmp(rB) * srB, z.UnscaledBig().Bit(0));
        } else {
            roundUp = true;
        }
        if (roundUp) {
            z.UnscaledBig().Add(z.UnscaledBig(), intSign[s + 1]);
        }
        return z;
    };
}

internal static void init() {
    RoundExact = new rndr(true,
        [GoFunc("init.0.func1")] (ж<Dec> z, ж<Dec> q, ж<big.Int> rA, ж<big.Int> rB) => {
            if (rA.Sign() != 0) {
                return default;
            }
            return z.Set(q);
        }
    );
    RoundDown = new rndr(false,
        [GoFunc("init.0.func2")] (ж<Dec> z, ж<Dec> q, ж<big.Int> rA, ж<big.Int> rB) => z.Set(q)
    );
    RoundUp = new rndr(true,
        [GoFunc("init.0.func3")] (ж<Dec> z, ж<Dec> q, ж<big.Int> rA, ж<big.Int> rB) => {
            z.Set(q);
            if (rA.Sign() != 0) {
                var evalᴛ1 = z.UnscaledBig();
                var evalᴛ2 = z.UnscaledBig();
                var evalᴛ3 = rA.Sign();
                var evalᴛ4 = rB.Sign();
                evalᴛ1.Add(evalᴛ2, intSign[evalᴛ3 * evalᴛ4 + 1]);
            }
            return z;
        }
    );
    RoundFloor = new rndr(true,
        [GoFunc("init.0.func4")] (ж<Dec> z, ж<Dec> q, ж<big.Int> rA, ж<big.Int> rB) => {
            z.Set(q);
            if (rA.Sign() * rB.Sign() < 0) {
                z.UnscaledBig().Add(z.UnscaledBig(), intSign[0]);
            }
            return z;
        }
    );
    RoundCeil = new rndr(true,
        [GoFunc("init.0.func5")] (ж<Dec> z, ж<Dec> q, ж<big.Int> rA, ж<big.Int> rB) => {
            z.Set(q);
            if (rA.Sign() * rB.Sign() > 0) {
                z.UnscaledBig().Add(z.UnscaledBig(), intSign[2]);
            }
            return z;
        }
    );
    RoundHalfDown = new rndr(true, roundHalf(
        [GoFunc("init.0.func6")] (nint c, nuint odd) => c > 0)
    );
    RoundHalfUp = new rndr(true, roundHalf(
        [GoFunc("init.0.func7")] (nint c, nuint odd) => c >= 0)
    );
    RoundHalfEven = new rndr(true, roundHalf(
        [GoFunc("init.0.func8")] (nint c, nuint odd) => c > 0 || c == 0 && odd == 1)
    );
}

} // end inf_package
