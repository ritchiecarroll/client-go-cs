// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using bytes = bytes_package;
using encoding = encoding_package;
using base64 = go.encoding.base64_package;
using binary = go.encoding.binary_package;
using hex = go.encoding.hex_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using big = go.math.big_package;
using reflect = reflect_package;
using strconv = strconv_package;
using time = time_package;
using utf8 = unicode.utf8_package;
using float16 = go.github.com.x448.float16_package;
using go.encoding;
using go.github.com.x448;
using go.math;
using unicode;

partial class cbor_package {

public static error Unmarshal(slice<byte> data, any v) {
    return defaultDecMode.Unmarshal(data, v);
}

public static (slice<byte> rest, error err) UnmarshalFirst(slice<byte> data, any v) {
    return defaultDecMode.UnmarshalFirst(data, v);
}

public static error Valid(slice<byte> data) {
    return defaultDecMode.Valid(data);
}

public static error Wellformed(slice<byte> data) {
    return defaultDecMode.Wellformed(data);
}

partial interface Unmarshaler {
    error UnmarshalCBOR(slice<byte> _);
}

partial interface unmarshaler {
    error unmarshalCBOR(slice<byte> _);
}

partial struct InvalidUnmarshalError {
    internal @string s;
}

internal static @string Error⁔(/*this*/ ref InvalidUnmarshalError e) {
    return e.s;
}

partial struct UnmarshalTypeError {
    public @string CBORType;
    public @string ΔGoType;
    public @string StructFieldName;
    internal @string errorMsg;
}

internal static @string Error⁔(/*this*/ ref UnmarshalTypeError e) {
    @string s = default;
    if (e.StructFieldName != ""u8) {
        s = "cbor: cannot unmarshal "u8 + e.CBORType + " into Go struct field "u8 + e.StructFieldName + " of type "u8 + e.ΔGoType;
    } else {
        s = "cbor: cannot unmarshal "u8 + e.CBORType + " into Go value of type "u8 + e.ΔGoType;
    }
    if (e.errorMsg != ""u8) {
        s += " ("u8 + e.errorMsg + ")"u8;
    }
    return s;
}

partial struct InvalidMapKeyTypeError {
    public @string ΔGoType;
}

internal static @string Error⁔(/*this*/ ref InvalidMapKeyTypeError e) {
    return "cbor: invalid map key type: "u8 + e.ΔGoType;
}

partial struct DupMapKeyError {
    public any Key;
    public nint Index;
}

internal static @string Error⁔(/*this*/ ref DupMapKeyError e) {
    return fmt.Sprintf("cbor: found duplicate map key %#v at map element index %d"u8, e.Key, e.Index);
}

partial struct UnknownFieldError {
    public nint Index;
}

internal static @string Error⁔(/*this*/ ref UnknownFieldError e) {
    return fmt.Sprintf("cbor: found unknown field at map element index %d"u8, e.Index);
}

partial struct UnacceptableDataItemError {
    public @string CBORType;
    public @string Message;
}

internal static @string Error⁔(/*this*/ UnacceptableDataItemError e) {
    return fmt.Sprintf("cbor: data item of cbor type %s is not accepted by protocol: %s"u8, e.CBORType, e.Message);
}

partial struct ByteStringExpectedFormatError {
    internal ByteStringExpectedFormatMode expectedFormatOption;
    internal error err;
}

internal static ж<ByteStringExpectedFormatError> newByteStringExpectedFormatError(ByteStringExpectedFormatMode expectedFormatOption, error err) {
    return Ꮡ(new ByteStringExpectedFormatError(expectedFormatOption, err));
}

internal static @string Error⁔(/*this*/ ref ByteStringExpectedFormatError e) {
    switch (e.expectedFormatOption) {
    case var ᴛ when ᴛ == ByteStringExpectedBase64URL: {
        return fmt.Sprintf("cbor: failed to decode base64url from byte string: %s"u8, e.err);
    }
    case var ᴛ when ᴛ == ByteStringExpectedBase64: {
        return fmt.Sprintf("cbor: failed to decode base64 from byte string: %s"u8, e.err);
    }
    case var ᴛ when ᴛ == ByteStringExpectedBase16: {
        return fmt.Sprintf("cbor: failed to decode hex from byte string: %s"u8, e.err);
    }
    default: {
        return fmt.Sprintf("cbor: failed to decode byte string in expected format %d: %s"u8, e.expectedFormatOption, e.err);
    }}

}

internal static error Unwrap⁔(/*this*/ ref ByteStringExpectedFormatError e) {
    return e.err;
}

partial struct InadmissibleTagContentTypeError {
    internal @string s;
    internal nint tagNum;
    internal @string expectedTagContentType;
    internal @string gotTagContentType;
}

internal static ж<InadmissibleTagContentTypeError> newInadmissibleTagContentTypeError(nint tagNum, @string expectedTagContentType, @string gotTagContentType) {
    return Ꮡ(new InadmissibleTagContentTypeError(
        tagNum: tagNum,
        expectedTagContentType: expectedTagContentType,
        gotTagContentType: gotTagContentType
    ));
}

internal static ж<InadmissibleTagContentTypeError> newInadmissibleTagContentTypeErrorf(@string s) {
    return Ꮡ(new InadmissibleTagContentTypeError(s: "cbor: "u8 + s));
}

internal static @string Error⁔(/*this*/ ref InadmissibleTagContentTypeError e) {
    if (e.s == ""u8) {
        return fmt.Sprintf(
            "cbor: tag number %d must be followed by %s, got %s"u8,
            e.tagNum,
            e.expectedTagContentType,
            e.gotTagContentType);
    }
    return e.s;
}

partial struct DupMapKeyMode /*num:nint*/;

public static DupMapKeyMode DupMapKeyQuiet => /* iota */ 0;
public static DupMapKeyMode DupMapKeyEnforcedAPF => 1;
internal static DupMapKeyMode maxDupMapKeyMode => 2;

internal static bool valid⁔(/*this*/ DupMapKeyMode dmkm) {
    return dmkm >= 0 && dmkm < maxDupMapKeyMode;
}

partial struct IndefLengthMode /*num:nint*/;

public static IndefLengthMode IndefLengthAllowed => /* iota */ 0;
public static IndefLengthMode IndefLengthForbidden => 1;
internal static IndefLengthMode maxIndefLengthMode => 2;

internal static bool valid⁔(/*this*/ IndefLengthMode m) {
    return m >= 0 && m < maxIndefLengthMode;
}

partial struct TagsMode /*num:nint*/;

public static TagsMode TagsAllowed => /* iota */ 0;
public static TagsMode TagsForbidden => 1;
internal static TagsMode maxTagsMode => 2;

internal static bool valid⁔(/*this*/ TagsMode tm) {
    return tm >= 0 && tm < maxTagsMode;
}

partial struct IntDecMode /*num:nint*/;

public static IntDecMode IntDecConvertNone => /* iota */ 0;
public static IntDecMode IntDecConvertSigned => 1;
public static IntDecMode IntDecConvertSignedOrFail => 2;
public static IntDecMode IntDecConvertSignedOrBigInt => 3;
internal static IntDecMode maxIntDec => 4;

internal static bool valid⁔(/*this*/ IntDecMode idm) {
    return idm >= 0 && idm < maxIntDec;
}

partial struct MapKeyByteStringMode /*num:nint*/;

public static MapKeyByteStringMode MapKeyByteStringAllowed => /* iota */ 0;
public static MapKeyByteStringMode MapKeyByteStringForbidden => 1;
internal static MapKeyByteStringMode maxMapKeyByteStringMode => 2;

internal static bool valid⁔(/*this*/ MapKeyByteStringMode mkbsm) {
    return mkbsm >= 0 && mkbsm < maxMapKeyByteStringMode;
}

partial struct ExtraDecErrorCond /*num:nuint*/;

public static ExtraDecErrorCond ExtraDecErrorNone => 0;

public static ExtraDecErrorCond ExtraDecErrorUnknownField => /* 1 << iota */ 1;
internal static ExtraDecErrorCond maxExtraDecError => 2;

internal static bool valid⁔(/*this*/ ExtraDecErrorCond ec) {
    return ec < maxExtraDecError;
}

partial struct UTF8Mode /*num:nint*/;

public static UTF8Mode UTF8RejectInvalid => /* iota */ 0;
public static UTF8Mode UTF8DecodeInvalid => 1;
internal static UTF8Mode maxUTF8Mode => 2;

internal static bool valid⁔(/*this*/ UTF8Mode um) {
    return um >= 0 && um < maxUTF8Mode;
}

partial struct FieldNameMatchingMode /*num:nint*/;

public static FieldNameMatchingMode FieldNameMatchingPreferCaseSensitive => /* iota */ 0;
public static FieldNameMatchingMode FieldNameMatchingCaseSensitive => 1;
internal static FieldNameMatchingMode maxFieldNameMatchingMode => 2;

internal static bool valid⁔(/*this*/ FieldNameMatchingMode fnmm) {
    return fnmm >= 0 && fnmm < maxFieldNameMatchingMode;
}

partial struct BigIntDecMode /*num:nint*/;

public static BigIntDecMode BigIntDecodeValue => /* iota */ 0;
public static BigIntDecMode BigIntDecodePointer => 1;
internal static BigIntDecMode maxBigIntDecMode => 2;

internal static bool valid⁔(/*this*/ BigIntDecMode bidm) {
    return bidm >= 0 && bidm < maxBigIntDecMode;
}

partial struct ByteStringToStringMode /*num:nint*/;

public static ByteStringToStringMode ByteStringToStringForbidden => /* iota */ 0;
public static ByteStringToStringMode ByteStringToStringAllowed => 1;
public static ByteStringToStringMode ByteStringToStringAllowedWithExpectedLaterEncoding => 2;
internal static ByteStringToStringMode maxByteStringToStringMode => 3;

internal static bool valid⁔(/*this*/ ByteStringToStringMode bstsm) {
    return bstsm >= 0 && bstsm < maxByteStringToStringMode;
}

partial struct FieldNameByteStringMode /*num:nint*/;

public static FieldNameByteStringMode FieldNameByteStringForbidden => /* iota */ 0;
public static FieldNameByteStringMode FieldNameByteStringAllowed => 1;
internal static FieldNameByteStringMode maxFieldNameByteStringMode => 2;

internal static bool valid⁔(/*this*/ FieldNameByteStringMode fnbsm) {
    return fnbsm >= 0 && fnbsm < maxFieldNameByteStringMode;
}

partial struct UnrecognizedTagToAnyMode /*num:nint*/;

public static UnrecognizedTagToAnyMode UnrecognizedTagNumAndContentToAny => /* iota */ 0;
public static UnrecognizedTagToAnyMode UnrecognizedTagContentToAny => 1;
internal static UnrecognizedTagToAnyMode maxUnrecognizedTagToAny => 2;

internal static bool valid⁔(/*this*/ UnrecognizedTagToAnyMode uttam) {
    return uttam >= 0 && uttam < maxUnrecognizedTagToAny;
}

partial struct TimeTagToAnyMode /*num:nint*/;

public static TimeTagToAnyMode TimeTagToTime => /* iota */ 0;
public static TimeTagToAnyMode TimeTagToRFC3339 => 1;
public static TimeTagToAnyMode TimeTagToRFC3339Nano => 2;
internal static TimeTagToAnyMode maxTimeTagToAnyMode => 3;

internal static bool valid⁔(/*this*/ TimeTagToAnyMode tttam) {
    return tttam >= 0 && tttam < maxTimeTagToAnyMode;
}

partial struct SimpleValueRegistry {
    internal array<bool> rejected = new(256);
}

public static Func<ж<SimpleValueRegistry>, error> WithRejectedSimpleValue(SimpleValue sv) {
    return [GoFunc("WithRejectedSimpleValue.func1")] error (ж<SimpleValueRegistry> r) => {
        if (sv >= 24 && sv <= 31) {
            return fmt.Errorf("cbor: cannot set analog for reserved simple value %d"u8, sv);
        }
        r.rejected[sv] = true;
        return default;
    };
}

public static (ж<SimpleValueRegistry>, error) NewSimpleValueRegistryFromDefaults(params variadic<Func<ж<SimpleValueRegistry>, error>> fnsʗp) {
    var fns = fnsʗp.sslice();

    ref var r = ref heap(new SimpleValueRegistry(), out var Ꮡr);
    foreach (var (_, fn) in range(fns)) {
        var err = fn(Ꮡr); if (err != nil) {
            return (default, err);
        }
    }
    return (Ꮡr, default);
}

partial struct NaNMode /*num:nint*/;

public static NaNMode NaNDecodeAllowed => /* iota */ 0;
public static NaNMode NaNDecodeForbidden => 1;
internal static NaNMode maxNaNDecode => 2;

internal static bool valid⁔(/*this*/ NaNMode ndm) {
    return ndm >= 0 && ndm < maxNaNDecode;
}

partial struct InfMode /*num:nint*/;

public static InfMode InfDecodeAllowed => /* iota */ 0;
public static InfMode InfDecodeForbidden => 1;
internal static InfMode maxInfDecode => 2;

internal static bool valid⁔(/*this*/ InfMode idm) {
    return idm >= 0 && idm < maxInfDecode;
}

partial struct ByteStringToTimeMode /*num:nint*/;

public static ByteStringToTimeMode ByteStringToTimeForbidden => /* iota */ 0;
public static ByteStringToTimeMode ByteStringToTimeAllowed => 1;
internal static ByteStringToTimeMode maxByteStringToTimeMode => 2;

internal static bool valid⁔(/*this*/ ByteStringToTimeMode bttm) {
    return bttm >= 0 && bttm < maxByteStringToTimeMode;
}

partial struct ByteStringExpectedFormatMode /*num:nint*/;

public static ByteStringExpectedFormatMode ByteStringExpectedFormatNone => /* iota */ 0;
public static ByteStringExpectedFormatMode ByteStringExpectedBase64URL => 1;
public static ByteStringExpectedFormatMode ByteStringExpectedBase64 => 2;
public static ByteStringExpectedFormatMode ByteStringExpectedBase16 => 3;
internal static ByteStringExpectedFormatMode maxByteStringExpectedFormatMode => 4;

internal static bool valid⁔(/*this*/ ByteStringExpectedFormatMode bsefm) {
    return bsefm >= 0 && bsefm < maxByteStringExpectedFormatMode;
}

partial struct BignumTagMode /*num:nint*/;

public static BignumTagMode BignumTagAllowed => /* iota */ 0;
public static BignumTagMode BignumTagForbidden => 1;
internal static BignumTagMode maxBignumTag => 2;

internal static bool valid⁔(/*this*/ BignumTagMode btm) {
    return btm >= 0 && btm < maxBignumTag;
}

partial struct BinaryUnmarshalerMode /*num:nint*/;

public static BinaryUnmarshalerMode BinaryUnmarshalerByteString => /* iota */ 0;
public static BinaryUnmarshalerMode BinaryUnmarshalerNone => 1;
internal static BinaryUnmarshalerMode maxBinaryUnmarshalerMode => 2;

internal static bool valid⁔(/*this*/ BinaryUnmarshalerMode bum) {
    return bum >= 0 && bum < maxBinaryUnmarshalerMode;
}

partial struct TextUnmarshalerMode /*num:nint*/;

public static TextUnmarshalerMode TextUnmarshalerNone => /* iota */ 0;
public static TextUnmarshalerMode TextUnmarshalerTextString => 1;
internal static TextUnmarshalerMode maxTextUnmarshalerMode => 2;

internal static bool valid⁔(/*this*/ TextUnmarshalerMode tum) {
    return tum >= 0 && tum < maxTextUnmarshalerMode;
}

partial struct DecOptions {
    public DupMapKeyMode DupMapKey;
    public DecTagMode TimeTag;
    public nint MaxNestedLevels;
    public nint MaxArrayElements;
    public nint MaxMapPairs;
    public IndefLengthMode IndefLength;
    public TagsMode TagsMd;
    public IntDecMode IntDec;
    public MapKeyByteStringMode MapKeyByteString;
    public ExtraDecErrorCond ExtraReturnErrors;
    public reflect.Type DefaultMapType;
    public UTF8Mode UTF8;
    public FieldNameMatchingMode FieldNameMatching;
    public BigIntDecMode BigIntDec;
    public reflect.Type DefaultByteStringType;
    public ByteStringToStringMode ByteStringToString;
    public FieldNameByteStringMode FieldNameByteString;
    public UnrecognizedTagToAnyMode UnrecognizedTagToAny;
    public TimeTagToAnyMode TimeTagToAny;
    public ж<SimpleValueRegistry> SimpleValues;
    public NaNMode NaN;
    public InfMode Inf;
    public ByteStringToTimeMode ByteStringToTime;
    public ByteStringExpectedFormatMode ByteStringExpectedFormat;
    public BignumTagMode BignumTag;
    public BinaryUnmarshalerMode BinaryUnmarshaler;
    public TextUnmarshalerMode TextUnmarshaler;
    public Transcoder JSONUnmarshalerTranscoder;
}

internal static partial (DecMode, error) DecMode⁔(/*this*/ DecOptions opts) {
    var (ᴛ1, ᴛ2) = opts.decMode();
    return (new decModeжDecMode(ᴛ1), ᴛ2);
}

internal static error validForTags⁔(/*this*/ DecOptions opts, TagSet tags) {
    if (opts.TagsMd == TagsForbidden) {
        return errors.New("cbor: cannot create DecMode with TagSet when TagsMd is TagsForbidden");
    }
    if (tags == nil) {
        return errors.New("cbor: cannot create DecMode with nil value as TagSet");
    }
    if (opts.ByteStringToString == ByteStringToStringAllowedWithExpectedLaterEncoding || opts.ByteStringExpectedFormat != ByteStringExpectedFormatNone) {
        foreach (var (_, tagNum) in range(slice<uint64>([
            tagNumExpectedLaterEncodingBase64URL,
            tagNumExpectedLaterEncodingBase64,
            tagNumExpectedLaterEncodingBase16
        ]))) {
            var rt = tags.getTypeFromTagNum([tagNum]); if (rt != nil) {
                return fmt.Errorf("cbor: DecMode with non-default StringExpectedEncoding or ByteSliceExpectedEncoding treats tag %d as built-in and conflicts with the provided TagSet's registration of %v"u8, tagNum, rt);
            }
        }
    }
    return default;
}

internal static (DecMode, error) DecModeWithTags⁔(/*this*/ DecOptions opts, TagSet tags) {
    var errΔ1 = opts.validForTags(tags); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (dm, err) = opts.decMode();
    if (err != nil) {
        return (default, err);
    }

    var ts = ((tagSet)new map<reflect.Type, ж<tagItem>>());
    var syncTags = tags._<ж<syncTagSet>>();
    syncTags.of(syncTagSet.ᏑRWMutex).RLock();
    foreach (var (contentType, tag) in syncTags.t) {
        if (tag.opts.DecTag != DecTagIgnored) {
            ts[contentType] = tag;
        }
    }
    syncTags.of(syncTagSet.ᏑRWMutex).RUnlock();

    if (len(ts) > 0) {
        dm.tags = ts;
    }

    return (new decModeжDecMode(dm), default);
}

internal static (DecMode, error) DecModeWithSharedTags⁔(/*this*/ DecOptions opts, TagSet tags) {
    var errΔ1 = opts.validForTags(tags); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (dm, err) = opts.decMode();
    if (err != nil) {
        return (default, err);
    }
    dm.tags = tags;
    return (new decModeжDecMode(dm), default);
}

internal static UntypedInt defaultMaxArrayElements => 131072;
internal static UntypedInt minMaxArrayElements => 16;
internal static UntypedInt maxMaxArrayElements => 2147483647;
internal static UntypedInt defaultMaxMapPairs => 131072;
internal static UntypedInt minMaxMapPairs => 16;
internal static UntypedInt maxMaxMapPairs => 2147483647;
internal static UntypedInt defaultMaxNestedLevels => 32;
internal static UntypedInt minMaxNestedLevels => 4;
internal static UntypedInt maxMaxNestedLevels => 65535;

internal static ж<SimpleValueRegistry> defaultSimpleValues = func([GoFunc("init.func1")] ж<SimpleValueRegistry> () => {
    var (registry, err) = NewSimpleValueRegistryFromDefaults();
    if (err != nil) {
        throw panic(err);
    }
    return registry;
})();

internal static partial (ж<decMode>, error) decMode⁔(/*this*/ DecOptions opts) {
    if (!opts.DupMapKey.valid()) {
        return (default, errors.New("cbor: invalid DupMapKey "u8 + strconv.Itoa((nint)opts.DupMapKey)));
    }

    if (!opts.TimeTag.valid()) {
        return (default, errors.New("cbor: invalid TimeTag "u8 + strconv.Itoa((nint)opts.TimeTag)));
    }

    if (!opts.IndefLength.valid()) {
        return (default, errors.New("cbor: invalid IndefLength "u8 + strconv.Itoa((nint)opts.IndefLength)));
    }

    if (!opts.TagsMd.valid()) {
        return (default, errors.New("cbor: invalid TagsMd "u8 + strconv.Itoa((nint)opts.TagsMd)));
    }

    if (!opts.IntDec.valid()) {
        return (default, errors.New("cbor: invalid IntDec "u8 + strconv.Itoa((nint)opts.IntDec)));
    }

    if (!opts.MapKeyByteString.valid()) {
        return (default, errors.New("cbor: invalid MapKeyByteString "u8 + strconv.Itoa((nint)opts.MapKeyByteString)));
    }

    if (opts.MaxNestedLevels == 0) {
        opts.MaxNestedLevels = defaultMaxNestedLevels;
    } else if (opts.MaxNestedLevels < minMaxNestedLevels || opts.MaxNestedLevels > maxMaxNestedLevels) {
        return (default, errors.New("cbor: invalid MaxNestedLevels "u8 + strconv.Itoa(opts.MaxNestedLevels) + " (range is ["u8 + strconv.Itoa(minMaxNestedLevels) + ", "u8 + strconv.Itoa(maxMaxNestedLevels) + "])"u8));
    }

    if (opts.MaxArrayElements == 0) {
        opts.MaxArrayElements = defaultMaxArrayElements;
    } else if (opts.MaxArrayElements < minMaxArrayElements || opts.MaxArrayElements > maxMaxArrayElements) {
        return (default, errors.New("cbor: invalid MaxArrayElements "u8 + strconv.Itoa(opts.MaxArrayElements) + " (range is ["u8 + strconv.Itoa(minMaxArrayElements) + ", "u8 + strconv.Itoa(maxMaxArrayElements) + "])"u8));
    }

    if (opts.MaxMapPairs == 0) {
        opts.MaxMapPairs = defaultMaxMapPairs;
    } else if (opts.MaxMapPairs < minMaxMapPairs || opts.MaxMapPairs > maxMaxMapPairs) {
        return (default, errors.New("cbor: invalid MaxMapPairs "u8 + strconv.Itoa(opts.MaxMapPairs) + " (range is ["u8 + strconv.Itoa(minMaxMapPairs) + ", "u8 + strconv.Itoa(maxMaxMapPairs) + "])"u8));
    }

    if (!opts.ExtraReturnErrors.valid()) {
        return (default, errors.New("cbor: invalid ExtraReturnErrors "u8 + strconv.Itoa((nint)opts.ExtraReturnErrors)));
    }

    if (opts.DefaultMapType != nil && opts.DefaultMapType.Kind() != reflect.Map) {
        return (default, fmt.Errorf("cbor: invalid DefaultMapType %s"u8, opts.DefaultMapType));
    }

    if (!opts.UTF8.valid()) {
        return (default, errors.New("cbor: invalid UTF8 "u8 + strconv.Itoa((nint)opts.UTF8)));
    }

    if (!opts.FieldNameMatching.valid()) {
        return (default, errors.New("cbor: invalid FieldNameMatching "u8 + strconv.Itoa((nint)opts.FieldNameMatching)));
    }

    if (!opts.BigIntDec.valid()) {
        return (default, errors.New("cbor: invalid BigIntDec "u8 + strconv.Itoa((nint)opts.BigIntDec)));
    }

    if (opts.DefaultByteStringType != nil && opts.DefaultByteStringType.Kind() != reflect.String && (opts.DefaultByteStringType.Kind() != reflect.Slice || opts.DefaultByteStringType.Elem().Kind() != reflect.Uint8)) {
        return (default, fmt.Errorf("cbor: invalid DefaultByteStringType: %s is not of kind string or []uint8"u8, opts.DefaultByteStringType));
    }

    if (!opts.ByteStringToString.valid()) {
        return (default, errors.New("cbor: invalid ByteStringToString "u8 + strconv.Itoa((nint)opts.ByteStringToString)));
    }

    if (!opts.FieldNameByteString.valid()) {
        return (default, errors.New("cbor: invalid FieldNameByteString "u8 + strconv.Itoa((nint)opts.FieldNameByteString)));
    }

    if (!opts.UnrecognizedTagToAny.valid()) {
        return (default, errors.New("cbor: invalid UnrecognizedTagToAnyMode "u8 + strconv.Itoa((nint)opts.UnrecognizedTagToAny)));
    }
    var simpleValues = opts.SimpleValues;
    if (simpleValues == nil) {
        simpleValues = defaultSimpleValues;
    }

    if (!opts.TimeTagToAny.valid()) {
        return (default, errors.New("cbor: invalid TimeTagToAny "u8 + strconv.Itoa((nint)opts.TimeTagToAny)));
    }

    if (!opts.NaN.valid()) {
        return (default, errors.New("cbor: invalid NaNDec "u8 + strconv.Itoa((nint)opts.NaN)));
    }

    if (!opts.Inf.valid()) {
        return (default, errors.New("cbor: invalid InfDec "u8 + strconv.Itoa((nint)opts.Inf)));
    }

    if (!opts.ByteStringToTime.valid()) {
        return (default, errors.New("cbor: invalid ByteStringToTime "u8 + strconv.Itoa((nint)opts.ByteStringToTime)));
    }

    if (!opts.ByteStringExpectedFormat.valid()) {
        return (default, errors.New("cbor: invalid ByteStringExpectedFormat "u8 + strconv.Itoa((nint)opts.ByteStringExpectedFormat)));
    }

    if (!opts.BignumTag.valid()) {
        return (default, errors.New("cbor: invalid BignumTag "u8 + strconv.Itoa((nint)opts.BignumTag)));
    }

    if (!opts.BinaryUnmarshaler.valid()) {
        return (default, errors.New("cbor: invalid BinaryUnmarshaler "u8 + strconv.Itoa((nint)opts.BinaryUnmarshaler)));
    }

    if (!opts.TextUnmarshaler.valid()) {
        return (default, errors.New("cbor: invalid TextUnmarshaler "u8 + strconv.Itoa((nint)opts.TextUnmarshaler)));
    }

    ref var dm = ref heap<decMode>(new decMode(
        dupMapKey: opts.DupMapKey,
        timeTag: opts.TimeTag,
        maxNestedLevels: opts.MaxNestedLevels,
        maxArrayElements: opts.MaxArrayElements,
        maxMapPairs: opts.MaxMapPairs,
        indefLength: opts.IndefLength,
        tagsMd: opts.TagsMd,
        intDec: opts.IntDec,
        mapKeyByteString: opts.MapKeyByteString,
        extraReturnErrors: opts.ExtraReturnErrors,
        defaultMapType: opts.DefaultMapType,
        utf8: opts.UTF8,
        fieldNameMatching: opts.FieldNameMatching,
        bigIntDec: opts.BigIntDec,
        defaultByteStringType: opts.DefaultByteStringType,
        byteStringToString: opts.ByteStringToString,
        fieldNameByteString: opts.FieldNameByteString,
        unrecognizedTagToAny: opts.UnrecognizedTagToAny,
        timeTagToAny: opts.TimeTagToAny,
        simpleValues: simpleValues,
        nan: opts.NaN,
        inf: opts.Inf,
        byteStringToTime: opts.ByteStringToTime,
        byteStringExpectedFormat: opts.ByteStringExpectedFormat,
        bignumTag: opts.BignumTag,
        binaryUnmarshaler: opts.BinaryUnmarshaler,
        textUnmarshaler: opts.TextUnmarshaler,
        jsonUnmarshalerTranscoder: opts.JSONUnmarshalerTranscoder
    ), out var Ꮡdm);

    return (Ꮡdm, default);
}

partial interface DecMode {
    error Unmarshal(slice<byte> data, any v);
    (slice<byte> rest, error err) UnmarshalFirst(slice<byte> data, any v);
    error Valid(slice<byte> data);
    error Wellformed(slice<byte> data);
    ж<Decoder> NewDecoder(io.Reader r);
    DecOptions DecOptions();
}

partial struct decMode {
    internal tagProvider tags;
    internal DupMapKeyMode dupMapKey;
    internal DecTagMode timeTag;
    internal nint maxNestedLevels;
    internal nint maxArrayElements;
    internal nint maxMapPairs;
    internal IndefLengthMode indefLength;
    internal TagsMode tagsMd;
    internal IntDecMode intDec;
    internal MapKeyByteStringMode mapKeyByteString;
    internal ExtraDecErrorCond extraReturnErrors;
    internal reflect.Type defaultMapType;
    internal UTF8Mode utf8;
    internal FieldNameMatchingMode fieldNameMatching;
    internal BigIntDecMode bigIntDec;
    internal reflect.Type defaultByteStringType;
    internal ByteStringToStringMode byteStringToString;
    internal FieldNameByteStringMode fieldNameByteString;
    internal UnrecognizedTagToAnyMode unrecognizedTagToAny;
    internal TimeTagToAnyMode timeTagToAny;
    internal ж<SimpleValueRegistry> simpleValues;
    internal NaNMode nan;
    internal InfMode inf;
    internal ByteStringToTimeMode byteStringToTime;
    internal ByteStringExpectedFormatMode byteStringExpectedFormat;
    internal BignumTagMode bignumTag;
    internal BinaryUnmarshalerMode binaryUnmarshaler;
    internal TextUnmarshalerMode textUnmarshaler;
    internal Transcoder jsonUnmarshalerTranscoder;
}

internal static ж<decMode> defaultDecMode = new DecOptions().decMode().Item1;

internal static DecOptions DecOptions⁔(/*this*/ ref decMode dm) {
    var simpleValues = dm.simpleValues;
    if (simpleValues == defaultSimpleValues) {
        simpleValues = default;
    }

    return new DecOptions(
        DupMapKey: dm.dupMapKey,
        TimeTag: dm.timeTag,
        MaxNestedLevels: dm.maxNestedLevels,
        MaxArrayElements: dm.maxArrayElements,
        MaxMapPairs: dm.maxMapPairs,
        IndefLength: dm.indefLength,
        TagsMd: dm.tagsMd,
        IntDec: dm.intDec,
        MapKeyByteString: dm.mapKeyByteString,
        ExtraReturnErrors: dm.extraReturnErrors,
        DefaultMapType: dm.defaultMapType,
        UTF8: dm.utf8,
        FieldNameMatching: dm.fieldNameMatching,
        BigIntDec: dm.bigIntDec,
        DefaultByteStringType: dm.defaultByteStringType,
        ByteStringToString: dm.byteStringToString,
        FieldNameByteString: dm.fieldNameByteString,
        UnrecognizedTagToAny: dm.unrecognizedTagToAny,
        TimeTagToAny: dm.timeTagToAny,
        SimpleValues: simpleValues,
        NaN: dm.nan,
        Inf: dm.inf,
        ByteStringToTime: dm.byteStringToTime,
        ByteStringExpectedFormat: dm.byteStringExpectedFormat,
        BignumTag: dm.bignumTag,
        BinaryUnmarshaler: dm.binaryUnmarshaler,
        TextUnmarshaler: dm.textUnmarshaler,
        JSONUnmarshalerTranscoder: dm.jsonUnmarshalerTranscoder
    );
}

internal static error Unmarshal⁔(/*this*/ ж<decMode> Ꮡdm, slice<byte> data, any v) {
    ref var d = ref heap<decoder>(new decoder(data: data, dm: Ꮡdm), out var Ꮡd);

    nint off = d.off;
    var err = d.wellformed(false, false);
    d.off = off;
    if (err != nil) {
        return err;
    }

    return Ꮡd.value(v);
}

internal static (slice<byte> rest, error err) UnmarshalFirst⁔(/*this*/ ж<decMode> Ꮡdm, slice<byte> data, any v) {
    error err = default;

    ref var d = ref heap<decoder>(new decoder(data: data, dm: Ꮡdm), out var Ꮡd);

    nint off = d.off;
    err = d.wellformed(true, false);
    d.off = off;

    if (err == nil) {
        err = Ꮡd.value(v);
    }

    if (err != nil) {
        return (default, err);
    }

    return (d.data.slice(d.off), default);
}

internal static error Valid⁔(/*this*/ ж<decMode> Ꮡdm, slice<byte> data) {
    return Ꮡdm.Wellformed(data);
}

internal static error Wellformed⁔(/*this*/ ж<decMode> Ꮡdm, slice<byte> data) {
    var d = new decoder(data: data, dm: Ꮡdm);
    return d.wellformed(false, false);
}

internal static ж<Decoder> NewDecoder⁔(/*this*/ ж<decMode> Ꮡdm, io.Reader r) {
    return Ꮡ(new Decoder(r: r, d: new decoder(dm: Ꮡdm)));
}

partial struct decoder {
    internal slice<byte> data;
    internal nint off;
    internal ж<decMode> dm;
    internal slice<uint64> expectedLaterEncodingTags;
}

internal static partial error value⁔(/*this*/ ж<decoder> Ꮡd, any v) {
    if (v == nil) {
        return new InvalidUnmarshalErrorжerror(Ꮡ(new InvalidUnmarshalError("cbor: Unmarshal(nil)")));
    }
    var rv = reflect.ValueOf(v);
    if (rv.Kind() != reflect.Pointer) {
        return new InvalidUnmarshalErrorжerror(Ꮡ(new InvalidUnmarshalError("cbor: Unmarshal(non-pointer "u8 + rv.Type().String() + ")"u8)));
    } else if (rv.IsNil()) {
        return new InvalidUnmarshalErrorжerror(Ꮡ(new InvalidUnmarshalError("cbor: Unmarshal(nil "u8 + rv.Type().String() + ")"u8)));
    }
    rv = rv.Elem();
    return Ꮡd.parseToValue(rv, getTypeInfo(rv.Type()));
}

internal static error parseToValue⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var tInfo = ref ᏑtInfo.DerefOrNull();

