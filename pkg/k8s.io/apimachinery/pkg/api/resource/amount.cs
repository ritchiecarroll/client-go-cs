/*
Copyright 2014 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.api;

using big = go.math.big_package;
using strconv = strconv_package;
using inf = gopkg.@in.inf.v0.inf_package;
using go.math;
using gopkg.@in.inf.v0;

partial class resource_package {

partial struct Scale /*num:int32*/;

internal static inf.Scale infScale⁔(/*this*/ Scale s) {
    return (inf.Scale)(int32)(-s);
}

public static Scale Nano => -9;
public static Scale Micro => -6;
public static Scale Milli => -3;
public static Scale Kilo => 3;
public static Scale Mega => 6;
public static Scale Giga => 9;
public static Scale Tera => 12;
public static Scale Peta => 15;
public static Scale Exa => 18;

public static readonly ж<int64Amount> ᏑZero = new StaticBox<int64Amount>(new int64Amount());
public static ref int64Amount Zero => ref ((StaticBox<int64Amount>)ᏑZero).ValueSlot;
internal static slice<byte> zeroBytes = slice<byte>("0"u8);

public partial struct int64Amount {
    internal int64 value;
    internal Scale scale;
}

internal static nint Sign⁔(/*this*/ int64Amount a) {
    switch (ᐧ) {
    case {} when a.value is 0: {
        return 0;
    }
    case {} when a.value is > 0: {
        return 1;
    }
    default: {
        return -1;
    }}

}

internal static (int64, bool) AsInt64⁔(/*this*/ int64Amount a) {
    if (a.scale == 0) {
        return (a.value, true);
    }
    if (a.scale < 0) {
        return (0, false);
    }
    return positiveScaleInt64(a.value, a.scale);
}

internal static (int64 result, bool ok) AsScaledInt64⁔(/*this*/ int64Amount a, Scale scale) {
    int64 result = default;

    if (a.scale < scale) {
        (result, _) = negativeScaleInt64(a.value, scale - a.scale);
        return (result, true);
    }
    return positiveScaleInt64(a.value, a.scale - scale);
}

internal static ж<inf.Dec> AsDec⁔(/*this*/ int64Amount a) {
    ref var @base = ref heap(new inf.Dec(), out var Ꮡbase);
    Ꮡbase.SetUnscaled(a.value);
    Ꮡbase.SetScale((inf.Scale)(int32)(-a.scale));
    return Ꮡbase;
}

internal static nint Cmp⁔(/*this*/ int64Amount a, int64Amount b) {
    switch (ᐧ) {
    case {} when a.scale == b.scale: {
        break;
    }
    case {} when a.scale > b.scale: {
        var (result, remainder, exact) = divideByScaleInt64(b.value, a.scale - b.scale);
        if (!exact) {
            return a.AsDec().Cmp(b.AsDec());
        }
        if (result == a.value) {
            switch (ᐧ) {
            case {} when remainder is 0: {
                return 0;
            }
            case {} when remainder is > 0: {
                return -1;
            }
            default: {
                return 1;
            }}

        }
        b.value = result;
        break;
    }
    default: {
        var (result, remainder, exact) = divideByScaleInt64(a.value, b.scale - a.scale);
        if (!exact) {
            return a.AsDec().Cmp(b.AsDec());
        }
        if (result == b.value) {
            switch (ᐧ) {
            case {} when remainder is 0: {
                return 0;
            }
            case {} when remainder is > 0: {
                return 1;
            }
            default: {
                return -1;
            }}

        }
        a.value = result;
        break;
    }}

    switch (ᐧ) {
    case {} when a.value == b.value: {
        return 0;
    }
    case {} when a.value < b.value: {
        return -1;
    }
    default: {
        return 1;
    }}

}

internal static bool Add⁔(/*this*/ ref int64Amount a, int64Amount b) {
    switch (ᐧ) {
    case {} when b.value is 0: {
        return true;
    }
    case {} when a.value is 0: {
        a.value = b.value;
        a.scale = b.scale;
        return true;
    }
    case {} when a.scale == b.scale: {
        var (c, ok) = int64Add(a.value, b.value);
        if (!ok) {
            return false;
        }
        a.value = c;
        break;
    }
    case {} when a.scale > b.scale: {
        var (c, ok) = positiveScaleInt64(a.value, a.scale - b.scale);
        if (!ok) {
            return false;
        }
        (c, ok) = int64Add(c, b.value);
        if (!ok) {
            return false;
        }
        a.scale = b.scale;
        a.value = c;
        break;
    }
    default: {
        var (c, ok) = positiveScaleInt64(b.value, b.scale - a.scale);
        if (!ok) {
            return false;
        }
        (c, ok) = int64Add(a.value, c);
        if (!ok) {
            return false;
        }
        a.value = c;
        break;
    }}

    return true;
}

