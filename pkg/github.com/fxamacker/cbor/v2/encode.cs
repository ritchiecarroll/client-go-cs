// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using bytes = bytes_package;
using encoding = encoding_package;
using binary = go.encoding.binary_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using big = go.math.big_package;
using rand = go.math.rand_package;
using reflect = reflect_package;
using sort = sort_package;
using strconv = strconv_package;
using sync = sync_package;
using time = time_package;
using float16 = go.github.com.x448.float16_package;
using go.encoding;
using go.github.com.x448;
using go.math;

partial class cbor_package {

public static (slice<byte>, error) Marshal(any v) {
    return defaultEncMode.Marshal(v);
}

public static partial error MarshalToBuffer(any v, ж<bytes.Buffer> buf) {
    return defaultEncMode.MarshalToBuffer(v, buf);
}

partial interface Marshaler {
    (slice<byte>, error) MarshalCBOR();
}

partial struct MarshalerError {
    internal reflect.Type typ;
    internal error err;
}

internal static partial @string Error⁔(/*this*/ ref MarshalerError e) {
    return "cbor: error calling MarshalCBOR for type "u8 + e.typ.String() + ": "u8 + e.err.Error();
}

internal static error Unwrap⁔(/*this*/ ref MarshalerError e) {
    return e.err;
}

partial struct TranscodeError {
    internal error err;
    internal reflect.Type rtype;
    internal @string sourceFormat, targetFormat;
}

internal static partial @string Error⁔(/*this*/ TranscodeError e) {
    return "cbor: cannot transcode from "u8 + e.sourceFormat + " to "u8 + e.targetFormat + ": "u8 + e.err.Error();
}

internal static error Unwrap⁔(/*this*/ TranscodeError e) {
    return e.err;
}

partial struct UnsupportedTypeError {
    public reflect.Type Type;
}

internal static partial @string Error⁔(/*this*/ ref UnsupportedTypeError e) {
    return "cbor: unsupported type: "u8 + e.Type.String();
}

partial struct UnsupportedValueError {
    internal @string msg;
}

internal static @string Error⁔(/*this*/ ref UnsupportedValueError e) {
    return "cbor: unsupported value: "u8 + e.msg;
}

partial struct SortMode /*num:nint*/;

public static SortMode SortNone => 0;
public static SortMode SortLengthFirst => 1;
public static SortMode SortBytewiseLexical => 2;
public static SortMode SortFastShuffle => 3;
public static SortMode SortCanonical => /* SortLengthFirst */ 1;
public static SortMode SortCTAP2 => /* SortBytewiseLexical */ 2;
public static SortMode SortCoreDeterministic => /* SortBytewiseLexical */ 2;
internal static SortMode maxSortMode => 4;

internal static bool valid⁔(/*this*/ SortMode sm) {
    return sm >= 0 && sm < maxSortMode;
}

partial struct StringMode /*num:nint*/;

public static StringMode StringToTextString => /* iota */ 0;
public static StringMode StringToByteString => 1;

internal static (cborType, error) cborType⁔(/*this*/ StringMode st) {
    switch (st) {
    case var ᴛ when ᴛ == StringToTextString: {
        return (cborTypeTextString, default);
    }
    case var ᴛ when ᴛ == StringToByteString: {
        return (cborTypeByteString, default);
    }}

    return (0, errors.New("cbor: invalid StringType "u8 + strconv.Itoa((nint)st)));
}

partial struct ShortestFloatMode /*num:nint*/;

public static ShortestFloatMode ShortestFloatNone => /* iota */ 0;
public static ShortestFloatMode ShortestFloat16 => 1;
internal static ShortestFloatMode maxShortestFloat => 2;

internal static bool valid⁔(/*this*/ ShortestFloatMode sfm) {
    return sfm >= 0 && sfm < maxShortestFloat;
}

partial struct NaNConvertMode /*num:nint*/;

public static NaNConvertMode NaNConvert7e00 => /* iota */ 0;
public static NaNConvertMode NaNConvertNone => 1;
public static NaNConvertMode NaNConvertPreserveSignal => 2;
public static NaNConvertMode NaNConvertQuiet => 3;
public static NaNConvertMode NaNConvertReject => 4;
internal static NaNConvertMode maxNaNConvert => 5;

internal static bool valid⁔(/*this*/ NaNConvertMode ncm) {
    return ncm >= 0 && ncm < maxNaNConvert;
}

partial struct InfConvertMode /*num:nint*/;

public static InfConvertMode InfConvertFloat16 => /* iota */ 0;
public static InfConvertMode InfConvertNone => 1;
public static InfConvertMode InfConvertReject => 2;
internal static InfConvertMode maxInfConvert => 3;

internal static bool valid⁔(/*this*/ InfConvertMode icm) {
    return icm >= 0 && icm < maxInfConvert;
}

partial struct TimeMode /*num:nint*/;

public static TimeMode TimeUnix => /* iota */ 0;
public static TimeMode TimeUnixMicro => 1;
public static TimeMode TimeUnixDynamic => 2;
public static TimeMode TimeRFC3339 => 3;
public static TimeMode TimeRFC3339Nano => 4;
public static TimeMode TimeRFC3339NanoUTC => 5;
internal static TimeMode maxTimeMode => 6;

internal static bool valid⁔(/*this*/ TimeMode tm) {
    return tm >= 0 && tm < maxTimeMode;
}

partial struct BigIntConvertMode /*num:nint*/;

public static BigIntConvertMode BigIntConvertShortest => /* iota */ 0;
public static BigIntConvertMode BigIntConvertNone => 1;
public static BigIntConvertMode BigIntConvertReject => 2;
internal static BigIntConvertMode maxBigIntConvert => 3;

internal static bool valid⁔(/*this*/ BigIntConvertMode bim) {
    return bim >= 0 && bim < maxBigIntConvert;
}

partial struct NilContainersMode /*num:nint*/;

public static NilContainersMode NilContainerAsNull => /* iota */ 0;
public static NilContainersMode NilContainerAsEmpty => 1;
internal static NilContainersMode maxNilContainersMode => 2;

internal static bool valid⁔(/*this*/ NilContainersMode m) {
    return m >= 0 && m < maxNilContainersMode;
}

partial struct OmitEmptyMode /*num:nint*/;

public static OmitEmptyMode OmitEmptyCBORValue => /* iota */ 0;
public static OmitEmptyMode OmitEmptyGoValue => 1;
internal static OmitEmptyMode maxOmitEmptyMode => 2;

internal static bool valid⁔(/*this*/ OmitEmptyMode om) {
    return om >= 0 && om < maxOmitEmptyMode;
}

partial struct FieldNameMode /*num:nint*/;

public static FieldNameMode FieldNameToTextString => /* iota */ 0;
public static FieldNameMode FieldNameToByteString => 1;
internal static FieldNameMode maxFieldNameMode => 2;

internal static bool valid⁔(/*this*/ FieldNameMode fnm) {
    return fnm >= 0 && fnm < maxFieldNameMode;
}

partial struct ByteSliceLaterFormatMode /*num:nint*/;

public static ByteSliceLaterFormatMode ByteSliceLaterFormatNone => /* iota */ 0;
public static ByteSliceLaterFormatMode ByteSliceLaterFormatBase64URL => 1;
public static ByteSliceLaterFormatMode ByteSliceLaterFormatBase64 => 2;
public static ByteSliceLaterFormatMode ByteSliceLaterFormatBase16 => 3;

internal static (uint64, error) encodingTag⁔(/*this*/ ByteSliceLaterFormatMode bsefm) {
    switch (bsefm) {
    case var ᴛ when ᴛ == ByteSliceLaterFormatNone: {
        return (0, default);
    }
    case var ᴛ when ᴛ == ByteSliceLaterFormatBase64URL: {
        return (tagNumExpectedLaterEncodingBase64URL, default);
    }
    case var ᴛ when ᴛ == ByteSliceLaterFormatBase64: {
        return (tagNumExpectedLaterEncodingBase64, default);
    }
    case var ᴛ when ᴛ == ByteSliceLaterFormatBase16: {
        return (tagNumExpectedLaterEncodingBase16, default);
    }}

    return (0, errors.New("cbor: invalid ByteSliceLaterFormat "u8 + strconv.Itoa((nint)bsefm)));
}

partial struct ByteArrayMode /*num:nint*/;

public static ByteArrayMode ByteArrayToByteSlice => /* iota */ 0;
public static ByteArrayMode ByteArrayToArray => 1;
internal static ByteArrayMode maxByteArrayMode => 2;

internal static bool valid⁔(/*this*/ ByteArrayMode bam) {
    return bam >= 0 && bam < maxByteArrayMode;
}

partial struct BinaryMarshalerMode /*num:nint*/;

public static BinaryMarshalerMode BinaryMarshalerByteString => /* iota */ 0;
public static BinaryMarshalerMode BinaryMarshalerNone => 1;
internal static BinaryMarshalerMode maxBinaryMarshalerMode => 2;

internal static bool valid⁔(/*this*/ BinaryMarshalerMode bmm) {
    return bmm >= 0 && bmm < maxBinaryMarshalerMode;
}

partial struct TextMarshalerMode /*num:nint*/;

public static TextMarshalerMode TextMarshalerNone => /* iota */ 0;
public static TextMarshalerMode TextMarshalerTextString => 1;
internal static TextMarshalerMode maxTextMarshalerMode => 2;

internal static bool valid⁔(/*this*/ TextMarshalerMode tmm) {
    return tmm >= 0 && tmm < maxTextMarshalerMode;
}

partial struct EncOptions {
    public SortMode Sort;
    public ShortestFloatMode ShortestFloat;
    public NaNConvertMode NaNConvert;
    public InfConvertMode InfConvert;
    public BigIntConvertMode BigIntConvert;
    public TimeMode Time;
    public EncTagMode TimeTag;
    public IndefLengthMode IndefLength;
    public NilContainersMode NilContainers;
    public TagsMode TagsMd;
    public OmitEmptyMode OmitEmpty;
    public StringMode String;
    public FieldNameMode FieldName;
    public ByteSliceLaterFormatMode ByteSliceLaterFormat;
    public ByteArrayMode ByteArray;
    public BinaryMarshalerMode BinaryMarshaler;
    public TextMarshalerMode TextMarshaler;
    public Transcoder JSONMarshalerTranscoder;
}

public static EncOptions CanonicalEncOptions() {
    return new EncOptions(
        Sort: SortCanonical,
        ShortestFloat: ShortestFloat16,
        NaNConvert: NaNConvert7e00,
        InfConvert: InfConvertFloat16,
        IndefLength: IndefLengthForbidden
    );
}

public static EncOptions CTAP2EncOptions() {
    return new EncOptions(
        Sort: SortCTAP2,
        ShortestFloat: ShortestFloatNone,
        NaNConvert: NaNConvertNone,
        InfConvert: InfConvertNone,
        IndefLength: IndefLengthForbidden,
        TagsMd: TagsForbidden
    );
}

public static EncOptions CoreDetEncOptions() {
    return new EncOptions(
        Sort: SortCoreDeterministic,
        ShortestFloat: ShortestFloat16,
        NaNConvert: NaNConvert7e00,
        InfConvert: InfConvertFloat16,
        IndefLength: IndefLengthForbidden
    );
}

public static EncOptions PreferredUnsortedEncOptions() {
    return new EncOptions(
        Sort: SortNone,
        ShortestFloat: ShortestFloat16,
        NaNConvert: NaNConvert7e00,
        InfConvert: InfConvertFloat16
    );
}

internal static (EncMode, error) EncMode⁔(/*this*/ EncOptions opts) {
    var (ᴛ1, ᴛ2) = opts.encMode();
    return (new encModeжEncMode(ᴛ1), ᴛ2);
}

internal static (UserBufferEncMode, error) UserBufferEncMode⁔(/*this*/ EncOptions opts) {
    var (ᴛ3, ᴛ4) = opts.encMode();
    return (new encModeжUserBufferEncMode(ᴛ3), ᴛ4);
}

internal static (EncMode, error) EncModeWithTags⁔(/*this*/ EncOptions opts, TagSet tags) {
    return opts.UserBufferEncModeWithTags(tags);
}

internal static (UserBufferEncMode, error) UserBufferEncModeWithTags⁔(/*this*/ EncOptions opts, TagSet tags) {
    if (opts.TagsMd == TagsForbidden) {
        return (default, errors.New("cbor: cannot create EncMode with TagSet when TagsMd is TagsForbidden"));
    }
    if (tags == nil) {
        return (default, errors.New("cbor: cannot create EncMode with nil value as TagSet"));
    }
    var (em, err) = opts.encMode();
    if (err != nil) {
        return (default, err);
    }
    var ts = ((tagSet)new map<reflect.Type, ж<tagItem>>());
    var syncTags = tags._<ж<syncTagSet>>();
    syncTags.of(syncTagSet.ᏑRWMutex).RLock();
    foreach (var (contentType, tag) in syncTags.t) {
        if (tag.opts.EncTag != EncTagNone) {
            ts[contentType] = tag;
        }
    }
    syncTags.of(syncTagSet.ᏑRWMutex).RUnlock();
    if (len(ts) > 0) {
        em.tags = ts;
    }
    return (new encModeжUserBufferEncMode(em), default);
}

internal static (EncMode, error) EncModeWithSharedTags⁔(/*this*/ EncOptions opts, TagSet tags) {
    return opts.UserBufferEncModeWithSharedTags(tags);
}

internal static (UserBufferEncMode, error) UserBufferEncModeWithSharedTags⁔(/*this*/ EncOptions opts, TagSet tags) {
    if (opts.TagsMd == TagsForbidden) {
        return (default, errors.New("cbor: cannot create EncMode with TagSet when TagsMd is TagsForbidden"));
    }
    if (tags == nil) {
        return (default, errors.New("cbor: cannot create EncMode with nil value as TagSet"));
    }
    var (em, err) = opts.encMode();
    if (err != nil) {
        return (default, err);
    }
    em.tags = tags;
    return (new encModeжUserBufferEncMode(em), default);
}

internal static (ж<encMode>, error) encMode⁔(/*this*/ EncOptions opts) {
    if (!opts.Sort.valid()) {
        return (default, errors.New("cbor: invalid SortMode "u8 + strconv.Itoa((nint)opts.Sort)));
    }
    if (!opts.ShortestFloat.valid()) {
        return (default, errors.New("cbor: invalid ShortestFloatMode "u8 + strconv.Itoa((nint)opts.ShortestFloat)));
    }
    if (!opts.NaNConvert.valid()) {
        return (default, errors.New("cbor: invalid NaNConvertMode "u8 + strconv.Itoa((nint)opts.NaNConvert)));
    }
    if (!opts.InfConvert.valid()) {
        return (default, errors.New("cbor: invalid InfConvertMode "u8 + strconv.Itoa((nint)opts.InfConvert)));
    }
    if (!opts.BigIntConvert.valid()) {
        return (default, errors.New("cbor: invalid BigIntConvertMode "u8 + strconv.Itoa((nint)opts.BigIntConvert)));
    }
    if (!opts.Time.valid()) {
        return (default, errors.New("cbor: invalid TimeMode "u8 + strconv.Itoa((nint)opts.Time)));
    }
    if (!opts.TimeTag.valid()) {
        return (default, errors.New("cbor: invalid TimeTag "u8 + strconv.Itoa((nint)opts.TimeTag)));
    }
    if (!opts.IndefLength.valid()) {
        return (default, errors.New("cbor: invalid IndefLength "u8 + strconv.Itoa((nint)opts.IndefLength)));
    }
    if (!opts.NilContainers.valid()) {
        return (default, errors.New("cbor: invalid NilContainers "u8 + strconv.Itoa((nint)opts.NilContainers)));
    }
    if (!opts.TagsMd.valid()) {
        return (default, errors.New("cbor: invalid TagsMd "u8 + strconv.Itoa((nint)opts.TagsMd)));
    }
    if (opts.TagsMd == TagsForbidden && opts.TimeTag == EncTagRequired) {
        return (default, errors.New("cbor: cannot set TagsMd to TagsForbidden when TimeTag is EncTagRequired"));
    }
    if (!opts.OmitEmpty.valid()) {
        return (default, errors.New("cbor: invalid OmitEmpty "u8 + strconv.Itoa((nint)opts.OmitEmpty)));
    }
    var (stringMajorType, err) = opts.String.cborType();
    if (err != nil) {
        return (default, err);
    }
    if (!opts.FieldName.valid()) {
        return (default, errors.New("cbor: invalid FieldName "u8 + strconv.Itoa((nint)opts.FieldName)));
    }
    (var byteSliceLaterEncodingTag, err) = opts.ByteSliceLaterFormat.encodingTag();
    if (err != nil) {
        return (default, err);
    }
    if (!opts.ByteArray.valid()) {
        return (default, errors.New("cbor: invalid ByteArray "u8 + strconv.Itoa((nint)opts.ByteArray)));
    }
    if (!opts.BinaryMarshaler.valid()) {
        return (default, errors.New("cbor: invalid BinaryMarshaler "u8 + strconv.Itoa((nint)opts.BinaryMarshaler)));
    }
    if (!opts.TextMarshaler.valid()) {
        return (default, errors.New("cbor: invalid TextMarshaler "u8 + strconv.Itoa((nint)opts.TextMarshaler)));
    }
    ref var em = ref heap<encMode>(new encMode(
        sort: opts.Sort,
        shortestFloat: opts.ShortestFloat,
        nanConvert: opts.NaNConvert,
        infConvert: opts.InfConvert,
        bigIntConvert: opts.BigIntConvert,
        time: opts.Time,
        timeTag: opts.TimeTag,
        indefLength: opts.IndefLength,
        nilContainers: opts.NilContainers,
        tagsMd: opts.TagsMd,
        omitEmpty: opts.OmitEmpty,
        stringType: opts.String,
        stringMajorType: stringMajorType,
        fieldName: opts.FieldName,
        byteSliceLaterFormat: opts.ByteSliceLaterFormat,
        byteSliceLaterEncodingTag: byteSliceLaterEncodingTag,
        byteArray: opts.ByteArray,
        binaryMarshaler: opts.BinaryMarshaler,
        textMarshaler: opts.TextMarshaler,
        jsonMarshalerTranscoder: opts.JSONMarshalerTranscoder
    ), out var Ꮡem);
    return (Ꮡem, default);
}

partial interface EncMode {
    (slice<byte>, error) Marshal(any v);
    ж<Encoder> NewEncoder(io.Writer w);
    EncOptions EncOptions();
}

partial interface UserBufferEncMode :
    EncMode
{
    error MarshalToBuffer(any v, ж<bytes.Buffer> buf);
    void unexport();
}

partial struct encMode {
    internal tagProvider tags;
    internal SortMode sort;
    internal ShortestFloatMode shortestFloat;
    internal NaNConvertMode nanConvert;
    internal InfConvertMode infConvert;
    internal BigIntConvertMode bigIntConvert;
    internal TimeMode time;
    internal EncTagMode timeTag;
    internal IndefLengthMode indefLength;
    internal NilContainersMode nilContainers;
    internal TagsMode tagsMd;
    internal OmitEmptyMode omitEmpty;
    internal StringMode stringType;
    internal cborType stringMajorType;
    internal FieldNameMode fieldName;
    internal ByteSliceLaterFormatMode byteSliceLaterFormat;
    internal uint64 byteSliceLaterEncodingTag;
    internal ByteArrayMode byteArray;
    internal BinaryMarshalerMode binaryMarshaler;
    internal TextMarshalerMode textMarshaler;
    internal Transcoder jsonMarshalerTranscoder;
}

internal static ж<encMode> defaultEncMode;
internal static void initᴛdefaultEncMode() { defaultEncMode = new EncOptions().encMode().Item1; }

internal static readonly ж<decMode> ᏑmarshalerForbidIndefLengthForbidTagsDecMode = new StaticBox<decMode>(new decMode(
    maxNestedLevels: maxMaxNestedLevels,
    maxArrayElements: maxMaxArrayElements,
    maxMapPairs: maxMaxMapPairs,
    indefLength: IndefLengthForbidden,
    tagsMd: TagsForbidden
));
internal static ref decMode marshalerForbidIndefLengthForbidTagsDecMode => ref ((StaticBox<decMode>)ᏑmarshalerForbidIndefLengthForbidTagsDecMode).ValueSlot;
internal static readonly ж<decMode> ᏑmarshalerAllowIndefLengthForbidTagsDecMode = new StaticBox<decMode>(new decMode(
    maxNestedLevels: maxMaxNestedLevels,
    maxArrayElements: maxMaxArrayElements,
    maxMapPairs: maxMaxMapPairs,
    indefLength: IndefLengthAllowed,
    tagsMd: TagsForbidden
));
internal static ref decMode marshalerAllowIndefLengthForbidTagsDecMode => ref ((StaticBox<decMode>)ᏑmarshalerAllowIndefLengthForbidTagsDecMode).ValueSlot;
internal static readonly ж<decMode> ᏑmarshalerForbidIndefLengthAllowTagsDecMode = new StaticBox<decMode>(new decMode(
    maxNestedLevels: maxMaxNestedLevels,
    maxArrayElements: maxMaxArrayElements,
    maxMapPairs: maxMaxMapPairs,
    indefLength: IndefLengthForbidden,
    tagsMd: TagsAllowed
));
internal static ref decMode marshalerForbidIndefLengthAllowTagsDecMode => ref ((StaticBox<decMode>)ᏑmarshalerForbidIndefLengthAllowTagsDecMode).ValueSlot;
internal static readonly ж<decMode> ᏑmarshalerAllowIndefLengthAllowTagsDecMode = new StaticBox<decMode>(new decMode(
    maxNestedLevels: maxMaxNestedLevels,
    maxArrayElements: maxMaxArrayElements,
    maxMapPairs: maxMaxMapPairs,
    indefLength: IndefLengthAllowed,
    tagsMd: TagsAllowed
));
internal static ref decMode marshalerAllowIndefLengthAllowTagsDecMode => ref ((StaticBox<decMode>)ᏑmarshalerAllowIndefLengthAllowTagsDecMode).ValueSlot;

internal static ж<decMode> getMarshalerDecMode(IndefLengthMode indefLength, TagsMode tagsMd) {
    switch (ᐧ) {
    case {} when indefLength == IndefLengthAllowed && tagsMd == TagsAllowed: {
        return ᏑmarshalerAllowIndefLengthAllowTagsDecMode;
    }
    case {} when indefLength == IndefLengthAllowed && tagsMd == TagsForbidden: {
        return ᏑmarshalerAllowIndefLengthForbidTagsDecMode;
    }
    case {} when indefLength == IndefLengthForbidden && tagsMd == TagsAllowed: {
        return ᏑmarshalerForbidIndefLengthAllowTagsDecMode;
    }
    case {} when indefLength == IndefLengthForbidden && tagsMd == TagsForbidden: {
        return ᏑmarshalerForbidIndefLengthForbidTagsDecMode;
    }
    default: {
        return Ꮡ(new decMode(
            maxNestedLevels: maxMaxNestedLevels,
            maxArrayElements: maxMaxArrayElements,
            maxMapPairs: maxMaxMapPairs,
            indefLength: indefLength,
            tagsMd: tagsMd
        ));
    }}

}

internal static EncOptions EncOptions⁔(/*this*/ ref encMode em) {
    return new EncOptions(
        Sort: em.sort,
        ShortestFloat: em.shortestFloat,
        NaNConvert: em.nanConvert,
        InfConvert: em.infConvert,
        BigIntConvert: em.bigIntConvert,
        Time: em.time,
        TimeTag: em.timeTag,
        IndefLength: em.indefLength,
        NilContainers: em.nilContainers,
        TagsMd: em.tagsMd,
        OmitEmpty: em.omitEmpty,
        String: em.stringType,
        FieldName: em.fieldName,
        ByteSliceLaterFormat: em.byteSliceLaterFormat,
        ByteArray: em.byteArray,
        BinaryMarshaler: em.binaryMarshaler,
        TextMarshaler: em.textMarshaler,
        JSONMarshalerTranscoder: em.jsonMarshalerTranscoder
    );
}

internal static void unexport⁔(/*this*/ ref encMode em) { }

internal static partial slice<byte> encTagBytes⁔(/*this*/ ref encMode em, reflect.Type t) {
    if (em.tags != nil) {
        var tagItem = em.tags.getTagItemFromType(t); if (tagItem != nil) {
            return tagItem.cborTagNum;
        }
    }
    return default;
}

internal static (slice<byte>, error) Marshal⁔(/*this*/ ж<encMode> Ꮡem, any v) {
    var e = getEncodeBuffer();

    var err = encode(e, Ꮡem, reflect.ValueOf(v)); if (err != nil) {
        putEncodeBuffer(e);
        return (default, err);
    }

    var buf = new slice<byte>(e.Len());
    copy(buf, e.Bytes());

    putEncodeBuffer(e);
    return (buf, default);
}

internal static partial error MarshalToBuffer⁔(/*this*/ ж<encMode> Ꮡem, any v, ж<bytes.Buffer> buf) {
    if (buf == nil) {
        return fmt.Errorf("cbor: encoding buffer provided by user is nil"u8);
    }
    return encode(buf, Ꮡem, reflect.ValueOf(v));
}

internal static ж<Encoder> NewEncoder⁔(/*this*/ ж<encMode> Ꮡem, io.Writer w) {
    return Ꮡ(new Encoder(w: w, em: Ꮡem));
}

[GoLazy] partial class lazyᴛencodeBufferPool { internal static readonly ж<sync.Pool> ᏑencodeBufferPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func2")] () => {
        var e = @new<bytes.Buffer>();
        e.Grow(32);
        return e.OrTypedNil();
    }
)); }
internal static ref sync.Pool encodeBufferPool => ref ((StaticBox<sync.Pool>)ᏑencodeBufferPool).ValueSlot;

