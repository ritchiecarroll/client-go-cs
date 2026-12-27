// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

using bytes = bytes_package;
using fmt = fmt_package;
using io = io_package;
using strconv = strconv_package;
using utf8 = global::go.unicode.utf8_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.unicode;
using ꓸꓸꓸany = variadic<any>;

partial class text_package {

partial struct Decoder {
    internal call lastCall;
    internal Token lastToken;
    internal error lastErr;
    internal slice<byte> openStack;
    internal slice<byte> orig;
    internal slice<byte> @in;
}

public static ж<Decoder> NewDecoder(slice<byte> b) {
    return Ꮡ(new Decoder(orig: b, @in: b));
}

public static error ErrUnexpectedEOF = errors.New("%v", io.ErrUnexpectedEOF);

partial struct call /*num:uint8*/;

internal static call readCall => /* iota */ 0;
internal static call peekCall => 1;

internal static (Token, error) Peek⁔(/*this*/ ж<Decoder> Ꮡd) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    defer([GoFunc("(*Decoder).Peek.func1")] () => {
        Ꮡd.Value.lastCall = peekCall;
    }, ref ᒐ);
    if (d.lastCall == readCall) {
        (d.lastToken, d.lastErr) = Ꮡd.Read();
    }
    return (d.lastToken, d.lastErr);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (Token, error) Read⁔(/*this*/ ж<Decoder> Ꮡd) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    defer([GoFunc("(*Decoder).Read.func1")] () => {
        Ꮡd.Value.lastCall = readCall;
    }, ref ᒐ);
    if (d.lastCall == peekCall) {
        return (d.lastToken, d.lastErr);
    }

    var (tok, err) = Ꮡd.parseNext(d.lastToken.kind);
    if (err != nil) {
        return (new Token(), err);
    }

    switch (tok.kind) {
    case var ᴛ when ᴛ == comma || ᴛ == semicolon: {
        (tok, err) = Ꮡd.parseNext(tok.kind);
        if (err != nil) {
            return (new Token(), err);
        }
        break;
    }}

