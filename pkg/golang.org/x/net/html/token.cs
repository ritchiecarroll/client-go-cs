// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bytes = bytes_package;
using errors = errors_package;
using io = io_package;
using strconv = strconv_package;
using strings = strings_package;
using atom = go.golang.org.x.net.html.atom_package;
using go.golang.org.x.net.html;
using ꓸꓸꓸstring = variadic<@string>;

partial class html_package {

partial struct TokenType /*num:uint32*/;

public static TokenType ErrorToken => /* iota */ 0;
public static TokenType TextToken => 1;
public static TokenType StartTagToken => 2;
public static TokenType EndTagToken => 3;
public static TokenType SelfClosingTagToken => 4;
public static TokenType CommentToken => 5;
public static TokenType DoctypeToken => 6;

public static error ErrBufferExceeded = errors.New("max buffer exceeded");

internal static @string String⁔(/*this*/ TokenType t) {
    switch (t) {
    case var ᴛ when ᴛ == ErrorToken: {
        return "Error";
    }
    case var ᴛ when ᴛ == TextToken: {
        return "Text";
    }
    case var ᴛ when ᴛ == StartTagToken: {
        return "StartTag";
    }
    case var ᴛ when ᴛ == EndTagToken: {
        return "EndTag";
    }
    case var ᴛ when ᴛ == SelfClosingTagToken: {
        return "SelfClosingTag";
    }
    case var ᴛ when ᴛ == CommentToken: {
        return "Comment";
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return "Doctype";
    }}

    return "Invalid("u8 + strconv.Itoa((nint)t) + ")"u8;
}

partial struct Attribute {
    public @string Namespace, Key, Val;
}

partial struct Token {
    public TokenType Type;
    public atom.Atom DataAtom;
    public @string Data;
    public slice<Attribute> Attr;
}

internal static @string tagString⁔(/*this*/ Token t) {
    if (len(t.Attr) == 0) {
        return t.Data;
    }
    var buf = bytes.NewBufferString(t.Data);
    foreach (var (_, a) in range(t.Attr)) {
        buf.WriteByte((byte)' ');
        buf.WriteString(a.Key);
        buf.WriteString(@"=""");
        escape(new bytes_Bufferжwriter(buf), a.Val);
        buf.WriteByte((byte)'"');
    }
    return buf.String();
}

internal static @string String⁔(/*this*/ Token t) {
    switch (t.Type) {
    case var ᴛ when ᴛ == ErrorToken: {
        return "";
    }
    case var ᴛ when ᴛ == TextToken: {
        return EscapeString(t.Data);
    }
    case var ᴛ when ᴛ == StartTagToken: {
        return "<"u8 + t.tagString() + ">"u8;
    }
    case var ᴛ when ᴛ == EndTagToken: {
        return "</"u8 + t.tagString() + ">"u8;
    }
    case var ᴛ when ᴛ == SelfClosingTagToken: {
        return "<"u8 + t.tagString() + "/>"u8;
    }
    case var ᴛ when ᴛ == CommentToken: {
        return "<!--"u8 + escapeCommentString(t.Data) + "-->"u8;
    }
    case var ᴛ when ᴛ == DoctypeToken: {
        return "<!DOCTYPE "u8 + EscapeString(t.Data) + ">"u8;
    }}

    return "Invalid("u8 + strconv.Itoa((nint)t.Type) + ")"u8;
}

partial struct span {
    internal nint start, end;
}

partial struct Tokenizer {
    internal io.Reader r;
    internal TokenType tt;
    internal error err;
    internal error readErr;
    internal span raw;
    internal slice<byte> buf;
    internal nint maxBuf;
    internal span data;
    internal array<span> pendingAttr = new(2);
    internal /*[2]*/ slice<array<span>> attr;
    internal map<@string, bool> attrNames;
    internal nint nAttrReturned;
    internal @string rawTag;
    internal bool textIsRaw;
    internal bool convertNUL;
    internal bool allowCDATA;
}

internal static void AllowCDATA⁔(/*this*/ ref Tokenizer z, bool allowCDATA) {
    z.allowCDATA = allowCDATA;
}

internal static void NextIsNotRawText⁔(/*this*/ ref Tokenizer z) {
    z.rawTag = "";
}

internal static error Err⁔(/*this*/ ref Tokenizer z) {
    if (z.tt != ErrorToken) {
        return default;
    }
    return z.err;
}

internal static byte readByte⁔(/*this*/ ref Tokenizer z) {
    if (z.raw.end >= len(z.buf)) {
        if (z.readErr != nil) {
            z.err = z.readErr;
            return 0;
        }
        nint c = cap(z.buf);
        nint d = z.raw.end - z.raw.start;
        slice<byte> buf1 = default;
        if (2 * d > c) {
            buf1 = new slice<byte>(d, 2 * c);
        } else {
            buf1 = z.buf.slice(0, d);
        }
        copy(buf1, z.buf.slice(z.raw.start, z.raw.end));
        nint xΔ1 = z.raw.start; if (xΔ1 != 0) {
            z.data.start -= xΔ1;
            z.data.end -= xΔ1;
            z.pendingAttr[0].start -= xΔ1;
            z.pendingAttr[0].end -= xΔ1;
            z.pendingAttr[1].start -= xΔ1;
            z.pendingAttr[1].end -= xΔ1;
            foreach (var i in range(len(z.attr))) {
                z.attr[i][0].start -= xΔ1;
                z.attr[i][0].end -= xΔ1;
                z.attr[i][1].start -= xΔ1;
                z.attr[i][1].end -= xΔ1;
            }
        }
        (z.raw.start, z.raw.end, z.buf) = (0, d, buf1.slice(0, d));
        nint n = default;
        (n, z.readErr) = readAtLeastOneByte(z.r, buf1.slice(d, cap(buf1)));
        if (n == 0) {
            z.err = z.readErr;
            return 0;
        }
        z.buf = buf1.slice(0, d + n);
    }
    var x = z.buf[z.raw.end];
    z.raw.end++;
    if (z.maxBuf > 0 && z.raw.end - z.raw.start >= z.maxBuf) {
        z.err = ErrBufferExceeded;
        return 0;
    }
    return x;
}

internal static slice<byte> Buffered⁔(/*this*/ ref Tokenizer z) {
    return z.buf.slice(z.raw.end);
}

internal static (nint, error) readAtLeastOneByte(io.Reader r, slice<byte> b) {
    for (nint i = 0; i < 100; i++) {
        var (n, err) = r.Read(b); if (n != 0 || err != nil) {
            return (n, err);
        }
    }
    return (0, io.ErrNoProgress);
}

internal static void skipWhiteSpace⁔(/*this*/ ref Tokenizer z) {
    if (z.err != nil) {
        return;
    }
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            return;
        }
        switch (c) {
        case (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t' or (byte)'\f': {
            break;
        }
        default: {
            z.raw.end--;
            return;
        }}

    }
}