internal static ж<bytes.Buffer> getEncodeBuffer() {
    return ᏑencodeBufferPool.Get()._<ж<bytes.Buffer>>();
}

internal static void putEncodeBuffer(ж<bytes.Buffer> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.Reset();
    ᏑencodeBufferPool.Put(Ꮡe.OrTypedNil());
}

internal delegate error encodeFunc(ж<bytes.Buffer> e, ж<encMode> em, reflect.Value v);
internal delegate (bool empty, error err) isEmptyFunc(ж<encMode> em, reflect.Value v);
internal delegate (bool zero, error err) isZeroFunc(reflect.Value v);

internal static partial error encode(ж<bytes.Buffer> Ꮡe, ж<encMode> em, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (!v.IsValid()) {
        e.Write(cborNil);
        return default;
    }
    var vt = v.Type();
    var (f, _, _) = getEncodeFunc(vt);
    if (f == nil) {
        return new UnsupportedTypeErrorжerror(Ꮡ(new UnsupportedTypeError(vt)));
    }

    return f(Ꮡe, em, v);
}

internal static error encodeBool(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    var bΔ1 = em.encTagBytes(v.Type()); if (bΔ1 != nil) {
        e.Write(bΔ1);
    }
    var b = cborFalse;
    if (v.Bool()) {
        b = cborTrue;
    }
    e.Write(b);
    return default;
}

