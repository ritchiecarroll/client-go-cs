// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using bytes = bytes_package;
using io = io_package;
using json = go.encoding.json_package;

partial class json_package {

partial struct Decoder {
    internal io.Reader r;
    internal slice<byte> buf;
    internal decodeState d;
    internal nint scanp;
    internal int64 scanned;
    internal scanner scan;
    internal error err;
    internal nint tokenState;
    internal slice<nint> tokenStack;
}

public static ж<Decoder> NewDecoder(io.Reader r) {
    return Ꮡ(new Decoder(r: r));
}

internal static void UseNumber⁔(/*this*/ ref Decoder dec) { dec.d.useNumber = true; }

internal static void DisallowUnknownFields⁔(/*this*/ ref Decoder dec) { dec.d.disallowUnknownFields = true; }

internal static error Decode⁔(/*this*/ ж<Decoder> Ꮡdec, any v) {
    ref var dec = ref Ꮡdec.DerefOrNull();

    if (dec.err != nil) {
        return dec.err;
    }

    var errΔ1 = dec.tokenPrepareForDecode(); if (errΔ1 != nil) {
        return errΔ1;
    }

    if (!dec.tokenValueAllowed()) {
        return new SyntaxErrorжerror(Ꮡ(new SyntaxError(msg: "not at beginning of value", Offset: dec.InputOffset())));
    }

    var (n, err) = Ꮡdec.readValue();
    if (err != nil) {
        return err;
    }
    Ꮡdec.Ꮡd.init(dec.buf.slice(dec.scanp, dec.scanp + n));
    dec.scanp += n;

    err = Ꮡdec.Ꮡd.unmarshal(v);

    dec.tokenValueEnd();

    return err;
}

internal static io.Reader Buffered⁔(/*this*/ ref Decoder dec) {
    return new bytes_ReaderжReader(bytes.NewReader(dec.buf.slice(dec.scanp)));
}

internal static (nint, error) readValue⁔(/*this*/ ж<Decoder> Ꮡdec) {
    ref var dec = ref Ꮡdec.DerefOrNull();

    dec.scan.reset();

    nint scanp = dec.scanp;
    error err = default;
Input:
    while (scanp >= 0) {
        for (; scanp < len(dec.buf); scanp++) {
            var c = dec.buf[scanp];
            dec.scan.bytes++;
            switch (dec.scan.step(Ꮡdec.Ꮡscan, c)) {
            case var ᴛ when ᴛ == scanEnd: {
                dec.scan.bytes--;
                goto break_Input;
                break;
            }
            case var ᴛ when ᴛ == scanEndObject || ᴛ == scanEndArray: {
                if (stateEndValue(Ꮡdec.Ꮡscan, (byte)' ') == scanEnd) {
                    scanp++;
                    goto break_Input;
                }
                break;
            }
            case var ᴛ when ᴛ == scanError: {
                dec.err = dec.scan.err;
                return (0, dec.scan.err);
            }}

        }

        if (err != nil) {
            if (AreEqual(err, io.EOF)) {
                if (dec.scan.step(Ꮡdec.Ꮡscan, (byte)' ') == scanEnd) {
                    goto break_Input;
                }
                if (nonSpace(dec.buf)) {
                    err = io.ErrUnexpectedEOF;
                }
            }
            dec.err = err;
            return (0, err);
        }

        nint n = scanp - dec.scanp;
        err = dec.refill();
        scanp = dec.scanp + n;
continue_Input:;
    }
break_Input:;
    return (scanp - dec.scanp, default);
}

internal static partial error refill⁔(/*this*/ ref Decoder dec) {
    if (dec.scanp > 0) {
        dec.scanned += (int64)dec.scanp;
        nint nΔ1 = copy(dec.buf, dec.buf.slice(dec.scanp));
        dec.buf = dec.buf.slice(0, nΔ1);
        dec.scanp = 0;
    }

    const nint minRead = 512;
    if (cap(dec.buf) - len(dec.buf) < minRead) {
        var newBuf = new slice<byte>(len(dec.buf), 2 * cap(dec.buf) + minRead);
        copy(newBuf, dec.buf);
        dec.buf = newBuf;
    }

    var (n, err) = dec.r.Read(dec.buf.slice(len(dec.buf), cap(dec.buf)));
    dec.buf = dec.buf.slice(0, len(dec.buf) + n);

    return err;
}

internal static bool nonSpace(slice<byte> b) {
    foreach (var (_, c) in range(b)) {
        if (!isSpace(c)) {
            return true;
        }
    }
    return false;
}

partial struct Encoder {
    internal io.Writer w;
    internal error err;
    internal bool escapeHTML;
    internal slice<byte> indentBuf;
    internal @string indentPrefix;
    internal @string indentValue;
}

public static ж<Encoder> NewEncoder(io.Writer w) {
    return Ꮡ(new Encoder(w: w, escapeHTML: true));
}

internal static error Encode⁔(/*this*/ ж<Encoder> Ꮡenc, any v) { GoFrame ᒐ = default; try {
    ref var enc = ref Ꮡenc.DerefOrNull();

    if (enc.err != nil) {
        return enc.err;
    }

    var e = newEncodeState();
    defer(ᏑencodeStatePool.Put, e.OrTypedNil(), ref ᒐ);

    var err = e.marshal(v, new encOpts(escapeHTML: enc.escapeHTML));
    if (err != nil) {
        return err;
    }

    e.of(encodeState.ᏑBuffer).WriteByte((byte)'\n');

    var b = e.of(encodeState.ᏑBuffer).Bytes();
    if (enc.indentPrefix != ""u8 || enc.indentValue != ""u8) {
        (enc.indentBuf, err) = appendIndent(enc.indentBuf[..0], b, enc.indentPrefix, enc.indentValue);
        if (err != nil) {
            return err;
        }
        b = enc.indentBuf;
    }
    (_, err) = enc.w.Write(b); if (err != nil) {
        enc.err = err;
    }
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void SetIndent⁔(/*this*/ ref Encoder enc, @string prefix, @string indent) {
    enc.indentPrefix = prefix;
    enc.indentValue = indent;
}

internal static void SetEscapeHTML⁔(/*this*/ ref Encoder enc, bool on) {
    enc.escapeHTML = on;
}

internal static Marshaler _ᴛ1ʗ = new json_RawMessageжMarshaler(((ж<RawMessage>)nil));
internal static Unmarshaler _ᴛ2ʗ = new json_RawMessageжUnmarshaler(((ж<RawMessage>)nil));

internal static UntypedInt tokenTopValue => iota;
internal static UntypedInt tokenArrayStart => 1;
internal static UntypedInt tokenArrayValue => 2;
internal static UntypedInt tokenArrayComma => 3;
internal static UntypedInt tokenObjectStart => 4;
internal static UntypedInt tokenObjectKey => 5;
internal static UntypedInt tokenObjectColon => 6;
internal static UntypedInt tokenObjectValue => 7;
internal static UntypedInt tokenObjectComma => 8;

internal static error tokenPrepareForDecode⁔(/*this*/ ref Decoder dec) {
    switch (dec.tokenState) {
    case var ᴛ when ᴛ == tokenArrayComma: {
        var (c, err) = dec.peek();
        if (err != nil) {
            return err;
        }
        if (c != ',') {
            return new SyntaxErrorжerror(Ꮡ(new SyntaxError("expected comma after array element", dec.InputOffset())));
        }
        dec.scanp++;
        dec.tokenState = tokenArrayValue;
        break;
    }
    case var ᴛ when ᴛ == tokenObjectColon: {
        var (c, err) = dec.peek();
        if (err != nil) {
            return err;
        }
        if (c != ':') {
            return new SyntaxErrorжerror(Ꮡ(new SyntaxError("expected colon after object key", dec.InputOffset())));
        }
        dec.scanp++;
        dec.tokenState = tokenObjectValue;
        break;
    }}

    return default;
}

internal static bool tokenValueAllowed⁔(/*this*/ ref Decoder dec) {
    switch (dec.tokenState) {
    case var ᴛ when ᴛ == tokenTopValue || ᴛ == tokenArrayStart || ᴛ == tokenArrayValue || ᴛ == tokenObjectValue: {
        return true;
    }}

    return false;
}

internal static void tokenValueEnd⁔(/*this*/ ref Decoder dec) {
    switch (dec.tokenState) {
    case var ᴛ when ᴛ == tokenArrayStart || ᴛ == tokenArrayValue: {
        dec.tokenState = tokenArrayComma;
        break;
    }
    case var ᴛ when ᴛ == tokenObjectValue: {
        dec.tokenState = tokenObjectComma;
        break;
    }}

}

internal static (jsonꓸToken, error) Token⁔(/*this*/ ж<Decoder> Ꮡdec) {
    ref var dec = ref Ꮡdec.DerefOrNull();

    for (;;) {
        var (c, err) = dec.peek();
        if (err != nil) {
            return (default, err);
        }
        var matchᴛ1 = false;
        if (c is (byte)'[') { matchᴛ1 = true;
            if (!dec.tokenValueAllowed()) {
                return dec.tokenError(c);
            }
            dec.scanp++;
            dec.tokenStack = append(dec.tokenStack, dec.tokenState);
            dec.tokenState = tokenArrayStart;
            return ((json.Delim)(rune)'[', default);
        }
        if (c is (byte)']') { matchᴛ1 = true;
            if (dec.tokenState != tokenArrayStart && dec.tokenState != tokenArrayComma) {
                return dec.tokenError(c);
            }
            dec.scanp++;
            dec.tokenState = dec.tokenStack[len(dec.tokenStack) - 1];
            dec.tokenStack = dec.tokenStack.slice(0, len(dec.tokenStack) - 1);
            dec.tokenValueEnd();
            return ((json.Delim)(rune)']', default);
        }
        if (c is (byte)'{') { matchᴛ1 = true;
            if (!dec.tokenValueAllowed()) {
                return dec.tokenError(c);
            }
            dec.scanp++;
            dec.tokenStack = append(dec.tokenStack, dec.tokenState);
            dec.tokenState = tokenObjectStart;
            return ((json.Delim)(rune)'{', default);
        }
        if (c is (byte)'}') { matchᴛ1 = true;
            if (dec.tokenState != tokenObjectStart && dec.tokenState != tokenObjectComma) {
                return dec.tokenError(c);
            }
            dec.scanp++;
            dec.tokenState = dec.tokenStack[len(dec.tokenStack) - 1];
            dec.tokenStack = dec.tokenStack.slice(0, len(dec.tokenStack) - 1);
            dec.tokenValueEnd();
            return ((json.Delim)(rune)'}', default);
        }
        if (c is (byte)':') { matchᴛ1 = true;
            if (dec.tokenState != tokenObjectColon) {
                return dec.tokenError(c);
            }
            dec.scanp++;
            dec.tokenState = tokenObjectValue;
            continue;
        }
        else if (c is (byte)',') { matchᴛ1 = true;
            if (dec.tokenState == tokenArrayComma) {
                dec.scanp++;
                dec.tokenState = tokenArrayValue;
                continue;
            }
            if (dec.tokenState == tokenObjectComma) {
                dec.scanp++;
                dec.tokenState = tokenObjectKey;
                continue;
            }
            return dec.tokenError(c);
        }
        else if (c is (byte)'"') { matchᴛ1 = true;
            if (dec.tokenState == tokenObjectStart || dec.tokenState == tokenObjectKey) {
                ref var x = ref heap(new @string(), out var Ꮡx);
                nint old = dec.tokenState;
                dec.tokenState = tokenTopValue;
                var errΔ3 = Ꮡdec.Decode(Ꮡx);
                dec.tokenState = old;
                if (errΔ3 != nil) {
                    return (default, errΔ3);
                }
                dec.tokenState = tokenObjectColon;
                return (x, default);
            }
            fallthrough = true;
        }
        if (fallthrough || !matchᴛ1) { /* default: */
            if (!dec.tokenValueAllowed()) {
                return dec.tokenError(c);
            }
            ref var x = ref heap<any>(out var Ꮡx);
            var errΔ4 = Ꮡdec.Decode(Ꮡx); if (errΔ4 != nil) {
                return (default, errΔ4);
            }
            return (x, default);
        }

    }
}

internal static (jsonꓸToken, error) tokenError⁔(/*this*/ ref Decoder dec, byte c) {
    @string context = default;
    switch (dec.tokenState) {
    case var ᴛ when ᴛ == tokenTopValue: {
        context = " looking for beginning of value";
        break;
    }
    case var ᴛ when ᴛ == tokenArrayStart || ᴛ == tokenArrayValue || ᴛ == tokenObjectValue: {
        context = " looking for beginning of value";
        break;
    }
    case var ᴛ when ᴛ == tokenArrayComma: {
        context = " after array element";
        break;
    }
    case var ᴛ when ᴛ == tokenObjectKey: {
        context = " looking for beginning of object key string";
        break;
    }
    case var ᴛ when ᴛ == tokenObjectColon: {
        context = " after object key";
        break;
    }
    case var ᴛ when ᴛ == tokenObjectComma: {
        context = " after object key:value pair";
        break;
    }}

    return (default, new SyntaxErrorжerror(Ꮡ(new SyntaxError("invalid character "u8 + quoteChar(c) + context, dec.InputOffset()))));
}

internal static bool More⁔(/*this*/ ref Decoder dec) {
    var (c, err) = dec.peek();
    return err == nil && c != ']' && c != '}';
}

internal static (byte, error) peek⁔(/*this*/ ref Decoder dec) {
    error err = default;
    for (;;) {
        for (nint i = dec.scanp; i < len(dec.buf); i++) {
            var c = dec.buf[i];
            if (isSpace(c)) {
                continue;
            }
            dec.scanp = i;
            return (c, default);
        }
        if (err != nil) {
            return (0, err);
        }
        err = dec.refill();
    }
}

internal static int64 InputOffset⁔(/*this*/ ref Decoder dec) {
    return dec.scanned + (int64)dec.scanp;
}

} // end json_package
