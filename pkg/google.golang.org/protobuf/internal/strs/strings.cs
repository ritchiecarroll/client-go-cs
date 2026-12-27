// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using token = global::go.go.token_package;
using strings = strings_package;
using unicode = unicode_package;
using utf8 = global::go.unicode.utf8_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.go;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using global::go.unicode;

partial class strs_package {

internal partial interface EnforceUTF8_type /*dyn*/ {
    bool EnforceUTF8();
}

public static partial bool EnforceUTF8(protoreflect.FieldDescriptor fd) {
    if (flags.ProtoLegacy || fd.Syntax() == protoreflect.Editions) {
        var (fdΔ1, ok) = fd._<EnforceUTF8_type>(ᐧ); if (ok) {
            return fdΔ1.EnforceUTF8();
        }
    }
    return fd.Syntax() == protoreflect.Proto3;
}

public static @string GoCamelCase(@string s) {
    slice<byte> b = default;
    for (nint i = 0; i < len(s); i++) {
        var c = s[i];
        switch (ᐧ) {
        case {} when c == (byte)'.' && i + 1 < len(s) && isASCIILower(s[i + 1]): {
            break;
        }
        case {} when c is (byte)'.': {
            b = append(b, (byte)'_');
            break;
        }
        case {} when c == (byte)'_' && (i == 0 || s[i - 1] == (byte)'.'): {
            b = append(b, (byte)'X');
            break;
        }
        case {} when c == (byte)'_' && i + 1 < len(s) && isASCIILower(s[i + 1]): {
            break;
        }
        case {} when isASCIIDigit(c): {
            b = append(b, c);
            break;
        }
        default: {
            if (isASCIILower(c)) {
                c -= (byte)((rune)'a' - (rune)'A');
            }
            b = append(b, c);

            for (; i + 1 < len(s) && isASCIILower(s[i + 1]); i++) {
                b = append(b, s[i + 1]);
            }
            break;
        }}

    }
    return (@string)b;
}

public static @string GoSanitized(@string s) {
    s = strings.Map([GoFunc("GoSanitized.func1")] (rune rΔ1) => {
        if (unicode.IsLetter(rΔ1) || unicode.IsDigit(rΔ1)) {
            return rΔ1;
        }
        return (rune)'_';
    }, s);

    var (r, _) = utf8.DecodeRuneInString(s);
    if (token.Lookup(s).IsKeyword() || !unicode.IsLetter(r)) {
        return "_"u8 + s;
    }
    return s;
}

public static @string JSONCamelCase(@string s) {
    slice<byte> b = default;
    bool wasUnderscore = default;
    for (nint i = 0; i < len(s); i++) {
        var c = s[i];
        if (c != '_') {
            if (wasUnderscore && isASCIILower(c)) {
                c -= (byte)((rune)'a' - (rune)'A');
            }
            b = append(b, c);
        }
        wasUnderscore = c == '_';
    }
    return (@string)b;
}

public static @string JSONSnakeCase(@string s) {
    slice<byte> b = default;
    for (nint i = 0; i < len(s); i++) {
        var c = s[i];
        if (isASCIIUpper(c)) {
            b = append(b, (byte)'_');
            c += (byte)((rune)'a' - (rune)'A');
        }
        b = append(b, c);
    }
    return (@string)b;
}

public static @string MapEntryName(@string s) {
    slice<byte> b = default;
    var upperNext = true;
    foreach (var (_, c) in s) {
        switch (ᐧ) {
        case {} when c is '_': {
            upperNext = true;
            break;
        }
        case {} when upperNext: {
            b = append(b, (byte)unicode.ToUpper(c));
            upperNext = false;
            break;
        }
        default: {
            b = append(b, (byte)c);
            break;
        }}

    }
    b = append(b, ((@string)"Entry").ꓸꓸꓸ);
    return (@string)b;
}

public static @string EnumValueName(@string s) {
    slice<byte> b = default;
    var upperNext = true;
    foreach (var (_, c) in s) {
        switch (ᐧ) {
        case {} when c is '_': {
            upperNext = true;
            break;
        }
        case {} when upperNext: {
            b = append(b, (byte)unicode.ToUpper(c));
            upperNext = false;
            break;
        }
        default: {
            b = append(b, (byte)unicode.ToLower(c));
            upperNext = false;
            break;
        }}

    }
    return (@string)b;
}

public static @string TrimEnumPrefix(@string s, @string prefix) {
    @string s0 = s;
    while (len(s) > 0 && len(prefix) > 0) {
        if (s[0] == '_') {
            s = s[1..];
            continue;
        }
        if (unicode.ToLower((rune)s[0]) != (rune)prefix[0]) {
            return s0;
        }
        (s, prefix) = (s[1..], prefix[1..]);
    }
    if (len(prefix) > 0) {
        return s0;
    }
    s = strings.TrimLeft(s, "_");
    if (len(s) == 0) {
        return s0;
    }
    return s;
}

internal static bool isASCIILower(byte c) {
    return 'a' <= c && c <= 'z';
}
internal static bool isASCIIUpper(byte c) {
    return 'A' <= c && c <= 'Z';
}
internal static bool isASCIIDigit(byte c) {
    return '0' <= c && c <= '9';
}

} // end strs_package