internal static error encodeInt(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }
    var i = v.Int();
    if (i >= 0) {
        encodeHead(Ꮡe, (byte)cborTypePositiveInt, (uint64)i);
        return default;
    }
    i = i * (-1) - 1;
    encodeHead(Ꮡe, (byte)cborTypeNegativeInt, (uint64)i);
    return default;
}

internal static error encodeUint(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }
    encodeHead(Ꮡe, (byte)cborTypePositiveInt, v.Uint());
    return default;
}

internal static error encodeFloat(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }
    var f64 = v.Float();
    if (math.IsNaN(f64)) {
        return encodeNaN(Ꮡe, ref (Ꮡem).DerefOrNull(), v);
    }
    if (math.IsInf(f64, 0)) {
        return encodeInf(Ꮡe, ref (Ꮡem).DerefOrNull(), v);
    }
    ShortestFloatMode fopt = em.shortestFloat;
    if (v.Kind() == reflect.Float64 && (fopt == ShortestFloatNone || cannotFitFloat32(f64))) {
        UntypedInt argumentSizeΔ1 = 8;
        UntypedInt headSizeΔ1 = /* 1 + argumentSize */ 9;
        array<byte> scratchΔ1 = new(9); /* headSize */
        scratchΔ1[0] = (byte)((byte)cborTypePrimitives | (byte)additionalInformationAsFloat64);
        var evalᴛ1 = scratchΔ1[1..];
        var evalᴛ2 = math.Float64bits(f64);
        binary.BigEndian.PutUint64(evalᴛ1, evalᴛ2);
        e.Write(scratchΔ1[..]);
        return default;
    }

    var f32 = (float32)f64;
    if (fopt == ShortestFloat16) {
        float16.Float16 f16 = default;
        float16.Precision p = float16.PrecisionFromfloat32(f32);
        switch (p) {
        case var ᴛ when ᴛ == float16.PrecisionExact: {
            f16 = float16.Fromfloat32(f32);
            break;
        }
        case var ᴛ when ᴛ == float16.PrecisionUnknown: {
            f16 = float16.Fromfloat32(f32);
            if (f16.Float32() == f32) {
                p = float16.PrecisionExact;
            }
            break;
        }}

        if (p == float16.PrecisionExact) {
            UntypedInt argumentSizeΔ2 = 2;
            UntypedInt headSizeΔ2 = /* 1 + argumentSize */ 3;
            array<byte> scratchΔ2 = new(3); /* headSize */
            scratchΔ2[0] = (byte)((byte)cborTypePrimitives | (byte)additionalInformationAsFloat16);
            binary.BigEndian.PutUint16(scratchΔ2[1..], (uint16)f16);
            e.Write(scratchΔ2[..]);
            return default;
        }
    }

    UntypedInt argumentSize = 4;
    UntypedInt headSize = /* 1 + argumentSize */ 5;
    array<byte> scratch = new(5); /* headSize */
    scratch[0] = (byte)((byte)cborTypePrimitives | (byte)additionalInformationAsFloat32);
    var evalᴛ3 = scratch[1..];
    var evalᴛ4 = math.Float32bits(f32);
    binary.BigEndian.PutUint32(evalᴛ3, evalᴛ4);
    e.Write(scratch[..]);
    return default;
}

