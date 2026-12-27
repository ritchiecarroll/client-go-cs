// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

using bytes = bytes_package;
using fmt = fmt_package;
using math = math_package;
using strconv = strconv_package;
using strings = strings_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using global::go.google.golang.org.protobuf.@internal;

partial class text_package {

partial struct Kind /*num:uint8*/;

public static Kind Invalid => /* iota */ 0;
public static Kind EOF => 1;
public static Kind Name => 2;
public static Kind Scalar => 3;
public static Kind MessageOpen => 4;
public static Kind MessageClose => 5;
public static Kind ListOpen => 6;
public static Kind ListClose => 7;
internal static Kind comma => 8;
internal static Kind semicolon => 9;
internal static Kind bof => /* Invalid */ 0;

internal static @string String⁔(/*this*/ Kind t) {
    switch (t) {
    case var ᴛ when ᴛ == Invalid: {
        return "<invalid>";
    }
    case var ᴛ when ᴛ == EOF: {
        return "eof";
    }
    case var ᴛ when ᴛ == Scalar: {
        return "scalar";
    }
    case var ᴛ when ᴛ == Name: {
        return "name";
    }
    case var ᴛ when ᴛ == MessageOpen: {
        return "{";
    }
    case var ᴛ when ᴛ == MessageClose: {
        return "}";
    }
    case var ᴛ when ᴛ == ListOpen: {
        return "[";
    }
    case var ᴛ when ᴛ == ListClose: {
        return "]";
    }
    case var ᴛ when ᴛ == comma: {
        return ",";
    }
    case var ᴛ when ᴛ == semicolon: {
        return ";";
    }
    default: {
        return fmt.Sprintf("<invalid:%v>"u8, (uint8)t);
    }}

}

partial struct NameKind /*num:uint8*/;

public static NameKind IdentName => /* iota + 1 */ 1;
public static NameKind TypeName => 2;
public static NameKind FieldNumber => 3;

internal static @string String⁔(/*this*/ NameKind t) {
    switch (t) {
    case var ᴛ when ᴛ == IdentName: {
        return "IdentName";
    }
    case var ᴛ when ᴛ == TypeName: {
        return "TypeName";
    }
    case var ᴛ when ᴛ == FieldNumber: {
        return "FieldNumber";
    }
    default: {
        return fmt.Sprintf("<invalid:%v>"u8, (uint8)t);
    }}

}

internal static UntypedInt hasSeparator => /* 1 << 7 */ 128;

internal static UntypedInt numberValue => /* iota + 1 */ 1;
internal static UntypedInt stringValue => 2;
internal static UntypedInt literalValue => 3;

internal static UntypedInt isNegative => /* 1 << 7 */ 128;

partial struct Token {
    internal Kind kind;
    internal uint8 attrs;
    internal uint8 numAttrs;
    internal nint pos;
    internal slice<byte> raw;
    internal @string str;
}

internal static Kind Kind⁔(/*this*/ Token t) {
    return t.kind;
}

internal static @string RawString⁔(/*this*/ Token t) {
    return (@string)t.raw;
}

internal static nint Pos⁔(/*this*/ Token t) {
    return t.pos;
}

internal static NameKind NameKind⁔(/*this*/ Token t) {
    if (t.kind == Name) {
        return (NameKind)((uint8)(t.attrs & ~(uint8)hasSeparator));
    }
    throw panic(fmt.Sprintf("Token is not a Name type: %s"u8, t.kind));
}

internal static bool HasSeparator⁔(/*this*/ Token t) {
    if (t.kind == Name) {
        return (uint8)(t.attrs & (uint8)hasSeparator) != 0;
    }
    throw panic(fmt.Sprintf("Token is not a Name type: %s"u8, t.kind));
}

internal static @string IdentName⁔(/*this*/ Token t) {
    if (t.kind == Name && (uint8)(t.attrs & (uint8)IdentName) != 0) {
        return (@string)t.raw;
    }
    throw panic(fmt.Sprintf("Token is not an IdentName: %s:%s"u8, t.kind, (NameKind)((uint8)(t.attrs & ~(uint8)hasSeparator))));
}

internal static @string TypeName⁔(/*this*/ Token t) {
    if (t.kind == Name && (uint8)(t.attrs & (uint8)TypeName) != 0) {
        return t.str;
    }
    throw panic(fmt.Sprintf("Token is not a TypeName: %s:%s"u8, t.kind, (NameKind)((uint8)(t.attrs & ~(uint8)hasSeparator))));
}

internal static int32 FieldNumber⁔(/*this*/ Token t) {
    if (t.kind != Name || (uint8)(t.attrs & (uint8)FieldNumber) == 0) {
        throw panic(fmt.Sprintf("Token is not a FieldNumber: %s:%s"u8, t.kind, (NameKind)((uint8)(t.attrs & ~(uint8)hasSeparator))));
    }
    var (num, _) = strconv.ParseInt((@string)t.raw, 10, 32);
    return (int32)num;
}

internal static (@string, bool) String⁔(/*this*/ Token t) {
    if (t.kind != Scalar || t.attrs != stringValue) {
        return ("", false);
    }
    return (t.str, true);
}

internal static (@string, bool) Enum⁔(/*this*/ Token t) {
    if (t.kind != Scalar || t.attrs != literalValue || (len(t.raw) > 0 && t.raw[0] == '-')) {
        return ("", false);
    }
    return ((@string)t.raw, true);
}

internal static (bool, bool) Bool⁔(/*this*/ Token t) {
    if (t.kind != Scalar) {
        return (false, false);
    }
    switch (t.attrs) {
    case var ᴛ when ᴛ == literalValue: {
        var (b, ok) = boolLits[builtin.tmpstring(t.raw), ꟷ]; if (ok) {
            return (b, true);
        }
        break;
    }
    case var ᴛ when ᴛ == numberValue: {
        var (n, err) = strconv.ParseUint(t.str, 0, 64);
        if (err == nil) {
            switch (n) {
            case 0: {
                return (false, true);
            }
            case 1: {
                return (true, true);
            }}

        }
        break;
    }}

    return (false, false);
}

[GoLazy] partial class lazyᴛboolLits { internal static map<@string, bool> boolLits = new map<@string, bool>{
    ["t"] = true,
    ["true"] = true,
    ["True"] = true,
    ["f"] = false,
    ["false"] = false,
    ["False"] = false
}; }

internal static (uint64, bool) Uint64⁔(/*this*/ Token t) {
    if (t.kind != Scalar || t.attrs != numberValue || (uint8)(t.numAttrs & (uint8)isNegative) > 0 || (uint8)(t.numAttrs & numFloat) > 0) {
        return (0, false);
    }
    var (n, err) = strconv.ParseUint(t.str, 0, 64);
    if (err != nil) {
        return (0, false);
    }
    return (n, true);
}

internal static (uint32, bool) Uint32⁔(/*this*/ Token t) {
    if (t.kind != Scalar || t.attrs != numberValue || (uint8)(t.numAttrs & (uint8)isNegative) > 0 || (uint8)(t.numAttrs & numFloat) > 0) {
        return (0, false);
    }
    var (n, err) = strconv.ParseUint(t.str, 0, 32);
    if (err != nil) {
        return (0, false);
    }
    return ((uint32)n, true);
}

internal static (int64, bool) Int64⁔(/*this*/ Token t) {
    if (t.kind != Scalar || t.attrs != numberValue || (uint8)(t.numAttrs & numFloat) > 0) {
        return (0, false);
    }
    {
        var (n, err) = strconv.ParseInt(t.str, 0, 64); if (err == nil) {
            return (n, true);
        }
    }
    if (flags.ProtoLegacy && (t.numAttrs == numHex)) {
        var (n, err) = strconv.ParseUint(t.str, 0, 64); if (err == nil) {
            return ((int64)n, true);
        }
    }
    return (0, false);
}

internal static (int32, bool) Int32⁔(/*this*/ Token t) {
    if (t.kind != Scalar || t.attrs != numberValue || (uint8)(t.numAttrs & numFloat) > 0) {
        return (0, false);
    }
    {
        var (n, err) = strconv.ParseInt(t.str, 0, 32); if (err == nil) {
            return ((int32)n, true);
        }
    }
    if (flags.ProtoLegacy && (t.numAttrs == numHex)) {
        var (n, err) = strconv.ParseUint(t.str, 0, 32); if (err == nil) {
            return ((int32)n, true);
        }
    }
    return (0, false);
}

internal static (float64, bool) Float64⁔(/*this*/ Token t) {
    if (t.kind != Scalar) {
        return (0D, false);
    }
    switch (t.attrs) {
    case var ᴛ when ᴛ == literalValue: {
        var evalᴛ1 = strings.ToLower((@string)t.raw);
        var (f, ok) = floatLits[evalᴛ1, ꟷ]; if (ok) {
            return (f, true);
        }
        break;
    }
    case var ᴛ when ᴛ == numberValue: {
        var (n, err) = strconv.ParseFloat(t.str, 64);
        if (err == nil) {
            return (n, true);
        }
        var nerr = err._<ж<strconv.NumError>>();
        if (AreEqual(nerr.Err, strconv.ErrRange)) {
            return (n, true);
        }
        break;
    }}

    return (0D, false);
}

internal static (float32, bool) Float32⁔(/*this*/ Token t) {
    if (t.kind != Scalar) {
        return (0F, false);
    }
    switch (t.attrs) {
    case var ᴛ when ᴛ == literalValue: {
        var evalᴛ1 = strings.ToLower((@string)t.raw);
        var (f, ok) = floatLits[evalᴛ1, ꟷ]; if (ok) {
            return ((float32)f, true);
        }
        break;
    }
    case var ᴛ when ᴛ == numberValue: {
        var (n, err) = strconv.ParseFloat(t.str, 64);
        if (err == nil) {
            return ((float32)n, true);
        }
        var nerr = err._<ж<strconv.NumError>>();
        if (AreEqual(nerr.Err, strconv.ErrRange)) {
            return ((float32)n, true);
        }
        break;
    }}

    return (0F, false);
}

internal static map<@string, float64> floatLits;
internal static void initᴛfloatLits() { floatLits = new map<@string, float64>{
    ["nan"] = math.NaN(),
    ["inf"] = math.Inf(1),
    ["infinity"] = math.Inf(1),
    ["-inf"] = math.Inf(-1),
    ["-infinity"] = math.Inf(-1)
}; }

public static bool TokenEquals(Token x, Token y) {
    return x.kind == y.kind && x.attrs == y.attrs && x.numAttrs == y.numAttrs && x.pos == y.pos && bytes.Equal(x.raw, y.raw) && x.str == y.str;
}

} // end text_package
