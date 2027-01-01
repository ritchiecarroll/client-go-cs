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

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using math = math_package;
using big = go.math.big_package;
using strconv = strconv_package;
using strings = strings_package;
using cbor = go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package;
using inf = gopkg.@in.inf.v0.inf_package;
using go.math;
using gopkg.@in.inf.v0;

partial class resource_package {

partial struct Quantity {
    internal int64Amount i;
    internal infDecAmount d;
    internal @string s;
    /*embed*/ public Format Format;
}

partial interface CanonicalValue {
    (slice<byte>, int32) AsCanonicalBytes(slice<byte> @out);
    (slice<byte>, int32) AsCanonicalBase1024Bytes(slice<byte> @out);
}

partial struct Format /*@string*/;

public static readonly Format DecimalExponent = "DecimalExponent"u8;
public static readonly Format BinarySI = "BinarySI"u8;
public static readonly Format DecimalSI = "DecimalSI"u8;

public static Quantity MustParse(@string str) {
    var (q, err) = ParseQuantity(str);
    if (err != nil) {
        throw panic(fmt.Errorf("cannot parse '%v': %v"u8, str, err));
    }
    return q;
}

internal static readonly @string splitREString = "^([+-]?[0-9.]+)([eEinumkKMGTP]*[-+]?[0-9]*)$"u8;

public static error ErrFormatWrong = errors.New("quantities must match the regular expression '" + splitREString + "'");
public static error ErrNumeric = errors.New("unable to parse numeric part of quantity");
public static error ErrSuffix = errors.New("unable to parse quantity's suffix");

internal static (bool positive, @string value, @string num, @string denom, @string suffix, error err) parseQuantityString(@string str) {
    bool positive = default;
    @string value = default;
    @string num = default;
    @string denom = default;
    @string suffix = default;
    error err = default;

    positive = true;
    nint pos = 0;
    nint end = len(str);

    if (pos < end) {
        switch (str[0]) {
        case (byte)'-': {
            positive = false;
            pos++;
            break;
        }
        case (byte)'+': {
            pos++;
            break;
        }}

    }

Zeroes:
    for (nint i = pos; ; i++) {
        if (i >= end) {
            num = "0";
            value = num;
            return (positive, value, num, denom, suffix, err);
        }
        switch (str[i]) {
        case (byte)'0': {
            pos++;
            break;
        }
        default: {
            goto break_Zeroes;
            break;
        }}

continue_Zeroes:;
    }
break_Zeroes:;

Num:
    for (nint i = pos; ; i++) {
        if (i >= end) {
            num = str.slice(pos, end);
            value = str.slice(0, end);
            return (positive, value, num, denom, suffix, err);
        }
        switch (str[i]) {
        case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
            break;
        }
        default: {
            num = str.slice(pos, i);
            pos = i;
            goto break_Num;
            break;
        }}

continue_Num:;
    }
break_Num:;

    if (len(num) == 0) {
        num = "0";
    }

    if (pos < end && str[pos] == '.') {
        pos++;
Denom:
        for (nint i = pos; ; i++) {
            if (i >= end) {
                denom = str.slice(pos, end);
                value = str.slice(0, end);
                return (positive, value, num, denom, suffix, err);
            }
            switch (str[i]) {
            case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
                break;
            }
            default: {
                denom = str.slice(pos, i);
                pos = i;
                goto break_Denom;
                break;
            }}

continue_Denom:;
        }
break_Denom:;
    }
    value = str.slice(0, pos);

    nint suffixStart = pos;
    for (nint i = pos; ; i++) {
        if (i >= end) {
            suffix = str.slice(suffixStart, end);
            return (positive, value, num, denom, suffix, err);
        }
        if (!strings.ContainsAny(str.slice(i, i + 1), "eEinumkKMGTP")) {
            pos = i;
            break;
        }
    }
    if (pos < end) {
        switch (str[pos]) {
        case (byte)'-' or (byte)'+': {
            pos++;
            break;
        }}

    }
Suffix:
    for (nint i = pos; ; i++) {
        if (i >= end) {
            suffix = str.slice(suffixStart, end);
            return (positive, value, num, denom, suffix, err);
        }
        switch (str[i]) {
        case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
            break;
        }
        default: {
            goto break_Suffix;
            break;
        }}

continue_Suffix:;
    }
break_Suffix:;
    err = ErrFormatWrong;
    return (positive, value, num, denom, suffix, err);
}

