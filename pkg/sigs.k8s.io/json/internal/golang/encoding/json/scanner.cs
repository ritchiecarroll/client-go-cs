// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using strconv = strconv_package;
using sync = sync_package;

partial class json_package {

public static bool Valid(slice<byte> data) { GoFrame ᒐ = default; try {
    var scan = newScanner();
    defer(freeScanner, scan, ref ᒐ);
    return checkValid(data, scan) == nil;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error checkValid(slice<byte> data, ж<scanner> Ꮡscan) {
    ref var scan = ref Ꮡscan.DerefOrNull();

    scan.reset();
    foreach (var (_, c) in range(data)) {
        scan.bytes++;
        if (scan.step(Ꮡscan, c) == scanError) {
            return scan.err;
        }
    }
    if (Ꮡscan.eof() == scanError) {
        return scan.err;
    }
    return default;
}

partial struct SyntaxError {
    internal @string msg;
    public int64 Offset;
}

internal static @string Error⁔(/*this*/ ref SyntaxError e) { return e.msg; }

partial struct scanner {
    internal Func<ж<scanner>, byte, nint> step;
    internal bool endTop;
    internal slice<nint> parseState;
    internal error err;
    internal int64 bytes;
}

internal static readonly ж<sync.Pool> ᏑscannerPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func1")] () => Ꮡ(new scanner())
));
internal static ref sync.Pool scannerPool => ref ((StaticBox<sync.Pool>)ᏑscannerPool).ValueSlot;

internal static ж<scanner> newScanner() {
    var scan = ᏑscannerPool.Get()._<ж<scanner>>();
    scan.bytes = 0;
    scan.reset();
    return scan;
}

internal static void freeScanner(ж<scanner> Ꮡscan) {
    ref var scan = ref Ꮡscan.DerefOrNull();

    if (len(scan.parseState) > 1024) {
        scan.parseState = default;
    }
    ᏑscannerPool.Put(Ꮡscan.OrTypedNil());
}

internal static UntypedInt scanContinue => iota;
internal static UntypedInt scanBeginLiteral => 1;
internal static UntypedInt scanBeginObject => 2;
internal static UntypedInt scanObjectKey => 3;
internal static UntypedInt scanObjectValue => 4;
internal static UntypedInt scanEndObject => 5;
internal static UntypedInt scanBeginArray => 6;
internal static UntypedInt scanArrayValue => 7;
internal static UntypedInt scanEndArray => 8;
internal static UntypedInt scanSkipSpace => 9;
internal static UntypedInt scanEnd => 10;
internal static UntypedInt scanError => 11;

internal static UntypedInt parseObjectKey => iota;
internal static UntypedInt parseObjectValue => 1;
internal static UntypedInt parseArrayValue => 2;

internal static UntypedInt maxNestingDepth => 10000;

internal static void reset⁔(/*this*/ ref scanner s) {
    s.step = stateBeginValue;
    s.parseState = s.parseState[0..0];
    s.err = default;
    s.endTop = false;
}

internal static partial nint eof⁔(/*this*/ ж<scanner> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.err != nil) {
        return scanError;
    }
    if (s.endTop) {
        return scanEnd;
    }
    s.step(Ꮡs, (byte)' ');
    if (s.endTop) {
        return scanEnd;
    }
    if (s.err == nil) {
        s.err = new SyntaxErrorжerror(Ꮡ(new SyntaxError("unexpected end of JSON input", s.bytes)));
    }
    return scanError;
}

internal static nint pushParseState⁔(/*this*/ ref scanner s, byte c, nint newParseState, nint successState) {
    s.parseState = append(s.parseState, newParseState);
    if (len(s.parseState) <= maxNestingDepth) {
        return successState;
    }
    return s.error(c, "exceeded max depth");
}

internal static void popParseState⁔(/*this*/ ref scanner s) {
    nint n = len(s.parseState) - 1;
    s.parseState = s.parseState.slice(0, n);
    if (n == 0) {
        s.step = stateEndTop;
        s.endTop = true;
    } else {
        s.step = stateEndValue;
    }
}

internal static bool isSpace(byte c) {
    return c <= ' ' && (c == ' ' || c == '\t' || c == '\r' || c == '\n');
}

internal static nint stateBeginValueOrEmpty(ж<scanner> s, byte c) {
    if (isSpace(c)) {
        return scanSkipSpace;
    }
    if (c == ']') {
        return stateEndValue(s, c);
    }
    return stateBeginValue(s, c);
}