internal static void readRawOrRCDATA⁔(/*this*/ ж<Tokenizer> Ꮡz) {
    ref var z = ref Ꮡz.DerefOrNull();

    if (z.rawTag == "script"u8) {
        Ꮡz.readScript();
        z.textIsRaw = true;
        z.rawTag = "";
        return;
    }
loop:
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            goto break_loop;
        }
        if (c != '<') {
            goto continue_loop;
        }
        c = z.readByte();
        if (z.err != nil) {
            goto break_loop;
        }
        if (c != '/') {
            z.raw.end--;
            goto continue_loop;
        }
        if (z.readRawEndTag() || z.err != nil) {
            goto break_loop;
        }
continue_loop:;
    }
break_loop:;
    z.data.end = z.raw.end;
    z.textIsRaw = z.rawTag != "textarea"u8 && z.rawTag != "title"u8;
    z.rawTag = "";
}

internal static bool readRawEndTag⁔(/*this*/ ref Tokenizer z) {
    for (nint i = 0; i < len(z.rawTag); i++) {
        var cΔ1 = z.readByte();
        if (z.err != nil) {
            return false;
        }
        if (cΔ1 != z.rawTag[i] && cΔ1 != (byte)(z.rawTag[i] - ((rune)'a' - (rune)'A'))) {
            z.raw.end--;
            return false;
        }
    }
    var c = z.readByte();
    if (z.err != nil) {
        return false;
    }
    switch (c) {
    case (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t' or (byte)'\f' or (byte)'/' or (byte)'>': {
        z.raw.end -= 3 + len(z.rawTag);
        return true;
    }}

    z.raw.end--;
    return false;
}