    if (d.nextCBORNil() && v.Kind() == reflect.Pointer) {
        d.skip();
        v.SetZero();
        return default;
    }

    if (tInfo.spclType == specialTypeIface) {
        if (!v.IsNil()) {
            v = v.Elem();
            ᏑtInfo = getTypeInfo(v.Type()); tInfo = ref ᏑtInfo.DerefOrNull();
        } else {
            if (d.dm.tags != nil && d.nextCBORType() == cborTypeTag) {
                nint offΔ1 = d.off;
                slice<uint64> tagNums = default;
                while (d.nextCBORType() == cborTypeTag) {
                    var (_, _, tagNum) = d.getHead();
                    tagNums = append(tagNums, tagNum);
                }
                d.off = offΔ1;

                var registeredType = d.dm.tags.getTypeFromTagNum(tagNums);
                if (registeredType != nil) {
                    if (registeredType.Implements(tInfo.nonPtrType) || reflect.PointerTo(registeredType).Implements(tInfo.nonPtrType)) {
                        v.Set(reflect.New(registeredType));
                        v = v.Elem();
                        ᏑtInfo = getTypeInfo(registeredType); tInfo = ref ᏑtInfo.DerefOrNull();
                    }
                }
            }
        }
    }

    while (v.Kind() == reflect.Pointer) {
        if (v.IsNil()) {
            if (!v.CanSet()) {
                d.skip();
                return errors.New("cbor: cannot set new value for "u8 + v.Type().String());
            }
            v.Set(reflect.New(v.Type().Elem()));
        }
        v = v.Elem();
    }