public static (Quantity, error) ParseQuantity(@string str) {
    if (len(str) == 0) {
        return (new Quantity(), ErrFormatWrong);
    }
    if (str == "0"u8) {
        return (new Quantity(Format: DecimalSI, s: str), default);
    }

    var (positive, value, num, denom, suf, err) = parseQuantityString(str);
    if (err != nil) {
        return (new Quantity(), err);
    }

    var (@base, exponent, format, ok) = quantitySuffixer.interpret((suffix)suf);
    if (!ok) {
        return (new Quantity(), ErrSuffix);
    }

    var precision = (int32)0;
    var scale = (int32)0;
    var mantissa = (int64)1;
    switch (ᐧ) {
    case {} when format == DecimalExponent || format == DecimalSI: {
        scale = exponent;
        precision = (int32)maxInt64Factors - (int32)(len(num) + len(denom));
        break;
    }
    case {} when format == BinarySI: {
        scale = 0;
        switch (ᐧ) {
        case {} when exponent >= 0 && len(denom) == 0: {
            mantissa = (int64)(((int64)mantissa).Lsh((uint64)exponent));
            precision = 15 - (int32)len(num) - trunc<int32>((float32)exponent * 3F / 10F) - 1;
            break;
        }
        default: {
            precision = -1;
            break;
        }}

        break;
    }}

    if (precision >= 0) {
        scale -= (int32)len(denom);
        if (scale >= (int32)Nano) {
            @string shifted = num + denom;

            int64 valueΔ1 = default;
            (valueΔ1, var errΔ1) = strconv.ParseInt(shifted, 10, 64);
            if (errΔ1 != nil) {
                return (new Quantity(), ErrNumeric);
            }
            var (result, okΔ1) = int64Multiply(valueΔ1, (int64)mantissa); if (okΔ1) {
                if (!positive) {
                    result = -result;
                }
                switch (ᐧ) {
                case {} when format == BinarySI: {
                    if (exponent % 10 == 0 && ((valueΔ1 & 0x07) != 0)) {
                        return (new Quantity(i: new int64Amount(value: result, scale: ((Scale)scale)), Format: format, s: str), default);
                    }
                    break;
                }
                default: {
                    if (scale % 3 == 0 && !strings.HasSuffix(shifted, "000") && shifted[0] != '0') {
                        return (new Quantity(i: new int64Amount(value: result, scale: ((Scale)scale)), Format: format, s: str), default);
                    }
                    break;
                }}

                return (new Quantity(i: new int64Amount(value: result, scale: ((Scale)scale)), Format: format), default);
            }
        }
    }

    var amount = @new<inf.Dec>();
    var (_, okΔ2) = amount.SetString(value); if (!okΔ2) {
        return (new Quantity(), ErrNumeric);
    }

    if (@base == 10) {
        amount.SetScale(amount.Scale() + ((Scale)exponent).infScale());
    } else if (@base == 2) {
        var numericSuffix = big.NewInt(1).Lsh(bigOne, (nuint)exponent);
        var ub = amount.UnscaledBig();
        amount.SetUnscaledBig(ub.Mul(ub, numericSuffix));
    }

    nint sign = amount.Sign();
    if (sign == -1) {
        amount.Neg(amount);
    }

    var (v, okΔ3) = amount.Unscaled(); if (v != (int64)0 || !okΔ3) {
        amount.Round(amount, Nano.infScale(), inf.RoundUp);
    }

    if (format == BinarySI && amount.Cmp(maxAllowed.Dec) > 0) {
        amount.Set(maxAllowed.Dec);
    }

    if (format == BinarySI && amount.Cmp(decOne) < 0 && amount.Cmp(decZero) > 0) {
        format = DecimalSI;
    }
    if (sign == -1) {
        amount.Neg(amount);
    }

    return (new Quantity(d: new infDecAmount(amount), Format: format), default);
}

internal static Quantity DeepCopy⁔(/*this*/ Quantity q) {
    if (q.d.Dec != nil) {
        var tmp = Ꮡ(new inf.Dec());
        q.d.Dec = tmp.Set(q.d.Dec);
    }
    return q;
}

internal static slice<@string> OpenAPISchemaType⁔(/*this*/ Quantity _) { return ["string"]; }

internal static @string OpenAPISchemaFormat⁔(/*this*/ Quantity _) { return ""; }

internal static slice<@string> OpenAPIV3OneOfTypes⁔(/*this*/ Quantity _) { return ["string", "number"]; }