internal static error encodeInf(ж<bytes.Buffer> Ꮡe, ref encMode em, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();

    var f64 = v.Float();
    switch (em.infConvert) {
    case var ᴛ when ᴛ == InfConvertReject: {
        return new UnsupportedValueErrorжerror(Ꮡ(new UnsupportedValueError(msg: "floating-point infinity")));
    }
    case var ᴛ when ᴛ == InfConvertFloat16: {
        if (f64 > 0D) {
            e.Write(cborPositiveInfinity);
        } else {
            e.Write(cborNegativeInfinity);
        }
        return default;
    }}

    if (v.Kind() == reflect.Float64) {
        return encodeFloat64(Ꮡe, f64);
    }
    return encodeFloat32(Ꮡe, (float32)f64);
}

internal static error encodeNaN(ж<bytes.Buffer> Ꮡe, ref encMode em, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();

    switch (em.nanConvert) {
    case var ᴛ when ᴛ == NaNConvert7e00: {
        e.Write(cborNaN);
        return default;
    }
    case var ᴛ when ᴛ == NaNConvertNone: {
        if (v.Kind() == reflect.Float64) {
            return encodeFloat64(Ꮡe, v.Float());
        }
        var f32 = float32NaNFromReflectValue(v);
        return encodeFloat32(Ꮡe, f32);
    }
    case var ᴛ when ᴛ == NaNConvertReject: {
        return new UnsupportedValueErrorжerror(Ꮡ(new UnsupportedValueError(msg: "floating-point NaN")));
    }
    default: {
        if (v.Kind() == reflect.Float64) {
            var f64 = v.Float();
            var f64bits = math.Float64bits(f64);
            if (em.nanConvert == NaNConvertQuiet && (uint64)(f64bits & ((uint64)1 << 51)) == 0) {
                f64bits |= (uint64)(((uint64)1 << 51));
                f64 = math.Float64frombits(f64bits);
            }
            if ((f64bits & 0x1fffffff) != 0) {
                return encodeFloat64(Ꮡe, f64);
            }
            var sign = (uint32)((uint32)(f64bits >> 32) & ((uint32)1 << 31));
            var exp = (uint32)0x7f800000;
            var coef = (uint32)((f64bits & 0xfffffffffffffUL) >> 29);
            var f32bitsΔ1 = sign | exp | coef;
            var f32Δ1 = math.Float32frombits(f32bitsΔ1);
            if ((f32bitsΔ1 & 0x1fff) != 0) {
                return encodeFloat32(Ꮡe, f32Δ1);
            }
            var (f16Δ1, _) = float16.FromNaN32ps(f32Δ1);
            return encodeFloat16(Ꮡe, f16Δ1);
        }

        var f32 = float32NaNFromReflectValue(v);
        var f32bits = math.Float32bits(f32);
        if (em.nanConvert == NaNConvertQuiet && (uint32)(f32bits & ((uint32)1 << 22)) == 0) {
            f32bits |= (uint32)(((uint32)1 << 22));
            f32 = math.Float32frombits(f32bits);
        }
        if ((f32bits & 0x1fff) != 0) {
            return encodeFloat32(Ꮡe, f32);
        }
        var (f16, _) = float16.FromNaN32ps(f32);
        return encodeFloat16(Ꮡe, f16);
    }}

}

internal static error encodeFloat16(ж<bytes.Buffer> Ꮡe, float16.Float16 f16) {
    ref var e = ref Ꮡe.DerefOrNull();

    UntypedInt argumentSize = 2;
    UntypedInt headSize = /* 1 + argumentSize */ 3;
    array<byte> scratch = new(3); /* headSize */
    scratch[0] = (byte)((byte)cborTypePrimitives | (byte)additionalInformationAsFloat16);
    binary.BigEndian.PutUint16(scratch[1..], (uint16)f16);
    e.Write(scratch[..]);
    return default;
}

internal static error encodeFloat32(ж<bytes.Buffer> Ꮡe, float32 f32) {
    ref var e = ref Ꮡe.DerefOrNull();

    UntypedInt argumentSize = 4;
    UntypedInt headSize = /* 1 + argumentSize */ 5;
    array<byte> scratch = new(5); /* headSize */
    scratch[0] = (byte)((byte)cborTypePrimitives | (byte)additionalInformationAsFloat32);
    var evalᴛ1 = scratch[1..];
    var evalᴛ2 = math.Float32bits(f32);
    binary.BigEndian.PutUint32(evalᴛ1, evalᴛ2);
    e.Write(scratch[..]);
    return default;
}

internal static error encodeFloat64(ж<bytes.Buffer> Ꮡe, float64 f64) {
    ref var e = ref Ꮡe.DerefOrNull();

    UntypedInt argumentSize = 8;
    UntypedInt headSize = /* 1 + argumentSize */ 9;
    array<byte> scratch = new(9); /* headSize */
    scratch[0] = (byte)((byte)cborTypePrimitives | (byte)additionalInformationAsFloat64);
    var evalᴛ1 = scratch[1..];
    var evalᴛ2 = math.Float64bits(f64);
    binary.BigEndian.PutUint64(evalᴛ1, evalᴛ2);
    e.Write(scratch[..]);
    return default;
}

internal static error encodeByteString(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    reflect.Kind vk = v.Kind();
    if (vk == reflect.Slice && v.IsNil() && em.nilContainers == NilContainerAsNull) {
        e.Write(cborNil);
        return default;
    }
    if (vk == reflect.Slice && v.Type().Elem().Kind() == reflect.Uint8 && em.byteSliceLaterEncodingTag != 0) {
        encodeHead(Ꮡe, (byte)cborTypeTag, em.byteSliceLaterEncodingTag);
    }
    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }
    nint slen = v.Len();
    if (slen == 0) {
        return e.WriteByte((byte)cborTypeByteString);
    }
    encodeHead(Ꮡe, (byte)cborTypeByteString, (uint64)slen);
    if (vk == reflect.Array) {
        for (nint i = 0; i < slen; i++) {
            e.WriteByte((byte)v.Index(i).Uint());
        }
        return default;
    }
    e.Write(v.Bytes());
    return default;
}

internal static error encodeString(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }
    @string s = v.String();
    encodeHead(Ꮡe, (byte)em.stringMajorType, (uint64)len(s));
    e.WriteString(s);
    return default;
}

partial struct arrayEncodeFunc {
    internal encodeFunc f;
}