internal static void readScript⁔(/*this*/ ж<Tokenizer> Ꮡz) { GoFrame ᒐ = default; try {
    ref var z = ref Ꮡz.DerefOrNull();

    defer([GoFunc("(*Tokenizer).readScript.func1")] () => {
        Ꮡz.Value.data.end = Ꮡz.Value.raw.end;
    }, ref ᒐ);
    byte c = default;

scriptData:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    if (c == '<') {
        goto scriptDataLessThanSign;
    }
    goto scriptData;

scriptDataLessThanSign:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)'/': {
        goto scriptDataEndTagOpen;
        break;
    }
    case (byte)'!': {
        goto scriptDataEscapeStart;
        break;
    }}

    z.raw.end--;
    goto scriptData;

scriptDataEndTagOpen:
    if (z.readRawEndTag() || z.err != nil) {
        return;
    }
    goto scriptData;

scriptDataEscapeStart:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    if (c == '-') {
        goto scriptDataEscapeStartDash;
    }
    z.raw.end--;
    goto scriptData;

scriptDataEscapeStartDash:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    if (c == '-') {
        goto scriptDataEscapedDashDash;
    }
    z.raw.end--;
    goto scriptData;

scriptDataEscaped:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)'-': {
        goto scriptDataEscapedDash;
        break;
    }
    case (byte)'<': {
        goto scriptDataEscapedLessThanSign;
        break;
    }}

    goto scriptDataEscaped;

scriptDataEscapedDash:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)'-': {
        goto scriptDataEscapedDashDash;
        break;
    }
    case (byte)'<': {
        goto scriptDataEscapedLessThanSign;
        break;
    }}

    goto scriptDataEscaped;

scriptDataEscapedDashDash:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)'-': {
        goto scriptDataEscapedDashDash;
        break;
    }
    case (byte)'<': {
        goto scriptDataEscapedLessThanSign;
        break;
    }
    case (byte)'>': {
        goto scriptData;
        break;
    }}

    goto scriptDataEscaped;

scriptDataEscapedLessThanSign:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    if (c == '/') {
        goto scriptDataEscapedEndTagOpen;
    }
    if ('a' <= c && c <= 'z' || 'A' <= c && c <= 'Z') {
        goto scriptDataDoubleEscapeStart;
    }
    z.raw.end--;
    goto scriptData;

scriptDataEscapedEndTagOpen:
    if (z.readRawEndTag() || z.err != nil) {
        return;
    }
    goto scriptDataEscaped;

scriptDataDoubleEscapeStart:
    z.raw.end--;
    for (nint i = 0; i < len("script"); i++) {
        c = z.readByte();
        if (z.err != nil) {
            return;
        }
        if (c != builtin.LiteralByteAt("script"u8, i) && c != builtin.LiteralByteAt("SCRIPT"u8, i)) {
            z.raw.end--;
            goto scriptDataEscaped;
        }
    }
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t' or (byte)'\f' or (byte)'/' or (byte)'>': {
        goto scriptDataDoubleEscaped;
        break;
    }}

    z.raw.end--;
    goto scriptDataEscaped;

scriptDataDoubleEscaped:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)'-': {
        goto scriptDataDoubleEscapedDash;
        break;
    }
    case (byte)'<': {
        goto scriptDataDoubleEscapedLessThanSign;
        break;
    }}

    goto scriptDataDoubleEscaped;

scriptDataDoubleEscapedDash:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)'-': {
        goto scriptDataDoubleEscapedDashDash;
        break;
    }
    case (byte)'<': {
        goto scriptDataDoubleEscapedLessThanSign;
        break;
    }}

    goto scriptDataDoubleEscaped;