internal static (slice<byte> result, slice<byte> suffix) CanonicalizeBytes⁔(/*this*/ ref Quantity q, slice<byte> @out) {
    if (q.IsZero()) {
        return (zeroBytes, default);
    }

    CanonicalValue rounded = default;
    Format format = q.Format;
    switch (ᐧ) {
    case {} when format == DecimalExponent || format == DecimalSI: {
        break;
    }
    case {} when format == BinarySI: {
        if (q.CmpInt64(-1024) > 0 && q.CmpInt64(1024) < 0) {
            format = DecimalSI;
        } else {
            bool exactΔ1 = default;
            (rounded, exactΔ1) = q.AsScale(0); if (!exactΔ1) {
                format = DecimalSI;
            }
        }
        break;
    }
    default: {
        format = DecimalExponent;
        break;
    }}

    switch (ᐧ) {
    case {} when format == DecimalExponent || format == DecimalSI: {
        var (number, exponent) = q.AsCanonicalBytes(@out);
        var (suffixΔ2, _) = quantitySuffixer.constructBytes(10, exponent, format);
        return (number, suffixΔ2);
    }
    default: {
        var (number, exponent) = rounded.AsCanonicalBase1024Bytes(@out);
        var (suffixΔ3, _) = quantitySuffixer.constructBytes(2, exponent * 10, format);
        return (number, suffixΔ3);
    }}

}

internal static float64 AsApproximateFloat64⁔(/*this*/ ref Quantity q) {
    float64 @base = default;
    nint exponent = default;
    if (q.d.Dec != nil) {
        (@base, _) = big.NewFloat(0D).SetInt(q.d.Dec.UnscaledBig()).Float64();
        exponent = (nint)(-q.d.Dec.Scale());
    } else {
        @base = (float64)q.i.value;
        exponent = (nint)q.i.scale;
    }
    if (exponent == 0) {
        return @base;
    }

    return @base * math.Pow10(exponent);
}

internal static float64 AsFloat64Slow⁔(/*this*/ ref Quantity q) {
    var infDec = q.AsDec();

    int64 absScale = default;
    if (infDec.Scale() < 0) {
        absScale = (int64)(-infDec.Scale());
    } else {
        absScale = (int64)infDec.Scale();
    }
    var pow10AbsScale = big.NewInt(10);
    pow10AbsScale = pow10AbsScale.Exp(pow10AbsScale, big.NewInt(absScale), nil);

    ж<big.Float> resultBigFloat = default;
    if (infDec.Scale() < 0) {
        var resultBigInt = @new<big.Int>().Mul(infDec.UnscaledBig(), pow10AbsScale);
        resultBigFloat = @new<big.Float>().SetInt(resultBigInt);
    } else {
        var pow10AbsScaleFloat = @new<big.Float>().SetInt(pow10AbsScale);
        resultBigFloat = @new<big.Float>().SetInt(infDec.UnscaledBig());
        resultBigFloat = resultBigFloat.Quo(resultBigFloat, pow10AbsScaleFloat);
    }

    var (result, _) = resultBigFloat.Float64();
    return result;
}

internal static (int64, bool) AsInt64⁔(/*this*/ ref Quantity q) {
    if (q.d.Dec != nil) {
        return (0, false);
    }
    return q.i.AsInt64();
}

internal static ж<Quantity> ToDec⁔(/*this*/ ж<Quantity> Ꮡq) {
    ref var q = ref Ꮡq.DerefOrNull();

    if (q.d.Dec == nil) {
        q.d.Dec = q.i.AsDec();
        q.i = new int64Amount();
    }
    return Ꮡq;
}

internal static ж<inf.Dec> AsDec⁔(/*this*/ ref Quantity q) {
    if (q.d.Dec != nil) {
        return q.d.Dec;
    }
    q.d.Dec = q.i.AsDec();
    q.i = new int64Amount();
    return q.d.Dec;
}

internal static (slice<byte> result, int32 exponent) AsCanonicalBytes⁔(/*this*/ ref Quantity q, slice<byte> @out) {
    if (q.d.Dec != nil) {
        return q.d.AsCanonicalBytes(@out);
    }
    return q.i.AsCanonicalBytes(@out);
}

internal static bool IsZero⁔(/*this*/ ref Quantity q) {
    if (q.d.Dec != nil) {
        return q.d.Dec.Sign() == 0;
    }
    return q.i.value == 0;
}

internal static nint Sign⁔(/*this*/ ref Quantity q) {
    if (q.d.Dec != nil) {
        return q.d.Dec.Sign();
    }
    return q.i.Sign();
}

internal static (CanonicalValue, bool) AsScale⁔(/*this*/ ref Quantity q, Scale scale) {
    if (q.d.Dec != nil) {
        var (ᴛ1, ᴛ2) = q.d.AsScale(scale);
        return (ᴛ1, ᴛ2);
    }
    var (ᴛ3, ᴛ4) = q.i.AsScale(scale);
    return (ᴛ3, ᴛ4);
}

