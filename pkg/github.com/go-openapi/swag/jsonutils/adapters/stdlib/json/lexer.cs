// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

using stdjson = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using strconv = strconv_package;
using conv = go.github.com.go_openapi.swag.conv_package;
using encoding;
using go.github.com.go_openapi.swag;
using json = encoding.json_package;

partial class json_package {

partial struct token {
    /*embed*/ public object Token;
}

internal static @string String⁔(/*this*/ token t) {
    if (t == invalidToken) {
        return "invalid token";
    }
    if (t == eofToken) {
        return "EOF";
    }

    return fmt.Sprintf("%v"u8, t.Token);
}

internal static tokenKind Kind⁔(/*this*/ token t) {
    switch (t.Token.type()) {
    case null: {
        return tokenNull;
    }
    case stdjson.Delim: {
        return tokenDelim;
    }
    case bool: {
        return tokenBool;
    }
    case float64: {
        return tokenFloat;
    }
    case stdjson.Number: {
        return tokenNumber;
    }
    case @string: {
        return tokenString;
    }
    default: {
        return tokenUndef;
    }}

}

internal static byte Delim⁔(/*this*/ token t) {
    var (r, ok) = t.Token._<stdjson.Delim>(ᐧ);
    if (!ok) {
        return 0;
    }

    return (byte)r;
}

partial struct tokenKind /*num:uint8*/;

internal static tokenKind tokenUndef => /* iota */ 0;
internal static tokenKind tokenString => 1;
internal static tokenKind tokenNumber => 2;
internal static tokenKind tokenFloat => 3;
internal static tokenKind tokenBool => 4;
internal static tokenKind tokenNull => 5;
internal static tokenKind tokenDelim => 6;

internal static token invalidToken = new token(
    Token: ((jsonꓸToken)new EmptyStruct())
);
internal static token eofToken = new token(
    Token: ((jsonꓸToken)(Ꮡ(new EmptyStruct())))
);
internal static token undefToken = new token(
    Token: ((jsonꓸToken)(uint8)0)
);

partial struct jlexer {
    internal ж<bytesReader> buf;
    internal ж<stdjson.Decoder> dec;
    internal error err;
    internal token next;
    internal nint depth;
    internal nint maxDepth;
}

partial struct bytesReader {
    internal slice<byte> buf;
    internal nint offset;
}

internal static void Reset⁔(/*this*/ ref bytesReader b) {
    b.buf = default;
    b.offset = 0;
}

internal static (nint, error) Read⁔(/*this*/ ref bytesReader b, slice<byte> p) {
    if (b.offset >= len(b.buf)) {
        return (0, io.EOF);
    }

    nint n = len(p);
    var buf = b.buf.slice(b.offset);
    nint m = len(buf);

    if (n >= m) {
        copy(p, buf);
        b.offset += m;

        return (m, default);
    }

    copy(p, buf.slice(0, n));
    b.offset += n;

    return (n, default);
}

internal static io.Reader _ᴛ2ʗ = new bytesReaderжReader(Ꮡ(new bytesReader()));

internal static ж<jlexer> newLexer(slice<byte> data) {
    var l = Ꮡ(new jlexer(
        next: undefToken,
        maxDepth: defaultMaxNestingDepth
    ));
    l.buf = Ꮡ(new bytesReader(
        buf: data
    ));
    l.dec = stdjson.NewDecoder(new bytesReaderжReader(l.buf));

    return l;
}

internal static void Reset⁔(/*this*/ ref jlexer l) {
    l.err = default;
    l.next = undefToken;
    l.depth = 0;
    l.maxDepth = defaultMaxNestingDepth;
    l.dec = default;
    l.buf = default;
}

internal static error Error⁔(/*this*/ ref jlexer l) {
    return l.err;
}

internal static void SetErr⁔(/*this*/ ref jlexer l, error err) {
    l.err = err;
}

internal static bool Ok⁔(/*this*/ ref jlexer l) {
    return l.err == nil;
}

internal static token NextToken⁔(/*this*/ ref jlexer l) {
    if (!l.Ok()) {
        return invalidToken;
    }

    if (l.next != undefToken) {
        var next = l.next;
        l.next = undefToken;

        return next;
    }

    return l.fetchToken();
}

internal static token PeekToken⁔(/*this*/ ref jlexer l) {
    if (l.next == undefToken) {
        l.next = l.fetchToken();
    }

    return l.next;
}

internal static void Skip⁔(/*this*/ ref jlexer l) {
    _ = l.NextToken();
}

internal static bool IsDelim⁔(/*this*/ ref jlexer l, byte c) {
    if (!l.Ok()) {
        return false;
    }

    var next = l.PeekToken();
    if (next.Kind() != tokenDelim) {
        return false;
    }

    if (next.Delim() != c) {
        return false;
    }

    return true;
}

internal static bool IsNull⁔(/*this*/ ref jlexer l) {
    if (!l.Ok()) {
        return false;
    }

    var next = l.PeekToken();

    return next.Kind() == tokenNull;
}

internal static void Delim⁔(/*this*/ ref jlexer l, byte c) {
    if (!l.Ok()) {
        return;
    }

    var tok = l.NextToken();
    if (tok.Kind() != tokenDelim) {
        l.err = fmt.Errorf("expected a delimiter token but got '%v': %w"u8, tok, ErrStdlib);

        return;
    }

    if (tok.Delim() != c) {
        l.err = fmt.Errorf("expected delimiter '%q' but got '%q': %w"u8, c, tok.Delim(), ErrStdlib);

        return;
    }

    switch (c) {
    case (byte)'{' or (byte)'[': {
        l.depth++;
        if (l.maxDepth > 0 && l.depth > l.maxDepth) {
            l.err = fmt.Errorf("maximum nesting depth of %d exceeded: %w"u8, l.maxDepth, ErrStdlib);
        }
        break;
    }
    case (byte)'}' or (byte)']': {
        l.depth--;
        break;
    }}

}

internal static void Null⁔(/*this*/ ref jlexer l) {
    if (!l.Ok()) {
        return;
    }

    var tok = l.NextToken();
    if (tok.Kind() != tokenNull) {
        l.err = fmt.Errorf("expected a null token but got '%v': %w"u8, tok, ErrStdlib);
    }
}

internal static any Number⁔(/*this*/ ref jlexer l) {
    if (!l.Ok()) {
        return (nint)0;
    }

    var tok = l.NextToken();

    switch (tok.Kind()) {
    case var ᴛ when ᴛ == tokenNumber: {
        @string n = tok.Token._<stdjson.Number>().String();
        var (f, _) = strconv.ParseFloat(n, 64);
        if (conv.IsFloat64AJSONInteger(f)) {
            return trunc<int64>(math.Trunc(f));
        }

        return f;
    }
    case var ᴛ when ᴛ == tokenFloat: {
        var f = tok.Token._<float64>();
        if (conv.IsFloat64AJSONInteger(f)) {
            return trunc<int64>(math.Trunc(f));
        }

        return f;
    }
    default: {
        l.err = fmt.Errorf("expected a number token but got '%v': %w"u8, tok, ErrStdlib);

        return (nint)0;
    }}

}

internal static bool Bool⁔(/*this*/ ref jlexer l) {
    if (!l.Ok()) {
        return false;
    }

    var tok = l.NextToken();
    if (tok.Kind() != tokenBool) {
        l.err = fmt.Errorf("expected a bool token but got '%v': %w"u8, tok, ErrStdlib);

        return false;
    }

    return tok.Token._<bool>();
}

internal static @string String⁔(/*this*/ ref jlexer l) {
    if (!l.Ok()) {
        return "";
    }

    var tok = l.NextToken();
    if (tok.Kind() != tokenString) {
        l.err = fmt.Errorf("expected a string token but got '%v': %w"u8, tok, ErrStdlib);

        return "";
    }

    return tok.Token._<@string>();
}

internal static token fetchToken⁔(/*this*/ ref jlexer l) {
    var (jtok, err) = l.dec.Token();
    if (err != nil) {
        if (errors.Is(err, io.EOF)) {
            return eofToken;
        }

        l.err = errors.Join(err, ErrStdlib);
        return invalidToken;
    }

    return new token(Token: jtok);
}

internal static Action setBuf⁔(/*this*/ ref jlexer l, slice<byte> data) {
    var (rdr, redeemBuf) = poolOfReaders.BorrowWithRedeem();
    l.buf = rdr;
    l.buf.buf = data;
    l.dec = stdjson.NewDecoder(new bytesReaderжReader(l.buf));

    return redeemBuf;
}

} // end json_package