scriptDataDoubleEscapedDashDash:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (c) {
    case (byte)'-': {
        goto scriptDataDoubleEscapedDashDash;
        break;
    }
    case (byte)'<': {
        goto scriptDataDoubleEscapedLessThanSign;
        break;
    }
    case (byte)'>': {
        goto scriptData;
        break;
    }}

    goto scriptDataDoubleEscaped;

scriptDataDoubleEscapedLessThanSign:
    c = z.readByte();
    if (z.err != nil) {
        return;
    }
    if (c == '/') {
        goto scriptDataDoubleEscapeEnd;
    }
    z.raw.end--;
    goto scriptDataDoubleEscaped;

scriptDataDoubleEscapeEnd:
    if (z.readRawEndTag()) {
        z.raw.end += len("</script>");
        goto scriptDataEscaped;
    }
    if (z.err != nil) {
        return;
    }
    goto scriptDataDoubleEscaped;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void readComment⁔(/*this*/ ж<Tokenizer> Ꮡz) { GoFrame ᒐ = default; try {
    ref var z = ref Ꮡz.DerefOrNull();

    z.data.start = z.raw.end;
    defer([GoFunc("(*Tokenizer).readComment.func1")] () => {
        if (Ꮡz.Value.data.end < Ꮡz.Value.data.start) {
            Ꮡz.Value.data.end = Ꮡz.Value.data.start;
        }
    }, ref ᒐ);

    nint dashCount = default;
    var beginning = true;
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            z.data.end = z.calculateAbruptCommentDataEnd();
            return;
        }
        switch (c) {
        case (byte)'-': {
            dashCount++;
            continue;
            break;
        }
        case (byte)'>': {
            if (dashCount >= 2 || beginning) {
                z.data.end = z.raw.end - len("-->");
                return;
            }
            break;
        }
        case (byte)'!': {
            if (dashCount >= 2) {
                c = z.readByte();
                if (z.err != nil) {
                    z.data.end = z.calculateAbruptCommentDataEnd();
                    return;
                } else if (c == '>') {
                    z.data.end = z.raw.end - len("--!>");
                    return;
                } else if (c == '-') {
                    dashCount = 1;
                    beginning = false;
                    continue;
                }
            }
            break;
        }}

        dashCount = 0;
        beginning = false;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static nint calculateAbruptCommentDataEnd⁔(/*this*/ ref Tokenizer z) {
    var raw = z.Raw();
    const nint prefixLen = /* len("<!--") */ 4;
    if (len(raw) >= prefixLen) {
        raw = raw[(int)(prefixLen)..];
        if (hasSuffix(raw, "--!")) {
            return z.raw.end - 3;
        } else if (hasSuffix(raw, "--")) {
            return z.raw.end - 2;
        } else if (hasSuffix(raw, "-")) {
            return z.raw.end - 1;
        }
    }
    return z.raw.end;
}

internal static bool hasSuffix(slice<byte> b, @string suffix) {
    if (len(b) < len(suffix)) {
        return false;
    }
    b = b.slice(len(b) - len(suffix));
    foreach (var i in range(len(b))) {
        if (b[i] != suffix[i]) {
            return false;
        }
    }
    return true;
}

internal static void readUntilCloseAngle⁔(/*this*/ ref Tokenizer z) {
    z.data.start = z.raw.end;
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            z.data.end = z.raw.end;
            return;
        }
        if (c == '>') {
            z.data.end = z.raw.end - len(">");
            return;
        }
    }
}

internal static TokenType readMarkupDeclaration⁔(/*this*/ ж<Tokenizer> Ꮡz) {
    ref var z = ref Ꮡz.DerefOrNull();

    z.data.start = z.raw.end;
    array<byte> c = new(2);
    for (nint i = 0; i < 2; i++) {
        c[i] = z.readByte();
        if (z.err != nil) {
            z.data.end = z.raw.end;
            if (i == 1 && c[0] == '>') {
                z.data.end--;
            }
            return CommentToken;
        }
    }
    if (c[0] == '-' && c[1] == '-') {
        Ꮡz.readComment();
        return CommentToken;
    }
    z.raw.end -= 2;
    if (z.readDoctype()) {
        return DoctypeToken;
    }
    if (z.allowCDATA && z.readCDATA()) {
        z.convertNUL = true;
        return TextToken;
    }
    z.readUntilCloseAngle();
    return CommentToken;
}