internal static error encode⁔(/*this*/ arrayEncodeFunc ae, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.byteArray == ByteArrayToByteSlice && v.Type().Elem().Kind() == reflect.Uint8) {
        return encodeByteString(Ꮡe, Ꮡem, v);
    }
    if (v.Kind() == reflect.Slice && v.IsNil() && em.nilContainers == NilContainerAsNull) {
        e.Write(cborNil);
        return default;
    }
    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }
    nint alen = v.Len();
    if (alen == 0) {
        return e.WriteByte((byte)cborTypeArray);
    }
    encodeHead(Ꮡe, (byte)cborTypeArray, (uint64)alen);
    for (nint i = 0; i < alen; i++) {
        var err = ae.f(Ꮡe, Ꮡem, v.Index(i)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal delegate error encodeKeyValueFunc(ж<bytes.Buffer> e, ж<encMode> em, reflect.Value v, slice<keyValue> kvs);

partial struct mapEncodeFunc {
    internal encodeKeyValueFunc e;
}

internal static error encode⁔(/*this*/ mapEncodeFunc me, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (v.IsNil() && em.nilContainers == NilContainerAsNull) {
        e.Write(cborNil);
        return default;
    }
    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }
    nint mlen = v.Len();
    if (mlen == 0) {
        return e.WriteByte((byte)cborTypeMap);
    }

    encodeHead(Ꮡe, (byte)cborTypeMap, (uint64)mlen);
    if (em.sort == SortNone || em.sort == SortFastShuffle || mlen <= 1) {
        return me.e(Ꮡe, Ꮡem, v, default);
    }

    var kvsp = getKeyValues(v.Len());
    defer(putKeyValues, kvsp, ref ᒐ);
    var kvs = kvsp.ValueSlot;

    nint kvBeginOffset = e.Len();
    var err = me.e(Ꮡe, Ꮡem, v, kvs); if (err != nil) {
        return err;
    }
    nint kvTotalLen = e.Len() - kvBeginOffset;

    e.Grow(kvTotalLen);
    var tmp = e.Bytes().slice(e.Len(), e.Len() + kvTotalLen);
    var dst = e.Bytes().slice(kvBeginOffset);

    if (em.sort == SortBytewiseLexical) {
        sort.Sort(new bytewiseKeyValueSorterжInterface(Ꮡ(new bytewiseKeyValueSorter(kvs: kvs, data: dst))));
    } else {
        sort.Sort(new lengthFirstKeyValueSorterжInterface(Ꮡ(new lengthFirstKeyValueSorter(kvs: kvs, data: dst))));
    }

    nint sortedOffset = 0;
    foreach (var (_, kv) in range(kvs)) {
        copy(tmp.slice(sortedOffset), dst.slice(kv.offset, kv.nextOffset));
        sortedOffset += kv.nextOffset - kv.offset;
    }
    copy(dst, tmp.slice(0, kvTotalLen));

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct keyValue {
    internal nint offset;
    internal nint valueOffset;
    internal nint nextOffset;
}

partial struct bytewiseKeyValueSorter {
    internal slice<keyValue> kvs;
    internal slice<byte> data;
}

internal static nint Len⁔(/*this*/ ref bytewiseKeyValueSorter x) {
    return len(x.kvs);
}

internal static void Swap⁔(/*this*/ ref bytewiseKeyValueSorter x, nint i, nint j) {
    (x.kvs[i], x.kvs[j]) = (x.kvs[j], x.kvs[i]);
}

internal static bool Less⁔(/*this*/ ref bytewiseKeyValueSorter x, nint i, nint j) {
    var (kvi, kvj) = (x.kvs[i], x.kvs[j]);
    return bytes.Compare(x.data.slice(kvi.offset, kvi.valueOffset), x.data.slice(kvj.offset, kvj.valueOffset)) < 0;
}

partial struct lengthFirstKeyValueSorter {
    internal slice<keyValue> kvs;
    internal slice<byte> data;
}

internal static nint Len⁔(/*this*/ ref lengthFirstKeyValueSorter x) {
    return len(x.kvs);
}

internal static void Swap⁔(/*this*/ ref lengthFirstKeyValueSorter x, nint i, nint j) {
    (x.kvs[i], x.kvs[j]) = (x.kvs[j], x.kvs[i]);
}

internal static bool Less⁔(/*this*/ ref lengthFirstKeyValueSorter x, nint i, nint j) {
    var (kvi, kvj) = (x.kvs[i], x.kvs[j]);
    nint keyLengthDifference = (kvi.valueOffset - kvi.offset) - (kvj.valueOffset - kvj.offset); if (keyLengthDifference != 0) {
        return keyLengthDifference < 0;
    }
    return bytes.Compare(x.data.slice(kvi.offset, kvi.valueOffset), x.data.slice(kvj.offset, kvj.valueOffset)) < 0;
}

internal static readonly ж<sync.Pool> ᏑkeyValuePool = new StaticBox<sync.Pool>(new sync.Pool());
internal static ref sync.Pool keyValuePool => ref ((StaticBox<sync.Pool>)ᏑkeyValuePool).ValueSlot;

internal static ж<slice<keyValue>> getKeyValues(nint length) {
    var v = ᏑkeyValuePool.Get();
    if (v == nil) {
        ref var yΔ1 = ref heap<slice<keyValue>>(new slice<keyValue>(length), out var ᏑyΔ1);
        return ᏑyΔ1;
    }
    var x = v._<ж<slice<keyValue>>>();
    if (cap(x.ValueSlot) >= length) {
        x.ValueSlot = (x.ValueSlot).slice(0, length);
        return x;
    }
    ᏑkeyValuePool.Put(x.OrTypedNil());
    ref var y = ref heap<slice<keyValue>>(new slice<keyValue>(length), out var Ꮡy);
    return Ꮡy;
}

internal static void putKeyValues(ж<slice<keyValue>> Ꮡx) {
    ref var x = ref Ꮡx.DerefOrNull();

    x = (x)[..0];
    ᏑkeyValuePool.Put(Ꮡx.OrTypedNil());
}

internal static error /*err*/ encodeStructToArray(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    error err = default;
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    (var structType, err) = getEncodingStructType(v.Type());
    if (err != nil) {
        return err;
    }

    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }

    var flds = structType.fields;

    encodeHead(Ꮡe, (byte)cborTypeArray, (uint64)len(flds));
    for (nint i = 0; i < len(flds); i++) {
        var f = flds[i];

        reflect.Value fv = new(nil);
        if (len(f.idx) == 1) {
            fv = v.Field(f.idx[0]);
        } else {
            (fv, _) = getFieldValue(v, f.idx, [GoFunc("encodeStructToArray.func1")] (reflect.Value _Δp0) => {
                Ꮡe.Write(cborNil);
                return (new reflect.Value(), default);
            });
            if (!fv.IsValid()) {
                continue;
            }
        }

        var errΔ1 = f.ef(Ꮡe, Ꮡem, fv); if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    return default;
}

internal static error /*err*/ encodeStruct(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    error err = default;
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    (var structType, err) = getEncodingStructType(v.Type());
    if (err != nil) {
        return err;
    }

    var flds = structType.getFields(Ꮡem);

    nint start = 0;
    if (em.sort == SortFastShuffle && len(flds) > 0) {
        start = rand.Intn(len(flds));
    }

    var b = em.encTagBytes(v.Type()); if (b != nil) {
        e.Write(b);
    }

    nint encodedHeadLen = encodeHead(Ꮡe, (byte)cborTypeMap, (uint64)len(flds));

    nint kvBeginOffset = e.Len();
    nint kvCount = 0;
    for (nint offset = 0; offset < len(flds); offset++) {
        var f = flds[(start + offset) % len(flds)];

        reflect.Value fv = new(nil);
        if (len(f.idx) == 1) {
            fv = v.Field(f.idx[0]);
        } else {
            (fv, _) = getFieldValue(v, f.idx, [GoFunc("encodeStruct.func1")] (reflect.Value _Δp0) => (new reflect.Value(), default));
            if (!fv.IsValid()) {
                continue;
            }
        }
        if (f.omitEmpty) {
            var (empty, errΔ1) = f.ief(Ꮡem, fv);
            if (errΔ1 != nil) {
                return errΔ1;
            }
            if (empty) {
                continue;
            }
        }
        if (f.omitZero) {
            var (zero, errΔ2) = f.izf(fv);
            if (errΔ2 != nil) {
                return errΔ2;
            }
            if (zero) {
                continue;
            }
        }

        if (!f.keyAsInt && em.fieldName == FieldNameToByteString) {
            e.Write(f.cborNameByteString);
        } else {
            e.Write(f.cborName);
        }

        var errΔ3 = f.ef(Ꮡe, Ꮡem, fv); if (errΔ3 != nil) {
            return errΔ3;
        }

        kvCount++;
    }

    if (len(flds) == kvCount) {
        return default;
    }

    nint actualHeadLen = default;
    {
        ref var headbuf = ref heap<bytes.Buffer>(bytes.NewBuffer(e.Bytes().slice(kvBeginOffset - encodedHeadLen, kvBeginOffset - encodedHeadLen, kvBeginOffset)).Value, out var Ꮡheadbuf);
        actualHeadLen = encodeHead(Ꮡheadbuf, (byte)cborTypeMap, (uint64)kvCount);
    }

    if (actualHeadLen == encodedHeadLen) {
        return default;
    }

    nint excessReservedBytes = encodedHeadLen - actualHeadLen;
    var dst = e.Bytes().slice(kvBeginOffset - excessReservedBytes, e.Len() - excessReservedBytes);
    var src = e.Bytes().slice(kvBeginOffset, e.Len());
    copy(dst, src);

    e.Truncate(e.Len() - excessReservedBytes);
    return default;
}

internal static error encodeIntf(ж<bytes.Buffer> Ꮡe, ж<encMode> em, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (v.IsNil()) {
        e.Write(cborNil);
        return default;
    }
    return encode(Ꮡe, em, v.Elem());
}

internal static error encodeTime(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    var t = v.Interface()._<time.Time>();
    if (t.IsZero()) {
        e.Write(cborNil);
        return default;
    }
    if (em.timeTag == EncTagRequired) {
        nint tagNumber = 1;
        if (em.time == TimeRFC3339 || em.time == TimeRFC3339Nano || em.time == TimeRFC3339NanoUTC) {
            tagNumber = 0;
        }
        encodeHead(Ꮡe, (byte)cborTypeTag, (uint64)tagNumber);
    }
    switch (em.time) {
    case var ᴛ when ᴛ == TimeUnix: {
        var secs = t.Unix();
        return encodeInt(Ꮡe, Ꮡem, reflect.ValueOf(secs));
    }
    case var ᴛ when ᴛ == TimeUnixMicro: {
        t = t.UTC().Round(time.Microsecond);
        var f = (float64)t.UnixNano() / 1e9D;
        return encodeFloat(Ꮡe, Ꮡem, reflect.ValueOf(f));
    }
    case var ᴛ when ᴛ == TimeUnixDynamic: {
        t = t.UTC().Round(time.Microsecond);
        var (secs, nsecs) = (t.Unix(), (uint64)t.Nanosecond());
        if (nsecs == 0) {
            return encodeInt(Ꮡe, Ꮡem, reflect.ValueOf(secs));
        }
        var f = (float64)secs + (float64)nsecs / 1e9D;
        return encodeFloat(Ꮡe, Ꮡem, reflect.ValueOf(f));
    }
    case var ᴛ when ᴛ == TimeRFC3339: {
        @string s = t.Format(time.RFC3339);
        return encodeString(Ꮡe, Ꮡem, reflect.ValueOf(s));
    }
    case var ᴛ when ᴛ == TimeRFC3339NanoUTC: {
        @string s = t.UTC().Format(time.RFC3339Nano);
        return encodeString(Ꮡe, Ꮡem, reflect.ValueOf(s));
    }
    default: {
        @string s = t.Format(time.RFC3339Nano);
        return encodeString(Ꮡe, Ꮡem, reflect.ValueOf(s));
    }}

}

internal static error encodeBigInt(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.bigIntConvert == BigIntConvertReject) {
        return new UnsupportedTypeErrorжerror(Ꮡ(new UnsupportedTypeError(Type: typeBigInt)));
    }

    var vbi = v.Interface()._<big.Int>();
    nint sign = vbi.Sign();
    var bi = @new<big.Int>().SetBytes(vbi.Bytes());
    if (sign < 0) {
        bi.Sub(bi, big.NewInt(1));
    }

    if (em.bigIntConvert == BigIntConvertShortest) {
        if (bi.IsUint64()) {
            if (sign >= 0) {
                encodeHead(Ꮡe, (byte)cborTypePositiveInt, bi.Uint64());
                return default;
            }
            encodeHead(Ꮡe, (byte)cborTypeNegativeInt, bi.Uint64());
            return default;
        }
    }

    nint tagNum = 2;
    if (sign < 0) {
        tagNum = 3;
    }
    encodeHead(Ꮡe, (byte)cborTypeTag, (uint64)tagNum);
    var b = bi.Bytes();
    encodeHead(Ꮡe, (byte)cborTypeByteString, (uint64)len(b));
    e.Write(b);
    return default;
}

partial struct binaryMarshalerEncoder {
    internal encodeFunc alternateEncode;
    internal isEmptyFunc alternateIsEmpty;
}

internal static partial error encode⁔(/*this*/ binaryMarshalerEncoder bme, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.binaryMarshaler != BinaryMarshalerByteString) {
        return bme.alternateEncode(Ꮡe, Ꮡem, v);
    }

    var vt = v.Type();
    var (m, ok) = v.Interface()._<encoding.BinaryMarshaler>(ᐧ);
    if (!ok) {
        var pv = reflect.New(vt);
        pv.Elem().Set(v);
        m = pv.Interface()._<encoding.BinaryMarshaler>();
    }
    var (data, err) = m.MarshalBinary();
    if (err != nil) {
        return err;
    }
    var b = em.encTagBytes(vt); if (b != nil) {
        e.Write(b);
    }
    encodeHead(Ꮡe, (byte)cborTypeByteString, (uint64)len(data));
    e.Write(data);
    return default;
}