internal static bool Sub⁔(/*this*/ ref int64Amount a, int64Amount b) {
    return a.Add(new int64Amount(value: -b.value, scale: b.scale));
}

internal static bool Mul⁔(/*this*/ ref int64Amount a, int64 b) {
    switch (ᐧ) {
    case {} when a.value is 0: {
        return true;
    }
    case {} when b is 0: {
        a.value = 0;
        a.scale = 0;
        return true;
    }
    case {} when a.scale == 0: {
        var (c, okΔ1) = int64Multiply(a.value, b);
        if (!okΔ1) {
            return false;
        }
        a.value = c;
        break;
    }
    case {} when a.scale > 0: {
        var (c, okΔ2) = int64Multiply(a.value, b);
        if (!okΔ2) {
            return false;
        }
        (_, okΔ2) = positiveScaleInt64(c, a.scale); if (!okΔ2) {
            return false;
        }
        a.value = c;
        break;
    }
    default: {
        var (c, ok) = int64Multiply(a.value, b);
        if (!ok) {
            return false;
        }
        (_, ok) = negativeScaleInt64(c, -a.scale); if (!ok) {
            return false;
        }
        a.value = c;
        break;
    }}

    return true;
}

internal static (int64Amount, bool) AsScale⁔(/*this*/ int64Amount a, Scale scale) {
    if (a.scale >= scale) {
        return (a, true);
    }
    var (result, exact) = negativeScaleInt64(a.value, scale - a.scale);
    return (new int64Amount(value: result, scale: scale), exact);
}

internal static (slice<byte> result, int32 exponent) AsCanonicalBytes⁔(/*this*/ int64Amount a, slice<byte> @out) {
    int32 exponent = default;

    var mantissa = a.value;
    exponent = (int32)a.scale;

    var (amount, times) = removeInt64Factors(mantissa, 10);
    exponent += (int32)times;

    bool ok = default;
    switch (exponent % 3) {
    case var ᴛ when ᴛ == 1 || ᴛ == -2: {
        (amount, ok) = int64MultiplyScale10(amount);
        if (!ok) {
            return new infDecAmount(a.AsDec()).AsCanonicalBytes(@out);
        }
        exponent = exponent - 1;
        break;
    }
    case var ᴛ when ᴛ == 2 || ᴛ == -1: {
        (amount, ok) = int64MultiplyScale100(amount);
        if (!ok) {
            return new infDecAmount(a.AsDec()).AsCanonicalBytes(@out);
        }
        exponent = exponent - 2;
        break;
    }}

    return (strconv.AppendInt(@out, amount, 10), exponent);
}

internal static (slice<byte> result, int32 exponent) AsCanonicalBase1024Bytes⁔(/*this*/ int64Amount a, slice<byte> @out) {
    int32 exponent = default;

    var (value, ok) = a.AsScaledInt64(0);
    if (!ok) {
        return new infDecAmount(a.AsDec()).AsCanonicalBase1024Bytes(@out);
    }
    (var amount, exponent) = removeInt64Factors(value, 1024);
    return (strconv.AppendInt(@out, amount, 10), exponent);
}

partial struct infDecAmount {
    /*embed*/ public ж<gopkg.@in.inf.v0.inf_package.Dec> Dec;
}

internal static (infDecAmount, bool) AsScale⁔(/*this*/ infDecAmount a, Scale scale) {
    var tmp = Ꮡ(new inf.Dec());
    tmp.Round(a.Dec, scale.infScale(), inf.RoundUp);
    return (new infDecAmount(tmp), tmp.Cmp(a.Dec) == 0);
}

internal static (slice<byte> result, int32 exponent) AsCanonicalBytes⁔(/*this*/ infDecAmount a, slice<byte> @out) {
    int32 exponent = default;

    var mantissa = a.Dec.UnscaledBig();
    exponent = (int32)(-a.Dec.Scale());
    var amount = big.NewInt(0).Set(mantissa);
    (amount, var times) = removeBigIntFactors(amount, bigTen);
    exponent += times;

    while (exponent % 3 != 0) {
        amount.Mul(amount, bigTen);
        exponent--;
    }

    return (append(@out, amount.String().ꓸꓸꓸ), exponent);
}

internal static (slice<byte> result, int32 exponent) AsCanonicalBase1024Bytes⁔(/*this*/ infDecAmount a, slice<byte> @out) {
    int32 exponent = default;

    var tmp = Ꮡ(new inf.Dec());
    tmp.Round(a.Dec, 0, inf.RoundUp);
    (var amount, exponent) = removeBigIntFactors(tmp.UnscaledBig(), big1024);
    return (append(@out, amount.String().ꓸꓸꓸ), exponent);
}

} // end resource_package
