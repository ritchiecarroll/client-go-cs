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
using inf = gopkg.@in.inf.v0.inf_package;
using go.math;

partial class resource_package {

internal static UntypedInt maxInt64Factors => 18;

internal static ж<big.Int> bigTen = big.NewInt(10);
internal static ж<big.Int> bigZero = big.NewInt(0);
internal static ж<big.Int> bigOne = big.NewInt(1);
internal static ж<big.Int> bigThousand = big.NewInt(1000);
internal static ж<big.Int> big1024 = big.NewInt(1024);
internal static ж<inf.Dec> decZero = inf.NewDec(0, 0);
internal static ж<inf.Dec> decOne = inf.NewDec(1, 0);
internal static infDecAmount maxAllowed = new infDecAmount(inf.NewDec(9223372036854775807L, 0));
public static readonly ж<int64> ᏑMaxMilliValue = new StaticBox<int64>((int64)(9223372036854775L));
public static ref int64 MaxMilliValue => ref ((StaticBox<int64>)ᏑMaxMilliValue).ValueSlot;

internal static UntypedInt mostNegative => /* -(mostPositive + 1) */ -9223372036854775808;
internal static UntypedInt mostPositive => /* 1<<63 - 1 */ 9223372036854775807;

internal static (int64, bool) int64Add(int64 a, int64 b) {
    var c = a + b;
    switch (ᐧ) {
    case {} when a > 0 && b > 0: {
        if (c < 0) {
            return (0, false);
        }
        break;
    }
    case {} when a < 0 && b < 0: {
        if (c > 0) {
            return (0, false);
        }
        if (a == mostNegative && b == mostNegative) {
            return (0, false);
        }
        break;
    }}

    return (c, true);
}

internal static (int64, bool) int64Multiply(int64 a, int64 b) {
    if (a == 0 || b == 0 || a == 1 || b == 1) {
        return (a * b, true);
    }
    if (a == mostNegative || b == mostNegative) {
        return (0, false);
    }
    var c = a * b;
    return (c, quo(c, b) == a);
}

internal static (int64, bool) int64MultiplyScale(int64 a, int64 b) {
    if (a == 0 || a == 1) {
        return (a * b, true);
    }
    if (a == mostNegative && b != 1) {
        return (0, false);
    }
    var c = a * b;
    return (c, quo(c, b) == a);
}

internal static (int64, bool) int64MultiplyScale10(int64 a) {
    if (a == 0 || a == 1) {
        return (a * 10, true);
    }
    if (a == mostNegative) {
        return (0, false);
    }
    var c = a * 10;
    return (c, c / 10 == a);
}

internal static (int64, bool) int64MultiplyScale100(int64 a) {
    if (a == 0 || a == 1) {
        return (a * 100, true);
    }
    if (a == mostNegative) {
        return (0, false);
    }
    var c = a * 100;
    return (c, c / 100 == a);
}

internal static (int64, bool) int64MultiplyScale1000(int64 a) {
    if (a == 0 || a == 1) {
        return (a * 1000, true);
    }
    if (a == mostNegative) {
        return (0, false);
    }
    var c = a * 1000;
    return (c, c / 1000 == a);
}

internal static (int64, bool) positiveScaleInt64(int64 @base, Scale scale) {
    switch (scale) {
    case var ᴛ when ᴛ == (Scale)(0): {
        return (@base, true);
    }
    case var ᴛ when ᴛ == (Scale)(1): {
        return int64MultiplyScale10(@base);
    }
    case var ᴛ when ᴛ == (Scale)(2): {
        return int64MultiplyScale100(@base);
    }
    case var ᴛ when ᴛ == (Scale)(3): {
        return int64MultiplyScale1000(@base);
    }
    case var ᴛ when ᴛ == (Scale)(6): {
        return int64MultiplyScale(@base, 1000000);
    }
    case var ᴛ when ᴛ == (Scale)(9): {
        return int64MultiplyScale(@base, 1000000000);
    }
    default: {
        var valueΔ1 = @base;
        bool okΔ1 = default;
        for (var i = (Scale)0; i < scale; i++) {
            (valueΔ1, okΔ1) = int64MultiplyScale(valueΔ1, 10); if (!okΔ1) {
                return (0, false);
            }
        }
        return (valueΔ1, true);
    }}

}

internal static (int64 result, bool exact) negativeScaleInt64(int64 @base, Scale scale) {
    if (scale == 0) {
        return (@base, true);
    }

    var value = @base;
    bool fraction = default;
    for (var i = (Scale)0; i < scale; i++) {
        if (!fraction && value % 10 != 0) {
            fraction = true;
        }
        value = value / 10;
        if (value == 0) {
            if (fraction) {
                if (@base > 0) {
                    return (1, false);
                }
                return (-1, false);
            }
            return (0, true);
        }
    }
    if (fraction) {
        if (@base > 0) {
            value++;
        } else {
            value--;
        }
    }
    return (value, !fraction);
}

internal static int64 pow10Int64(int64 b) {
    switch (b) {
    case 0: {
        return 1;
    }
    case 1: {
        return 10;
    }
    case 2: {
        return 100;
    }
    case 3: {
        return 1000;
    }
    case 4: {
        return 10000;
    }
    case 5: {
        return 100000;
    }
    case 6: {
        return 1000000;
    }
    case 7: {
        return 10000000;
    }
    case 8: {
        return 100000000;
    }
    case 9: {
        return 1000000000;
    }
    case 10: {
        return 10000000000L;
    }
    case 11: {
        return 100000000000L;
    }
    case 12: {
        return 1000000000000L;
    }
    case 13: {
        return 10000000000000L;
    }
    case 14: {
        return 100000000000000L;
    }
    case 15: {
        return 1000000000000000L;
    }
    case 16: {
        return 10000000000000000L;
    }
    case 17: {
        return 100000000000000000L;
    }
    case 18: {
        return 1000000000000000000L;
    }
    default: {
        return 0;
    }}

}

internal static (int64 result, int64 remainder, bool exact) divideByScaleInt64(int64 @base, Scale scale) {
    if (scale == 0) {
        return (@base, 0, true);
    }
    if (scale >= 18) {
        return (0, @base, false);
    }
    var divisor = pow10Int64((int64)scale);
    return (quo(@base, divisor), rem(@base, divisor), true);
}

internal static (int64 result, int32 times) removeInt64Factors(int64 value, int64 @base) {
    int64 result = default;
    int32 times = default;

    times = 0;
    result = value;
    var negative = result < 0;
    if (negative) {
        result = -result;
    }
    switch (@base) {
    case 10: {
        while (result >= 10 && result % 10 == 0) {
            times++;
            result = result / 10;
        }
        break;
    }
    case 1024: {
        while (result >= 1024 && result % 1024 == 0) {
            times++;
            result = result / 1024;
        }
        break;
    }
    default: {
        while (result >= @base && rem(result, @base) == 0) {
            times++;
            result = quo(result, @base);
        }
        break;
    }}

    if (negative) {
        result = -result;
    }
    return (result, times);
}

internal static (ж<big.Int> result, int32 times) removeBigIntFactors(ж<big.Int> Ꮡd, ж<big.Int> factor) {
    int32 times = default;
    ref var d = ref Ꮡd.DerefOrNull();

    var q = big.NewInt(0);
    var m = big.NewInt(0);
    while (Ꮡd.Cmp(bigZero) != 0) {
        q.DivMod(Ꮡd, factor, m);
        if (m.Cmp(bigZero) != 0) {
            break;
        }
        times++;
        (Ꮡd, q) = (q, Ꮡd); d = ref Ꮡd.DerefOrNull();
    }
    return (Ꮡd, times);
}

} // end resource_package