internal static partial (bool, error) isEmpty⁔(/*this*/ binaryMarshalerEncoder bme, ж<encMode> Ꮡem, reflect.Value v) {
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.binaryMarshaler != BinaryMarshalerByteString) {
        return bme.alternateIsEmpty(Ꮡem, v);
    }

    var (m, ok) = v.Interface()._<encoding.BinaryMarshaler>(ᐧ);
    if (!ok) {
        var pv = reflect.New(v.Type());
        pv.Elem().Set(v);
        m = pv.Interface()._<encoding.BinaryMarshaler>();
    }
    var (data, err) = m.MarshalBinary();
    if (err != nil) {
        return (false, err);
    }
    return (len(data) == 0, default);
}

partial struct textMarshalerEncoder {
    internal encodeFunc alternateEncode;
    internal isEmptyFunc alternateIsEmpty;
}

internal static partial error encode⁔(/*this*/ textMarshalerEncoder tme, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.textMarshaler == TextMarshalerNone) {
        return tme.alternateEncode(Ꮡe, Ꮡem, v);
    }

    var vt = v.Type();
    var (m, ok) = v.Interface()._<encoding.TextMarshaler>(ᐧ);
    if (!ok) {
        var pv = reflect.New(vt);
        pv.Elem().Set(v);
        m = pv.Interface()._<encoding.TextMarshaler>();
    }
    var (data, err) = m.MarshalText();
    if (err != nil) {
        return fmt.Errorf("cbor: cannot marshal text for %s: %w"u8, vt, err);
    }
    var b = em.encTagBytes(vt); if (b != nil) {
        e.Write(b);
    }

    encodeHead(Ꮡe, (byte)cborTypeTextString, (uint64)len(data));
    e.Write(data);
    return default;
}

internal static partial (bool, error) isEmpty⁔(/*this*/ textMarshalerEncoder tme, ж<encMode> Ꮡem, reflect.Value v) {
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.textMarshaler == TextMarshalerNone) {
        return tme.alternateIsEmpty(Ꮡem, v);
    }

    var (m, ok) = v.Interface()._<encoding.TextMarshaler>(ᐧ);
    if (!ok) {
        var pv = reflect.New(v.Type());
        pv.Elem().Set(v);
        m = pv.Interface()._<encoding.TextMarshaler>();
    }
    var (data, err) = m.MarshalText();
    if (err != nil) {
        return (false, fmt.Errorf("cbor: cannot marshal text for %s: %w"u8, v.Type(), err));
    }
    return (len(data) == 0, default);
}

partial struct jsonMarshalerEncoder {
    internal encodeFunc alternateEncode;
    internal isEmptyFunc alternateIsEmpty;
}

internal static partial error encode⁔(/*this*/ jsonMarshalerEncoder jme, ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.jsonMarshalerTranscoder == nil) {
        return jme.alternateEncode(Ꮡe, Ꮡem, v);
    }

    var vt = v.Type();
    var (m, ok) = v.Interface()._<jsonMarshaler>(ᐧ);
    if (!ok) {
        var pv = reflect.New(vt);
        pv.Elem().Set(v);
        m = pv.Interface()._<jsonMarshaler>();
    }

    var (json, err) = m.MarshalJSON();
    if (err != nil) {
        return err;
    }

    nint offset = e.Len();

    var b = em.encTagBytes(vt); if (b != nil) {
        e.Write(b);
    }

    var evalᴛ1 = bytes.NewReader(json);
    var errΔ1 = em.jsonMarshalerTranscoder.Transcode(new bytes_BufferжWriter(Ꮡe), new bytes_ReaderжReader(evalᴛ1)); if (errΔ1 != nil) {
        return new TranscodeErrorжerror(Ꮡ(new TranscodeError(err: errΔ1, rtype: vt, sourceFormat: "json", targetFormat: "cbor")));
    }

    var d = new decoder(data: e.Bytes().slice(offset), dm: getMarshalerDecMode(em.indefLength, em.tagsMd));
    var errΔ2 = d.wellformed(false, true); if (errΔ2 != nil) {
        e.Truncate(offset);
        return new TranscodeErrorжerror(Ꮡ(new TranscodeError(err: errΔ2, rtype: vt, sourceFormat: "json", targetFormat: "cbor")));
    }

    return default;
}

internal static partial (bool, error) isEmpty⁔(/*this*/ jsonMarshalerEncoder jme, ж<encMode> Ꮡem, reflect.Value v) {
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.jsonMarshalerTranscoder == nil) {
        return jme.alternateIsEmpty(Ꮡem, v);
    }

    return (false, default);
}