    while (d.nextCBORType() == cborTypeTag) {
        nint offΔ2 = d.off;
        var (_, _, tagNum) = d.getHead();
        if (tagNum != tagNumSelfDescribedCBOR) {
            d.off = offΔ2;
            break;
        }
    }

    nint off = d.off;
    while (d.nextCBORType() == cborTypeTag) {
        var (_, _, tagNum) = d.getHead();
        var err = validBuiltinTag(tagNum, d.data[d.off]); if (err != nil) {
            d.skip();
            return err;
        }
    }
    d.off = off;

    if (tInfo.spclType != specialTypeNone) {
        switch (tInfo.spclType) {
        case var ᴛ when ᴛ == specialTypeEmptyIface: {
            var (iv, err) = Ꮡd.parse(false);
            if (iv != nil) {
                v.Set(reflect.ValueOf(iv));
            }
            return err;
        }
        case var ᴛ when ᴛ == specialTypeTag: {
            return Ꮡd.parseToTag(v);
        }
        case var ᴛ when ᴛ == specialTypeTime: {
            if (d.nextCBORNil()) {
                d.skip();
                return default;
            }
            var (tm, ok, err) = d.parseToTime();
            if (err != nil) {
                return err;
            }
            if (ok) {
                v.Set(reflect.ValueOf(tm));
            }
            return default;
        }
        case var ᴛ when ᴛ == specialTypeUnmarshalerIface: {
            return d.parseToUnmarshaler(v);
        }
        case var ᴛ when ᴛ == specialTypeUnexportedUnmarshalerIface: {
            return d.parseToUnexportedUnmarshaler(v);
        }
        case var ᴛ when ᴛ == specialTypeJSONUnmarshalerIface: {
            if (d.dm.jsonUnmarshalerTranscoder == nil) {
                break;
            }
            return Ꮡd.parseToJSONUnmarshaler(v);
        }}

    }