internal static bool readDoctype⁔(/*this*/ ref Tokenizer z) {
    @string s = "DOCTYPE";
    for (nint i = 0; i < len(s); i++) {
        var c = z.readByte();
        if (z.err != nil) {
            if (AreEqual(z.err, io.EOF)) {
                z.raw.end = z.data.start;
                z.err = default;
                return false;
            }
            z.data.end = z.raw.end;
            return false;
        }
        if (c != s[i] && c != (byte)(s[i] + ((rune)'a' - (rune)'A'))) {
            z.raw.end = z.data.start;
            return false;
        }
    }
    z.skipWhiteSpace(); if (z.err != nil) {
        z.data.start = z.raw.end;
        z.data.end = z.raw.end;
        return true;
    }
    z.readUntilCloseAngle();
    return true;
}

internal static bool readCDATA⁔(/*this*/ ref Tokenizer z) {
    @string s = "[CDATA[";
    for (nint i = 0; i < len(s); i++) {
        var c = z.readByte();
        if (z.err != nil) {
            if (AreEqual(z.err, io.EOF)) {
                z.raw.end = z.data.start;
                z.err = default;
                return false;
            }
            z.data.end = z.raw.end;
            return false;
        }
        if (c != s[i]) {
            z.raw.end = z.data.start;
            return false;
        }
    }
    z.data.start = z.raw.end;
    nint brackets = 0;
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            z.data.end = z.raw.end;
            return true;
        }
        switch (c) {
        case (byte)']': {
            brackets++;
            break;
        }
        case (byte)'>': {
            if (brackets >= 2) {
                z.data.end = z.raw.end - len("]]>");
                return true;
            }
            brackets = 0;
            break;
        }
        default: {
            brackets = 0;
            break;
        }}

    }
}

internal static bool startTagIn⁔(/*this*/ ref Tokenizer z, params ꓸꓸꓸstring ssʗp) {
    var ss = ssʗp.sslice();

loop:
    foreach (var (_, s) in range(ss)) {
        if (z.data.end - z.data.start != len(s)) {
            goto continue_loop;
        }
        for (nint i = 0; i < len(s); i++) {
            var c = z.buf[z.data.start + i];
            if ('A' <= c && c <= 'Z') {
                c += (byte)((rune)'a' - (rune)'A');
            }
            if (c != s[i]) {
                goto continue_loop;
            }
        }
        return true;
continue_loop:;
    }
break_loop:;
    return false;
}

internal static TokenType readStartTag⁔(/*this*/ ref Tokenizer z) {
    z.readTag(true);
    if (z.err != nil) {
        return ErrorToken;
    }
    var (c, raw) = (z.buf[z.data.start], false);
    if ('A' <= c && c <= 'Z') {
        c += (byte)((rune)'a' - (rune)'A');
    }
    switch (c) {
    case (byte)'i': {
        raw = z.startTagIn("iframe");
        break;
    }
    case (byte)'n': {
        raw = z.startTagIn("noembed", "noframes", "noscript");
        break;
    }
    case (byte)'p': {
        raw = z.startTagIn("plaintext");
        break;
    }
    case (byte)'s': {
        raw = z.startTagIn("script", "style");
        break;
    }
    case (byte)'t': {
        raw = z.startTagIn("textarea", "title");
        break;
    }
    case (byte)'x': {
        raw = z.startTagIn("xmp");
        break;
    }}

    if (raw) {
        z.rawTag = strings.ToLower((@string)(z.buf.slice(z.data.start, z.data.end)));
    }
    nint nAttrs = len(z.attr);
    if (z.err == nil && z.buf[z.raw.end - 2] == '/' && (nAttrs == 0 || z.raw.end - 2 != z.attr[nAttrs - 1][1].end - 1)) {
        return SelfClosingTagToken;
    }
    return StartTagToken;
}

