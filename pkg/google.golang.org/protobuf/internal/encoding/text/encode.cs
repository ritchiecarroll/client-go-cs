// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

using math = math_package;
using bits = global::go.math.bits_package;
using strconv = strconv_package;
using strings = strings_package;
using utf8 = global::go.unicode.utf8_package;
using detrand = global::go.google.golang.org.protobuf.@internal.detrand_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.math;
using global::go.unicode;

partial class text_package {

partial struct encType /*num:uint8*/;

internal static encType _ᴛ1ʗ => /* (1 << iota) / 2 */ 0;
internal static encType name => 1;
internal static encType scalar => 2;
internal static encType messageOpen => 4;
internal static encType messageClose => 8;

partial struct Encoder {
    /*embed*/ internal encoderState encoderState;
    internal @string indent;
    internal array<byte> delims = new(2);
    internal bool outputASCII;
}

public partial struct encoderState {
    internal encType lastType;
    internal slice<byte> indents;
    internal slice<byte> @out;
}

public static (ж<Encoder>, error) NewEncoder(slice<byte> buf, @string indent, /*[2]*/ array<byte> delims, bool outputASCII) {
    delims = delims.Clone();

    var e = Ꮡ(new Encoder(
        encoderState: new encoderState(@out: buf)
    ));
    if (len(indent) > 0) {
        if (strings.Trim(indent, " \t") != ""u8) {
            return (default, errors.New("indent may only be composed of space and tab characters"));
        }
        e.indent = indent;
    }
    switch (delims) {
    case var ᴛ when ᴛ == array<byte>([0, 0]): {
        e.delims.Assign(array<byte>([(byte)'{', (byte)'}']));
        break;
    }
    case var ᴛ when ᴛ == array<byte>([(byte)'{', (byte)'}']) || ᴛ == array<byte>([(byte)'<', (byte)'>']): {
        e.delims.Assign(delims);
        break;
    }
    default: {
        return (default, errors.New("delimiters may only be \"{}\" or \"<>\""));
    }}

    e.outputASCII = outputASCII;

    return (e, default);
}

internal static slice<byte> Bytes⁔(/*this*/ ref Encoder e) {
    return e.@out;
}

internal static void StartMessage⁔(/*this*/ ж<Encoder> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(messageOpen);
    e.@out = append(e.@out, e.delims[0]);
}

internal static void EndMessage⁔(/*this*/ ж<Encoder> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(messageClose);
    e.@out = append(e.@out, e.delims[1]);
}

internal static void WriteName⁔(/*this*/ ж<Encoder> Ꮡe, @string s) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(name);
    e.@out = append(e.@out, s.ꓸꓸꓸ);
    e.@out = append(e.@out, (byte)':');
}

internal static void WriteBool⁔(/*this*/ ж<Encoder> Ꮡe, bool b) {
    if (b) {
        Ꮡe.WriteLiteral("true");
    } else {
        Ꮡe.WriteLiteral("false");
    }
}

internal static void WriteString⁔(/*this*/ ж<Encoder> Ꮡe, @string s) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(scalar);
    e.@out = appendString(e.@out, s, e.outputASCII);
}

internal static slice<byte> appendString(slice<byte> @out, @string @in, bool outputASCII) {
    @out = append(@out, (byte)'"');
    nint i = indexNeedEscapeInString(@in);
    (@in, @out) = (@in.slice(i), append(@out, @in.slice(0, i).ꓸꓸꓸ));
    while (len(@in) > 0) {
        var (r, n) = utf8.DecodeRuneInString(@in);
        var matchᴛ1 = false;
        if (r == utf8.RuneError && n == 1) { matchᴛ1 = true;
            r = (rune)@in[0];
            fallthrough = true;
        }
        if (fallthrough || !matchᴛ1 && (r < ' ' || r == '"' || r == '\\' || r == 0x7f)) { matchᴛ1 = true;
            @out = append(@out, (byte)'\\');
            switch (r) {
            case '"' or '\\': {
                @out = append(@out, (byte)r);
                break;
            }
            case '\n': {
                @out = append(@out, (byte)'n');
                break;
            }
            case '\r': {
                @out = append(@out, (byte)'r');
                break;
            }
            case '\t': {
                @out = append(@out, (byte)'t');
                break;
            }
            default: {
                @out = append(@out, (byte)'x');
                @out = append(@out, "00"u8.slice(1 + (bits.Len32((uint32)r) - 1) / 4));
                @out = strconv.AppendUint(@out, (uint64)r, 16);
                break;
            }}

            @in = @in.slice(n);
        }
        else if (r >= utf8.RuneSelf && (outputASCII || r <= 0x009f)) {
            @out = append(@out, (byte)'\\');
            if (r <= math.MaxUint16) {
                @out = append(@out, (byte)'u');
                @out = append(@out, "0000"u8.slice(1 + (bits.Len32((uint32)r) - 1) / 4));
                @out = strconv.AppendUint(@out, (uint64)r, 16);
            } else {
                @out = append(@out, (byte)'U');
                @out = append(@out, "00000000"u8.slice(1 + (bits.Len32((uint32)r) - 1) / 4));
                @out = strconv.AppendUint(@out, (uint64)r, 16);
            }
            @in = @in.slice(n);
        }
        else if (!matchᴛ1) { /* default: */
            nint iΔ2 = indexNeedEscapeInString(@in.slice(n));
            (@in, @out) = (@in.slice(n + iΔ2), append(@out, @in.slice(0, n + iΔ2).ꓸꓸꓸ));
        }

    }
    @out = append(@out, (byte)'"');
    return @out;
}