internal static partial error encodeMarshalerType(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.tagsMd == TagsForbidden && AreEqual(v.Type(), typeRawTag)) {
        return errors.New("cbor: cannot encode cbor.RawTag when TagsMd is TagsForbidden");
    }
    var (m, ok) = v.Interface()._<Marshaler>(ᐧ);
    if (!ok) {
        var pv = reflect.New(v.Type());
        pv.Elem().Set(v);
        m = pv.Interface()._<Marshaler>();
    }
    var (data, err) = m.MarshalCBOR();
    if (err != nil) {
        return err;
    }

    var d = new decoder(data: data, dm: getMarshalerDecMode(em.indefLength, em.tagsMd));
    err = d.wellformed(false, true);
    if (err != nil) {
        return new MarshalerErrorжerror(Ꮡ(new MarshalerError(typ: v.Type(), err: err)));
    }

    e.Write(data);
    return default;
}

internal static error encodeTag(ж<bytes.Buffer> Ꮡe, ж<encMode> Ꮡem, reflect.Value v) {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var em = ref Ꮡem.DerefOrNull();

    if (em.tagsMd == TagsForbidden) {
        return errors.New("cbor: cannot encode cbor.Tag when TagsMd is TagsForbidden");
    }

    var t = v.Interface()._<Tag>();

    if (t.Number == 0 && t.Content == nil) {
        e.Write(cborNil);
        return default;
    }

    encodeHead(Ꮡe, (byte)cborTypeTag, t.Number);

    ref var vem = ref heap<encMode>(em, out var Ꮡvem);

    switch (t.Number) {
    case var ᴛ when ᴛ == tagNumRFC3339Time: {
        vem.stringType = StringToTextString;
        vem.stringMajorType = cborTypeTextString;
        break;
    }
    case var ᴛ when ᴛ == tagNumUnsignedBignum || ᴛ == tagNumNegativeBignum: {
        vem.byteSliceLaterFormat = ByteSliceLaterFormatNone;
        vem.byteSliceLaterEncodingTag = 0;
        break;
    }}

    return encode(Ꮡe, Ꮡvem, reflect.ValueOf(t.Content));
}

internal static nint encodeHead(ж<bytes.Buffer> Ꮡe, byte t, uint64 n) {
    ref var e = ref Ꮡe.DerefOrNull();

    if (n <= maxAdditionalInformationWithoutArgument) {
        const nint headSizeΔ1 = 1;
        e.WriteByte((byte)(t | (byte)n));
        return headSizeΔ1;
    }

    if (n <= math.MaxUint8) {
        UntypedInt headSizeΔ2 = 2;
        var scratchΔ1 = array<byte>([
            (byte)(t | (byte)additionalInformationWith1ByteArgument),
            (byte)n
        ]);
        e.Write(scratchΔ1[..]);
        return headSizeΔ2;
    }

    if (n <= math.MaxUint16) {
        UntypedInt headSizeΔ3 = 3;
        array<byte> scratchΔ2 = new(3); /* headSize */
        scratchΔ2[0] = (byte)(t | (byte)additionalInformationWith2ByteArgument);
        binary.BigEndian.PutUint16(scratchΔ2[1..], (uint16)n);
        e.Write(scratchΔ2[..]);
        return headSizeΔ3;
    }

    if (n <= math.MaxUint32) {
        UntypedInt headSizeΔ4 = 5;
        array<byte> scratchΔ3 = new(5); /* headSize */
        scratchΔ3[0] = (byte)(t | (byte)additionalInformationWith4ByteArgument);
        binary.BigEndian.PutUint32(scratchΔ3[1..], (uint32)n);
        e.Write(scratchΔ3[..]);
        return headSizeΔ4;
    }

    UntypedInt headSize = 9;
    array<byte> scratch = new(9); /* headSize */
    scratch[0] = (byte)(t | (byte)additionalInformationWith8ByteArgument);
    binary.BigEndian.PutUint64(scratch[1..], n);
    e.Write(scratch[..]);
    return headSize;
}

partial interface jsonMarshaler {
    (slice<byte>, error) MarshalJSON();
}

internal static reflect.Type typeMarshaler;
internal static void initᴛtypeMarshaler() { typeMarshaler = reflect.TypeOf((ж<Marshaler>)nil).Elem(); }
internal static reflect.Type typeBinaryMarshaler;
internal static void initᴛtypeBinaryMarshaler() { typeBinaryMarshaler = reflect.TypeOf((ж<encoding.BinaryMarshaler>)nil).Elem(); }
internal static reflect.Type typeTextMarshaler;
internal static void initᴛtypeTextMarshaler() { typeTextMarshaler = reflect.TypeOf((ж<encoding.TextMarshaler>)nil).Elem(); }
internal static reflect.Type typeJSONMarshaler;
internal static void initᴛtypeJSONMarshaler() { typeJSONMarshaler = reflect.TypeOf((ж<jsonMarshaler>)nil).Elem(); }
internal static reflect.Type typeRawMessage;
internal static void initᴛtypeRawMessage() { typeRawMessage = reflect.TypeOf((RawMessage)default); }
internal static reflect.Type typeByteString;
internal static void initᴛtypeByteString() { typeByteString = reflect.TypeOf((ByteString)(@string)""u8); }

