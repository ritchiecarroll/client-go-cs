// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

using bytes = bytes_package;
using strconv = strconv_package;
using strings = strings_package;
using unicode = unicode_package;
using utf16 = global::go.unicode.utf16_package;
using utf8 = global::go.unicode.utf8_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.unicode;

partial class text_package {

internal static (Token, error) parseStringValue⁔(/*this*/ ref Decoder d) {
    var in0 = d.@in;
    slice<@string> ss = default;
    while (len(d.@in) > 0 && (d.@in[0] == '"' || d.@in[0] == '\'')) {
        var (s, err) = d.parseString();
        if (err != nil) {
            return (new Token(), err);
        }
        ss = append(ss, s);
    }
    return (new Token(
        kind: Scalar,
        attrs: stringValue,
        pos: len(d.orig) - len(in0),
        raw: in0.slice(0, len(in0) - len(d.@in)),
        str: strings.Join(ss, "")
    ), default);
}

internal static (@string, error) parseString⁔(/*this*/ ref Decoder d) {
    var @in = d.@in;
    if (len(@in) == 0) {
        return ("", ErrUnexpectedEOF);
    }
    var quote = @in[0];
    @in = @in[1..];
    nint i = indexNeedEscapeInBytes(@in);
    (@in, var @out) = (@in.slice(i), @in.slice(0, i, i));
    while (len(@in) > 0) {
        var (r, n) = utf8.DecodeRune(@in);
        switch (ᐧ) {
        case {} when r == utf8.RuneError && n == 1: {
            return ("", d.newSyntaxError("invalid UTF-8 detected"));
        }
        case {} when r == 0 || r == '\n': {
            return ("", d.newSyntaxError("invalid character %q in string", r));
        }
        case {} when r == (rune)quote: {
            @in = @in[1..];
            d.consume(len(d.@in) - len(@in));
            return ((@string)@out, default);
        }
        case {} when r is '\\': {
            if (len(@in) < 2) {
                return ("", ErrUnexpectedEOF);
            }
            var rΔ4 = @in[1];
            switch (rΔ4) {
            case (byte)'"' or (byte)'\'' or (byte)'\\' or (byte)'?': {
                (@in, @out) = (@in[2..], append(@out, rΔ4));
                break;
            }
            case (byte)'a': {
                (@in, @out) = (@in[2..], append(@out, (byte)'\a'));
                break;
            }
            case (byte)'b': {
                (@in, @out) = (@in[2..], append(@out, (byte)'\b'));
                break;
            }
            case (byte)'n': {
                (@in, @out) = (@in[2..], append(@out, (byte)'\n'));
                break;
            }
            case (byte)'r': {
                (@in, @out) = (@in[2..], append(@out, (byte)'\r'));
                break;
            }
            case (byte)'t': {
                (@in, @out) = (@in[2..], append(@out, (byte)'\t'));
                break;
            }
            case (byte)'v': {
                (@in, @out) = (@in[2..], append(@out, (byte)'\v'));
                break;
            }
            case (byte)'f': {
                (@in, @out) = (@in[2..], append(@out, (byte)'\f'));
                break;
            }
            case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7': {
                nint nΔ6 = len(@in[1..]) - len(bytes.TrimLeft(@in[1..], "01234567"));
                if (nΔ6 > 3) {
                    nΔ6 = 3;
                }
                var (v, err) = strconv.ParseUint((@string)(@in.slice(1, 1 + nΔ6)), 8, 8);
                if (err != nil) {
                    return ("", d.newSyntaxError("invalid octal escape code %q in string", @in.slice(0, 1 + nΔ6)));
                }
                (@in, @out) = (@in.slice(1 + nΔ6), append(@out, (byte)v));
                break;
            }
            case (byte)'x': {
                nint nΔ7 = len(@in[2..]) - len(bytes.TrimLeft(@in[2..], "0123456789abcdefABCDEF"));
                if (nΔ7 > 2) {
                    nΔ7 = 2;
                }
                var (v, err) = strconv.ParseUint((@string)(@in.slice(2, 2 + nΔ7)), 16, 8);
                if (err != nil) {
                    return ("", d.newSyntaxError("invalid hex escape code %q in string", @in.slice(0, 2 + nΔ7)));
                }
                (@in, @out) = (@in.slice(2 + nΔ7), append(@out, (byte)v));
                break;
            }
            case (byte)'u' or (byte)'U': {
                nint nΔ8 = 6;
                if (rΔ4 == 'U') {
                    nΔ8 = 10;
                }
                if (len(@in) < nΔ8) {
                    return ("", ErrUnexpectedEOF);
                }
                var (v, err) = strconv.ParseUint((@string)(@in.slice(2, nΔ8)), 16, 32);
                if (utf8.MaxRune < v || err != nil) {
                    return ("", d.newSyntaxError("invalid Unicode escape code %q in string", @in.slice(0, nΔ8)));
                }
                @in = @in.slice(nΔ8);

                var rΔ6 = (rune)v;
                if (utf16.IsSurrogate(rΔ6)) {
                    if (len(@in) < 6) {
                        return ("", ErrUnexpectedEOF);
                    }
                    var (vΔ1, errΔ1) = strconv.ParseUint((@string)(@in[2..6]), 16, 16);
                    rΔ6 = utf16.DecodeRune(rΔ6, (rune)vΔ1);
                    if (@in[0] != '\\' || @in[1] != 'u' || rΔ6 == unicode.ReplacementChar || errΔ1 != nil) {
                        return ("", d.newSyntaxError("invalid Unicode escape code %q in string", @in[..6]));
                    }
                    @in = @in[6..];
                }
                @out = append(@out, ((@string)rΔ6).ꓸꓸꓸ);
                break;
            }
            default: {
                return ("", d.newSyntaxError("invalid escape code %q in string", @in[..2]));
            }}

            break;
        }
        default: {
            nint iΔ2 = indexNeedEscapeInBytes(@in.slice(n));
            (@in, @out) = (@in.slice(n + iΔ2), appendꓸꓸꓸ(@out, @in.slice(0, n + iΔ2)));
            break;
        }}

    }
    return ("", ErrUnexpectedEOF);
}

internal static nint indexNeedEscapeInBytes(slice<byte> b) { return indexNeedEscapeInString(strs.UnsafeString(b)); }

public static (@string, error) UnmarshalString(@string s) {
    var d = NewDecoder(slice<byte>(s));
    return d.parseString();
}

} // end text_package