internal static nint indexNeedEscapeInString(@string s) {
    for (nint i = 0; i < len(s); i++) {
        var c = s[i]; if (c < ' ' || c == '"' || c == '\'' || c == '\\' || c >= 0x7f) {
            return i;
        }
    }
    return len(s);
}

internal static void WriteFloat⁔(/*this*/ ж<Encoder> Ꮡe, float64 n, nint bitSize) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(scalar);
    e.@out = appendFloat(e.@out, n, bitSize);
}

internal static slice<byte> appendFloat(slice<byte> @out, float64 n, nint bitSize) {
    switch (ᐧ) {
    case {} when math.IsNaN(n): {
        return append(@out, ((@string)"nan").ꓸꓸꓸ);
    }
    case {} when math.IsInf(n, +1): {
        return append(@out, ((@string)"inf").ꓸꓸꓸ);
    }
    case {} when math.IsInf(n, -1): {
        return append(@out, ((@string)"-inf").ꓸꓸꓸ);
    }
    default: {
        return strconv.AppendFloat(@out, n, (byte)'g', -1, bitSize);
    }}

}

internal static void WriteInt⁔(/*this*/ ж<Encoder> Ꮡe, int64 n) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(scalar);
    e.@out = strconv.AppendInt(e.@out, n, 10);
}

internal static void WriteUint⁔(/*this*/ ж<Encoder> Ꮡe, uint64 n) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(scalar);
    e.@out = strconv.AppendUint(e.@out, n, 10);
}

internal static void WriteLiteral⁔(/*this*/ ж<Encoder> Ꮡe, @string s) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.prepareNext(scalar);
    e.@out = append(e.@out, s.ꓸꓸꓸ);
}

internal static void prepareNext⁔(/*this*/ ж<Encoder> Ꮡe, encType next) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    defer([GoFunc("(*Encoder).prepareNext.func1")] () => {
        Ꮡe.Value.lastType = next;
    }, ref ᒐ);

    if (len(e.indent) == 0) {
        if ((encType)(e.lastType & ((encType)(scalar | messageClose))) != 0 && next == name) {
            e.@out = append(e.@out, (byte)' ');
            if (detrand.Bool()) {
                e.@out = append(e.@out, (byte)' ');
            }
        }
        return;
    }

    switch (ᐧ) {
    case {} when e.lastType == name: {
        e.@out = append(e.@out, (byte)' ');
        if (detrand.Bool()) {
            e.@out = append(e.@out, (byte)' ');
        }
        break;
    }
    case {} when e.lastType == messageOpen && next != messageClose: {
        e.indents = append(e.indents, e.indent.ꓸꓸꓸ);
        e.@out = append(e.@out, (byte)'\n');
        e.@out = appendꓸꓸꓸ(e.@out, e.indents);
        break;
    }
    case {} when (encType)(e.lastType & ((encType)(scalar | messageClose))) != 0: {
        if (next == messageClose) {
            e.indents = e.indents.slice(0, len(e.indents) - len(e.indent));
        }
        e.@out = append(e.@out, (byte)'\n');
        e.@out = appendꓸꓸꓸ(e.@out, e.indents);
        break;
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static encoderState Snapshot⁔(/*this*/ ref Encoder e) {
    return e.encoderState;
}

internal static void Reset⁔(/*this*/ ref Encoder e, encoderState es) {
    e.encoderState = es;
}

public static slice<byte> AppendString(slice<byte> b, @string s) {
    return appendString(b, s, false);
}

} // end text_package