internal static bool RoundUp⁔(/*this*/ ref Quantity q, Scale scale) {
    if (q.d.Dec != nil) {
        q.s = "";
        var (d, exactΔ1) = q.d.AsScale(scale);
        q.d = d;
        return exactΔ1;
    }
    if (q.i.scale >= scale) {
        return true;
    }
    q.s = "";
    var (i, exact) = q.i.AsScale(scale);
    q.i = i;
    return exact;
}

internal static void Add⁔(/*this*/ ж<Quantity> Ꮡq, Quantity y) {
    ref var q = ref Ꮡq.DerefOrNull();

    q.s = "";
    if (q.d.Dec == nil && y.d.Dec == nil) {
        if (q.i.value == 0) {
            q.Format = y.Format;
        }
        if (q.i.Add(y.i)) {
            return;
        }
    } else if (q.IsZero()) {
        q.Format = y.Format;
    }
    var evalᴛ1 = Ꮡq.ToDec();
    var evalᴛ2 = y.AsDec();
    evalᴛ1.d.Dec.Add(q.d.Dec, evalᴛ2);
}

internal static void Sub⁔(/*this*/ ж<Quantity> Ꮡq, Quantity y) {
    ref var q = ref Ꮡq.DerefOrNull();

    q.s = "";
    if (q.IsZero()) {
        q.Format = y.Format;
    }
    if (q.d.Dec == nil && y.d.Dec == nil && q.i.Sub(y.i)) {
        return;
    }
    var evalᴛ1 = Ꮡq.ToDec();
    var evalᴛ2 = y.AsDec();
    evalᴛ1.d.Dec.Sub(q.d.Dec, evalᴛ2);
}

internal static bool Mul⁔(/*this*/ ж<Quantity> Ꮡq, int64 y) {
    ref var q = ref Ꮡq.DerefOrNull();

    q.s = "";
    if (q.d.Dec == nil && q.i.Mul(y)) {
        return true;
    }
    var evalᴛ1 = Ꮡq.ToDec();
    var evalᴛ2 = inf.NewDec(y, (inf.Scale)0);
    return evalᴛ1.d.Dec.Mul(q.d.Dec, evalᴛ2).UnscaledBig().IsInt64();
}

internal static nint Cmp⁔(/*this*/ ref Quantity q, Quantity y) {
    if (q.d.Dec == nil && y.d.Dec == nil) {
        return q.i.Cmp(y.i);
    }
    return q.AsDec().Cmp(y.AsDec());
}

internal static nint CmpInt64⁔(/*this*/ ref Quantity q, int64 y) {
    if (q.d.Dec != nil) {
        var evalᴛ1 = inf.NewDec(y, (inf.Scale)0);
        return q.d.Dec.Cmp(evalᴛ1);
    }
    return q.i.Cmp(new int64Amount(value: y));
}

internal static void Neg⁔(/*this*/ ref Quantity q) {
    q.s = "";
    if (q.d.Dec == nil) {
        q.i.value = -q.i.value;
        return;
    }
    q.d.Dec.Neg(q.d.Dec);
}

internal static bool Equal⁔(/*this*/ Quantity q, Quantity v) {
    return q.Cmp(v) == 0;
}

internal static UntypedInt int64QuantityExpectedBytes => 18;

internal static @string String⁔(/*this*/ ж<Quantity> Ꮡq) {
    ref var q = ref Ꮡq.DerefOrNull();

    if (Ꮡq == nil) {
        return "<nil>";
    }
    if (len(q.s) == 0) {
        var result = new slice<byte>(0, int64QuantityExpectedBytes);
        var (number, suffix) = q.CanonicalizeBytes(result);
        number = appendꓸꓸꓸ(number, suffix);
        q.s = (@string)number;
    }
    return q.s;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ Quantity q) {
    if (len(q.s) > 0) {
        var @out = new slice<byte>(len(q.s) + 2);
        (@out[0], @out[len(@out) - 1]) = ((byte)'"', (byte)'"');
        copy(@out[1..], q.s);
        return (@out, default);
    }
    var result = new slice<byte>(int64QuantityExpectedBytes);
    result[0] = (byte)'"';
    var (number, suffix) = q.CanonicalizeBytes(result[1..1]);
    if (len(number) > 0 && Ꮡelem(number, 0) == Ꮡelem(result, 1) && (len(number) + len(suffix) + 2) <= int64QuantityExpectedBytes) {
        number = appendꓸꓸꓸ(number, suffix);
        number = append(number, (byte)'"');
        return (result.slice(0, 1 + len(number)), default);
    }
    result = result[..1];
    result = appendꓸꓸꓸ(result, number);
    result = appendꓸꓸꓸ(result, suffix);
    result = append(result, (byte)'"');
    return (result, default);
}

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ Quantity qʗp) {
    ref var q = ref heap(qʗp, out var Ꮡq);

    return cbor.Marshal(Ꮡq.String());
}