    var tagItem = d.getRegisteredTagItem(tInfo.nonPtrType); if (tagItem != nil) {
        var tΔ1 = d.nextCBORType();
        if (tΔ1 != cborTypeTag) {
            if (tagItem.opts.DecTag == DecTagRequired) {
                d.skip();
                return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                    CBORType: tΔ1.String(),
                    ΔGoType: tInfo.typ.String(),
                    errorMsg: "expect CBOR tag value")));
            }
        } else if (d.validRegisteredTagNums(tagItem) is var err && err != nil) {
            d.skip();
            return err;
        }
    }

    var t = d.nextCBORType();

    switch (t) {
    case var ᴛ when ᴛ == cborTypePositiveInt: {
        var (_, _, val) = d.getHead();
        return fillPositiveInt(t, val, v);
    }
    case var ᴛ when ᴛ == cborTypeNegativeInt: {
        var (_, _, val) = d.getHead();
        if (val > math.MaxInt64) {
            var bi = @new<big.Int>();
            bi.SetUint64(val);
            bi.Add(bi, big.NewInt(1));
            bi.Neg(bi);

            if (AreEqual(tInfo.nonPtrType, typeBigInt)) {
                v.Set(reflect.ValueOf(bi.Value));
                return default;
            }
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: tInfo.nonPtrType.String(),
                errorMsg: bi.String() + " overflows Go's int64"u8
            )));
        }
        var nValue = (int64)(-1) ^ (int64)val;
        return fillNegativeInt(t, nValue, v);
    }
    case var ᴛ when ᴛ == cborTypeByteString: {
        var (b, copied) = d.parseByteString();
        (b, var converted, var err) = d.applyByteStringTextConversion(b, v.Type());
        if (err != nil) {
            return err;
        }
        copied = copied || converted;
        return fillByteString(t, b, !copied, v, d.dm.byteStringToString, d.dm.binaryUnmarshaler, d.dm.textUnmarshaler);
    }
    case var ᴛ when ᴛ == cborTypeTextString: {
        var (b, err) = d.parseTextString();
        if (err != nil) {
            return err;
        }
        return fillTextString(t, b, v, d.dm.textUnmarshaler);
    }
    case var ᴛ when ᴛ == cborTypePrimitives: {
        var (_, ai, val) = d.getHead();
        switch (ai) {
        case var ᴛ2 when ᴛ2 == additionalInformationAsFloat16: {
            var f = (float64)float16.Frombits((uint16)val).Float32();
            return fillFloat(t, f, v);
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsFloat32: {
            var f = (float64)math.Float32frombits((uint32)val);
            return fillFloat(t, f, v);
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsFloat64: {
            var f = math.Float64frombits(val);
            return fillFloat(t, f, v);
        }
        default: {
            if (d.dm.simpleValues.rejected[((SimpleValue)(uint8)val)]) {
                return new UnacceptableDataItemErrorжerror(Ꮡ(new UnacceptableDataItemError(
                    CBORType: t.String(),
                    Message: "simple value "u8 + strconv.FormatInt((int64)val, 10) + " is not recognized"u8
                )));
            }

            switch (ai) {
            case var ᴛ3 when ᴛ3 == additionalInformationAsFalse || ᴛ3 == additionalInformationAsTrue: {
                return fillBool(t, ai == additionalInformationAsTrue, v);
            }
            case var ᴛ3 when ᴛ3 == additionalInformationAsNull || ᴛ3 == additionalInformationAsUndefined: {
                return fillNil(t, v);
            }
            default: {
                return fillPositiveInt(t, val, v);
            }}

            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == cborTypeTag: {
        var (_, _, tagNum) = d.getHead();
        switch (tagNum) {
        case var ᴛ2 when ᴛ2 == tagNumUnsignedBignum: {
            var (b, copied) = d.parseByteString();
            var bi = @new<big.Int>().SetBytes(b);

            if (AreEqual(tInfo.nonPtrType, typeBigInt)) {
                v.Set(reflect.ValueOf(bi.Value));
                return default;
            }
            if (tInfo.nonPtrKind == reflect.Slice || tInfo.nonPtrKind == reflect.Array) {
                return fillByteString(t, b, !copied, v, ByteStringToStringForbidden, d.dm.binaryUnmarshaler, d.dm.textUnmarshaler);
            }
            if (bi.IsUint64()) {
                return fillPositiveInt(t, bi.Uint64(), v);
            }
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: tInfo.nonPtrType.String(),
                errorMsg: bi.String() + " overflows "u8 + v.Type().String()
            )));
        }
        case var ᴛ2 when ᴛ2 == tagNumNegativeBignum: {
            var (b, copied) = d.parseByteString();
            var bi = @new<big.Int>().SetBytes(b);
            bi.Add(bi, big.NewInt(1));
            bi.Neg(bi);

            if (AreEqual(tInfo.nonPtrType, typeBigInt)) {
                v.Set(reflect.ValueOf(bi.Value));
                return default;
            }
            if (tInfo.nonPtrKind == reflect.Slice || tInfo.nonPtrKind == reflect.Array) {
                return fillByteString(t, b, !copied, v, ByteStringToStringForbidden, d.dm.binaryUnmarshaler, d.dm.textUnmarshaler);
            }
            if (bi.IsInt64()) {
                return fillNegativeInt(t, bi.Int64(), v);
            }
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: tInfo.nonPtrType.String(),
                errorMsg: bi.String() + " overflows "u8 + v.Type().String()
            )));
        }
        case var ᴛ2 when ᴛ2 == tagNumExpectedLaterEncodingBase64URL || ᴛ2 == tagNumExpectedLaterEncodingBase64 || ᴛ2 == tagNumExpectedLaterEncodingBase16: {
            if (d.dm.byteStringToString == ByteStringToStringAllowedWithExpectedLaterEncoding || d.dm.byteStringExpectedFormat != ByteStringExpectedFormatNone) {
                d.expectedLaterEncodingTags = append(d.expectedLaterEncodingTags, tagNum);
                defer([GoFunc("(*decoder).parseToValue.func1")] () => {
                    Ꮡd.Value.expectedLaterEncodingTags = Ꮡd.Value.expectedLaterEncodingTags.slice(0, len(Ꮡd.Value.expectedLaterEncodingTags) - 1);
                }, ref ᒐ);
            }
            break;
        }}

        return Ꮡd.parseToValue(v, ᏑtInfo);
    }
    case var ᴛ when ᴛ == cborTypeArray: {
        switch (tInfo.nonPtrKind) {
        case var ᴛ2 when ᴛ2 == reflect.Slice: {
            return Ꮡd.parseArrayToSlice(v, ᏑtInfo);
        }
        case var ᴛ2 when ᴛ2 == reflect.Array: {
            return Ꮡd.parseArrayToArray(v, ᏑtInfo);
        }
        case var ᴛ2 when ᴛ2 == reflect.Struct: {
            return Ꮡd.parseArrayToStruct(v, ᏑtInfo);
        }}

        d.skip();
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: tInfo.nonPtrType.String())));
    }
    case var ᴛ when ᴛ == cborTypeMap: {
        switch (tInfo.nonPtrKind) {
        case var ᴛ2 when ᴛ2 == reflect.Struct: {
            return Ꮡd.parseMapToStruct(v, ᏑtInfo);
        }
        case var ᴛ2 when ᴛ2 == reflect.Map: {
            return Ꮡd.parseMapToMap(v, ᏑtInfo);
        }}

        d.skip();
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: tInfo.nonPtrType.String())));
    }}

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial error parseToTag⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (d.nextCBORNil()) {
        d.skip();
        return default;
    }

    var t = d.nextCBORType();
    if (t != cborTypeTag) {
        d.skip();
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: typeTag.String())));
    }

    var (_, _, num) = d.getHead();

    var (content, err) = Ꮡd.parse(false);
    if (err != nil) {
        return err;
    }

    v.Set(reflect.ValueOf(new Tag(num, content)));
    return default;
}

internal static (time.Time, bool, error) parseToTime⁔(/*this*/ ref decoder d) {
    {
        var t = d.nextCBORType(); if (t == cborTypeTag) {
            if (d.dm.timeTag == DecTagIgnored) {
                while (t == cborTypeTag) {
                    d.getHead();
                    t = d.nextCBORType();
                }
                if (d.nextCBORNil()) {
                    d.skip();
                    return (new time.Time(), false, default);
                }
            } else {
                var (_, _, tagNum) = d.getHead();
                if (tagNum != 0 && tagNum != 1) {
                    d.skip();
                    return (new time.Time(), false, errors.New("cbor: wrong tag number for time.Time, got "u8 + strconv.Itoa((nint)tagNum) + ", expect 0 or 1"u8));
                }
            }
        } else {
            if (d.dm.timeTag == DecTagRequired) {
                d.skip();
                return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: typeTime.String(), errorMsg: "expect CBOR tag value"))));
            }
        }
    }

    {
        var t = d.nextCBORType();
        switch (t) {
        case var ᴛ when ᴛ == cborTypeByteString: {
            if (d.dm.byteStringToTime == ByteStringToTimeAllowed) {
                var (b, _) = d.parseByteString();
                var (tΔ3, err) = time.Parse(time.RFC3339, (@string)b);
                if (err != nil) {
                    return (new time.Time(), false, fmt.Errorf("cbor: cannot set %q for time.Time: %w"u8, (@string)b, err));
                }
                return (tΔ3, true, default);
            }
            return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: typeTime.String()))));
        }
        case var ᴛ when ᴛ == cborTypeTextString: {
            var (s, err) = d.parseTextString();
            if (err != nil) {
                return (new time.Time(), false, err);
            }
            (var tΔ4, err) = time.Parse(time.RFC3339, (@string)s);
            if (err != nil) {
                var evalᴛ1 = err.Error();
                return (new time.Time(), false, errors.New("cbor: cannot set "u8 + ((sstring)s) + " for time.Time: "u8 + evalᴛ1));
            }
            return (tΔ4, true, default);
        }
        case var ᴛ when ᴛ == cborTypePositiveInt: {
            var (_, _, val) = d.getHead();
            if (val > math.MaxInt64) {
                return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                    CBORType: t.String(),
                    ΔGoType: typeTime.String(),
                    errorMsg: fmt.Sprintf("%d overflows Go's int64"u8, val)
                ))));
            }
            return (time.Unix((int64)val, 0), true, default);
        }
        case var ᴛ when ᴛ == cborTypeNegativeInt: {
            var (_, _, val) = d.getHead();
            if (val > math.MaxInt64) {
                if (val == math.MaxUint64) {
                    return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                        CBORType: t.String(),
                        ΔGoType: typeTime.String(),
                        errorMsg: "-18446744073709551616 overflows Go's int64"
                    ))));
                }
                return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                    CBORType: t.String(),
                    ΔGoType: typeTime.String(),
                    errorMsg: fmt.Sprintf("-%d overflows Go's int64"u8, val + 1)
                ))));
            }
            return (time.Unix((int64)(-1) ^ (int64)val, 0), true, default);
        }
        case var ᴛ when ᴛ == cborTypePrimitives: {
            var (_, ai, val) = d.getHead();
            float64 f = default;
            switch (ai) {
            case var ᴛ2 when ᴛ2 == additionalInformationAsFloat16: {
                f = (float64)float16.Frombits((uint16)val).Float32();
                break;
            }
            case var ᴛ2 when ᴛ2 == additionalInformationAsFloat32: {
                f = (float64)math.Float32frombits((uint32)val);
                break;
            }
            case var ᴛ2 when ᴛ2 == additionalInformationAsFloat64: {
                f = math.Float64frombits(val);
                break;
            }
            default: {
                return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: typeTime.String()))));
            }}

            if (math.IsNaN(f) || math.IsInf(f, 0)) {
                return (new time.Time(), true, default);
            }
            var (seconds, fractional) = math.Modf(f);
            if (seconds > math.MaxInt64 || seconds < math.MinInt64) {
                return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                    CBORType: t.String(),
                    ΔGoType: typeTime.String(),
                    errorMsg: fmt.Sprintf("%v overflows Go's int64"u8, f)
                ))));
            }
            return (time.Unix(trunc<int64>(seconds), trunc<int64>(fractional * 1e9D)), true, default);
        }
        default: {
            return (new time.Time(), false, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: typeTime.String()))));
        }}
    }

}