internal static void readTag⁔(/*this*/ ref Tokenizer z, bool saveAttr) {
    z.attr = GoReflect.WithElemDims(z.attr[..0], 2);
    z.nAttrReturned = 0;
    clear(z.attrNames);
    z.readTagName();
    z.skipWhiteSpace(); if (z.err != nil) {
        return;
    }
    for (;;) {
        var c = z.readByte();
        if (z.err != nil || c == '>') {
            break;
        }
        z.raw.end--;
        z.readTagAttrKey();
        z.readTagAttrVal();
        @string key = (@string)lower(bytes.Clone(z.buf.slice(z.pendingAttr[0].start, z.pendingAttr[0].end)));
        if (saveAttr && z.pendingAttr[0].start != z.pendingAttr[0].end && !z.attrNames[key]) {
            z.attr = append(z.attr, z.pendingAttr.Clone());
            z.attrNames[key] = true;
        }
        z.skipWhiteSpace(); if (z.err != nil) {
            break;
        }
    }
}

internal static void readTagName⁔(/*this*/ ref Tokenizer z) {
    z.data.start = z.raw.end - 1;
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            z.data.end = z.raw.end;
            return;
        }
        switch (c) {
        case (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t' or (byte)'\f': {
            z.data.end = z.raw.end - 1;
            return;
        }
        case (byte)'/' or (byte)'>': {
            z.raw.end--;
            z.data.end = z.raw.end;
            return;
        }}

    }
}

internal static void readTagAttrKey⁔(/*this*/ ref Tokenizer z) {
    z.pendingAttr[0].start = z.raw.end;
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            z.pendingAttr[0].end = z.raw.end;
            return;
        }
        var matchᴛ1 = false;
        if (c is (byte)'=') {
            if (z.pendingAttr[0].start + 1 == z.raw.end) {
                continue;
            }
            fallthrough = true;
        }
        if (fallthrough || !matchᴛ1 && (c is (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t' or (byte)'\f' or (byte)'/' or (byte)'>')) { matchᴛ1 = true;
            z.raw.end--;
            z.pendingAttr[0].end = z.raw.end;
            return;
        }

    }
}

internal static void readTagAttrVal⁔(/*this*/ ref Tokenizer z) {
    z.pendingAttr[1].start = z.raw.end;
    z.pendingAttr[1].end = z.raw.end;
    z.skipWhiteSpace(); if (z.err != nil) {
        return;
    }
    var c = z.readByte();
    if (z.err != nil) {
        return;
    }
    if (c == '/') {
        return;
    }
    if (c != '=') {
        z.raw.end--;
        return;
    }
    z.skipWhiteSpace(); if (z.err != nil) {
        return;
    }
    var quote = z.readByte();
    if (z.err != nil) {
        return;
    }
    switch (quote) {
    case (byte)'>': {
        z.raw.end--;
        return;
    }
    case (byte)'\'' or (byte)'"': {
        z.pendingAttr[1].start = z.raw.end;
        for (;;) {
            var cΔ3 = z.readByte();
            if (z.err != nil) {
                z.pendingAttr[1].end = z.raw.end;
                return;
            }
            if (cΔ3 == quote) {
                z.pendingAttr[1].end = z.raw.end - 1;
                return;
            }
        }
        break;
    }
    default: {
        z.pendingAttr[1].start = z.raw.end - 1;
        for (;;) {
            var cΔ4 = z.readByte();
            if (z.err != nil) {
                z.pendingAttr[1].end = z.raw.end;
                return;
            }
            switch (cΔ4) {
            case (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t' or (byte)'\f': {
                z.pendingAttr[1].end = z.raw.end - 1;
                return;
            }
            case (byte)'>': {
                z.raw.end--;
                z.pendingAttr[1].end = z.raw.end;
                return;
            }}

        }
        break;
    }}

}

