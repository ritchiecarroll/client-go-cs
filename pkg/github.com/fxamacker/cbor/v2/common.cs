// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using fmt = fmt_package;
using io = io_package;
using strconv = strconv_package;

partial class cbor_package {

partial struct cborType /*num:uint8*/;

internal static cborType cborTypePositiveInt => 0x00;
internal static cborType cborTypeNegativeInt => 0x20;
internal static cborType cborTypeByteString => 0x40;
internal static cborType cborTypeTextString => 0x60;
internal static cborType cborTypeArray => 0x80;
internal static cborType cborTypeMap => 0xa0;
internal static cborType cborTypeTag => 0xc0;
internal static cborType cborTypePrimitives => 0xe0;

internal static @string String⁔(/*this*/ cborType t) {
    switch (t) {
    case var ᴛ when ᴛ == cborTypePositiveInt: {
        return "positive integer";
    }
    case var ᴛ when ᴛ == cborTypeNegativeInt: {
        return "negative integer";
    }
    case var ᴛ when ᴛ == cborTypeByteString: {
        return "byte string";
    }
    case var ᴛ when ᴛ == cborTypeTextString: {
        return "UTF-8 text string";
    }
    case var ᴛ when ᴛ == cborTypeArray: {
        return "array";
    }
    case var ᴛ when ᴛ == cborTypeMap: {
        return "map";
    }
    case var ᴛ when ᴛ == cborTypeTag: {
        return "tag";
    }
    case var ᴛ when ᴛ == cborTypePrimitives: {
        return "primitives";
    }
    default: {
        return "Invalid type "u8 + strconv.Itoa((nint)t);
    }}

}

partial struct additionalInformation /*num:uint8*/;

internal static UntypedInt maxAdditionalInformationWithoutArgument => 23;
internal static UntypedInt additionalInformationWith1ByteArgument => 24;
internal static UntypedInt additionalInformationWith2ByteArgument => 25;
internal static UntypedInt additionalInformationWith4ByteArgument => 26;
internal static UntypedInt additionalInformationWith8ByteArgument => 27;
internal static UntypedInt additionalInformationAsFalse => 20;
internal static UntypedInt additionalInformationAsTrue => 21;
internal static UntypedInt additionalInformationAsNull => 22;
internal static UntypedInt additionalInformationAsUndefined => 23;
internal static UntypedInt additionalInformationAsFloat16 => 25;
internal static UntypedInt additionalInformationAsFloat32 => 26;
internal static UntypedInt additionalInformationAsFloat64 => 27;
internal static UntypedInt additionalInformationAsIndefiniteLengthFlag => 31;

internal static UntypedInt maxSimpleValueInAdditionalInformation => 23;
internal static UntypedInt minSimpleValueIn1ByteArgument => 32;

internal static bool isIndefiniteLength⁔(/*this*/ additionalInformation ai) {
    return ai == additionalInformationAsIndefiniteLengthFlag;
}

internal static UntypedInt typeMask => 0xe0;
internal static UntypedInt additionalInformationMask => 0x1f;

internal static cborType getType(byte raw) {
    return (cborType)((byte)(raw & (byte)typeMask));
}

internal static byte getAdditionalInformation(byte raw) {
    return (byte)(raw & (byte)additionalInformationMask);
}

internal static bool isBreakFlag(byte raw) {
    return raw == cborBreakFlag;
}

internal static (cborType t, byte ai) parseInitialByte(byte b) {
    return (getType(b), getAdditionalInformation(b));
}

internal static UntypedInt tagNumRFC3339Time => 0;
internal static UntypedInt tagNumEpochTime => 1;
internal static UntypedInt tagNumUnsignedBignum => 2;
internal static UntypedInt tagNumNegativeBignum => 3;
internal static UntypedInt tagNumExpectedLaterEncodingBase64URL => 21;
internal static UntypedInt tagNumExpectedLaterEncodingBase64 => 22;
internal static UntypedInt tagNumExpectedLaterEncodingBase16 => 23;
internal static UntypedInt tagNumSelfDescribedCBOR => 55799;

internal const byte cborBreakFlag = /* byte(0xff) */ 255;
internal const byte cborByteStringWithIndefiniteLengthHead = /* byte(0x5f) */ 95;
internal const byte cborTextStringWithIndefiniteLengthHead = /* byte(0x7f) */ 127;
internal const byte cborArrayWithIndefiniteLengthHead = /* byte(0x9f) */ 159;
internal const byte cborMapWithIndefiniteLengthHead = /* byte(0xbf) */ 191;

internal static slice<byte> cborFalse = [0xf4];
internal static slice<byte> cborTrue = [0xf5];
internal static slice<byte> cborNil = [0xf6];
internal static slice<byte> cborNaN = [0xf9, 0x7e, 0x00];
internal static slice<byte> cborPositiveInfinity = [0xf9, 0x7c, 0x00];
internal static slice<byte> cborNegativeInfinity = [0xf9, 0xfc, 0x00];

internal static error validBuiltinTag(uint64 tagNum, byte contentHead) {
    var t = getType(contentHead);
    switch (tagNum) {
    case var ᴛ when ᴛ == tagNumRFC3339Time: {
        if (t != cborTypeTextString) {
            return new InadmissibleTagContentTypeErrorжerror(newInadmissibleTagContentTypeError(
                tagNumRFC3339Time,
                "text string",
                t.String()));
        }
        return default;
    }
    case var ᴛ when ᴛ == tagNumEpochTime: {
        if (t != cborTypePositiveInt && t != cborTypeNegativeInt && (contentHead < 0xf9 || contentHead > 0xfb)) {
            return new InadmissibleTagContentTypeErrorжerror(newInadmissibleTagContentTypeError(
                tagNumEpochTime,
                "integer or floating-point number",
                t.String()));
        }
        return default;
    }
    case var ᴛ when ᴛ == tagNumUnsignedBignum || ᴛ == tagNumNegativeBignum: {
        if (t != cborTypeByteString) {
            return new InadmissibleTagContentTypeErrorжerror(newInadmissibleTagContentTypeErrorf(
                fmt.Sprintf(
                    "tag number %d or %d must be followed by byte string, got %s"u8,
                    (nint)(tagNumUnsignedBignum),
                    (nint)(tagNumNegativeBignum),
                    t.String())));
        }
        return default;
    }
    case var ᴛ when ᴛ == tagNumExpectedLaterEncodingBase64URL || ᴛ == tagNumExpectedLaterEncodingBase64 || ᴛ == tagNumExpectedLaterEncodingBase16: {
        return default;
    }}

    return default;
}

partial interface Transcoder {
    error Transcode(io.Writer dst, io.Reader src);
}

} // end cbor_package