internal static nint stateBeginValue(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (isSpace(c)) {
        return scanSkipSpace;
    }
    switch (c) {
    case (byte)'{': {
        s.step = stateBeginStringOrEmpty;
        return s.pushParseState(c, parseObjectKey, scanBeginObject);
    }
    case (byte)'[': {
        s.step = stateBeginValueOrEmpty;
        return s.pushParseState(c, parseArrayValue, scanBeginArray);
    }
    case (byte)'"': {
        s.step = stateInString;
        return scanBeginLiteral;
    }
    case (byte)'-': {
        s.step = stateNeg;
        return scanBeginLiteral;
    }
    case (byte)'0': {
        s.step = state0;
        return scanBeginLiteral;
    }
    case (byte)'t': {
        s.step = stateT;
        return scanBeginLiteral;
    }
    case (byte)'f': {
        s.step = stateF;
        return scanBeginLiteral;
    }
    case (byte)'n': {
        s.step = stateN;
        return scanBeginLiteral;
    }}

    if ('1' <= c && c <= '9') {
        s.step = state1;
        return scanBeginLiteral;
    }
    return s.error(c, "looking for beginning of value");
}

internal static nint stateBeginStringOrEmpty(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (isSpace(c)) {
        return scanSkipSpace;
    }
    if (c == '}') {
        nint n = len(s.parseState);
        s.parseState[n - 1] = parseObjectValue;
        return stateEndValue(Ꮡs, c);
    }
    return stateBeginString(Ꮡs, c);
}

internal static nint stateBeginString(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (isSpace(c)) {
        return scanSkipSpace;
    }
    if (c == '"') {
        s.step = stateInString;
        return scanBeginLiteral;
    }
    return s.error(c, "looking for beginning of object key string");
}

internal static nint stateEndValue(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    nint n = len(s.parseState);
    if (n == 0) {
        s.step = stateEndTop;
        s.endTop = true;
        return stateEndTop(Ꮡs, c);
    }
    if (isSpace(c)) {
        s.step = stateEndValue;
        return scanSkipSpace;
    }
    nint ps = s.parseState[n - 1];
    switch (ps) {
    case var ᴛ when ᴛ == parseObjectKey: {
        if (c == ':') {
            s.parseState[n - 1] = parseObjectValue;
            s.step = stateBeginValue;
            return scanObjectKey;
        }
        return s.error(c, "after object key");
    }
    case var ᴛ when ᴛ == parseObjectValue: {
        if (c == ',') {
            s.parseState[n - 1] = parseObjectKey;
            s.step = stateBeginString;
            return scanObjectValue;
        }
        if (c == '}') {
            s.popParseState();
            return scanEndObject;
        }
        return s.error(c, "after object key:value pair");
    }
    case var ᴛ when ᴛ == parseArrayValue: {
        if (c == ',') {
            s.step = stateBeginValue;
            return scanArrayValue;
        }
        if (c == ']') {
            s.popParseState();
            return scanEndArray;
        }
        return s.error(c, "after array element");
    }}

    return s.error(c, "");
}

internal static nint stateEndTop(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (!isSpace(c)) {
        s.error(c, "after top-level value");
    }
    return scanEnd;
}

internal static nint stateInString(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == '"') {
        s.step = stateEndValue;
        return scanContinue;
    }
    if (c == '\\') {
        s.step = stateInStringEsc;
        return scanContinue;
    }
    if (c < 0x20) {
        return s.error(c, "in string literal");
    }
    return scanContinue;
}

internal static nint stateInStringEsc(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    switch (c) {
    case (byte)'b' or (byte)'f' or (byte)'n' or (byte)'r' or (byte)'t' or (byte)'\\' or (byte)'/' or (byte)'"': {
        s.step = stateInString;
        return scanContinue;
    }
    case (byte)'u': {
        s.step = stateInStringEscU;
        return scanContinue;
    }}

    return s.error(c, "in string escape code");
}

internal static nint stateInStringEscU(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9' || 'a' <= c && c <= 'f' || 'A' <= c && c <= 'F') {
        s.step = stateInStringEscU1;
        return scanContinue;
    }
    return s.error(c, "in \\u hexadecimal character escape");
}

internal static nint stateInStringEscU1(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9' || 'a' <= c && c <= 'f' || 'A' <= c && c <= 'F') {
        s.step = stateInStringEscU12;
        return scanContinue;
    }
    return s.error(c, "in \\u hexadecimal character escape");
}