internal static partial error parseToUnmarshaler⁔(/*this*/ ref decoder d, reflect.Value v) {
    if (d.nextCBORNil() && v.Kind() == reflect.Pointer && v.IsNil()) {
        d.skip();
        return default;
    }

    if (v.Kind() != reflect.Pointer && v.CanAddr()) {
        v = v.Addr();
    }
    var (u, ok) = v.Interface()._<Unmarshaler>(ᐧ); if (ok) {
        nint start = d.off;
        d.skip();
        return u.UnmarshalCBOR(d.data.slice(start, d.off));
    }
    d.skip();
    return errors.New("cbor: failed to assert "u8 + v.Type().String() + " as cbor.Unmarshaler"u8);
}

internal static partial error parseToUnexportedUnmarshaler⁔(/*this*/ ref decoder d, reflect.Value v) {
    if (d.nextCBORNil() && v.Kind() == reflect.Pointer && v.IsNil()) {
        d.skip();
        return default;
    }

    if (v.Kind() != reflect.Pointer && v.CanAddr()) {
        v = v.Addr();
    }
    var (u, ok) = v.Interface()._<unmarshaler>(ᐧ); if (ok) {
        nint start = d.off;
        d.skip();
        return u.unmarshalCBOR(d.data.slice(start, d.off));
    }
    d.skip();
    return errors.New("cbor: failed to assert "u8 + v.Type().String() + " as cbor.unmarshaler"u8);
}