internal static TokenType Next⁔(/*this*/ ж<Tokenizer> Ꮡz) {
    ref var z = ref Ꮡz.DerefOrNull();

    z.raw.start = z.raw.end;
    z.data.start = z.raw.end;
    z.data.end = z.raw.end;
    if (z.err != nil) {
        z.tt = ErrorToken;
        return z.tt;
    }
    if (z.rawTag != ""u8) {
        if (z.rawTag == "plaintext"u8) {
            while (z.err == nil) {
                z.readByte();
            }
            z.data.end = z.raw.end;
            z.textIsRaw = true;
        } else {
            Ꮡz.readRawOrRCDATA();
        }
        if (z.data.end > z.data.start) {
            z.tt = TextToken;
            z.convertNUL = true;
            return z.tt;
        }
    }
    z.textIsRaw = false;
    z.convertNUL = false;

loop:
    for (;;) {
        var c = z.readByte();
        if (z.err != nil) {
            goto break_loop;
        }
        if (c != '<') {
            goto continue_loop;
        }

        c = z.readByte();
        if (z.err != nil) {
            goto break_loop;
        }
        TokenType tokenType = default;
        switch (ᐧ) {
        case {} when (byte)'a' <= c && c <= (byte)'z' || (byte)'A' <= c && c <= (byte)'Z': {
            tokenType = StartTagToken;
            break;
        }
        case {} when c is (byte)'/': {
            tokenType = EndTagToken;
            break;
        }
        case {} when c == (byte)'!' || c == (byte)'?': {
            tokenType = CommentToken;
            break;
        }
        default: {
            z.raw.end--;
            continue;
            break;
        }}

        nint x = z.raw.end - len("<a"); if (z.raw.start < x) {
            z.raw.end = x;
            z.data.end = x;
            z.tt = TextToken;
            return z.tt;
        }
        switch (tokenType) {
        case var ᴛ when ᴛ == StartTagToken: {
            z.tt = z.readStartTag();
            return z.tt;
        }
        case var ᴛ when ᴛ == EndTagToken: {
            c = z.readByte();
            if (z.err != nil) {
                goto break_loop;
            }
            if (c == '>') {
                z.tt = CommentToken;
                return z.tt;
            }
            if ('a' <= c && c <= 'z' || 'A' <= c && c <= 'Z') {
                z.readTag(false);
                if (z.err != nil) {
                    z.tt = ErrorToken;
                } else {
                    z.tt = EndTagToken;
                }
                return z.tt;
            }
            z.raw.end--;
            z.readUntilCloseAngle();
            z.tt = CommentToken;
            return z.tt;
        }
        case var ᴛ when ᴛ == CommentToken: {
            if (c == '!') {
                z.tt = Ꮡz.readMarkupDeclaration();
                return z.tt;
            }
            z.raw.end--;
            z.readUntilCloseAngle();
            z.tt = CommentToken;
            return z.tt;
        }}

continue_loop:;
    }
break_loop:;
    if (z.raw.start < z.raw.end) {
        z.data.end = z.raw.end;
        z.tt = TextToken;
        return z.tt;
    }
    z.tt = ErrorToken;
    return z.tt;
}

internal static slice<byte> Raw⁔(/*this*/ ref Tokenizer z) {
    return z.buf.slice(z.raw.start, z.raw.end);
}

internal static slice<byte> convertNewlines(slice<byte> s) {
    foreach (var (i, c) in range(s)) {
        if (c != '\r') {
            continue;
        }

        nint src = i + 1;
        if (src >= len(s) || s[src] != '\n') {
            s[i] = (byte)'\n';
            continue;
        }

        nint dst = i;
        while (src < len(s)) {
            if (s[src] == '\r') {
                if (src + 1 < len(s) && s[src + 1] == '\n') {
                    src++;
                }
                s[dst] = (byte)'\n';
            } else {
                s[dst] = s[src];
            }
            src++;
            dst++;
        }
        return s.slice(0, dst);
    }
    return s;
}

internal static slice<byte> nul = slice<byte>("\x00"u8);
internal static slice<byte> replacement = slice<byte>("\ufffd"u8);