internal static (encodeFunc ef, isEmptyFunc ief, isZeroFunc izf) getEncodeFuncInternal(reflect.Type t) { encodeFunc ef = default; isEmptyFunc ief = default; isZeroFunc izf = default; GoFrame ᒐ = default; try {
    reflect.Kind k = t.Kind();
    if (k == reflect.Pointer) {
        (ef, ief, izf) = (getEncodeIndirectValueFunc(t), isEmptyPtr, getIsZeroFunc(t)); goto ᒐdone;
    }
    switch (t) {
    case var ᴛ when AreEqual(ᴛ, typeSimpleValue): {
        (ef, ief, izf) = (encodeMarshalerType, isEmptyUint, getIsZeroFunc(t)); goto ᒐdone;
    }
    case var ᴛ when AreEqual(ᴛ, typeTag): {
        (ef, ief, izf) = (encodeTag, alwaysNotEmpty, getIsZeroFunc(t)); goto ᒐdone;
    }
    case var ᴛ when AreEqual(ᴛ, typeTime): {
        (ef, ief, izf) = (encodeTime, alwaysNotEmpty, getIsZeroFunc(t)); goto ᒐdone;
    }
    case var ᴛ when AreEqual(ᴛ, typeBigInt): {
        (ef, ief, izf) = (encodeBigInt, alwaysNotEmpty, getIsZeroFunc(t)); goto ᒐdone;
    }
    case var ᴛ when AreEqual(ᴛ, typeRawMessage): {
        (ef, ief, izf) = (encodeMarshalerType, isEmptySlice, getIsZeroFunc(t)); goto ᒐdone;
    }
    case var ᴛ when AreEqual(ᴛ, typeByteString): {
        (ef, ief, izf) = (encodeMarshalerType, isEmptyString, getIsZeroFunc(t)); goto ᒐdone;
    }}

    if (reflect.PointerTo(t).Implements(typeMarshaler)) {
        (ef, ief, izf) = (encodeMarshalerType, alwaysNotEmpty, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (reflect.PointerTo(t).Implements(typeBinaryMarshaler)) {
        defer([GoFunc("getEncodeFuncInternal.func1")] () => {
            ref var bme = ref heap<binaryMarshalerEncoder>(new binaryMarshalerEncoder(
                alternateEncode: ef,
                alternateIsEmpty: ief
            ), out var Ꮡbme);
            var bmeʗ1 = bme;
                        ef = [GoWrapper("binaryMarshalerEncoder.encode-fm")] (ж<bytes.Buffer> p1, ж<encMode> p2, reflect.Value p3) => bmeʗ1.encode(p1, p2, p3);
            var bmeʗ2 = bme;
                        ief = [GoWrapper("binaryMarshalerEncoder.isEmpty-fm")] (ж<encMode> p1, reflect.Value p2) => bmeʗ2.isEmpty(p1, p2);
        }, ref ᒐ);
    }
    if (reflect.PointerTo(t).Implements(typeTextMarshaler)) {
        defer([GoFunc("getEncodeFuncInternal.func2")] () => {
            ref var tme = ref heap<textMarshalerEncoder>(new textMarshalerEncoder(
                alternateEncode: ef,
                alternateIsEmpty: ief
            ), out var Ꮡtme);
            var tmeʗ1 = tme;
                        ef = [GoWrapper("textMarshalerEncoder.encode-fm")] (ж<bytes.Buffer> p1, ж<encMode> p2, reflect.Value p3) => tmeʗ1.encode(p1, p2, p3);
            var tmeʗ2 = tme;
                        ief = [GoWrapper("textMarshalerEncoder.isEmpty-fm")] (ж<encMode> p1, reflect.Value p2) => tmeʗ2.isEmpty(p1, p2);
        }, ref ᒐ);
    }
    if (reflect.PointerTo(t).Implements(typeJSONMarshaler)) {
        defer([GoFunc("getEncodeFuncInternal.func3")] () => {
            ref var jme = ref heap<jsonMarshalerEncoder>(new jsonMarshalerEncoder(
                alternateEncode: ef,
                alternateIsEmpty: ief
            ), out var Ꮡjme);
            var jmeʗ1 = jme;
                        ef = [GoWrapper("jsonMarshalerEncoder.encode-fm")] (ж<bytes.Buffer> p1, ж<encMode> p2, reflect.Value p3) => jmeʗ1.encode(p1, p2, p3);
            var jmeʗ2 = jme;
                        ief = [GoWrapper("jsonMarshalerEncoder.isEmpty-fm")] (ж<encMode> p1, reflect.Value p2) => jmeʗ2.isEmpty(p1, p2);
        }, ref ᒐ);
    }

    var matchᴛ1 = false;
    if (k == reflect.Bool) { matchᴛ1 = true;
        (ef, ief, izf) = (encodeBool, isEmptyBool, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.Int || k == reflect.Int8 || k == reflect.Int16 || k == reflect.Int32 || k == reflect.Int64) { matchᴛ1 = true;
        (ef, ief, izf) = (encodeInt, isEmptyInt, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.Uint || k == reflect.Uint8 || k == reflect.Uint16 || k == reflect.Uint32 || k == reflect.Uint64) { matchᴛ1 = true;
        (ef, ief, izf) = (encodeUint, isEmptyUint, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.Float32 || k == reflect.Float64) { matchᴛ1 = true;
        (ef, ief, izf) = (encodeFloat, isEmptyFloat, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.String) { matchᴛ1 = true;
        (ef, ief, izf) = (encodeString, isEmptyString, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.Slice) { matchᴛ1 = true;
        if (t.Elem().Kind() == reflect.Uint8) {
            (ef, ief, izf) = (encodeByteString, isEmptySlice, getIsZeroFunc(t)); goto ᒐdone;
        }
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && k == reflect.Array) { matchᴛ1 = true;
        var (f, _, _) = getEncodeFunc(t.Elem());
        if (f == nil) {
            (ef, ief, izf) = (default, default, default); goto ᒐdone;
        }
        var recvʗ1 = new arrayEncodeFunc(f: f);
        (ef, ief, izf) = ([GoWrapper("arrayEncodeFunc.encode-fm")] (ж<bytes.Buffer> p1, ж<encMode> p2, reflect.Value p3) => recvʗ1.encode(p1, p2, p3), isEmptySlice, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.Map) { matchᴛ1 = true;
        var f = getEncodeMapFunc(t);
        if (f == nil) {
            (ef, ief, izf) = (default, default, default); goto ᒐdone;
        }
        (ef, ief, izf) = (f, isEmptyMap, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.Struct) {
        {
            var (f, ok) = t.FieldByName("_"); if (ok) {
                @string tag = f.Tag.Get("cbor");
                if (tag != "-"u8) {
                    if (hasToArrayOption(tag)) {
                        (ef, ief, izf) = (encodeStructToArray, isEmptyStruct, isZeroFieldStruct); goto ᒐdone;
                    }
                }
            }
        }
        (ef, ief, izf) = (encodeStruct, isEmptyStruct, getIsZeroFunc(t)); goto ᒐdone;
    }
    if (k == reflect.Interface) { matchᴛ1 = true;
        (ef, ief, izf) = (encodeIntf, isEmptyIntf, getIsZeroFunc(t)); goto ᒐdone;
    }

    (ef, ief, izf) = (default, default, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (ef, ief, izf); }

internal static encodeFunc getEncodeIndirectValueFunc(reflect.Type t) {
    while (t.Kind() == reflect.Pointer) {
        t = t.Elem();
    }
    var (f, _, _) = getEncodeFunc(t);
    if (f == nil) {
        return default;
    }
    var fʗ1 = f;
    return [GoFunc("getEncodeIndirectValueFunc.func1")] error (ж<bytes.Buffer> e, ж<encMode> em, reflect.Value v) => {
        while (v.Kind() == reflect.Pointer && !v.IsNil()) {
            v = v.Elem();
        }
        if (v.Kind() == reflect.Pointer && v.IsNil()) {
            e.Write(cborNil);
            return default;
        }
        return fʗ1(e, em, v);
    };
}

internal static (bool empty, error err) alwaysNotEmpty(ж<encMode> _Δp0, reflect.Value _Δp1) {
    return (false, default);
}

internal static (bool, error) isEmptyBool(ж<encMode> _, reflect.Value v) {
    return (!v.Bool(), default);
}

internal static (bool, error) isEmptyInt(ж<encMode> _, reflect.Value v) {
    return (v.Int() == 0, default);
}

internal static (bool, error) isEmptyUint(ж<encMode> _, reflect.Value v) {
    return (v.Uint() == 0, default);
}

internal static (bool, error) isEmptyFloat(ж<encMode> _, reflect.Value v) {
    return (v.Float() == 0.0D, default);
}

internal static (bool, error) isEmptyString(ж<encMode> _, reflect.Value v) {
    return (v.Len() == 0, default);
}

internal static (bool, error) isEmptySlice(ж<encMode> _, reflect.Value v) {
    return (v.Len() == 0, default);
}

internal static (bool, error) isEmptyMap(ж<encMode> _, reflect.Value v) {
    return (v.Len() == 0, default);
}

internal static (bool, error) isEmptyPtr(ж<encMode> _, reflect.Value v) {
    return (v.IsNil(), default);
}

internal static (bool, error) isEmptyIntf(ж<encMode> _, reflect.Value v) {
    return (v.IsNil(), default);
}

internal static (bool, error) isEmptyStruct(ж<encMode> Ꮡem, reflect.Value v) {
    ref var em = ref Ꮡem.DerefOrNull();

    var (structType, err) = getEncodingStructType(v.Type());
    if (err != nil) {
        return (false, err);
    }

    if (em.omitEmpty == OmitEmptyGoValue) {
        return (false, default);
    }

    if (structType.toArray) {
        return (len(structType.fields) == 0, default);
    }

    if (len(structType.fields) > len(structType.omitEmptyFieldsIdx)) {
        return (false, default);
    }

    foreach (var (_, i) in range(structType.omitEmptyFieldsIdx)) {
        var f = structType.fields[i];

        reflect.Value fv = new(nil);
        if (len(f.idx) == 1) {
            fv = v.Field(f.idx[0]);
        } else {
            (fv, _) = getFieldValue(v, f.idx, [GoFunc("isEmptyStruct.func1")] (reflect.Value _Δp0) => (new reflect.Value(), default));
            if (!fv.IsValid()) {
                continue;
            }
        }

        var (empty, errΔ1) = f.ief(Ꮡem, fv);
        if (errΔ1 != nil) {
            return (false, errΔ1);
        }
        if (!empty) {
            return (false, default);
        }
    }
    return (true, default);
}

internal static bool cannotFitFloat32(float64 f64) {
    var f32 = (float32)f64;
    return (float64)f32 != f64;
}

internal static float32 float32NaNFromReflectValue(reflect.Value v) {
    var p = reflect.New(v.Type());
    p.Elem().Set(v);
    var f32 = p.Convert(reflect.TypeOf((ж<float32>)nil)).Elem().Interface()._<float32>();
    return f32;
}

partial interface isZeroer {
    bool IsZero();
}

internal static reflect.Type isZeroerType;
internal static void initᴛisZeroerType() { isZeroerType = reflect.TypeOf((ж<isZeroer>)nil).Elem(); }

internal static isZeroFunc getIsZeroFunc(reflect.Type t) {
    switch (ᐧ) {
    case {} when t == nil: {
        return isZeroDefault;
    }
    case {} when t.Kind() == reflect.Interface && t.Implements(isZeroerType): {
        return isZeroInterfaceCustom;
    }
    case {} when t.Kind() == reflect.Pointer && t.Implements(isZeroerType): {
        return isZeroPointerCustom;
    }
    case {} when t.Implements(isZeroerType): {
        return isZeroCustom;
    }
    case {} when reflect.PointerTo(t).Implements(isZeroerType): {
        return isZeroAddrCustom;
    }
    default: {
        return isZeroDefault;
    }}

}

internal static (bool, error) isZeroInterfaceCustom(reflect.Value v) {
    reflect.Kind kind = v.Kind();

    switch (kind) {
    case var ᴛ when ᴛ == reflect.Chan || ᴛ == reflect.Func || ᴛ == reflect.Map || ᴛ == reflect.Pointer || ᴛ == reflect.Interface || ᴛ == reflect.Slice: {
        if (v.IsNil()) {
            return (true, default);
        }
        break;
    }}

    switch (kind) {
    case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Pointer: {
        var elem = v.Elem(); if (elem.Kind() == reflect.Pointer && elem.IsNil()) {
            return (true, default);
        }
        break;
    }}

    return (v.Interface()._<isZeroer>().IsZero(), default);
}

internal static partial (bool, error) isZeroPointerCustom(reflect.Value v) {
    if (v.IsNil()) {
        return (true, default);
    }
    return (v.Interface()._<isZeroer>().IsZero(), default);
}

internal static partial (bool, error) isZeroCustom(reflect.Value v) {
    return (v.Interface()._<isZeroer>().IsZero(), default);
}

internal static partial (bool, error) isZeroAddrCustom(reflect.Value v) {
    if (!v.CanAddr()) {
        var v2 = reflect.New(v.Type()).Elem();
        v2.Set(v);
        v = v2;
    }
    return (v.Addr().Interface()._<isZeroer>().IsZero(), default);
}

internal static (bool, error) isZeroDefault(reflect.Value v) {
    if (!v.IsValid()) {
        return (true, default);
    }
    return (v.IsZero(), default);
}

internal static (bool, error) isZeroFieldStruct(reflect.Value v) {
    var (structType, err) = getEncodingStructType(v.Type());
    if (err != nil) {
        return (false, err);
    }
    return (len(structType.fields) == 0, default);
}

} // end cbor_package