internal static error parseToJSONUnmarshaler⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    if (d.nextCBORNil() && v.Kind() == reflect.Pointer && v.IsNil()) {
        d.skip();
        return default;
    }

    if (v.Kind() != reflect.Pointer && v.CanAddr()) {
        v = v.Addr();
    }
    {
        var (u, ok) = v.Interface()._<jsonUnmarshaler>(ᐧ); if (ok) {
            nint start = d.off;
            d.skip();
            var e = getEncodeBuffer();
            defer(putEncodeBuffer, e, ref ᒐ);
            var evalᴛ1 = d.data.slice(start, d.off);
            var evalᴛ2 = bytes.NewReader(evalᴛ1);
            var err = d.dm.jsonUnmarshalerTranscoder.Transcode(new bytes_BufferжWriter(e), new bytes_ReaderжReader(evalᴛ2)); if (err != nil) {
                return new TranscodeErrorжerror(Ꮡ(new TranscodeError(err: err, rtype: v.Type(), sourceFormat: "cbor", targetFormat: "json")));
            }
            return u.UnmarshalJSON(e.Bytes());
        }
    }
    d.skip();
    return errors.New("cbor: failed to assert "u8 + v.Type().String() + " as json.Unmarshaler"u8);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (any, error) parse⁔(/*this*/ ж<decoder> Ꮡd, bool skipSelfDescribedTag) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    if (skipSelfDescribedTag) {
        while (d.nextCBORType() == cborTypeTag) {
            nint offΔ1 = d.off;
            var (_, _, tagNum) = d.getHead();
            if (tagNum != tagNumSelfDescribedCBOR) {
                d.off = offΔ1;
                break;
            }
        }
    }

    nint off = d.off;
    while (d.nextCBORType() == cborTypeTag) {
        var (_, _, tagNum) = d.getHead();
        var err = validBuiltinTag(tagNum, d.data[d.off]); if (err != nil) {
            d.skip();
            return (default, err);
        }
    }
    d.off = off;

    var t = d.nextCBORType();
    switch (t) {
    case var ᴛ when ᴛ == cborTypePositiveInt: {
        var (_, _, val) = d.getHead();

        switch (d.dm.intDec) {
        case var ᴛ2 when ᴛ2 == IntDecConvertNone: {
            return (val, default);
        }
        case var ᴛ2 when ᴛ2 == IntDecConvertSigned || ᴛ2 == IntDecConvertSignedOrFail: {
            if (val > math.MaxInt64) {
                return (default, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                    CBORType: t.String(),
                    ΔGoType: reflect.TypeOf((int64)0).String(),
                    errorMsg: strconv.FormatUint(val, 10) + " overflows Go's int64"u8
                ))));
            }

            return ((int64)val, default);
        }
        case var ᴛ2 when ᴛ2 == IntDecConvertSignedOrBigInt: {
            if (val > math.MaxInt64) {
                var bi = @new<big.Int>().SetUint64(val);
                if (d.dm.bigIntDec == BigIntDecodePointer) {
                    return (bi.OrTypedNil(), default);
                }
                return (bi.Value, default);
            }

            return ((int64)val, default);
        }
        default: {
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == cborTypeNegativeInt: {
        var (_, _, val) = d.getHead();

        if (val > math.MaxInt64) {
            var bi = @new<big.Int>().SetUint64(val);
            bi.Add(bi, big.NewInt(1));
            bi.Neg(bi);

            if (d.dm.intDec == IntDecConvertSignedOrFail) {
                return (default, new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                    CBORType: t.String(),
                    ΔGoType: reflect.TypeOf((int64)0).String(),
                    errorMsg: bi.String() + " overflows Go's int64"u8
                ))));
            }

            if (d.dm.bigIntDec == BigIntDecodePointer) {
                return (bi.OrTypedNil(), default);
            }
            return (bi.Value, default);
        }

        var nValue = (int64)(-1) ^ (int64)val;
        return (nValue, default);
    }
    case var ᴛ when ᴛ == cborTypeByteString: {
        var (b, copied) = d.parseByteString();
        reflect.Type effectiveByteStringType = d.dm.defaultByteStringType;
        if (effectiveByteStringType == nil) {
            effectiveByteStringType = typeByteSlice;
        }
        (b, var converted, var err) = d.applyByteStringTextConversion(b, effectiveByteStringType);
        if (err != nil) {
            return (default, err);
        }
        copied = copied || converted;

        switch (effectiveByteStringType) {
        case var ᴛ2 when AreEqual(ᴛ2, typeByteSlice): {
            if (copied) {
                return (b, default);
            }
            var clone = new slice<byte>(len(b));
            copy(clone, b);
            return (clone, default);
        }
        case var ᴛ2 when AreEqual(ᴛ2, typeString): {
            return ((@string)b, default);
        }
        default: {
            if (copied || d.dm.defaultByteStringType.Kind() == reflect.String) {
                return (reflect.ValueOf(b).Convert(d.dm.defaultByteStringType).Interface(), default);
            }
            var clone = new slice<byte>(len(b));
            copy(clone, b);
            return (reflect.ValueOf(clone).Convert(d.dm.defaultByteStringType).Interface(), default);
        }}

        break;
    }
    case var ᴛ when ᴛ == cborTypeTextString: {
        var (b, err) = d.parseTextString();
        if (err != nil) {
            return (default, err);
        }
        return ((@string)b, default);
    }
    case var ᴛ when ᴛ == cborTypeTag: {
        nint tagOff = d.off;
        var (_, _, tagNum) = d.getHead();
        nint contentOff = d.off;

        switch (tagNum) {
        case var ᴛ2 when ᴛ2 == tagNumRFC3339Time || ᴛ2 == tagNumEpochTime: {
            d.off = tagOff;
            var (tm, _, errΔ5) = d.parseToTime();
            if (errΔ5 != nil) {
                return (default, errΔ5);
            }

            switch (d.dm.timeTagToAny) {
            case var ᴛ3 when ᴛ3 == TimeTagToTime: {
                return (tm, default);
            }
            case var ᴛ3 when ᴛ3 == TimeTagToRFC3339: {
                if (tagNum == 1) {
                    tm = tm.UTC();
                }
                var (text, errΔ7) = tm.Truncate(time.Second).MarshalText();
                if (errΔ7 != nil) {
                    return (default, fmt.Errorf("cbor: decoded time cannot be represented in RFC3339 format: %v"u8, errΔ7));
                }
                return ((@string)text, default);
            }
            case var ᴛ3 when ᴛ3 == TimeTagToRFC3339Nano: {
                if (tagNum == 1) {
                    tm = tm.UTC();
                }
                var (text, errΔ8) = tm.MarshalText();
                if (errΔ8 != nil) {
                    return (default, fmt.Errorf("cbor: decoded time cannot be represented in RFC3339 format with sub-second precision: %v"u8, errΔ8));
                }
                return ((@string)text, default);
            }
            default: {
                break;
            }}

            break;
        }
        case var ᴛ2 when ᴛ2 == tagNumUnsignedBignum: {
            var (b, _) = d.parseByteString();
            var bi = @new<big.Int>().SetBytes(b);

            if (d.dm.bigIntDec == BigIntDecodePointer) {
                return (bi.OrTypedNil(), default);
            }
            return (bi.Value, default);
        }
        case var ᴛ2 when ᴛ2 == tagNumNegativeBignum: {
            var (b, _) = d.parseByteString();
            var bi = @new<big.Int>().SetBytes(b);
            bi.Add(bi, big.NewInt(1));
            bi.Neg(bi);

            if (d.dm.bigIntDec == BigIntDecodePointer) {
                return (bi.OrTypedNil(), default);
            }
            return (bi.Value, default);
        }
        case var ᴛ2 when ᴛ2 == tagNumExpectedLaterEncodingBase64URL || ᴛ2 == tagNumExpectedLaterEncodingBase64 || ᴛ2 == tagNumExpectedLaterEncodingBase16: {
            if (d.dm.byteStringToString == ByteStringToStringAllowedWithExpectedLaterEncoding || d.dm.byteStringExpectedFormat != ByteStringExpectedFormatNone) {
                d.expectedLaterEncodingTags = append(d.expectedLaterEncodingTags, tagNum);
                defer([GoFunc("(*decoder).parse.func1")] () => {
                    Ꮡd.Value.expectedLaterEncodingTags = Ꮡd.Value.expectedLaterEncodingTags.slice(0, len(Ꮡd.Value.expectedLaterEncodingTags) - 1);
                }, ref ᒐ);
                return Ꮡd.parse(false);
            }
            break;
        }}

        if (d.dm.tags != nil) {
            var tagNums = slice<uint64>([tagNum]);
            while (d.nextCBORType() == cborTypeTag) {
                var (_, _, num) = d.getHead();
                tagNums = append(tagNums, num);
            }
            var registeredType = d.dm.tags.getTypeFromTagNum(tagNums);
            if (registeredType != nil) {
                d.off = tagOff;
                var rv = reflect.New(registeredType);
                var errΔ9 = Ꮡd.parseToValue(rv.Elem(), getTypeInfo(registeredType)); if (errΔ9 != nil) {
                    return (default, errΔ9);
                }
                return (rv.Elem().Interface(), default);
            }
        }

        d.off = contentOff;
        var (content, err) = Ꮡd.parse(false);
        if (err != nil) {
            return (default, err);
        }
        if (d.dm.unrecognizedTagToAny == UnrecognizedTagContentToAny) {
            return (content, default);
        }
        return (new Tag(tagNum, content), default);
    }
    case var ᴛ when ᴛ == cborTypePrimitives: {
        var (_, ai, val) = d.getHead();
        if (ai <= 24 && d.dm.simpleValues.rejected[((SimpleValue)(uint8)val)]) {
            return (default, new UnacceptableDataItemErrorжerror(Ꮡ(new UnacceptableDataItemError(
                CBORType: t.String(),
                Message: "simple value "u8 + strconv.FormatInt((int64)val, 10) + " is not recognized"u8
            ))));
        }
        if (ai < 20 || ai == 24) {
            return ((SimpleValue)(uint8)val, default);
        }

        switch (ai) {
        case var ᴛ2 when ᴛ2 == additionalInformationAsFalse || ᴛ2 == additionalInformationAsTrue: {
            return ((ai == additionalInformationAsTrue), default);
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsNull || ᴛ2 == additionalInformationAsUndefined: {
            return (default, default);
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsFloat16: {
            var f = (float64)float16.Frombits((uint16)val).Float32();
            return (f, default);
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsFloat32: {
            var f = (float64)math.Float32frombits((uint32)val);
            return (f, default);
        }
        case var ᴛ2 when ᴛ2 == additionalInformationAsFloat64: {
            var f = math.Float64frombits(val);
            return (f, default);
        }}

        break;
    }
    case var ᴛ when ᴛ == cborTypeArray: {
        var (ᴛ4, ᴛ5) = Ꮡd.parseArray();
        return (ᴛ4, ᴛ5);
    }
    case var ᴛ when ᴛ == cborTypeMap: {
        if (d.dm.defaultMapType != nil) {
            var m = reflect.New(d.dm.defaultMapType);
            var err = Ꮡd.parseToValue(m, getTypeInfo(m.Elem().Type()));
            if (err != nil) {
                return (default, err);
            }
            return (m.Elem().Interface(), default);
        }
        return Ꮡd.parseMap();
    }}

    return (default, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<byte>, bool) parseByteString⁔(/*this*/ ref decoder d) {
    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    if (!indefiniteLength) {
        var bΔ1 = d.data.slice(d.off, d.off + (nint)val);
        d.off += (nint)val;
        return (bΔ1, false);
    }
    var b = slice<byte>([]);
    while (!d.foundBreak()) {
        (_, _, val) = d.getHead();
        b = appendꓸꓸꓸ(b, d.data.slice(d.off, d.off + (nint)val));
        d.off += (nint)val;
    }
    return (b, true);
}

internal static (slice<byte> dst, bool transformed, error err) applyByteStringTextConversion⁔(/*this*/ ref decoder d, slice<byte> src, reflect.Type dstType) {
    switch (dstType.Kind()) {
    case var ᴛ when ᴛ == reflect.String: {
        if (d.dm.byteStringToString != ByteStringToStringAllowedWithExpectedLaterEncoding || len(d.expectedLaterEncodingTags) == 0) {
            return (src, false, default);
        }

        switch (d.expectedLaterEncodingTags[len(d.expectedLaterEncodingTags) - 1]) {
        case var ᴛ2 when ᴛ2 == tagNumExpectedLaterEncodingBase64URL: {
            var encoded = new slice<byte>(base64.RawURLEncoding.EncodedLen(len(src)));
            base64.RawURLEncoding.Encode(encoded, src);
            return (encoded, true, default);
        }
        case var ᴛ2 when ᴛ2 == tagNumExpectedLaterEncodingBase64: {
            var encoded = new slice<byte>(base64.StdEncoding.EncodedLen(len(src)));
            base64.StdEncoding.Encode(encoded, src);
            return (encoded, true, default);
        }
        case var ᴛ2 when ᴛ2 == tagNumExpectedLaterEncodingBase16: {
            var encoded = new slice<byte>(hex.EncodedLen(len(src)));
            hex.Encode(encoded, src);
            return (encoded, true, default);
        }
        default: {
            throw panic(fmt.Sprintf("unrecognized expected later encoding tag: %d"u8, d.expectedLaterEncodingTags));
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (dstType.Elem().Kind() != reflect.Uint8 || len(d.expectedLaterEncodingTags) > 0) {
            return (src, false, default);
        }

        switch (d.dm.byteStringExpectedFormat) {
        case var ᴛ2 when ᴛ2 == ByteStringExpectedBase64URL: {
            var decoded = new slice<byte>(base64.RawURLEncoding.DecodedLen(len(src)));
            var (n, errΔ6) = base64.RawURLEncoding.Decode(decoded, src);
            if (errΔ6 != nil) {
                return (default, false, new ByteStringExpectedFormatErrorжerror(newByteStringExpectedFormatError(ByteStringExpectedBase64URL, errΔ6)));
            }
            return (decoded.slice(0, n), true, default);
        }
        case var ᴛ2 when ᴛ2 == ByteStringExpectedBase64: {
            var decoded = new slice<byte>(base64.StdEncoding.DecodedLen(len(src)));
            var (n, errΔ7) = base64.StdEncoding.Decode(decoded, src);
            if (errΔ7 != nil) {
                return (default, false, new ByteStringExpectedFormatErrorжerror(newByteStringExpectedFormatError(ByteStringExpectedBase64, errΔ7)));
            }
            return (decoded.slice(0, n), true, default);
        }
        case var ᴛ2 when ᴛ2 == ByteStringExpectedBase16: {
            var decoded = new slice<byte>(hex.DecodedLen(len(src)));
            var (n, errΔ8) = hex.Decode(decoded, src);
            if (errΔ8 != nil) {
                return (default, false, new ByteStringExpectedFormatErrorжerror(newByteStringExpectedFormatError(ByteStringExpectedBase16, errΔ8)));
            }
            return (decoded.slice(0, n), true, default);
        }}

        break;
    }}

    return (src, false, default);
}

internal static (slice<byte>, error) parseTextString⁔(/*this*/ ref decoder d) {
    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    if (!indefiniteLength) {
        var bΔ1 = d.data.slice(d.off, d.off + (nint)val);
        d.off += (nint)val;
        if (d.dm.utf8 == UTF8RejectInvalid && !utf8.Valid(bΔ1)) {
            return (default, new SemanticErrorжerror(Ꮡ(new SemanticError("cbor: invalid UTF-8 string"))));
        }
        return (bΔ1, default);
    }
    var b = slice<byte>([]);
    while (!d.foundBreak()) {
        (_, _, val) = d.getHead();
        var x = d.data.slice(d.off, d.off + (nint)val);
        d.off += (nint)val;
        if (d.dm.utf8 == UTF8RejectInvalid && !utf8.Valid(x)) {
            while (!d.foundBreak()) {
                d.skip();
            }
            return (default, new SemanticErrorжerror(Ꮡ(new SemanticError("cbor: invalid UTF-8 string"))));
        }
        b = appendꓸꓸꓸ(b, x);
    }
    return (b, default);
}

internal static (slice<any>, error) parseArray⁔(/*this*/ ж<decoder> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    var hasSize = !indefiniteLength;
    nint count = (nint)val;
    if (!hasSize) {
        count = d.numOfItemsUntilBreak();
    }
    var v = new slice<any>(count);
    any e = default;
    error err = default, lastErr = default;
    for (nint i = 0; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
        (e, lastErr) = Ꮡd.parse(true); if (lastErr != nil) {
            if (err == nil) {
                err = lastErr;
            }
            continue;
        }
        v[i] = e;
    }
    return (v, err);
}

internal static error parseArrayToSlice⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var tInfo = ref ᏑtInfo.DerefOrNull();

    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    var hasSize = !indefiniteLength;
    nint count = (nint)val;
    if (!hasSize) {
        count = d.numOfItemsUntilBreak();
    }
    if (v.IsNil() || v.Cap() < count || count == 0) {
        v.Set(reflect.MakeSlice(tInfo.nonPtrType, count, count));
    }
    v.SetLen(count);
    error err = default;
    for (nint i = 0; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
        var lastErr = Ꮡd.parseToValue(v.Index(i), tInfo.elemTypeInfo); if (lastErr != nil) {
            if (err == nil) {
                err = lastErr;
            }
        }
    }
    return err;
}

internal static error parseArrayToArray⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var tInfo = ref ᏑtInfo.DerefOrNull();

    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    var hasSize = !indefiniteLength;
    nint count = (nint)val;
    nint gi = 0;
    nint vLen = v.Len();
    error err = default;
    for (nint ci = 0; (hasSize && ci < count) || (!hasSize && !d.foundBreak()); ci++) {
        if (gi < vLen) {
            var lastErr = Ꮡd.parseToValue(v.Index(gi), tInfo.elemTypeInfo); if (lastErr != nil) {
                if (err == nil) {
                    err = lastErr;
                }
            }
            gi++;
        } else {
            d.skip();
        }
    }
    if (gi < vLen) {
        for (; gi < vLen; gi++) {
            v.Index(gi).SetZero();
        }
    }
    return err;
}

internal static (any, error) parseMap⁔(/*this*/ ж<decoder> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    var hasSize = !indefiniteLength;
    nint count = (nint)val;
    var m = new map<any, any>();
    any k = default, e = default;
    error err = default, lastErr = default;
    nint keyCount = 0;
    {
        ref var i = ref heap<nint>(out var Ꮡi);
        for (i = 0; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
            (k, lastErr) = Ꮡd.parse(true); if (lastErr != nil) {
                if (err == nil) {
                    err = lastErr;
                }
                d.skip();
                continue;
            }

            var rv = reflect.ValueOf(k);
            if (!isHashableValue(rv)) {
                bool converted = default;
                if (d.dm.mapKeyByteString == MapKeyByteStringAllowed) {
                    (k, converted) = convertByteSliceToByteString(k);
                }
                if (!converted) {
                    if (err == nil) {
                        err = new InvalidMapKeyTypeErrorжerror(Ꮡ(new InvalidMapKeyTypeError(rv.Type().String())));
                    }
                    d.skip();
                    continue;
                }
            }

            (e, lastErr) = Ꮡd.parse(true); if (lastErr != nil) {
                if (err == nil) {
                    err = lastErr;
                }
                continue;
            }

            m[k] = e;

            if (d.dm.dupMapKey == DupMapKeyEnforcedAPF) {
                nint newKeyCount = len(m);
                if (newKeyCount == keyCount) {
                    m[k] = default;
                    err = new DupMapKeyErrorжerror(Ꮡ(new DupMapKeyError(k, i)));
                    i++;
                    for (; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
                        d.skip();
                        d.skip();
                    }
                    return (m, err);
                }
                keyCount = newKeyCount;
            }
        }
    }
    return (m, err);
}

internal static error parseMapToMap⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var tInfo = ref ᏑtInfo.DerefOrNull();

    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    var hasSize = !indefiniteLength;
    nint count = (nint)val;
    if (v.IsNil()) {
        nint mapsize = count;
        if (!hasSize) {
            mapsize = 0;
        }
        v.Set(reflect.MakeMapWithSize(tInfo.nonPtrType, mapsize));
    }
    var (keyType, eleType) = (tInfo.keyTypeInfo.typ, tInfo.elemTypeInfo.typ);
    var (reuseKey, reuseEle) = (isImmutableKind(tInfo.keyTypeInfo.kind), isImmutableKind(tInfo.elemTypeInfo.kind));
    reflect.Value keyValue = new(nil), eleValue = new(nil);
    var keyIsInterfaceType = AreEqual(keyType, typeIntf);
    error err = default, lastErr = default;
    nint keyCount = v.Len();
    map<any, bool> existingKeys = default;
    if (d.dm.dupMapKey == DupMapKeyEnforcedAPF) {
        existingKeys = new map<any, bool>(keyCount);
        if (keyCount > 0) {
            var vKeys = v.MapKeys();
            for (nint iΔ1 = 0; iΔ1 < len(vKeys); iΔ1++) {
                existingKeys[vKeys[iΔ1].Interface()] = true;
            }
        }
    }
    {
        ref var i = ref heap<nint>(out var Ꮡi);
        for (i = 0; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
            if (!keyValue.IsValid()) {
                keyValue = reflect.New(keyType).Elem();
            } else if (!reuseKey) {
                keyValue.SetZero();
            }
            lastErr = Ꮡd.parseToValue(keyValue, tInfo.keyTypeInfo); if (lastErr != nil) {
                if (err == nil) {
                    err = lastErr;
                }
                d.skip();
                continue;
            }

            if (keyIsInterfaceType && keyValue.Elem().IsValid()) {
                if (!isHashableValue(keyValue.Elem())) {
                    bool converted = default;
                    if (d.dm.mapKeyByteString == MapKeyByteStringAllowed) {
                        any k = default;
                        (k, converted) = convertByteSliceToByteString(keyValue.Elem().Interface());
                        if (converted) {
                            keyValue.Set(reflect.ValueOf(k));
                        }
                    }
                    if (!converted) {
                        if (err == nil) {
                            err = new InvalidMapKeyTypeErrorжerror(Ꮡ(new InvalidMapKeyTypeError(keyValue.Elem().Type().String())));
                        }
                        d.skip();
                        continue;
                    }
                }
            }

            if (!eleValue.IsValid()) {
                eleValue = reflect.New(eleType).Elem();
            } else if (!reuseEle) {
                eleValue.SetZero();
            }
            var lastErrΔ1 = Ꮡd.parseToValue(eleValue, tInfo.elemTypeInfo); if (lastErrΔ1 != nil) {
                if (err == nil) {
                    err = lastErrΔ1;
                }
                continue;
            }

            v.SetMapIndex(keyValue, eleValue);

            if (d.dm.dupMapKey == DupMapKeyEnforcedAPF) {
                nint newKeyCount = v.Len();
                if (newKeyCount == keyCount) {
                    var kvi = keyValue.Interface();
                    if (!existingKeys[kvi]) {
                        v.SetMapIndex(keyValue, reflect.New(eleType).Elem());
                        err = new DupMapKeyErrorжerror(Ꮡ(new DupMapKeyError(kvi, i)));
                        i++;
                        for (; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
                            d.skip();
                            d.skip();
                        }
                        return err;
                    }
                    delete(existingKeys, kvi);
                }
                keyCount = newKeyCount;
            }
        }
    }
    return err;
}

internal static error parseArrayToStruct⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var tInfo = ref ᏑtInfo.DerefOrNull();

    var (structType, structTypeErr) = getDecodingStructType(tInfo.nonPtrType);
    if (structTypeErr != nil) {
        return structTypeErr;
    }

    if (!structType.toArray) {
        var t = d.nextCBORType();
        d.skip();
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
            CBORType: t.String(),
            ΔGoType: tInfo.nonPtrType.String(),
            errorMsg: "cannot decode CBOR array to struct without toarray option"
        )));
    }

    nint start = d.off;
    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    var hasSize = !indefiniteLength;
    nint count = (nint)val;
    if (!hasSize) {
        count = d.numOfItemsUntilBreak();
    }
    if (count != len(structType.fields)) {
        d.off = start;
        d.skip();
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
            CBORType: cborTypeArray.String(),
            ΔGoType: tInfo.typ.String(),
            errorMsg: "cannot decode CBOR array to struct with different number of elements"
        )));
    }
    error err = default, lastErr = default;
    for (nint i = 0; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
        var f = structType.fields[i];

        reflect.Value fv = new(nil);
        if (len(f.idx) == 1) {
            fv = v.Field(f.idx[0]);
        } else {
            (fv, lastErr) = getFieldValue(v, f.idx, [GoFunc("(*decoder).parseArrayToStruct.func1")] (reflect.Value vΔ1) => {
                if (!vΔ1.CanSet()) {
                    return (new reflect.Value(), errors.New("cbor: cannot set embedded pointer to unexported struct: "u8 + vΔ1.Type().String()));
                }
                vΔ1.Set(reflect.New(vΔ1.Type().Elem()));
                return (vΔ1, default);
            });
            if (lastErr != nil && err == nil) {
                err = lastErr;
            }
            if (!fv.IsValid()) {
                d.skip();
                continue;
            }
        }

        lastErr = Ꮡd.parseToValue(fv, f.typInfo); if (lastErr != nil) {
            if (err == nil) {
                var (typeError, ok) = lastErr._<ж<UnmarshalTypeError>>(ᐧ); if (ok) {
                    typeError.StructFieldName = tInfo.typ.String() + "."u8 + f.name;
                    err = new UnmarshalTypeErrorжerror(typeError);
                } else {
                    err = lastErr;
                }
            }
        }
    }
    return err;
}

