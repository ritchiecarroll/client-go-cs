// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using binary = go.encoding.binary_package;
using errors = errors_package;
using io = io_package;
using math = math_package;
using strconv = strconv_package;
using float16 = go.github.com.x448.float16_package;
using go.encoding;
using go.github.com.x448;

partial class cbor_package {

partial struct SyntaxError {
    internal @string msg;
}

internal static @string Error⁔(/*this*/ ref SyntaxError e) { return e.msg; }

partial struct SemanticError {
    internal @string msg;
}

internal static @string Error⁔(/*this*/ ref SemanticError e) { return e.msg; }

partial struct MaxNestedLevelError {
    internal nint maxNestedLevels;
}

internal static @string Error⁔(/*this*/ ref MaxNestedLevelError e) {
    return "cbor: exceeded max nested level "u8 + strconv.Itoa(e.maxNestedLevels);
}

partial struct MaxArrayElementsError {
    internal nint maxArrayElements;
}

internal static @string Error⁔(/*this*/ ref MaxArrayElementsError e) {
    return "cbor: exceeded max number of elements "u8 + strconv.Itoa(e.maxArrayElements) + " for CBOR array"u8;
}

partial struct MaxMapPairsError {
    internal nint maxMapPairs;
}

internal static @string Error⁔(/*this*/ ref MaxMapPairsError e) {
    return "cbor: exceeded max number of key-value pairs "u8 + strconv.Itoa(e.maxMapPairs) + " for CBOR map"u8;
}

partial struct IndefiniteLengthError {
    internal cborType t;
}

internal static @string Error⁔(/*this*/ ref IndefiniteLengthError e) {
    return "cbor: indefinite-length "u8 + e.t.String() + " isn't allowed"u8;
}

partial struct TagsMdError {
}

internal static @string Error⁔(/*this*/ ref TagsMdError e) {
    return "cbor: CBOR tag isn't allowed";
}

partial struct ExtraneousDataError {
    internal nint numOfBytes;
    internal nint index;
}

internal static @string Error⁔(/*this*/ ref ExtraneousDataError e) {
    return "cbor: "u8 + strconv.Itoa(e.numOfBytes) + " bytes of extraneous data starting at index "u8 + strconv.Itoa(e.index);
}

internal static error wellformed⁔(/*this*/ ref decoder d, bool allowExtraData, bool checkBuiltinTags) {
    if (len(d.data) == d.off) {
        return io.EOF;
    }
    var (_, err) = d.wellformedInternal(0, checkBuiltinTags);
    if (err == nil) {
        if (!allowExtraData && d.off != len(d.data)) {
            err = new ExtraneousDataErrorжerror(Ꮡ(new ExtraneousDataError(len(d.data) - d.off, d.off)));
        }
    }
    return err;
}

internal static (nint, error) wellformedInternal⁔(/*this*/ ref decoder d, nint depth, bool checkBuiltinTags) {
    ref var t = ref heap<cborType>(out var Ꮡt);
    (t, _, var val, var indefiniteLength, var err) = d.wellformedHeadWithIndefiniteLengthFlag();
    if (err != nil) {
        return (0, err);
    }

    switch (t) {
    case var ᴛ when ᴛ == cborTypeByteString || ᴛ == cborTypeTextString: {
        if (indefiniteLength) {
            if (d.dm.indefLength == IndefLengthForbidden) {
                return (0, new IndefiniteLengthErrorжerror(Ꮡ(new IndefiniteLengthError(t))));
            }
            return d.wellformedIndefiniteString(t, depth, checkBuiltinTags);
        }
        nint valInt = (nint)val;
        if (valInt < 0) {
            return (0, errors.New("cbor: "u8 + t.String() + " length "u8 + strconv.FormatUint(val, 10) + " is too large, causing integer overflow"u8));
        }
        if (len(d.data) - d.off < valInt) {
            return (0, io.ErrUnexpectedEOF);
        }
        d.off += valInt;
        break;
    }
    case var ᴛ when ᴛ == cborTypeArray || ᴛ == cborTypeMap: {
        depth++;
        if (depth > d.dm.maxNestedLevels) {
            return (0, new MaxNestedLevelErrorжerror(Ꮡ(new MaxNestedLevelError(d.dm.maxNestedLevels))));
        }

        if (indefiniteLength) {
            if (d.dm.indefLength == IndefLengthForbidden) {
                return (0, new IndefiniteLengthErrorжerror(Ꮡ(new IndefiniteLengthError(t))));
            }
            return d.wellformedIndefiniteArrayOrMap(t, depth, checkBuiltinTags);
        }

        nint valInt = (nint)val;
        if (valInt < 0) {
            return (0, errors.New("cbor: "u8 + t.String() + " length "u8 + strconv.FormatUint(val, 10) + " is too large, it would cause integer overflow"u8));
        }

        if (t == cborTypeArray) {
            if (valInt > d.dm.maxArrayElements) {
                return (0, new MaxArrayElementsErrorжerror(Ꮡ(new MaxArrayElementsError(d.dm.maxArrayElements))));
            }
        } else {
            if (valInt > d.dm.maxMapPairs) {
                return (0, new MaxMapPairsErrorжerror(Ꮡ(new MaxMapPairsError(d.dm.maxMapPairs))));
            }
        }

        nint count = 1;
        if (t == cborTypeMap) {
            count = 2;
        }
        nint maxDepth = depth;
        for (nint j = 0; j < count; j++) {
            for (nint i = 0; i < valInt; i++) {
                nint dptΔ1 = default;
                (dptΔ1, err) = d.wellformedInternal(depth, checkBuiltinTags); if (err != nil) {
                    return (0, err);
                }
                if (dptΔ1 > maxDepth) {
                    maxDepth = dptΔ1;
                }
            }
        }
        depth = maxDepth;
        break;
    }
    case var ᴛ when ᴛ == cborTypeTag: {
        if (d.dm.tagsMd == TagsForbidden) {
            return (0, new TagsMdErrorжerror(Ꮡ(new TagsMdError())));
        }

        var tagNumΔ1 = val;

        for (;;) {
            if (len(d.data) == d.off) {
                return (0, io.ErrUnexpectedEOF);
            }
            if (checkBuiltinTags) {
                err = validBuiltinTag(tagNumΔ1, d.data[d.off]);
                if (err != nil) {
                    return (0, err);
                }
            }
            if (d.dm.bignumTag == BignumTagForbidden && (tagNumΔ1 == 2 || tagNumΔ1 == 3)) {
                return (0, new UnacceptableDataItemErrorжerror(Ꮡ(new UnacceptableDataItemError(
                    CBORType: cborTypeTag.String(),
                    Message: "bignum"
                ))));
            }
            if (getType(d.data[d.off]) != cborTypeTag) {
                break;
            }
            (_, _, tagNumΔ1, err) = d.wellformedHead(); if (err != nil) {
                return (0, err);
            }
            depth++;
            if (depth > d.dm.maxNestedLevels) {
                return (0, new MaxNestedLevelErrorжerror(Ꮡ(new MaxNestedLevelError(d.dm.maxNestedLevels))));
            }
        }
        return d.wellformedInternal(depth, checkBuiltinTags);
    }}

    return (depth, default);
}

internal static (nint, error) wellformedIndefiniteString⁔(/*this*/ ref decoder d, cborType t, nint depth, bool checkBuiltinTags) {
    error err = default;
    for (;;) {
        if (len(d.data) == d.off) {
            return (0, io.ErrUnexpectedEOF);
        }
        if (isBreakFlag(d.data[d.off])) {
            d.off++;
            break;
        }
        var (nt, ai) = parseInitialByte(d.data[d.off]);
        if (t != nt) {
            return (0, new SyntaxErrorжerror(Ꮡ(new SyntaxError("cbor: wrong element type "u8 + nt.String() + " for indefinite-length "u8 + t.String()))));
        }
        if (((additionalInformation)ai).isIndefiniteLength()) {
            return (0, new SyntaxErrorжerror(Ꮡ(new SyntaxError("cbor: indefinite-length "u8 + t.String() + " chunk is not definite-length"u8))));
        }
        (depth, err) = d.wellformedInternal(depth, checkBuiltinTags); if (err != nil) {
            return (0, err);
        }
    }
    return (depth, default);
}

internal static (nint, error) wellformedIndefiniteArrayOrMap⁔(/*this*/ ref decoder d, cborType t, nint depth, bool checkBuiltinTags) {
    error err = default;
    nint maxDepth = depth;
    nint i = 0;
    for (;;) {
        if (len(d.data) == d.off) {
            return (0, io.ErrUnexpectedEOF);
        }
        if (isBreakFlag(d.data[d.off])) {
            d.off++;
            break;
        }
        nint dpt = default;
        (dpt, err) = d.wellformedInternal(depth, checkBuiltinTags); if (err != nil) {
            return (0, err);
        }
        if (dpt > maxDepth) {
            maxDepth = dpt;
        }
        i++;
        if (t == cborTypeArray) {
            if (i > d.dm.maxArrayElements) {
                return (0, new MaxArrayElementsErrorжerror(Ꮡ(new MaxArrayElementsError(d.dm.maxArrayElements))));
            }
        } else {
            if (i % 2 == 0 && i / 2 > d.dm.maxMapPairs) {
                return (0, new MaxMapPairsErrorжerror(Ꮡ(new MaxMapPairsError(d.dm.maxMapPairs))));
            }
        }
    }
    if (t == cborTypeMap && i % 2 == 1) {
        return (0, new SyntaxErrorжerror(Ꮡ(new SyntaxError("cbor: unexpected \"break\" code"))));
    }
    return (maxDepth, default);
}

internal static (cborType t, byte ai, uint64 val, bool indefiniteLength, error err) wellformedHeadWithIndefiniteLengthFlag⁔(/*this*/ ref decoder d) {
    cborType t = default;
    byte ai = default;
    uint64 val = default;
    bool indefiniteLength = default;
    error err = default;

    (t, ai, val, err) = d.wellformedHead();
    if (err != nil) {
        return (t, ai, val, indefiniteLength, err);
    }
    indefiniteLength = ((additionalInformation)ai).isIndefiniteLength();
    return (t, ai, val, indefiniteLength, err);
}

internal static (cborType t, byte ai, uint64 val, error err) wellformedHead⁔(/*this*/ ref decoder d) {
    cborType t = default;
    byte ai = default;
    uint64 val = default;

    nint dataLen = len(d.data) - d.off;
    if (dataLen == 0) {
        return (0, 0, 0, io.ErrUnexpectedEOF);
    }

    (t, ai) = parseInitialByte(d.data[d.off]);
    val = (uint64)ai;
    d.off++;
    dataLen--;

    if (ai <= maxAdditionalInformationWithoutArgument) {
        return (t, ai, val, default);
    }

    if (ai == additionalInformationWith1ByteArgument) {
        const nint argumentSize = 1;
        if (dataLen < argumentSize) {
            return (0, 0, 0, io.ErrUnexpectedEOF);
        }
        val = (uint64)d.data[d.off];
        d.off++;
        if (t == cborTypePrimitives && val < 32) {
            return (0, 0, 0, new SyntaxErrorжerror(Ꮡ(new SyntaxError("cbor: invalid simple value "u8 + strconv.Itoa((nint)val) + " for type "u8 + t.String()))));
        }
        return (t, ai, val, default);
    }

    if (ai == additionalInformationWith2ByteArgument) {
        const nint argumentSize = 2;
        if (dataLen < argumentSize) {
            return (0, 0, 0, io.ErrUnexpectedEOF);
        }
        val = (uint64)binary.BigEndian.Uint16(d.data.slice(d.off, d.off + argumentSize));
        d.off += argumentSize;
        if (t == cborTypePrimitives) {
            var errΔ1 = d.acceptableFloat((float64)float16.Frombits((uint16)val).Float32()); if (errΔ1 != nil) {
                return (0, 0, 0, errΔ1);
            }
        }
        return (t, ai, val, default);
    }

    if (ai == additionalInformationWith4ByteArgument) {
        const nint argumentSize = 4;
        if (dataLen < argumentSize) {
            return (0, 0, 0, io.ErrUnexpectedEOF);
        }
        val = (uint64)binary.BigEndian.Uint32(d.data.slice(d.off, d.off + argumentSize));
        d.off += argumentSize;
        if (t == cborTypePrimitives) {
            var errΔ2 = d.acceptableFloat((float64)math.Float32frombits((uint32)val)); if (errΔ2 != nil) {
                return (0, 0, 0, errΔ2);
            }
        }
        return (t, ai, val, default);
    }

    if (ai == additionalInformationWith8ByteArgument) {
        const nint argumentSize = 8;
        if (dataLen < argumentSize) {
            return (0, 0, 0, io.ErrUnexpectedEOF);
        }
        val = binary.BigEndian.Uint64(d.data.slice(d.off, d.off + argumentSize));
        d.off += argumentSize;
        if (t == cborTypePrimitives) {
            var errΔ3 = d.acceptableFloat(math.Float64frombits(val)); if (errΔ3 != nil) {
                return (0, 0, 0, errΔ3);
            }
        }
        return (t, ai, val, default);
    }

    if (((additionalInformation)ai).isIndefiniteLength()) {
        switch (t) {
        case var ᴛ when ᴛ == cborTypePositiveInt || ᴛ == cborTypeNegativeInt || ᴛ == cborTypeTag: {
            return (0, 0, 0, new SyntaxErrorжerror(Ꮡ(new SyntaxError("cbor: invalid additional information "u8 + strconv.Itoa((nint)ai) + " for type "u8 + t.String()))));
        }
        case var ᴛ when ᴛ == cborTypePrimitives: {
            return (0, 0, 0, new SyntaxErrorжerror(Ꮡ(new SyntaxError("cbor: unexpected \"break\" code"))));
        }}

        return (t, ai, val, default);
    }

    return (0, 0, 0, new SyntaxErrorжerror(Ꮡ(new SyntaxError("cbor: invalid additional information "u8 + strconv.Itoa((nint)ai) + " for type "u8 + t.String()))));
}

internal static error acceptableFloat⁔(/*this*/ ref decoder d, float64 f) {
    switch (ᐧ) {
    case {} when d.dm.nan == NaNDecodeForbidden && math.IsNaN(f): {
        return new UnacceptableDataItemErrorжerror(Ꮡ(new UnacceptableDataItemError(
            CBORType: cborTypePrimitives.String(),
            Message: "floating-point NaN"
        )));
    }
    case {} when d.dm.inf == InfDecodeForbidden && math.IsInf(f, 0): {
        return new UnacceptableDataItemErrorжerror(Ꮡ(new UnacceptableDataItemError(
            CBORType: cborTypePrimitives.String(),
            Message: "floating-point infinity"
        )));
    }}

    return default;
}

} // end cbor_package