internal static nint stateInStringEscU12(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9' || 'a' <= c && c <= 'f' || 'A' <= c && c <= 'F') {
        s.step = stateInStringEscU123;
        return scanContinue;
    }
    return s.error(c, "in \\u hexadecimal character escape");
}

internal static nint stateInStringEscU123(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9' || 'a' <= c && c <= 'f' || 'A' <= c && c <= 'F') {
        s.step = stateInString;
        return scanContinue;
    }
    return s.error(c, "in \\u hexadecimal character escape");
}

internal static nint stateNeg(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == '0') {
        s.step = state0;
        return scanContinue;
    }
    if ('1' <= c && c <= '9') {
        s.step = state1;
        return scanContinue;
    }
    return s.error(c, "in numeric literal");
}

internal static nint state1(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9') {
        s.step = state1;
        return scanContinue;
    }
    return state0(Ꮡs, c);
}

internal static nint state0(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == '.') {
        s.step = stateDot;
        return scanContinue;
    }
    if (c == 'e' || c == 'E') {
        s.step = stateE;
        return scanContinue;
    }
    return stateEndValue(Ꮡs, c);
}

internal static nint stateDot(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9') {
        s.step = stateDot0;
        return scanContinue;
    }
    return s.error(c, "after decimal point in numeric literal");
}

internal static nint stateDot0(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9') {
        return scanContinue;
    }
    if (c == 'e' || c == 'E') {
        s.step = stateE;
        return scanContinue;
    }
    return stateEndValue(Ꮡs, c);
}

internal static nint stateE(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == '+' || c == '-') {
        s.step = stateESign;
        return scanContinue;
    }
    return stateESign(Ꮡs, c);
}

internal static nint stateESign(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if ('0' <= c && c <= '9') {
        s.step = stateE0;
        return scanContinue;
    }
    return s.error(c, "in exponent of numeric literal");
}

internal static nint stateE0(ж<scanner> s, byte c) {
    if ('0' <= c && c <= '9') {
        return scanContinue;
    }
    return stateEndValue(s, c);
}

internal static nint stateT(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'r') {
        s.step = stateTr;
        return scanContinue;
    }
    return s.error(c, "in literal true (expecting 'r')");
}

internal static nint stateTr(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'u') {
        s.step = stateTru;
        return scanContinue;
    }
    return s.error(c, "in literal true (expecting 'u')");
}

internal static nint stateTru(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'e') {
        s.step = stateEndValue;
        return scanContinue;
    }
    return s.error(c, "in literal true (expecting 'e')");
}

internal static nint stateF(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'a') {
        s.step = stateFa;
        return scanContinue;
    }
    return s.error(c, "in literal false (expecting 'a')");
}

internal static nint stateFa(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'l') {
        s.step = stateFal;
        return scanContinue;
    }
    return s.error(c, "in literal false (expecting 'l')");
}

internal static nint stateFal(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 's') {
        s.step = stateFals;
        return scanContinue;
    }
    return s.error(c, "in literal false (expecting 's')");
}

internal static nint stateFals(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'e') {
        s.step = stateEndValue;
        return scanContinue;
    }
    return s.error(c, "in literal false (expecting 'e')");
}

internal static nint stateN(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'u') {
        s.step = stateNu;
        return scanContinue;
    }
    return s.error(c, "in literal null (expecting 'u')");
}

internal static nint stateNu(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'l') {
        s.step = stateNul;
        return scanContinue;
    }
    return s.error(c, "in literal null (expecting 'l')");
}

internal static nint stateNul(ж<scanner> Ꮡs, byte c) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c == 'l') {
        s.step = stateEndValue;
        return scanContinue;
    }
    return s.error(c, "in literal null (expecting 'l')");
}

internal static nint stateError(ж<scanner> s, byte c) {
    return scanError;
}

internal static nint error⁔(/*this*/ ref scanner s, byte c, @string context) {
    s.step = stateError;
    s.err = new SyntaxErrorжerror(Ꮡ(new SyntaxError("invalid character "u8 + quoteChar(c) + " "u8 + context, s.bytes)));
    return scanError;
}

internal static @string quoteChar(byte c) {
    if (c == '\'') {
        return @"'\''";
    }
    if (c == '"') {
        return @"'""'";
    }

    @string s = strconv.Quote((@string)c);
    return "'" + s.slice(1, len(s) - 1) + "'";
}

} // end json_package