internal static void skipMapEntriesFromIndex⁔(/*this*/ ref decoder d, nint i, nint count, bool hasSize) {
    for (; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
        d.skip();
        d.skip();
    }
}

internal static error skipMapForDupKey⁔(/*this*/ ref decoder d, any dupKey, nint i, nint count, bool hasSize) {
    d.skip();
    d.skipMapEntriesFromIndex(i + 1, count, hasSize);
    return new DupMapKeyErrorжerror(Ꮡ(new DupMapKeyError(dupKey, i)));
}

internal static error skipMapForUnknownField⁔(/*this*/ ref decoder d, nint i, nint count, bool hasSize) {
    d.skip();
    d.skipMapEntriesFromIndex(i + 1, count, hasSize);
    return new UnknownFieldErrorжerror(Ꮡ(new UnknownFieldError(i)));
}

internal static error decodeToStructField⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v, ж<decodingField> Ꮡf, ж<typeInfo> ᏑtInfo) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();
    ref var tInfo = ref ᏑtInfo.DerefOrNull();

    reflect.Value fv = new(nil);

    if (len(f.idx) == 1) {
        fv = v.Field(f.idx[0]);
    } else {
        error errΔ1 = default;
        (fv, errΔ1) = getFieldValue(v, f.idx, [GoFunc("(*decoder).decodeToStructField.func1")] (reflect.Value vΔ1) => {
            if (!vΔ1.CanSet()) {
                return (new reflect.Value(), errors.New("cbor: cannot set embedded pointer to unexported struct: "u8 + vΔ1.Type().String()));
            }
            vΔ1.Set(reflect.New(vΔ1.Type().Elem()));
            return (vΔ1, default);
        });
        if (!fv.IsValid()) {
            d.skip();
            return errΔ1;
        }
    }

    var err = Ꮡd.parseToValue(fv, f.typInfo);
    if (err != nil) {
        var (typeError, ok) = err._<ж<UnmarshalTypeError>>(ᐧ); if (ok) {
            typeError.StructFieldName = tInfo.nonPtrType.String() + "."u8 + f.name;
        }
        return err;
    }

    return default;
}

internal static error parseMapToStruct⁔(/*this*/ ж<decoder> Ꮡd, reflect.Value v, ж<typeInfo> ᏑtInfo) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var tInfo = ref ᏑtInfo.DerefOrNull();

    var (structType, structTypeErr) = getDecodingStructType(tInfo.nonPtrType);
    if (structTypeErr != nil) {
        return structTypeErr;
    }

    if (structType.toArray) {
        var t = d.nextCBORType();
        d.skip();
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
            CBORType: t.String(),
            ΔGoType: tInfo.nonPtrType.String(),
            errorMsg: "cannot decode CBOR map to struct with toarray option"
        )));
    }

    var (_, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();
    var hasSize = !indefiniteLength;
    nint count = (nint)val;

    slice<bool> foundFldIdx = default;
    {
        UntypedInt maxStackFields = 128;
        nint nfields = len(structType.fields); if (nfields <= maxStackFields) {
            array<bool> a = new(128); /* maxStackFields */
            foundFldIdx = a.slice(0, nfields);
        } else {
            foundFldIdx = new slice<bool>(len(structType.fields));
        }
    }

    ref var unmatchedMapKeys = ref heap<map<any, EmptyStruct>>(out var ᏑunmatchedMapKeys);

    error err = default;

    var caseInsensitive = d.dm.fieldNameMatching == FieldNameMatchingPreferCaseSensitive;

    for (nint i = 0; (hasSize && i < count) || (!hasSize && !d.foundBreak()); i++) {
        var t = d.nextCBORType();

        var keyType = t;
        if (t == cborTypeByteString && d.dm.fieldNameByteString != FieldNameByteStringAllowed) {
            keyType = 0xff;
        }

        switch (keyType) {
        case var ᴛ when ᴛ == cborTypeTextString || ᴛ == cborTypeByteString: {
            slice<byte> keyBytes = default;
            if (t == cborTypeTextString) {
                error parseErr = default;
                (keyBytes, parseErr) = d.parseTextString();
                if (parseErr != nil) {
                    if (err == nil) {
                        err = parseErr;
                    }
                    d.skip();
                    continue;
                }
            } else {
                (keyBytes, _) = d.parseByteString();
            }

            {
                var (fldIdx, ok) = findStructFieldByKey(ref (structType).DerefOrNull(), keyBytes, caseInsensitive); if (ok) {
                    var fld = structType.fields[fldIdx];

                    switch (checkDupField(ref (d.dm).DerefOrNull(), foundFldIdx, fldIdx)) {
                    case var ᴛ2 when ᴛ2 == mapActionParseValueAndContinue: {
                        var fieldErr = Ꮡd.decodeToStructField(v, fld, ᏑtInfo); if (fieldErr != nil && err == nil) {
                            err = fieldErr;
                        }
                        continue;
                        break;
                    }
                    case var ᴛ2 when ᴛ2 == mapActionSkipAllAndReturnError: {
                        return d.skipMapForDupKey((@string)keyBytes, i, count, hasSize);
                    }
                    case var ᴛ2 when ᴛ2 == mapActionSkipValueAndContinue: {
                        d.skip();
                        continue;
                        break;
                    }}

                }
            }

            {
                var unmatchedErr = handleUnmatchedMapKey(Ꮡd, (@string)keyBytes, i, count, hasSize, ref unmatchedMapKeys); if (unmatchedErr != nil) {
                    return unmatchedErr;
                }
            }
            break;
        }
        case var ᴛ when ᴛ == cborTypePositiveInt || ᴛ == cborTypeNegativeInt: {
            int64 nameAsInt = default;

            if (t == cborTypePositiveInt) {
                var (_, _, valΔ3) = d.getHead();
                if (valΔ3 > math.MaxInt64) {
                    if (err == nil) {
                        err = new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                            CBORType: t.String(),
                            ΔGoType: reflect.TypeOf((int64)0).String(),
                            errorMsg: strconv.FormatUint(valΔ3, 10) + " overflows Go's int64"u8
                        )));
                    }
                    d.skip();
                    continue;
                }
                nameAsInt = (int64)valΔ3;
            } else {
                var (_, _, valΔ4) = d.getHead();
                if (valΔ4 > math.MaxInt64) {
                    if (err == nil) {
                        err = new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                            CBORType: t.String(),
                            ΔGoType: reflect.TypeOf((int64)0).String(),
                            errorMsg: "-1-"u8 + strconv.FormatUint(valΔ4, 10) + " overflows Go's int64"u8
                        )));
                    }
                    d.skip();
                    continue;
                }
                nameAsInt = (int64)(-1) ^ (int64)valΔ4;
            }

            {
                var (fldIdx, ok) = structType.fieldIndicesByIntKey[nameAsInt, ꟷ]; if (ok) {
                    var fld = structType.fields[fldIdx];

                    switch (checkDupField(ref (d.dm).DerefOrNull(), foundFldIdx, fldIdx)) {
                    case var ᴛ2 when ᴛ2 == mapActionParseValueAndContinue: {
                        var fieldErr = Ꮡd.decodeToStructField(v, fld, ᏑtInfo); if (fieldErr != nil && err == nil) {
                            err = fieldErr;
                        }
                        continue;
                        break;
                    }
                    case var ᴛ2 when ᴛ2 == mapActionSkipAllAndReturnError: {
                        return d.skipMapForDupKey(nameAsInt, i, count, hasSize);
                    }
                    case var ᴛ2 when ᴛ2 == mapActionSkipValueAndContinue: {
                        d.skip();
                        continue;
                        break;
                    }}

                }
            }

            {
                var unmatchedErr = handleUnmatchedMapKey(Ꮡd, nameAsInt, i, count, hasSize, ref unmatchedMapKeys); if (unmatchedErr != nil) {
                    return unmatchedErr;
                }
            }
            break;
        }
        default: {
            if (err == nil) {
                err = new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                    CBORType: t.String(),
                    ΔGoType: reflect.TypeOf("").String(),
                    errorMsg: "map key is of type "u8 + t.String() + " and cannot be used to match struct field name"u8
                )));
            }

            any otherKey = default;
            if (d.dm.dupMapKey == DupMapKeyEnforcedAPF) {
                error parseErr = default;
                (otherKey, parseErr) = Ꮡd.parse(true);
                if (parseErr != nil) {
                    d.skip();
                    continue;
                }
                if (!isHashableValue(reflect.ValueOf(otherKey))) {
                    d.skip();
                    continue;
                }
            } else {
                d.skip();
            }

            {
                var unmatchedErr = handleUnmatchedMapKey(Ꮡd, otherKey, i, count, hasSize, ref unmatchedMapKeys); if (unmatchedErr != nil) {
                    return unmatchedErr;
                }
            }
            break;
        }}

    }

    return err;
}