    d.lastToken = tok;
    return (tok, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static readonly @string mismatchedFmt = "mismatched close character %q"u8;
internal static readonly @string unexpectedFmt = "unexpected character %q"u8;

internal static (Token, error) parseNext⁔(/*this*/ ж<Decoder> Ꮡd, Kind lastKind) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.consume(0);
    var isEOF = false;
    if (len(d.@in) == 0) {
        isEOF = true;
    }

    switch (lastKind) {
    case var ᴛ when ᴛ == EOF: {
        return (d.consumeToken(EOF, 0, 0), default);
    }
    case var ᴛ when ᴛ == bof: {
        if (isEOF) {
            return (d.consumeToken(EOF, 0, 0), default);
        }
        return Ꮡd.parseFieldName();
    }
    case var ᴛ when ᴛ == Name: {
        if (isEOF) {
            return (new Token(), ErrUnexpectedEOF);
        }
        {
            var ch = d.@in[0];
            switch (ch) {
            case (byte)'{' or (byte)'<': {
                d.pushOpenStack(ch);
                return (d.consumeToken(MessageOpen, 1, 0), default);
            }
            case (byte)'[': {
                d.pushOpenStack(ch);
                return (d.consumeToken(ListOpen, 1, 0), default);
            }
            default: {
                return d.parseScalar();
            }}
        }

        break;
    }
    case var ᴛ when ᴛ == Scalar: {
        var (openKind, closeCh) = d.currentOpenKind();
        switch (openKind) {
        case var ᴛ2 when ᴛ2 == bof: {
            if (isEOF) {
                return (d.consumeToken(EOF, 0, 0), default);
            }
            switch (d.@in[0]) {
            case (byte)',': {
                return (d.consumeToken(comma, 1, 0), default);
            }
            case (byte)';': {
                return (d.consumeToken(semicolon, 1, 0), default);
            }
            default: {
                return Ꮡd.parseFieldName();
            }}

            break;
        }
        case var ᴛ2 when ᴛ2 == MessageOpen: {
            if (isEOF) {
                return (new Token(), ErrUnexpectedEOF);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case var ᴛ3 when ᴛ3 == closeCh: {
                    d.popOpenStack();
                    return (d.consumeToken(MessageClose, 1, 0), default);
                }
                case var ᴛ3 when ᴛ3 == otherCloseChar[closeCh]: {
                    return (new Token(), d.newSyntaxError(mismatchedFmt, ch));
                }
                case (byte)',': {
                    return (d.consumeToken(comma, 1, 0), default);
                }
                case (byte)';': {
                    return (d.consumeToken(semicolon, 1, 0), default);
                }
                default: {
                    return Ꮡd.parseFieldName();
                }}
            }

            break;
        }
        case var ᴛ2 when ᴛ2 == ListOpen: {
            if (isEOF) {
                return (new Token(), ErrUnexpectedEOF);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case (byte)']': {
                    d.popOpenStack();
                    return (d.consumeToken(ListClose, 1, 0), default);
                }
                case (byte)',': {
                    return (d.consumeToken(comma, 1, 0), default);
                }
                default: {
                    return (new Token(), d.newSyntaxError(unexpectedFmt, ch));
                }}
            }

            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == MessageOpen: {
        if (isEOF) {
            return (new Token(), ErrUnexpectedEOF);
        }
        var (_, closeCh) = d.currentOpenKind();
        {
            var ch = d.@in[0];
            switch (ch) {
            case var ᴛ2 when ᴛ2 == closeCh: {
                d.popOpenStack();
                return (d.consumeToken(MessageClose, 1, 0), default);
            }
            case var ᴛ2 when ᴛ2 == otherCloseChar[closeCh]: {
                return (new Token(), d.newSyntaxError(mismatchedFmt, ch));
            }
            default: {
                return Ꮡd.parseFieldName();
            }}
        }

        break;
    }
    case var ᴛ when ᴛ == MessageClose: {
        var (openKind, closeCh) = d.currentOpenKind();
        switch (openKind) {
        case var ᴛ2 when ᴛ2 == bof: {
            if (isEOF) {
                return (d.consumeToken(EOF, 0, 0), default);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case (byte)',': {
                    return (d.consumeToken(comma, 1, 0), default);
                }
                case (byte)';': {
                    return (d.consumeToken(semicolon, 1, 0), default);
                }
                default: {
                    return Ꮡd.parseFieldName();
                }}
            }

            break;
        }
        case var ᴛ2 when ᴛ2 == MessageOpen: {
            if (isEOF) {
                return (new Token(), ErrUnexpectedEOF);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case var ᴛ3 when ᴛ3 == closeCh: {
                    d.popOpenStack();
                    return (d.consumeToken(MessageClose, 1, 0), default);
                }
                case var ᴛ3 when ᴛ3 == otherCloseChar[closeCh]: {
                    return (new Token(), d.newSyntaxError(mismatchedFmt, ch));
                }
                case (byte)',': {
                    return (d.consumeToken(comma, 1, 0), default);
                }
                case (byte)';': {
                    return (d.consumeToken(semicolon, 1, 0), default);
                }
                default: {
                    return Ꮡd.parseFieldName();
                }}
            }

            break;
        }
        case var ᴛ2 when ᴛ2 == ListOpen: {
            if (isEOF) {
                return (new Token(), ErrUnexpectedEOF);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case var ᴛ3 when ᴛ3 == closeCh: {
                    d.popOpenStack();
                    return (d.consumeToken(ListClose, 1, 0), default);
                }
                case (byte)',': {
                    return (d.consumeToken(comma, 1, 0), default);
                }
                default: {
                    return (new Token(), d.newSyntaxError(unexpectedFmt, ch));
                }}
            }

            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == ListOpen: {
        if (isEOF) {
            return (new Token(), ErrUnexpectedEOF);
        }
        {
            var ch = d.@in[0];
            switch (ch) {
            case (byte)']': {
                d.popOpenStack();
                return (d.consumeToken(ListClose, 1, 0), default);
            }
            case (byte)'{' or (byte)'<': {
                d.pushOpenStack(ch);
                return (d.consumeToken(MessageOpen, 1, 0), default);
            }
            default: {
                return d.parseScalar();
            }}
        }

        break;
    }
    case var ᴛ when ᴛ == ListClose: {
        var (openKind, closeCh) = d.currentOpenKind();
        switch (openKind) {
        case var ᴛ2 when ᴛ2 == bof: {
            if (isEOF) {
                return (d.consumeToken(EOF, 0, 0), default);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case (byte)',': {
                    return (d.consumeToken(comma, 1, 0), default);
                }
                case (byte)';': {
                    return (d.consumeToken(semicolon, 1, 0), default);
                }
                default: {
                    return Ꮡd.parseFieldName();
                }}
            }

            break;
        }
        case var ᴛ2 when ᴛ2 == MessageOpen: {
            if (isEOF) {
                return (new Token(), ErrUnexpectedEOF);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case var ᴛ3 when ᴛ3 == closeCh: {
                    d.popOpenStack();
                    return (d.consumeToken(MessageClose, 1, 0), default);
                }
                case var ᴛ3 when ᴛ3 == otherCloseChar[closeCh]: {
                    return (new Token(), d.newSyntaxError(mismatchedFmt, ch));
                }
                case (byte)',': {
                    return (d.consumeToken(comma, 1, 0), default);
                }
                case (byte)';': {
                    return (d.consumeToken(semicolon, 1, 0), default);
                }
                default: {
                    return Ꮡd.parseFieldName();
                }}
            }

            break;
        }
        default: {
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == comma || ᴛ == semicolon: {
        var (openKind, closeCh) = d.currentOpenKind();
        switch (openKind) {
        case var ᴛ2 when ᴛ2 == bof: {
            if (isEOF) {
                return (d.consumeToken(EOF, 0, 0), default);
            }
            return Ꮡd.parseFieldName();
        }
        case var ᴛ2 when ᴛ2 == MessageOpen: {
            if (isEOF) {
                return (new Token(), ErrUnexpectedEOF);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case var ᴛ3 when ᴛ3 == closeCh: {
                    d.popOpenStack();
                    return (d.consumeToken(MessageClose, 1, 0), default);
                }
                case var ᴛ3 when ᴛ3 == otherCloseChar[closeCh]: {
                    return (new Token(), d.newSyntaxError(mismatchedFmt, ch));
                }
                default: {
                    return Ꮡd.parseFieldName();
                }}
            }

            break;
        }
        case var ᴛ2 when ᴛ2 == ListOpen: {
            if (lastKind == semicolon) {
                break;
            }
            if (isEOF) {
                return (new Token(), ErrUnexpectedEOF);
            }
            {
                var ch = d.@in[0];
                switch (ch) {
                case (byte)'{' or (byte)'<': {
                    d.pushOpenStack(ch);
                    return (d.consumeToken(MessageOpen, 1, 0), default);
                }
                default: {
                    return d.parseScalar();
                }}
            }

            break;
        }}

        break;
    }}

    var (line, column) = d.Position(len(d.orig) - len(d.@in));
    throw panic(fmt.Sprintf("Decoder.parseNext: bug at handling line %d:%d with lastKind=%v"u8, line, column, lastKind));
}

internal static map<byte, byte> otherCloseChar = new map<byte, byte>{
    [(byte)'}'] = (byte)'>',
    [(byte)'>'] = (byte)'}'
};

internal static (Kind, byte) currentOpenKind⁔(/*this*/ ref Decoder d) {
    if (len(d.openStack) == 0) {
        return (bof, 0);
    }
    var openCh = d.openStack[len(d.openStack) - 1];
    switch (openCh) {
    case (byte)'{': {
        return (MessageOpen, (byte)'}');
    }
    case (byte)'<': {
        return (MessageOpen, (byte)'>');
    }
    case (byte)'[': {
        return (ListOpen, (byte)']');
    }}

    throw panic(fmt.Sprintf("Decoder: openStack contains invalid byte %c"u8, openCh));
}

internal static void pushOpenStack⁔(/*this*/ ref Decoder d, byte ch) {
    d.openStack = append(d.openStack, ch);
}

internal static void popOpenStack⁔(/*this*/ ref Decoder d) {
    d.openStack = d.openStack.slice(0, len(d.openStack) - 1);
}

internal static (Token tok, error err) parseFieldName⁔(/*this*/ ж<Decoder> Ꮡd) { Token tok = default; error err = default; GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    defer([GoFunc("(*Decoder).parseFieldName.func1")] () => {
        if (err == nil && Ꮡd.Value.tryConsumeChar((byte)':')) {
            tok.attrs |= (uint8)(hasSeparator);
        }
    }, ref ᒐ);

    if (d.@in[0] == '[') {
        (tok, err) = d.parseTypeName(); goto ᒐdone;
    }

    nint size = parseIdent(d.@in, false); if (size > 0) {
        (tok, err) = (d.consumeToken(Name, size, (uint8)IdentName), default); goto ᒐdone;
    }

    var num = parseNumber(d.@in); if (num.size > 0) {
        @string str = num.@string(d.@in);
        if (!num.neg && num.kind == numDec) {
            var (_, errΔ1) = strconv.ParseInt(str, 10, 32); if (errΔ1 == nil) {
                (tok, err) = (d.consumeToken(Name, num.size, (uint8)FieldNumber), default); goto ᒐdone;
            }
        }
        (tok, err) = (new Token(), d.newSyntaxError("invalid field number: %s", str)); goto ᒐdone;
    }

    (tok, err) = (new Token(), d.newSyntaxError("invalid field name: %s", errId(d.@in)));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (tok, err); }

internal static (Token, error) parseTypeName⁔(/*this*/ ref Decoder d) {
    var s = consume(d.@in[1..], 0);
    if (len(s) == 0) {
        return (new Token(), ErrUnexpectedEOF);
    }

    slice<byte> name = default;
    bool closed = default;
    while (len(s) > 0 && !closed) {
        switch (ᐧ) {
        case {} when s[0] is (byte)']': {
            s = s[1..];
            closed = true;
            break;
        }
        case {} when s[0] == (byte)'/' || isTypeNameChar(s[0]) || isUrlExtraChar(s[0]): {
            name = append(name, s[0]);
            s = consume(s[1..], 0);
            break;
        }
        case {} when s[0] is (byte)'%': {
            if (len(s) < 3 || !isHexChar(s[1]) || !isHexChar(s[2])) {
                return (new Token(), d.parseTypeNameError(s, 3));
            }
            name = append(name, s[0], s[1], s[2]);
            s = consume(s[3..], 0);
            break;
        }
        default: {
            return (new Token(), d.parseTypeNameError(s, 1));
        }}

    }

    if (!closed) {
        return (new Token(), ErrUnexpectedEOF);
    }

    var typeName = name;
    nint i = bytes.LastIndexByte(name, (byte)'/'); if (i != -1) {
        var urlPrefix = name.slice(0, i);
        typeName = name.slice(i + 1);

        if (len(urlPrefix) > 0 && urlPrefix[0] == '/') {
            return (new Token(), d.parseTypeNameError(s, 0));
        }
    }

    foreach (var (_, ident) in range(bytes.Split(typeName, [(byte)'.']))) {
        if (len(ident) == 0) {
            return (new Token(), d.parseTypeNameError(s, 0));
        }
    }

    foreach (var (_, b) in range(typeName)) {
        if (b == '%' || (b != '.' && isUrlExtraChar(b))) {
            return (new Token(), d.parseTypeNameError(s, 0));
        }
    }

    nint startPos = len(d.orig) - len(d.@in);
    nint endPos = len(d.orig) - len(s);
    d.@in = s;
    d.consume(0);

    return (new Token(
        kind: Name,
        attrs: (uint8)TypeName,
        pos: startPos,
        raw: d.orig.slice(startPos, endPos),
        str: ((@string)name)
    ), default);
}

internal static error parseTypeNameError⁔(/*this*/ ref Decoder d, slice<byte> s, nint numUnconsumedChars) {
    return d.newSyntaxError(
        "invalid type URL/extension field name: %s",
        d.@in.slice(0, len(d.@in) - len(s) + min(numUnconsumedChars, len(s))));
}

internal static bool isHexChar(byte b) {
    return ('0' <= b && b <= '9') || ('a' <= b && b <= 'f') || ('A' <= b && b <= 'F');
}

internal static bool isTypeNameChar(byte b) {
    return b == '-' || b == '_' || ('0' <= b && b <= '9') || ('a' <= b && b <= 'z') || ('A' <= b && b <= 'Z');
}

internal static bool isUrlExtraChar(byte b) {
    switch (b) {
    case (byte)'.' or (byte)'~' or (byte)'!' or (byte)'$' or (byte)'&' or (byte)'(' or (byte)')' or (byte)'*' or (byte)'+' or (byte)',' or (byte)';' or (byte)'=': {
        return true;
    }
    default: {
        return false;
    }}

}

internal static nint parseIdent(slice<byte> input, bool allowNeg) {
    nint size = default;

    var s = input;
    if (len(s) == 0) {
        return 0;
    }

    if (allowNeg && s[0] == '-') {
        s = s[1..];
        size++;
        if (len(s) == 0) {
            return 0;
        }
    }

    switch (ᐧ) {
    case {} when (s[0] == (byte)'_') || ((byte)'a' <= s[0] && s[0] <= (byte)'z') || ((byte)'A' <= s[0] && s[0] <= (byte)'Z'): {
        s = s[1..];
        size++;
        break;
    }
    default: {
        return 0;
    }}

    while (len(s) > 0 && (s[0] == '_' || 'a' <= s[0] && s[0] <= 'z' || 'A' <= s[0] && s[0] <= 'Z' || '0' <= s[0] && s[0] <= '9')) {
        s = s[1..];
        size++;
    }

    if (len(s) > 0 && !isDelim(s[0])) {
        return 0;
    }

    return size;
}

internal static (Token, error) parseScalar⁔(/*this*/ ref Decoder d) {
    if (d.@in[0] == '"' || d.@in[0] == '\'') {
        return d.parseStringValue();
    }

    {
        var (tok, ok) = d.parseLiteralValue(); if (ok) {
            return (tok, default);
        }
    }

    {
        var (tok, ok) = d.parseNumberValue(); if (ok) {
            return (tok, default);
        }
    }

    return (new Token(), d.newSyntaxError("invalid scalar value: %s", errId(d.@in)));
}

internal static (Token, bool) parseLiteralValue⁔(/*this*/ ref Decoder d) {
    nint size = parseIdent(d.@in, true);
    if (size == 0) {
        return (new Token(), false);
    }
    return (d.consumeToken(Scalar, size, literalValue), true);
}

internal static Token consumeToken⁔(/*this*/ ref Decoder d, Kind kind, nint size, uint8 attrs) {
    var tok = new Token(
        kind: kind,
        attrs: attrs,
        pos: len(d.orig) - len(d.@in),
        raw: d.@in.slice(0, size)
    );
    d.consume(size);
    return tok;
}

internal static error newSyntaxError⁔(/*this*/ ref Decoder d, @string f, params ꓸꓸꓸany xʗp) {
    var x = xʗp;

    var e = errors.New(f, x.ꓸꓸꓸ);
    var (line, column) = d.Position(len(d.orig) - len(d.@in));
    return errors.New("syntax error (line %d:%d): %v", line, column, e);
}

internal static (nint line, nint column) Position⁔(/*this*/ ref Decoder d, nint idx) {
    nint line = default;
    nint column = default;

    var b = d.orig.slice(0, idx);
    line = bytes.Count(b, slice<byte>("\n"u8)) + 1;
    nint i = bytes.LastIndexByte(b, (byte)'\n'); if (i >= 0) {
        b = b.slice(i + 1);
    }
    column = utf8.RuneCount(b) + 1;
    return (line, column);
}

internal static bool tryConsumeChar⁔(/*this*/ ref Decoder d, byte c) {
    if (len(d.@in) > 0 && d.@in[0] == c) {
        d.consume(1);
        return true;
    }
    return false;
}

internal static void consume⁔(/*this*/ ref Decoder d, nint n) {
    d.@in = consume(d.@in, n);
    return;
}

internal static slice<byte> consume(slice<byte> b, nint n) {
    b = b.slice(n);
    while (len(b) > 0) {
        switch (b[0]) {
        case (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t': {
            b = b[1..];
            break;
        }
        case (byte)'#': {
            nint i = bytes.IndexByte(b, (byte)'\n'); if (i >= 0) {
                b = b.slice(i + len("\n"));
            } else {
                b = default;
            }
            break;
        }
        default: {
            return b;
        }}

    }
    return b;
}

internal static slice<byte> errId(slice<byte> seq) {
    const nint maxLen = 32;
    for (nint i = 0; i < len(seq); ) {
        if (i > maxLen) {
            return append(seq.slice(0, i, i), ((@string)"…").ꓸꓸꓸ);
        }
        var (r, size) = utf8.DecodeRune(seq.slice(i));
        if (r > utf8.RuneSelf || (r != '/' && isDelim((byte)r))) {
            if (i == 0) {
                i = size;
            }
            return seq.slice(0, i, i);
        }
        i += size;
    }
    return seq;
}

internal static bool isDelim(byte c) {
    return !(c == '-' || c == '+' || c == '.' || c == '_' || ('a' <= c && c <= 'z') || ('A' <= c && c <= 'Z') || ('0' <= c && c <= '9'));
}

} // end text_package