internal static slice<byte> Text⁔(/*this*/ ref Tokenizer z) {
    switch (z.tt) {
    case var ᴛ when ᴛ == TextToken || ᴛ == CommentToken || ᴛ == DoctypeToken: {
        var s = z.buf.slice(z.data.start, z.data.end);
        z.data.start = z.raw.end;
        z.data.end = z.raw.end;
        s = convertNewlines(s);
        if ((z.convertNUL || z.tt == CommentToken) && bytes.Contains(s, nul)) {
            s = bytes.Replace(s, nul, replacement, -1);
        }
        if (!z.textIsRaw) {
            s = unescape(s, false);
        }
        return s;
    }}

    return default;
}

internal static (slice<byte> name, bool hasAttr) TagName⁔(/*this*/ ref Tokenizer z) {
    if (z.data.start < z.data.end) {
        switch (z.tt) {
        case var ᴛ when ᴛ == StartTagToken || ᴛ == EndTagToken || ᴛ == SelfClosingTagToken: {
            var s = bytes.ReplaceAll(z.buf.slice(z.data.start, z.data.end), nul, replacement);
            z.data.start = z.raw.end;
            z.data.end = z.raw.end;
            return (lower(s), z.nAttrReturned < len(z.attr));
        }}

    }
    return (default, false);
}

internal static (slice<byte> key, slice<byte> val, bool moreAttr) TagAttr⁔(/*this*/ ref Tokenizer z) {
    slice<byte> key = default;
    slice<byte> val = default;

    if (z.nAttrReturned < len(z.attr)) {
        switch (z.tt) {
        case var ᴛ when ᴛ == StartTagToken || ᴛ == SelfClosingTagToken: {
            var x = z.attr[z.nAttrReturned].Clone();
            z.nAttrReturned++;
            key = bytes.ReplaceAll(z.buf.slice(x[0].start, x[0].end), nul, replacement);
            val = bytes.ReplaceAll(z.buf.slice(x[1].start, x[1].end), nul, replacement);
            return (lower(key), unescape(convertNewlines(val), true), z.nAttrReturned < len(z.attr));
        }}

    }
    return (default, default, false);
}

internal static Token Token⁔(/*this*/ ref Tokenizer z) {
    var t = new Token(Type: z.tt);
    switch (z.tt) {
    case var ᴛ when ᴛ == TextToken || ᴛ == CommentToken || ᴛ == DoctypeToken: {
        t.Data = (@string)z.Text();
        break;
    }
    case var ᴛ when ᴛ == StartTagToken || ᴛ == SelfClosingTagToken || ᴛ == EndTagToken: {
        var (name, moreAttr) = z.TagName();
        while (moreAttr) {
            slice<byte> key = default, val = default;
            (key, val, moreAttr) = z.TagAttr();
            t.Attr = append(t.Attr, new Attribute("", atom.String(key), (@string)val));
        }
        var a = atom.Lookup(name); if (a != 0) {
            (t.DataAtom, t.Data) = (a, a.String());
        } else {
            (t.DataAtom, t.Data) = (0, (@string)name);
        }
        break;
    }}

    return t;
}

internal static void SetMaxBuf⁔(/*this*/ ref Tokenizer z, nint n) {
    z.maxBuf = n;
}

public static ж<Tokenizer> NewTokenizer(io.Reader r) {
    return NewTokenizerFragment(r, "");
}

public static ж<Tokenizer> NewTokenizerFragment(io.Reader r, @string contextTag) {
    var z = Ꮡ(new Tokenizer(
        r: r,
        buf: new slice<byte>(0, 4096),
        attrNames: new map<@string, bool>()
    ));
    if (contextTag != ""u8) {
        @string s = strings.ToLower(contextTag);
        switch (ᐧ) {
        case {} when s == "title"u8 || s == "textarea"u8: {
            z.rawTag = s;
            break;
        }
        case {} when s == "style"u8 || s == "xmp"u8 || s == "iframe"u8 || s == "noembed"u8 || s == "noframes"u8 || s == "script"u8 || s == "noscript"u8 || s == "plaintext"u8: {
            z.rawTag = "plaintext";
            break;
        }}

    }
    return z;
}

} // end html_package
