// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

partial class text_package {

internal static (Token, bool) parseNumberValue⁔(/*this*/ ref Decoder d) {
    var @in = d.@in;
    var num = parseNumber(@in);
    if (num.size == 0) {
        return (new Token(), false);
    }
    var numAttrs = num.kind;
    if (num.neg) {
        numAttrs |= (uint8)(isNegative);
    }
    var tok = new Token(
        kind: Scalar,
        attrs: numberValue,
        pos: len(d.orig) - len(d.@in),
        raw: d.@in.slice(0, num.size),
        str: num.@string(d.@in),
        numAttrs: numAttrs
    );
    d.consume(num.size);
    return (tok, true);
}

internal const uint8 numDec = /* (1 << iota) / 2 */ 0;
internal const uint8 numHex = 1;
internal const uint8 numOct = 2;
internal const uint8 numFloat = 4;

partial struct number {
    internal uint8 kind;
    internal bool neg;
    internal nint size;
    internal nint sep;
}

internal static @string string⁔(/*this*/ number num, slice<byte> data) {
    nint strSize = num.size;
    nint last = num.size - 1;
    if (num.kind == numFloat && (data[last] == 'f' || data[last] == 'F')) {
        strSize = last;
    }
    if (num.neg && num.sep > 0) {
        nint strLen = strSize - num.sep;
        var str = new slice<byte>(strLen);
        str[0] = data[0];
        copy(str[1..], data.slice(num.sep + 1, strSize));
        return (@string)str;
    }
    return (@string)(data.slice(0, strSize));
}

internal static number parseNumber(slice<byte> input) {
    var kind = numDec;
    nint size = default;
    bool neg = default;

    var s = input;
    if (len(s) == 0) {
        return new number();
    }

    nint sep = default;
    if (s[0] == '-') {
        neg = true;
        s = s[1..];
        size++;
        nint lenBefore = len(s);
        s = consume(s, 0);
        sep = lenBefore - len(s);
        size += sep;
        if (len(s) == 0) {
            return new number();
        }
    }

    switch (ᐧ) {
    case {} when s[0] is (byte)'0': {
        if (len(s) > 1) {
            switch (ᐧ) {
            case {} when s[1] == (byte)'x' || s[1] == (byte)'X': {
                kind = numHex;
                nint n = 2;
                s = s[2..];
                while (len(s) > 0 && (('0' <= s[0] && s[0] <= '9') || ('a' <= s[0] && s[0] <= 'f') || ('A' <= s[0] && s[0] <= 'F'))) {
                    s = s[1..];
                    n++;
                }
                if (n == 2) {
                    return new number();
                }
                size += n;
                break;
            }
            case {} when (byte)'0' <= s[1] && s[1] <= (byte)'7': {
                kind = numOct;
                nint n = 2;
                s = s[2..];
                while (len(s) > 0 && '0' <= s[0] && s[0] <= '7') {
                    s = s[1..];
                    n++;
                }
                size += n;
                break;
            }}

            if ((uint8)(kind & ((uint8)(numHex | numOct))) > 0) {
                if (len(s) > 0 && !isDelim(s[0])) {
                    return new number();
                }
                return new number(kind: kind, neg: neg, size: size, sep: sep);
            }
        }
        s = s[1..];
        size++;
        break;
    }
    case {} when (byte)'1' <= s[0] && s[0] <= (byte)'9': {
        nint n = 1;
        s = s[1..];
        while (len(s) > 0 && '0' <= s[0] && s[0] <= '9') {
            s = s[1..];
            n++;
        }
        size += n;
        break;
    }
    case {} when s[0] is (byte)'.': {
        kind = numFloat;
        break;
    }
    default: {
        return new number();
    }}

    if (len(s) > 0 && s[0] == '.') {
        nint n = 1;
        s = s[1..];
        if (len(s) == 0 && kind == numFloat) {
            return new number();
        }
        while (len(s) > 0 && '0' <= s[0] && s[0] <= '9') {
            s = s[1..];
            n++;
        }
        size += n;
        kind = numFloat;
    }

    if (len(s) >= 2 && (s[0] == 'e' || s[0] == 'E')) {
        kind = numFloat;
        s = s[1..];
        nint n = 1;
        if (s[0] == '+' || s[0] == '-') {
            s = s[1..];
            n++;
            if (len(s) == 0) {
                return new number();
            }
        }
        while (len(s) > 0 && '0' <= s[0] && s[0] <= '9') {
            s = s[1..];
            n++;
        }
        size += n;
    }

    if (len(s) > 0 && (s[0] == 'f' || s[0] == 'F')) {
        kind = numFloat;
        s = s[1..];
        size++;
    }

    if (len(s) > 0 && !isDelim(s[0])) {
        return new number();
    }

    return new number(kind: kind, neg: neg, size: size, sep: sep);
}

} // end text_package