internal static error validRegisteredTagNums⁔(/*this*/ ref decoder d, ж<tagItem> ᏑregisteredTag) {
    ref var registeredTag = ref ᏑregisteredTag.DerefOrNull();

    var tagNums = new slice<uint64>(0, 1);
    while (d.nextCBORType() == cborTypeTag) {
        var (_, _, val) = d.getHead();
        tagNums = append(tagNums, val);
    }

    if (!registeredTag.equalTagNum(tagNums)) {
        return new WrongTagErrorжerror(Ꮡ(new WrongTagError(registeredTag.contentType, registeredTag.num, tagNums)));
    }
    return default;
}

internal static partial ж<tagItem> getRegisteredTagItem⁔(/*this*/ ref decoder d, reflect.Type vt) {
    if (d.dm.tags != nil) {
        return d.dm.tags.getTagItemFromType(vt);
    }
    return default;
}

internal static void skip⁔(/*this*/ ref decoder d) {
    var (t, _, val, indefiniteLength) = d.getHeadWithIndefiniteLengthFlag();

    if (indefiniteLength) {
        switch (t) {
        case var ᴛ when ᴛ == cborTypeByteString || ᴛ == cborTypeTextString || ᴛ == cborTypeArray || ᴛ == cborTypeMap: {
            for (;;) {
                if (isBreakFlag(d.data[d.off])) {
                    d.off++;
                    return;
                }
                d.skip();
            }
            break;
        }}

    }

    switch (t) {
    case var ᴛ when ᴛ == cborTypeByteString || ᴛ == cborTypeTextString: {
        d.off += (nint)val;
        break;
    }
    case var ᴛ when ᴛ == cborTypeArray: {
        for (nint i = 0; i < (nint)val; i++) {
            d.skip();
        }
        break;
    }
    case var ᴛ when ᴛ == cborTypeMap: {
        for (nint i = 0; i < (nint)val * 2; i++) {
            d.skip();
        }
        break;
    }
    case var ᴛ when ᴛ == cborTypeTag: {
        d.skip();
        break;
    }}

}

internal static (cborType t, byte ai, uint64 val, bool indefiniteLength) getHeadWithIndefiniteLengthFlag⁔(/*this*/ ref decoder d) {
    cborType t = default;
    byte ai = default;
    uint64 val = default;
    bool indefiniteLength = default;

    (t, ai, val) = d.getHead();
    indefiniteLength = ((additionalInformation)ai).isIndefiniteLength();
    return (t, ai, val, indefiniteLength);
}

internal static (cborType t, byte ai, uint64 val) getHead⁔(/*this*/ ref decoder d) {
    cborType t = default;
    byte ai = default;
    uint64 val = default;

    (t, ai) = parseInitialByte(d.data[d.off]);
    val = (uint64)ai;
    d.off++;

    if (ai <= maxAdditionalInformationWithoutArgument) {
        return (t, ai, val);
    }

    if (ai == additionalInformationWith1ByteArgument) {
        val = (uint64)d.data[d.off];
        d.off++;
        return (t, ai, val);
    }

    if (ai == additionalInformationWith2ByteArgument) {
        const nint argumentSize = 2;
        val = (uint64)binary.BigEndian.Uint16(d.data.slice(d.off, d.off + argumentSize));
        d.off += argumentSize;
        return (t, ai, val);
    }

    if (ai == additionalInformationWith4ByteArgument) {
        const nint argumentSize = 4;
        val = (uint64)binary.BigEndian.Uint32(d.data.slice(d.off, d.off + argumentSize));
        d.off += argumentSize;
        return (t, ai, val);
    }

    if (ai == additionalInformationWith8ByteArgument) {
        const nint argumentSize = 8;
        val = binary.BigEndian.Uint64(d.data.slice(d.off, d.off + argumentSize));
        d.off += argumentSize;
        return (t, ai, val);
    }
    return (t, ai, val);
}

internal static nint numOfItemsUntilBreak⁔(/*this*/ ref decoder d) {
    nint savedOff = d.off;
    nint i = 0;
    while (!d.foundBreak()) {
        d.skip();
        i++;
    }
    d.off = savedOff;
    return i;
}

internal static bool foundBreak⁔(/*this*/ ref decoder d) {
    if (isBreakFlag(d.data[d.off])) {
        d.off++;
        return true;
    }
    return false;
}

internal static void reset⁔(/*this*/ ref decoder d, slice<byte> data) {
    d.data = data;
    d.off = 0;
    d.expectedLaterEncodingTags = d.expectedLaterEncodingTags[..0];
}

internal static cborType nextCBORType⁔(/*this*/ ref decoder d) {
    return getType(d.data[d.off]);
}

internal static bool nextCBORNil⁔(/*this*/ ref decoder d) {
    return d.data[d.off] == 0xf6 || d.data[d.off] == 0xf7;
}

partial interface jsonUnmarshaler {
    error UnmarshalJSON(slice<byte> _);
}

internal static reflect.Type typeIntf = reflect.TypeOf(slice<any>(default)).Elem();
internal static reflect.Type typeTime = reflect.TypeOf(new time.Time());
internal static reflect.Type typeBigInt = reflect.TypeOf(new big.Int());
internal static reflect.Type typeUnmarshaler = reflect.TypeOf((ж<Unmarshaler>)nil).Elem();
internal static reflect.Type typeUnexportedUnmarshaler = reflect.TypeOf((ж<unmarshaler>)nil).Elem();
internal static reflect.Type typeBinaryUnmarshaler = reflect.TypeOf((ж<encoding.BinaryUnmarshaler>)nil).Elem();
internal static reflect.Type typeTextUnmarshaler = reflect.TypeOf((ж<encoding.TextUnmarshaler>)nil).Elem();
internal static reflect.Type typeJSONUnmarshaler = reflect.TypeOf((ж<jsonUnmarshaler>)nil).Elem();
internal static reflect.Type typeString = reflect.TypeOf("");
internal static reflect.Type typeByteSlice = reflect.TypeOf(slice<byte>(default));

internal static error fillNil(cborType _, reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Slice || ᴛ == reflect.Map || ᴛ == reflect.Interface || ᴛ == reflect.Pointer: {
        v.SetZero();
        return default;
    }}

    return default;
}

internal static error fillPositiveInt(cborType t, uint64 val, reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        if (val > math.MaxInt64) {
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: v.Type().String(),
                errorMsg: strconv.FormatUint(val, 10) + " overflows "u8 + v.Type().String()
            )));
        }
        if (v.OverflowInt((int64)val)) {
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: v.Type().String(),
                errorMsg: strconv.FormatUint(val, 10) + " overflows "u8 + v.Type().String()
            )));
        }
        v.SetInt((int64)val);
        return default;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64: {
        if (v.OverflowUint(val)) {
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: v.Type().String(),
                errorMsg: strconv.FormatUint(val, 10) + " overflows "u8 + v.Type().String()
            )));
        }
        v.SetUint(val);
        return default;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        var f = (float64)val;
        v.SetFloat(f);
        return default;
    }}

    if (AreEqual(v.Type(), typeBigInt)) {
        var i = @new<big.Int>().SetUint64(val);
        v.Set(reflect.ValueOf(i.Value));
        return default;
    }
    return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: v.Type().String())));
}

internal static error fillNegativeInt(cborType t, int64 val, reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        if (v.OverflowInt(val)) {
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: v.Type().String(),
                errorMsg: strconv.FormatInt(val, 10) + " overflows "u8 + v.Type().String()
            )));
        }
        v.SetInt(val);
        return default;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        var f = (float64)val;
        v.SetFloat(f);
        return default;
    }}

    if (AreEqual(v.Type(), typeBigInt)) {
        var i = @new<big.Int>().SetInt64(val);
        v.Set(reflect.ValueOf(i.Value));
        return default;
    }
    return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: v.Type().String())));
}

internal static partial error fillBool(cborType t, bool val, reflect.Value v) {
    if (v.Kind() == reflect.Bool) {
        v.SetBool(val);
        return default;
    }
    return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: v.Type().String())));
}

internal static error fillFloat(cborType t, float64 val, reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        if (v.OverflowFloat(val)) {
            return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(
                CBORType: t.String(),
                ΔGoType: v.Type().String(),
                errorMsg: strconv.FormatFloat(val, (byte)'E', -1, 64) + " overflows "u8 + v.Type().String()
            )));
        }
        v.SetFloat(val);
        return default;
    }}

    return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: v.Type().String())));
}

internal static error fillByteString(cborType t, slice<byte> val, bool shared, reflect.Value v, ByteStringToStringMode bsts, BinaryUnmarshalerMode bum, TextUnmarshalerMode tum) {
    if (bum == BinaryUnmarshalerByteString && reflect.PointerTo(v.Type()).Implements(typeBinaryUnmarshaler)) {
        if (v.CanAddr()) {
            v = v.Addr();
            var (u, ok) = v.Interface()._<encoding.BinaryUnmarshaler>(ᐧ); if (ok) {
                return u.UnmarshalBinary(val);
            }
        }
        return errors.New("cbor: cannot set new value for "u8 + v.Type().String());
    }
    if (bsts != ByteStringToStringForbidden) {
        if (tum == TextUnmarshalerTextString && reflect.PointerTo(v.Type()).Implements(typeTextUnmarshaler)) {
            if (v.CanAddr()) {
                v = v.Addr();
                var (u, ok) = v.Interface()._<encoding.TextUnmarshaler>(ᐧ); if (ok) {
                    var err = u.UnmarshalText(val); if (err != nil) {
                        return fmt.Errorf("cbor: cannot unmarshal text for %s: %w"u8, v.Type(), err);
                    }
                    return default;
                }
            }
            return errors.New("cbor: cannot set new value for "u8 + v.Type().String());
        }

        if (v.Kind() == reflect.String) {
            v.SetString((@string)val);
            return default;
        }
    }
    if (v.Kind() == reflect.Slice && v.Type().Elem().Kind() == reflect.Uint8) {
        var src = val;
        if (shared) {
            src = new slice<byte>(len(val));
            copy(src, val);
        }
        v.SetBytes(src);
        return default;
    }
    if (v.Kind() == reflect.Array && v.Type().Elem().Kind() == reflect.Uint8) {
        nint vLen = v.Len();
        nint i = 0;
        for (; i < vLen && i < len(val); i++) {
            v.Index(i).SetUint((uint64)val[i]);
        }
        if (i < vLen) {
            for (; i < vLen; i++) {
                v.Index(i).SetZero();
            }
        }
        return default;
    }
    return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: v.Type().String())));
}

internal static partial error fillTextString(cborType t, slice<byte> val, reflect.Value v, TextUnmarshalerMode tum) {
    if (tum == TextUnmarshalerTextString && reflect.PointerTo(v.Type()).Implements(typeTextUnmarshaler)) {
        if (v.CanAddr()) {
            v = v.Addr();
            var (u, ok) = v.Interface()._<encoding.TextUnmarshaler>(ᐧ); if (ok) {
                var err = u.UnmarshalText(val); if (err != nil) {
                    return fmt.Errorf("cbor: cannot unmarshal text for %s: %w"u8, v.Type(), err);
                }
                return default;
            }
        }
        return errors.New("cbor: cannot set new value for "u8 + v.Type().String());
    }

    if (v.Kind() == reflect.String) {
        v.SetString((@string)val);
        return default;
    }

    return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: t.String(), ΔGoType: v.Type().String())));
}

internal static bool isImmutableKind(reflect.Kind k) {
    switch (k) {
    case var ᴛ when ᴛ == reflect.Bool || ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.String: {
        return true;
    }
    default: {
        return false;
    }}

}

internal static bool isHashableValue(reflect.Value rv) {
    switch (rv.Kind()) {
    case var ᴛ when ᴛ == reflect.Slice || ᴛ == reflect.Map || ᴛ == reflect.Func: {
        return false;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        switch (rv.Type()) {
        case var ᴛ2 when AreEqual(ᴛ2, typeTag): {
            var tag = rv.Interface()._<Tag>();
            return isHashableValue(reflect.ValueOf(tag.Content));
        }
        case var ᴛ2 when AreEqual(ᴛ2, typeBigInt): {
            return false;
        }}

        break;
    }}

    return true;
}

internal static (any, bool) convertByteSliceToByteString(any v) {
    switch (v.type()) {
    case slice<byte> vΔ1: {
        return ((ByteString)vΔ1, true);
    }
    case Tag vΔ1: {
        var (content, converted) = convertByteSliceToByteString(vΔ1.Content);
        if (converted) {
            return (new Tag(Number: vΔ1.Number, Content: content), true);
        }
        break;
    }}
    return (v, false);
}

} // end cbor_package
