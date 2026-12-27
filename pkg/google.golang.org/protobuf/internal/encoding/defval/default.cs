// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

using fmt = fmt_package;
using math = math_package;
using strconv = strconv_package;
using ptext = global::go.google.golang.org.protobuf.@internal.encoding.text_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;

partial class defval_package {

partial struct Format /*num:nint*/;

internal static Format _ᴛ1ʗ => /* iota */ 0;
public static Format Descriptor => 1;
public static Format ΔGoTag => 2;

public static (protoreflect.Value, protoreflect.EnumValueDescriptor, error) Unmarshal(@string s, protoreflect.Kind k, protoreflect.EnumValueDescriptors evs, Format f) {
    switch (k) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        if (f == ΔGoTag) {
            switch (ᐧ) {
            case {} when s == "1"u8: {
                return (protoreflect.ValueOfBool(true), default, default);
            }
            case {} when s == "0"u8: {
                return (protoreflect.ValueOfBool(false), default, default);
            }}

        } else {
            switch (ᐧ) {
            case {} when s == "true"u8: {
                return (protoreflect.ValueOfBool(true), default, default);
            }
            case {} when s == "false"u8: {
                return (protoreflect.ValueOfBool(false), default, default);
            }}

        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        if (f == ΔGoTag) {
            var (n, err) = strconv.ParseInt(s, 10, 32); if (err == nil) {
                var ev = evs.ByNumber((protoreflect.EnumNumber)(int32)n); if (ev != nil) {
                    return (protoreflect.ValueOfEnum(ev.Number()), ev, default);
                }
            }
        } else {
            var ev = evs.ByName((protoreflect.Name)s);
            if (ev != nil) {
                return (protoreflect.ValueOfEnum(ev.Number()), ev, default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind || ᴛ == protoreflect.Sint32Kind || ᴛ == protoreflect.Sfixed32Kind: {
        {
            var (v, err) = strconv.ParseInt(s, 10, 32); if (err == nil) {
                return (protoreflect.ValueOfInt32((int32)v), default, default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int64Kind || ᴛ == protoreflect.Sint64Kind || ᴛ == protoreflect.Sfixed64Kind: {
        {
            var (v, err) = strconv.ParseInt(s, 10, 64); if (err == nil) {
                return (protoreflect.ValueOfInt64((int64)v), default, default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind || ᴛ == protoreflect.Fixed32Kind: {
        {
            var (v, err) = strconv.ParseUint(s, 10, 32); if (err == nil) {
                return (protoreflect.ValueOfUint32((uint32)v), default, default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint64Kind || ᴛ == protoreflect.Fixed64Kind: {
        {
            var (v, err) = strconv.ParseUint(s, 10, 64); if (err == nil) {
                return (protoreflect.ValueOfUint64((uint64)v), default, default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind || ᴛ == protoreflect.DoubleKind: {
        float64 v = default;
        error err = default;
        switch (ᐧ) {
        case {} when s == "-inf"u8: {
            v = math.Inf(-1);
            break;
        }
        case {} when s == "inf"u8: {
            v = math.Inf(+1);
            break;
        }
        case {} when s == "nan"u8: {
            v = math.NaN();
            break;
        }
        default: {
            (v, err) = strconv.ParseFloat(s, 64);
            break;
        }}

        if (err == nil) {
            if (k == protoreflect.FloatKind) {
                return (protoreflect.ValueOfFloat32((float32)v), default, default);
            } else {
                return (protoreflect.ValueOfFloat64((float64)v), default, default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        return (protoreflect.ValueOfString(s), default, default);
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        var (b, ok) = unmarshalBytes(s); if (ok) {
            return (protoreflect.ValueOfBytes(b), default, default);
        }
        break;
    }}

    return (new protoreflect.Value(), default, errors.New("could not parse value for %v: %q", k, s));
}

public static (@string, error) Marshal(protoreflect.Value v, protoreflect.EnumValueDescriptor ev, protoreflect.Kind k, Format f) {
    switch (k) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        if (f == ΔGoTag) {
            if (v.Bool()) {
                return ("1", default);
            } else {
                return ("0", default);
            }
        } else {
            if (v.Bool()) {
                return ("true", default);
            } else {
                return ("false", default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        if (f == ΔGoTag) {
            return (strconv.FormatInt((int64)v.Enum(), 10), default);
        } else {
            return ((@string)ev.Name(), default);
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind || ᴛ == protoreflect.Sint32Kind || ᴛ == protoreflect.Sfixed32Kind || ᴛ == protoreflect.Int64Kind || ᴛ == protoreflect.Sint64Kind || ᴛ == protoreflect.Sfixed64Kind: {
        return (strconv.FormatInt(v.Int(), 10), default);
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind || ᴛ == protoreflect.Fixed32Kind || ᴛ == protoreflect.Uint64Kind || ᴛ == protoreflect.Fixed64Kind: {
        return (strconv.FormatUint(v.Uint(), 10), default);
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind || ᴛ == protoreflect.DoubleKind: {
        var fΔ2 = v.Float();
        switch (ᐧ) {
        case {} when math.IsInf(fΔ2, -1): {
            return ("-inf", default);
        }
        case {} when math.IsInf(fΔ2, +1): {
            return ("inf", default);
        }
        case {} when math.IsNaN(fΔ2): {
            return ("nan", default);
        }
        default: {
            if (k == protoreflect.FloatKind) {
                return (strconv.FormatFloat(fΔ2, (byte)'g', -1, 32), default);
            } else {
                return (strconv.FormatFloat(fΔ2, (byte)'g', -1, 64), default);
            }
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        return (v.String(), default);
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        var (s, ok) = marshalBytes(v.Bytes()); if (ok) {
            return (s, default);
        }
        break;
    }}

    return ("", errors.New("could not format value for %v: %v", k, v));
}

internal static (slice<byte>, bool) unmarshalBytes(@string s) {
    var (v, err) = ptext.UnmarshalString(@""""u8 + s + @""""u8);
    if (err != nil) {
        return (default, false);
    }
    return (slice<byte>(v), true);
}

internal static (@string, bool) marshalBytes(slice<byte> b) {
    slice<byte> s = default;
    foreach (var (_, c) in range(b)) {
        switch (c) {
        case (byte)'\n': {
            s = append(s, ((@string)@"\n").ꓸꓸꓸ);
            break;
        }
        case (byte)'\r': {
            s = append(s, ((@string)@"\r").ꓸꓸꓸ);
            break;
        }
        case (byte)'\t': {
            s = append(s, ((@string)@"\t").ꓸꓸꓸ);
            break;
        }
        case (byte)'"': {
            s = append(s, ((@string)@"\""").ꓸꓸꓸ);
            break;
        }
        case (byte)'\'': {
            s = append(s, ((@string)@"\'").ꓸꓸꓸ);
            break;
        }
        case (byte)'\\': {
            s = append(s, ((@string)@"\\").ꓸꓸꓸ);
            break;
        }
        default: {
            var printableASCII = c >= 0x20 && c <= 0x7e; if (printableASCII) {
                s = append(s, c);
            } else {
                s = append(s, fmt.Sprintf(@"\%03o"u8, c).ꓸꓸꓸ);
            }
            break;
        }}

    }
    return ((@string)s, true);
}

} // end defval_package