internal static any ToUnstructured⁔(/*this*/ Quantity qʗp) {
    ref var q = ref heap(qʗp, out var Ꮡq);

    return Ꮡq.String();
}

internal static error UnmarshalJSON⁔(/*this*/ ref Quantity q, slice<byte> value) {
    nint l = len(value);
    if (l == 4 && bytes.Equal(value, slice<byte>("null"u8))) {
        q.d.Dec = default;
        q.i = new int64Amount();
        return default;
    }
    if (l >= 2 && value[0] == '"' && value[l - 1] == '"') {
        value = value.slice(1, l - 1);
    }

    var (parsed, err) = ParseQuantity(strings.TrimSpace((@string)value));
    if (err != nil) {
        return err;
    }

    q = parsed;
    return default;
}

internal static error UnmarshalCBOR⁔(/*this*/ ref Quantity q, slice<byte> value) {
    ref var s = ref heap<ж<@string>>(out var Ꮡs);
    var errΔ1 = cbor.Unmarshal(value, Ꮡs); if (errΔ1 != nil) {
        return errΔ1;
    }

    if (s == nil) {
        q.d.Dec = default;
        q.i = new int64Amount();
        return default;
    }

    var (parsed, err) = ParseQuantity(strings.TrimSpace(s.Value));
    if (err != nil) {
        return err;
    }

    q = parsed;
    return default;
}

public static ж<Quantity> NewDecimalQuantity(inf.Dec bʗp, Format format) {
    ref var b = ref heap(bʗp, out var Ꮡb);

    return Ꮡ(new Quantity(
        d: new infDecAmount(Ꮡb),
        Format: format
    ));
}

public static ж<Quantity> NewQuantity(int64 value, Format format) {
    return Ꮡ(new Quantity(
        i: new int64Amount(value: value),
        Format: format
    ));
}

public static ж<Quantity> NewMilliQuantity(int64 value, Format format) {
    return Ꮡ(new Quantity(
        i: new int64Amount(value: value, scale: -3),
        Format: format
    ));
}

public static ж<Quantity> NewScaledQuantity(int64 value, Scale scale) {
    return Ꮡ(new Quantity(
        i: new int64Amount(value: value, scale: scale),
        Format: DecimalSI
    ));
}

internal static int64 Value⁔(/*this*/ ref Quantity q) {
    return q.ScaledValue(0);
}

internal static int64 MilliValue⁔(/*this*/ ref Quantity q) {
    return q.ScaledValue(Milli);
}

internal static int64 ScaledValue⁔(/*this*/ ref Quantity q, Scale scale) {
    if (q.d.Dec == nil) {
        var (i, _) = q.i.AsScaledInt64(scale);
        return i;
    }
    var dec = q.d.Dec;
    return scaledValue(dec.UnscaledBig(), (nint)dec.Scale(), (nint)scale.infScale());
}

internal static void Set⁔(/*this*/ ref Quantity q, int64 value) {
    q.SetScaled(value, 0);
}

internal static void SetMilli⁔(/*this*/ ref Quantity q, int64 value) {
    q.SetScaled(value, Milli);
}

internal static void SetScaled⁔(/*this*/ ref Quantity q, int64 value, Scale scale) {
    q.s = "";
    q.d.Dec = default;
    q.i = new int64Amount(value: value, scale: scale);
}

partial struct QuantityValue {
    /*embed*/ public Quantity Quantity;
}

internal static error Set⁔(/*this*/ ref QuantityValue q, @string s) {
    var (quantity, err) = ParseQuantity(s);
    if (err != nil) {
        return err;
    }
    q.Quantity = quantity;
    return default;
}

internal static @string Type⁔(/*this*/ QuantityValue q) {
    return "quantity";
}

public static bool QuantityPtrEqual(ж<Quantity> a, ж<Quantity> Ꮡb) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (a == nil && Ꮡb == nil) {
        return true;
    }
    if (a == nil || Ꮡb == nil) {
        return false;
    }
    return a.Equal(b);
}

} // end resource_package
