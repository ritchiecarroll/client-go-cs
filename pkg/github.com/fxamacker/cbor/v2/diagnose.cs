// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using bytes = bytes_package;
using base32 = go.encoding.base32_package;
using base64 = go.encoding.base64_package;
using hex = go.encoding.hex_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using big = go.math.big_package;
using strconv = strconv_package;
using utf16 = unicode.utf16_package;
using utf8 = unicode.utf8_package;
using float16 = go.github.com.x448.float16_package;
using go.encoding;
using go.github.com.x448;
using go.math;
using unicode;

partial class cbor_package {

partial interface DiagMode {
    (@string, error) Diagnose(slice<byte> _);
    (@string, slice<byte>, error) DiagnoseFirst(slice<byte> _);
    DiagOptions DiagOptions();
}

partial struct ByteStringEncoding /*num:uint8*/;

public static ByteStringEncoding ByteStringBase16Encoding => /* iota */ 0;
public static ByteStringEncoding ByteStringBase32Encoding => 1;
public static ByteStringEncoding ByteStringBase32HexEncoding => 2;
public static ByteStringEncoding ByteStringBase64Encoding => 3;
internal static ByteStringEncoding maxByteStringEncoding => 4;

internal static bool valid⁔(/*this*/ ByteStringEncoding bse) {
    return bse < maxByteStringEncoding;
}

partial struct DiagOptions {
    public ByteStringEncoding ByteStringEncoding;
    public bool ByteStringHexWhitespace;
    public bool ByteStringText;
    public bool ByteStringEmbeddedCBOR;
    public bool CBORSequence;
    public bool FloatPrecisionIndicator;
    public nint MaxNestedLevels;
    public nint MaxArrayElements;
    public nint MaxMapPairs;
}

internal static (DiagMode, error) DiagMode⁔(/*this*/ DiagOptions opts) {
    var (ᴛ1, ᴛ2) = opts.diagMode();
    return (new diagModeжDiagMode(ᴛ1), ᴛ2);
}

internal static (ж<diagMode>, error) diagMode⁔(/*this*/ DiagOptions opts) {
    if (!opts.ByteStringEncoding.valid()) {
        return (default, errors.New("cbor: invalid ByteStringEncoding "u8 + strconv.Itoa((nint)opts.ByteStringEncoding)));
    }

    var (decMode, err) = new DecOptions(
        MaxNestedLevels: opts.MaxNestedLevels,
        MaxArrayElements: opts.MaxArrayElements,
        MaxMapPairs: opts.MaxMapPairs
    ).decMode();
    if (err != nil) {
        return (default, err);
    }

    return (Ꮡ(new diagMode(
        byteStringEncoding: opts.ByteStringEncoding,
        byteStringHexWhitespace: opts.ByteStringHexWhitespace,
        byteStringText: opts.ByteStringText,
        byteStringEmbeddedCBOR: opts.ByteStringEmbeddedCBOR,
        cborSequence: opts.CBORSequence,
        floatPrecisionIndicator: opts.FloatPrecisionIndicator,
        decMode: decMode
    )), default);
}

partial struct diagMode {
    internal ByteStringEncoding byteStringEncoding;
    internal bool byteStringHexWhitespace;
    internal bool byteStringText;
    internal bool byteStringEmbeddedCBOR;
    internal bool cborSequence;
    internal bool floatPrecisionIndicator;
    internal ж<decMode> decMode;
}

internal static DiagOptions DiagOptions⁔(/*this*/ ref diagMode dm) {
    return new DiagOptions(
        ByteStringEncoding: dm.byteStringEncoding,
        ByteStringHexWhitespace: dm.byteStringHexWhitespace,
        ByteStringText: dm.byteStringText,
        ByteStringEmbeddedCBOR: dm.byteStringEmbeddedCBOR,
        CBORSequence: dm.cborSequence,
        FloatPrecisionIndicator: dm.floatPrecisionIndicator,
        MaxNestedLevels: dm.decMode.maxNestedLevels,
        MaxArrayElements: dm.decMode.maxArrayElements,
        MaxMapPairs: dm.decMode.maxMapPairs
    );
}

internal static (@string, error) Diagnose⁔(/*this*/ ж<diagMode> Ꮡdm, slice<byte> data) {
    ref var dm = ref Ꮡdm.DerefOrNull();

    return newDiagnose(data, dm.decMode, Ꮡdm).diag(dm.cborSequence);
}

internal static (@string diagNotation, slice<byte> rest, error err) DiagnoseFirst⁔(/*this*/ ж<diagMode> Ꮡdm, slice<byte> data) {
    ref var dm = ref Ꮡdm.DerefOrNull();

    return newDiagnose(data, dm.decMode, Ꮡdm).diagFirst();
}

internal static ж<diagMode> defaultDiagMode;
internal static void initᴛdefaultDiagMode() { defaultDiagMode = new DiagOptions().diagMode().Item1; }

public static (@string, error) Diagnose(slice<byte> data) {
    return defaultDiagMode.Diagnose(data);
}

public static (@string diagNotation, slice<byte> rest, error err) DiagnoseFirst(slice<byte> data) {
    return defaultDiagMode.DiagnoseFirst(data);
}

partial struct diagnose {
    internal ж<diagMode> dm;
    internal ж<decoder> d;
    internal ж<bytes.Buffer> w;
}

internal static ж<diagnose> newDiagnose(slice<byte> data, ж<decMode> decm, ж<diagMode> diagm) {
    return Ꮡ(new diagnose(
        dm: diagm,
        d: Ꮡ(new decoder(data: data, dm: decm)),
        w: Ꮡ(new bytes.Buffer())
    ));
}

internal static (@string, error) diag⁔(/*this*/ ref diagnose di, bool cborSequence) {
    var firstItem = true;
    for (;;) {
        var err = di.wellformed(cborSequence);
        switch (err) {
        case var ᴛ when AreEqual(ᴛ, default): {
            if (!firstItem) {
                di.w.WriteString(", ");
            }
            firstItem = false;
            var itemErr = di.item(); if (itemErr != nil) {
                return (di.w.String(), itemErr);
            }
            break;
        }
        case var ᴛ when AreEqual(ᴛ, io.EOF): {
            if (firstItem) {
                return (di.w.String(), err);
            }
            return (di.w.String(), default);
        }
        default: {
            return (di.w.String(), err);
        }}

    }
}

internal static (@string diagNotation, slice<byte> rest, error err) diagFirst⁔(/*this*/ ref diagnose di) {
    error err = default;

    err = di.wellformed(true);
    if (err == nil) {
        err = di.item();
    }

    if (err == nil) {
        return (di.w.String(), di.d.data.slice(di.d.off), default);
    }

    return (di.w.String(), default, err);
}

internal static error wellformed⁔(/*this*/ ref diagnose di, bool allowExtraData) {
    nint off = di.d.off;
    var err = di.d.wellformed(allowExtraData, false);
    di.d.off = off;
    return err;
}

internal static error item⁔(/*this*/ ref diagnose di) {
    var initialByte = di.d.data[di.d.off];
    switch (initialByte) {
    case cborByteStringWithIndefiniteLengthHead or cborTextStringWithIndefiniteLengthHead: {
        di.d.off++;
        if (isBreakFlag(di.d.data[di.d.off])) {
            di.d.off++;
            switch (initialByte) {
            case cborByteStringWithIndefiniteLengthHead: {
                di.w.WriteString(@"''_");
                return default;
            }
            case cborTextStringWithIndefiniteLengthHead: {
                di.w.WriteString(@"""""_");
                return default;
            }}

        }

        di.w.WriteString("(_ ");

        nint i = 0;
        while (!di.d.foundBreak()) {
            if (i > 0) {
                di.w.WriteString(", ");
            }

            i++;
            var err = di.item(); if (err != nil) {
                return err;
            }
        }

        di.w.WriteByte((byte)')');
        return default;
    }
    case cborArrayWithIndefiniteLengthHead: {
        di.d.off++;
        di.w.WriteString("[_ ");

        nint i = 0;
        while (!di.d.foundBreak()) {
            if (i > 0) {
                di.w.WriteString(", ");
            }

            i++;
            var err = di.item(); if (err != nil) {
                return err;
            }
        }

        di.w.WriteByte((byte)']');
        return default;
    }
    case cborMapWithIndefiniteLengthHead: {
        di.d.off++;
        di.w.WriteString("{_ ");

        nint i = 0;
        while (!di.d.foundBreak()) {
            if (i > 0) {
                di.w.WriteString(", ");
            }

            i++;
            {
                var err = di.item(); if (err != nil) {
                    return err;
                }
            }

            di.w.WriteString(": ");

            {
                var err = di.item(); if (err != nil) {
                    return err;
                }
            }
        }

        di.w.WriteByte((byte)'}');
        return default;
    }}

    var t = di.d.nextCBORType();
    switch (t) {
    case var ᴛ when ᴛ == cborTypePositiveInt: {
        var (_, _, val) = di.d.getHead();
        var evalᴛ1 = strconv.FormatUint(val, 10);
        di.w.WriteString(evalᴛ1);
        return default;
    }
    case var ᴛ when ᴛ == cborTypeNegativeInt: {
        var (_, _, val) = di.d.getHead();
        if (val > math.MaxInt64) {
            var bi = @new<big.Int>();
            bi.SetUint64(val);
            bi.Add(bi, big.NewInt(1));
            bi.Neg(bi);
            var evalᴛ2 = bi.String();
            di.w.WriteString(evalᴛ2);
            return default;
        }

        var nValue = (int64)(-1) ^ (int64)val;
        var evalᴛ3 = strconv.FormatInt(nValue, 10);
        di.w.WriteString(evalᴛ3);
        return default;
    }
    case var ᴛ when ᴛ == cborTypeByteString: {
        var (b, _) = di.d.parseByteString();
        return di.encodeByteString(b);
    }
    case var ᴛ when ᴛ == cborTypeTextString: {
        var (b, err) = di.d.parseTextString();
        if (err != nil) {
            return err;
        }
        return di.encodeTextString((@string)b, (byte)'"');
    }
    case var ᴛ when ᴛ == cborTypeArray: {
        var (_, _, val) = di.d.getHead();
        nint count = (nint)val;
        di.w.WriteByte((byte)'[');

        for (nint i = 0; i < count; i++) {
            if (i > 0) {
                di.w.WriteString(", ");
            }
            var err = di.item(); if (err != nil) {
                return err;
            }
        }
        di.w.WriteByte((byte)']');
        return default;
    }
    case var ᴛ when ᴛ == cborTypeMap: {
        var (_, _, val) = di.d.getHead();
        nint count = (nint)val;
        di.w.WriteByte((byte)'{');

        for (nint i = 0; i < count; i++) {
            if (i > 0) {
                di.w.WriteString(", ");
            }
            {
                var err = di.item(); if (err != nil) {
                    return err;
                }
            }
            di.w.WriteString(": ");
            {
                var err = di.item(); if (err != nil) {
                    return err;
                }
            }
        }
        di.w.WriteByte((byte)'}');
        return default;
    }
    case var ᴛ when ᴛ == cborTypeTag: {
        var (_, _, tagNum) = di.d.getHead();
        switch (tagNum) {
        case var ᴛ2 when ᴛ2 == tagNumUnsignedBignum: {
            {
                var nt = di.d.nextCBORType(); if (nt != cborTypeByteString) {
                    return new InadmissibleTagContentTypeErrorжerror(newInadmissibleTagContentTypeError(
                        tagNumUnsignedBignum,
                        "byte string",
                        nt.String()));
                }
            }

            var (b, _) = di.d.parseByteString();
            var bi = @new<big.Int>().SetBytes(b);
            var evalᴛ4 = bi.String();
            di.w.WriteString(evalᴛ4);
            return default;
        }
        case var ᴛ2 when ᴛ2 == tagNumNegativeBignum: {
            {
                var nt = di.d.nextCBORType(); if (nt != cborTypeByteString) {
                    return new InadmissibleTagContentTypeErrorжerror(newInadmissibleTagContentTypeError(
                        tagNumNegativeBignum,
                        "byte string",
                        nt.String()));
                }
            }

            var (b, _) = di.d.parseByteString();
            var bi = @new<big.Int>().SetBytes(b);
            bi.Add(bi, big.NewInt(1));
            bi.Neg(bi);
            var evalᴛ5 = bi.String();
            di.w.WriteString(evalᴛ5);
            return default;
        }
        default: {
            var evalᴛ6 = strconv.FormatUint(tagNum, 10);
            di.w.WriteString(evalᴛ6);
            di.w.WriteByte((byte)'(');
            var err = di.item(); if (err != nil) {
                return err;
            }
            di.w.WriteByte((byte)')');
            return default;
        }}

        break;
    }
    case var ᴛ when ᴛ == cborTypePrimitives: {
        var (_, ai, val) = di.d.getHead();
        switch (ai) {
        case var ᴛ2 when ᴛ2 == additionalInformationAsFalse: {
            di.w.WriteString("false");
            return default;
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsTrue: {
            di.w.WriteString("true");
            return default;
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsNull: {
            di.w.WriteString("null");
            return default;
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsUndefined: {
            di.w.WriteString("undefined");
            return default;
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsFloat16 || ᴛ2 == additionalInformationAsFloat32 || ᴛ2 == additionalInformationAsFloat64: {
            return di.encodeFloat(ai, val);
        }
        default: {
            di.w.WriteString("simple(");
            var evalᴛ7 = strconv.FormatUint(val, 10);
            di.w.WriteString(evalᴛ7);
            di.w.WriteByte((byte)')');
            return default;
        }}

        break;
    }}

    return default;
}

internal static void writeU16⁔(/*this*/ ref diagnose di, rune val) {
    di.w.WriteString("\\u");
    array<byte> @in = new(2);
    @in[0] = (byte)(val >> 8);
    @in[1] = (byte)val;
    nint sz = hex.EncodedLen(len(@in));
    di.w.Grow(sz);
    var dst = di.w.Bytes().slice(di.w.Len(), di.w.Len() + sz);
    hex.Encode(dst, @in[..]);
    di.w.Write(dst);
}

internal static ж<base32.Encoding> rawBase32Encoding;
internal static void initᴛrawBase32Encoding() { rawBase32Encoding = base32.StdEncoding.WithPadding(base32.NoPadding); }
internal static ж<base32.Encoding> rawBase32HexEncoding;
internal static void initᴛrawBase32HexEncoding() { rawBase32HexEncoding = base32.HexEncoding.WithPadding(base32.NoPadding); }

internal static error encodeByteString⁔(/*this*/ ref diagnose di, slice<byte> val) {
    if (len(val) > 0) {
        if (di.dm.byteStringText && utf8.Valid(val)) {
            return di.encodeTextString((@string)val, (byte)'\'');
        }

        if (di.dm.byteStringEmbeddedCBOR) {
            var di2 = newDiagnose(val, di.dm.decMode, di.dm);
            var (str, err) = di2.diag(true); if (err == nil) {
                di.w.WriteString("<<");
                di.w.WriteString(str);
                di.w.WriteString(">>");
                return default;
            }
        }
    }

    switch (di.dm.byteStringEncoding) {
    case var ᴛ when ᴛ == ByteStringBase16Encoding: {
        di.w.WriteString("h'");
        if (di.dm.byteStringHexWhitespace) {
            nint sz = hex.EncodedLen(len(val));
            if (len(val) > 0) {
                sz += len(val) - 1;
            }
            di.w.Grow(sz);

            var dst = di.w.Bytes().slice(di.w.Len());
            foreach (var i in range(len(val))) {
                if (i > 0) {
                    dst = append(dst, (byte)' ');
                }
                hex.Encode(dst.slice(len(dst), len(dst) + 2), val.slice(i, i + 1));
                dst = dst.slice(0, len(dst) + 2);
            }
            di.w.Write(dst);
        } else {
            nint sz = hex.EncodedLen(len(val));
            di.w.Grow(sz);
            var dst = di.w.Bytes().slice(di.w.Len(), di.w.Len() + sz);
            hex.Encode(dst, val);
            di.w.Write(dst);
        }
        di.w.WriteByte((byte)'\'');
        return default;
    }
    case var ᴛ when ᴛ == ByteStringBase32Encoding: {
        di.w.WriteString("b32'");
        nint sz = rawBase32Encoding.EncodedLen(len(val));
        di.w.Grow(sz);
        var dst = di.w.Bytes().slice(di.w.Len(), di.w.Len() + sz);
        rawBase32Encoding.Encode(dst, val);
        di.w.Write(dst);
        di.w.WriteByte((byte)'\'');
        return default;
    }
    case var ᴛ when ᴛ == ByteStringBase32HexEncoding: {
        di.w.WriteString("h32'");
        nint sz = rawBase32HexEncoding.EncodedLen(len(val));
        di.w.Grow(sz);
        var dst = di.w.Bytes().slice(di.w.Len(), di.w.Len() + sz);
        rawBase32HexEncoding.Encode(dst, val);
        di.w.Write(dst);
        di.w.WriteByte((byte)'\'');
        return default;
    }
    case var ᴛ when ᴛ == ByteStringBase64Encoding: {
        di.w.WriteString("b64'");
        nint sz = base64.RawURLEncoding.EncodedLen(len(val));
        di.w.Grow(sz);
        var dst = di.w.Bytes().slice(di.w.Len(), di.w.Len() + sz);
        base64.RawURLEncoding.Encode(dst, val);
        di.w.Write(dst);
        di.w.WriteByte((byte)'\'');
        return default;
    }
    default: {
        throw panic(fmt.Sprintf("diagmode has invalid ByteStringEncoding %v"u8, di.dm.byteStringEncoding));
        break;
    }}

}

internal const rune utf16SurrSelf = /* rune(0x10000) */ 65536;

internal static error encodeTextString⁔(/*this*/ ref diagnose di, @string val, byte quote) {
    di.w.WriteByte(quote);

    for (nint i = 0; i < len(val); ) {
        var b = val[i]; if (b < utf8.RuneSelf) {
            switch (ᐧ) {
            case {} when (b == (byte)'\t') || (b == (byte)'\n') || (b == (byte)'\r') || (b == (byte)'\\') || (b == quote): {
                di.w.WriteByte((byte)'\\');

                switch (b) {
                case (byte)'\t': {
                    b = (byte)'t';
                    break;
                }
                case (byte)'\n': {
                    b = (byte)'n';
                    break;
                }
                case (byte)'\r': {
                    b = (byte)'r';
                    break;
                }}

                di.w.WriteByte(b);
                break;
            }
            case {} when b >= (byte)' ' && b <= (byte)'~': {
                di.w.WriteByte(b);
                break;
            }
            default: {
                di.writeU16((rune)b);
                break;
            }}

            i++;
            continue;
        }

        var (c, size) = utf8.DecodeRuneInString(val.slice(i));
        switch (ᐧ) {
        case {} when c == utf8.RuneError && size == 1: {
            return new SemanticErrorжerror(Ꮡ(new SemanticError("cbor: invalid UTF-8 string")));
        }
        case {} when c is < utf16SurrSelf: {
            di.writeU16(c);
            break;
        }
        default: {
            var (c1, c2) = utf16.EncodeRune(c);
            di.writeU16(c1);
            di.writeU16(c2);
            break;
        }}

        i += size;
    }

    di.w.WriteByte(quote);
    return default;
}

internal static error encodeFloat⁔(/*this*/ ref diagnose di, byte ai, uint64 val) {
    var f64 = (float64)0D;
    switch (ai) {
    case var ᴛ when ᴛ == additionalInformationAsFloat16: {
        var f16 = float16.Frombits((uint16)val);
        switch (ᐧ) {
        case {} when f16.IsNaN(): {
            di.w.WriteString("NaN");
            return default;
        }
        case {} when f16.IsInf(1): {
            di.w.WriteString("Infinity");
            return default;
        }
        case {} when f16.IsInf(-1): {
            di.w.WriteString("-Infinity");
            return default;
        }
        default: {
            f64 = (float64)f16.Float32();
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == additionalInformationAsFloat32: {
        var f32 = math.Float32frombits((uint32)val);
        switch (ᐧ) {
        case {} when f32 != f32: {
            di.w.WriteString("NaN");
            return default;
        }
        case {} when f32 > (float32)math.MaxFloat32: {
            di.w.WriteString("Infinity");
            return default;
        }
        case {} when f32 < /* -math.MaxFloat32 */ -3.4028235e+38F: {
            di.w.WriteString("-Infinity");
            return default;
        }
        default: {
            f64 = (float64)f32;
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == additionalInformationAsFloat64: {
        f64 = math.Float64frombits(val);
        switch (ᐧ) {
        case {} when f64 != f64: {
            di.w.WriteString("NaN");
            return default;
        }
        case {} when f64 > math.MaxFloat64: {
            di.w.WriteString("Infinity");
            return default;
        }
        case {} when f64 < /* -math.MaxFloat64 */ -1.7976931348623157e+308D: {
            di.w.WriteString("-Infinity");
            return default;
        }}

        break;
    }}

    const nint bitSize = 64;
    var b = new slice<byte>(0, 32);
    var abs = math.Abs(f64); if (abs != 0D && (abs < 1e-6D || abs >= 1e21D)) {
        b = strconv.AppendFloat(b, f64, (byte)'e', -1, bitSize);
        nint n = len(b);
        if (n >= 4 && ((sstring)(b.slice(n - 4, n - 1))) == "e-0"u8) {
            b = append(b.slice(0, n - 2), b[n - 1]);
        }
    } else {
        b = strconv.AppendFloat(b, f64, (byte)'f', -1, bitSize);
    }

    if (bytes.IndexByte(b, (byte)'.') < 0) {
        nint i = bytes.IndexByte(b, (byte)'e'); if (i < 0) {
            b = append(b, (byte)'.', (byte)'0');
        } else {
            b = appendꓸꓸꓸ(b.slice(0, i + 2), b.slice(i));
            b[i] = (byte)'.';
            b[i + 1] = (byte)'0';
        }
    }

    di.w.WriteString((@string)b);

    if (di.dm.floatPrecisionIndicator) {
        switch (ai) {
        case var ᴛ when ᴛ == additionalInformationAsFloat16: {
            di.w.WriteString("_1");
            return default;
        }
        case var ᴛ when ᴛ == additionalInformationAsFloat32: {
            di.w.WriteString("_2");
            return default;
        }
        case var ᴛ when ᴛ == additionalInformationAsFloat64: {
            di.w.WriteString("_3");
            return default;
        }}

    }

    return default;
}

} // end cbor_package
