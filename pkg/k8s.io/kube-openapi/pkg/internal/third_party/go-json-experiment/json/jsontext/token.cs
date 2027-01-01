// Copyright 2020 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json;

using bytes = bytes_package;
using errors = errors_package;
using math = math_package;
using strconv = strconv_package;
using jsonflags = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonflags_package;
using jsonwire = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonwire_package;
using go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal;

partial class jsontext_package {

internal static UntypedInt maxInt64 => /* math.MaxInt64 */ 9223372036854775807;
internal static UntypedInt minInt64 => /* math.MinInt64 */ -9223372036854775808;
internal static UntypedInt maxUint64 => /* math.MaxUint64 */ 18446744073709551615;
internal static UntypedInt minUint64 => 0;
internal static readonly @string invalidTokenPanic = "invalid jsontext.Token; it has been voided by a subsequent json.Decoder call"u8;

internal static error errInvalidToken = errors.New("invalid jsontext.Token");

partial struct Token {
    /*embed*/ internal nonComparable nonComparable;
    internal ж<decodeBuffer> raw;
    internal @string str;
    internal uint64 num;
}

public static readonly ж<Token> ᏑNull = new StaticBox<Token>(rawToken("null"));
public static ref Token Null => ref ((StaticBox<Token>)ᏑNull).ValueSlot;
public static readonly ж<Token> ᏑFalse = new StaticBox<Token>(rawToken("false"));
public static ref Token False => ref ((StaticBox<Token>)ᏑFalse).ValueSlot;
public static readonly ж<Token> ᏑTrue = new StaticBox<Token>(rawToken("true"));
public static ref Token True => ref ((StaticBox<Token>)ᏑTrue).ValueSlot;
public static readonly ж<Token> ᏑBeginObject = new StaticBox<Token>(rawToken("{"));
public static ref Token BeginObject => ref ((StaticBox<Token>)ᏑBeginObject).ValueSlot;
public static readonly ж<Token> ᏑEndObject = new StaticBox<Token>(rawToken("}"));
public static ref Token EndObject => ref ((StaticBox<Token>)ᏑEndObject).ValueSlot;
public static readonly ж<Token> ᏑBeginArray = new StaticBox<Token>(rawToken("["));
public static ref Token BeginArray => ref ((StaticBox<Token>)ᏑBeginArray).ValueSlot;
public static readonly ж<Token> ᏑEndArray = new StaticBox<Token>(rawToken("]"));
public static ref Token EndArray => ref ((StaticBox<Token>)ᏑEndArray).ValueSlot;
internal static Token zeroString = rawToken(@"""""");
internal static Token zeroNumber = rawToken(@"0");
internal static Token nanString = String("NaN");
internal static Token pinfString = String("Infinity");
internal static Token ninfString = String("-Infinity");

internal static Token rawToken(@string s) {
    return new Token(raw: Ꮡ(new decodeBuffer(buf: slice<byte>(s), prevStart: 0, prevEnd: len(s))));
}

public static Token Bool(bool b) {
    if (b) {
        return True;
    }
    return False;
}

public static Token String(@string s) {
    if (len(s) == 0) {
        return zeroString;
    }
    return new Token(str: s);
}

public static Token Float(float64 n) {
    switch (ᐧ) {
    case {} when math.Float64bits(n) is 0: {
        return zeroNumber;
    }
    case {} when math.IsNaN(n): {
        return nanString;
    }
    case {} when math.IsInf(n, +1): {
        return pinfString;
    }
    case {} when math.IsInf(n, -1): {
        return ninfString;
    }}

    return new Token(str: "f", num: math.Float64bits(n));
}

public static Token Int(int64 n) {
    if (n == 0) {
        return zeroNumber;
    }
    return new Token(str: "i", num: (uint64)n);
}

public static Token Uint(uint64 n) {
    if (n == 0) {
        return zeroNumber;
    }
    return new Token(str: "u", num: (uint64)n);
}

internal static Token Clone⁔(/*this*/ Token t) {
    var raw = t.raw; if (raw != nil) {
        if (t.raw.prevStart == 0) {
            switch (t.raw) {
            case var ᴛ when ᴛ == Null.raw: {
                return Null;
            }
            case var ᴛ when ᴛ == False.raw: {
                return False;
            }
            case var ᴛ when ᴛ == True.raw: {
                return True;
            }
            case var ᴛ when ᴛ == BeginObject.raw: {
                return BeginObject;
            }
            case var ᴛ when ᴛ == EndObject.raw: {
                return EndObject;
            }
            case var ᴛ when ᴛ == BeginArray.raw: {
                return BeginArray;
            }
            case var ᴛ when ᴛ == EndArray.raw: {
                return EndArray;
            }}

        }

        if ((uint64)raw.previousOffsetStart() != t.num) {
            throw panic(invalidTokenPanic);
        }
        var buf = bytes.Clone(raw.previousBuffer());
        return new Token(raw: Ꮡ(new decodeBuffer(buf: buf, prevStart: 0, prevEnd: len(buf))));
    }
    return t;
}

internal static bool Bool⁔(/*this*/ Token t) {
    switch (t.raw) {
    case var ᴛ when ᴛ == True.raw: {
        return true;
    }
    case var ᴛ when ᴛ == False.raw: {
        return false;
    }
    default: {
        throw panic("invalid JSON token kind: " + t.Kind().String());
        break;
    }}

}

internal static (slice<byte>, error) appendString⁔(/*this*/ Token t, slice<byte> dst, ж<jsonflags.Flags> flags) {
    var raw = t.raw; if (raw != nil) {
        var buf = raw.previousBuffer();
        if (((Kind)buf[0]) == (rune)'"') {
            if (jsonwire.ConsumeSimpleString(buf) == len(buf)) {
                return (appendꓸꓸꓸ(dst, buf), default);
            }
            var (dstΔ1, _, err) = jsonwire.ReformatString(dst, buf, flags);
            return (dstΔ1, err);
        }
    } else if (len(t.str) != 0 && t.num == 0) {
        return jsonwire.AppendQuote(dst, t.str, flags);
    }

    throw panic("invalid JSON token kind: " + t.Kind().String());
}

internal static @string String⁔(/*this*/ Token t) {
    var (s, b) = t.@string();
    if (len(b) > 0) {
        return (@string)b;
    }
    return s;
}
internal static (@string, slice<byte>) string⁔(/*this*/ Token t) {
    var raw = t.raw; if (raw != nil) {
        if ((uint64)raw.previousOffsetStart() != t.num) {
            throw panic(invalidTokenPanic);
        }
        var buf = raw.previousBuffer();
        if (buf[0] == '"') {
            var isVerbatim = jsonwire.ConsumeSimpleString(buf) == len(buf);
            return ("", jsonwire.UnquoteMayCopy(buf, isVerbatim));
        }
        return ("", buf);
    }
    if (len(t.str) != 0 && t.num == 0) {
        return (t.str, default);
    }
    if (t.num > 0) {
        switch (t.str[0]) {
        case (byte)'f': {
            return ((@string)jsonwire.AppendFloat(default, math.Float64frombits(t.num), 64), default);
        }
        case (byte)'i': {
            return (strconv.FormatInt((int64)t.num, 10), default);
        }
        case (byte)'u': {
            return (strconv.FormatUint((uint64)t.num, 10), default);
        }}

    }
    return ("<invalid jsontext.Token>", default);
}

internal static (slice<byte>, error) appendNumber⁔(/*this*/ Token t, slice<byte> dst, ж<jsonflags.Flags> flags) {
    var raw = t.raw; if (raw != nil) {
        var buf = raw.previousBuffer();
        if (((Kind)buf[0]).normalize() == (rune)'0') {
            var (dstΔ1, _, err) = jsonwire.ReformatNumber(dst, buf, flags);
            return (dstΔ1, err);
        }
    } else if (t.num != 0) {
        switch (t.str[0]) {
        case (byte)'f': {
            return (jsonwire.AppendFloat(dst, math.Float64frombits(t.num), 64), default);
        }
        case (byte)'i': {
            return (strconv.AppendInt(dst, (int64)t.num, 10), default);
        }
        case (byte)'u': {
            return (strconv.AppendUint(dst, (uint64)t.num, 10), default);
        }}

    }

    throw panic("invalid JSON token kind: " + t.Kind().String());
}

internal static float64 Float⁔(/*this*/ Token t) {
    var raw = t.raw; if (raw != nil) {
        if ((uint64)raw.previousOffsetStart() != t.num) {
            throw panic(invalidTokenPanic);
        }
        var buf = raw.previousBuffer();
        if (((Kind)buf[0]).normalize() == (rune)'0') {
            var (fv, _) = jsonwire.ParseFloat(buf, 64);
            return fv;
        }
    } else if (t.num != 0) {
        switch (t.str[0]) {
        case (byte)'f': {
            return math.Float64frombits(t.num);
        }
        case (byte)'i': {
            return (float64)(int64)t.num;
        }
        case (byte)'u': {
            return (float64)(uint64)t.num;
        }}

    }

    if (t.Kind() == (rune)'"') {
        var exprᴛ1 = t.String();
        switch (ᐧ) {
        case {} when exprᴛ1 == "NaN"u8: {
            return math.NaN();
        }
        case {} when exprᴛ1 == "Infinity"u8: {
            return math.Inf(+1);
        }
        case {} when exprᴛ1 == "-Infinity"u8: {
            return math.Inf(-1);
        }}

    }

    throw panic("invalid JSON token kind: " + t.Kind().String());
}

internal static int64 Int⁔(/*this*/ Token t) {
    var raw = t.raw; if (raw != nil) {
        if ((uint64)raw.previousOffsetStart() != t.num) {
            throw panic(invalidTokenPanic);
        }
        var neg = false;
        var buf = raw.previousBuffer();
        if (len(buf) > 0 && buf[0] == '-') {
            (neg, buf) = (true, buf[1..]);
        }
        var (numAbs, ok) = jsonwire.ParseUint(buf); if (ok) {
            if (neg) {
                if (numAbs > (uint64)(-minInt64)) {
                    return minInt64;
                }
                return -1 * (int64)numAbs;
            } else {
                if (numAbs > (uint64)(+maxInt64)) {
                    return maxInt64;
                }
                return +1 * (int64)numAbs;
            }
        }
    } else if (t.num != 0) {
        switch (t.str[0]) {
        case (byte)'i': {
            return (int64)t.num;
        }
        case (byte)'u': {
            if (t.num > maxInt64) {
                return maxInt64;
            }
            return (int64)t.num;
        }}

    }

    if (t.Kind() == (rune)'0') {
        var fv = t.Float();
        switch (ᐧ) {
        case {} when fv >= maxInt64: {
            return maxInt64;
        }
        case {} when fv <= minInt64: {
            return minInt64;
        }
        default: {
            return trunc<int64>(fv);
        }}

    }

    throw panic("invalid JSON token kind: " + t.Kind().String());
}

internal static uint64 Uint⁔(/*this*/ Token t) {
    var raw = t.raw; if (raw != nil) {
        if ((uint64)raw.previousOffsetStart() != t.num) {
            throw panic(invalidTokenPanic);
        }
        var neg = false;
        var buf = raw.previousBuffer();
        if (len(buf) > 0 && buf[0] == '-') {
            (neg, buf) = (true, buf[1..]);
        }
        var (num, ok) = jsonwire.ParseUint(buf); if (ok) {
            if (neg) {
                return minUint64;
            }
            return num;
        }
    } else if (t.num != 0) {
        switch (t.str[0]) {
        case (byte)'u': {
            return t.num;
        }
        case (byte)'i': {
            if ((int64)t.num < minUint64) {
                return minUint64;
            }
            return (uint64)(int64)t.num;
        }}

    }

    if (t.Kind() == (rune)'0') {
        var fv = t.Float();
        switch (ᐧ) {
        case {} when fv >= maxUint64: {
            return maxUint64;
        }
        case {} when fv <= minUint64: {
            return minUint64;
        }
        default: {
            return trunc<uint64>(fv);
        }}

    }

    throw panic("invalid JSON token kind: " + t.Kind().String());
}

internal static Kind Kind⁔(/*this*/ Token t) {
    switch (ᐧ) {
    case {} when t.raw != nil: {
        var raw = t.raw;
        if ((uint64)raw.previousOffsetStart() != t.num) {
            throw panic(invalidTokenPanic);
        }
        return ((Kind)t.raw.buf[raw.prevStart]).normalize();
    }
    case {} when t.num is not 0: {
        return (rune)'0';
    }
    case {} when len(t.str) is not 0: {
        return (rune)'"';
    }
    default: {
        return invalidKind;
    }}

}

partial struct Kind /*num:byte*/;

internal static Kind invalidKind => 0;

internal static @string String⁔(/*this*/ Kind k) {
    switch (k) {
    case var ᴛ when ᴛ == (Kind)((rune)'n'): {
        return "null";
    }
    case var ᴛ when ᴛ == (Kind)((rune)'f'): {
        return "false";
    }
    case var ᴛ when ᴛ == (Kind)((rune)'t'): {
        return "true";
    }
    case var ᴛ when ᴛ == (Kind)((rune)'"'): {
        return "string";
    }
    case var ᴛ when ᴛ == (Kind)((rune)'0'): {
        return "number";
    }
    case var ᴛ when ᴛ == (Kind)((rune)'{'): {
        return "{";
    }
    case var ᴛ when ᴛ == (Kind)((rune)'}'): {
        return "}";
    }
    case var ᴛ when ᴛ == (Kind)((rune)'['): {
        return "[";
    }
    case var ᴛ when ᴛ == (Kind)((rune)']'): {
        return "]";
    }
    default: {
        return "<invalid jsontext.Kind: "u8 + jsonwire.QuoteRune((@string)(byte)k) + ">"u8;
    }}

}

internal static Kind normalize⁔(/*this*/ Kind k) {
    if (k == (rune)'-' || ((rune)'0' <= k && k <= (rune)'9')) {
        return (rune)'0';
    }
    return k;
}

} // end jsontext_package
