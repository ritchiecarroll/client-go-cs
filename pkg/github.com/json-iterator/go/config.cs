namespace go.github.com.json_iterator.go;

using json = global::go.encoding.json_package;
using io = io_package;
using reflect = reflect_package;
using sync = sync_package;
using @unsafe = unsafe_package;
using concurrent = global::go.github.com.modern_go.concurrent_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using global::go.encoding;
using global::go.github.com.modern_go;
using ꓸꓸꓸany = variadic<any>;

partial class jsoniter_package {

partial struct Config {
    public nint IndentionStep;
    public bool MarshalFloatWith6Digits;
    public bool EscapeHTML;
    public bool SortMapKeys;
    public bool UseNumber;
    public bool DisallowUnknownFields;
    public @string TagKey;
    public bool OnlyTaggedField;
    public bool ValidateJsonRawMessage;
    public bool ObjectFieldMustBeSimpleString;
    public bool CaseSensitive;
}

partial interface API :
    IteratorPool,
    StreamPool
{
    (@string, error) MarshalToString(any v);
    (slice<byte>, error) Marshal(any v);
    (slice<byte>, error) MarshalIndent(any v, @string prefix, @string indent);
    error UnmarshalFromString(@string str, any v);
    error Unmarshal(slice<byte> data, any v);
    Any Get(slice<byte> data, params ꓸꓸꓸany pathʗp);
    ж<Encoder> NewEncoder(io.Writer writer);
    ж<Decoder> NewDecoder(io.Reader reader);
    bool Valid(slice<byte> data);
    void RegisterExtension(Extension extension);
    ValDecoder DecoderOf(reflect2.Type typ);
    ValEncoder EncoderOf(reflect2.Type typ);
}

public static API ConfigDefault;
internal static void initᴛConfigDefault() { ConfigDefault = new Config(
    EscapeHTML: true
).Froze(); }

public static API ConfigCompatibleWithStandardLibrary;
internal static void initᴛConfigCompatibleWithStandardLibrary() { ConfigCompatibleWithStandardLibrary = new Config(
    EscapeHTML: true,
    SortMapKeys: true,
    ValidateJsonRawMessage: true
).Froze(); }

public static API ConfigFastest;
internal static void initᴛConfigFastest() { ConfigFastest = new Config(
    EscapeHTML: false,
    MarshalFloatWith6Digits: true,
    ObjectFieldMustBeSimpleString: true
).Froze(); }

partial struct frozenConfig {
    internal Config configBeforeFrozen;
    internal bool sortMapKeys;
    internal nint indentionStep;
    internal bool objectFieldMustBeSimpleString;
    internal bool onlyTaggedField;
    internal bool disallowUnknownFields;
    internal ж<concurrent.Map> decoderCache;
    internal ж<concurrent.Map> encoderCache;
    internal Extension encoderExtension;
    internal Extension decoderExtension;
    internal slice<Extension> extraExtensions;
    internal ж<sync.Pool> streamPool;
    internal ж<sync.Pool> iteratorPool;
    internal bool caseSensitive;
}

internal static void initCache⁔(/*this*/ ref frozenConfig cfg) {
    cfg.decoderCache = concurrent.NewMap();
    cfg.encoderCache = concurrent.NewMap();
}

internal static void addDecoderToCache⁔(/*this*/ ref frozenConfig cfg, uintptr cacheKey, ValDecoder decoder) {
    cfg.decoderCache.of(concurrent.Map.ᏑΔMap).Store(cacheKey, decoder);
}

internal static void addEncoderToCache⁔(/*this*/ ref frozenConfig cfg, uintptr cacheKey, ValEncoder encoder) {
    cfg.encoderCache.of(concurrent.Map.ᏑΔMap).Store(cacheKey, encoder);
}

internal static ValDecoder getDecoderFromCache⁔(/*this*/ ref frozenConfig cfg, uintptr cacheKey) {
    var (decoder, found) = cfg.decoderCache.of(concurrent.Map.ᏑΔMap).Load(cacheKey);
    if (found) {
        return decoder._<ValDecoder>();
    }
    return default;
}

internal static ValEncoder getEncoderFromCache⁔(/*this*/ ref frozenConfig cfg, uintptr cacheKey) {
    var (encoder, found) = cfg.encoderCache.of(concurrent.Map.ᏑΔMap).Load(cacheKey);
    if (found) {
        return encoder._<ValEncoder>();
    }
    return default;
}

internal static ж<concurrent.Map> cfgCache;
internal static void initᴛcfgCache() { cfgCache = concurrent.NewMap(); }

internal static ж<frozenConfig> getFrozenConfigFromCache(Config cfg) {
    var (obj, found) = cfgCache.of(concurrent.Map.ᏑΔMap).Load(cfg);
    if (found) {
        return obj._<ж<frozenConfig>>();
    }
    return default;
}

internal static void addFrozenConfigToCache(Config cfg, ж<frozenConfig> frozenConfig) {
    cfgCache.of(concurrent.Map.ᏑΔMap).Store(cfg, frozenConfig.OrTypedNil());
}

internal static API Froze⁔(/*this*/ Config cfg) {
    var api = Ꮡ(new frozenConfig(
        sortMapKeys: cfg.SortMapKeys,
        indentionStep: cfg.IndentionStep,
        objectFieldMustBeSimpleString: cfg.ObjectFieldMustBeSimpleString,
        onlyTaggedField: cfg.OnlyTaggedField,
        disallowUnknownFields: cfg.DisallowUnknownFields,
        caseSensitive: cfg.CaseSensitive
    ));
        var apiʗ1 = api;
    api.streamPool = Ꮡ(new sync.Pool(
        New: [GoFunc("Config.Froze.func1")] () => NewStream(new frozenConfigжAPI(apiʗ1), default, 512).OrTypedNil()
    ));
        var apiʗ2 = api;
    api.iteratorPool = Ꮡ(new sync.Pool(
        New: [GoFunc("Config.Froze.func2")] () => NewIterator(new frozenConfigжAPI(apiʗ2)).OrTypedNil()
    ));
    api.initCache();
    var encoderExtension = new EncoderExtension(new map<reflect2.Type, ValEncoder>{});
    var decoderExtension = new DecoderExtension(new map<reflect2.Type, ValDecoder>{});
    if (cfg.MarshalFloatWith6Digits) {
        api.marshalFloatWith6Digits(encoderExtension);
    }
    if (cfg.EscapeHTML) {
        api.escapeHTML(encoderExtension);
    }
    if (cfg.UseNumber) {
        api.useNumber(decoderExtension);
    }
    if (cfg.ValidateJsonRawMessage) {
        api.validateJsonRawMessage(encoderExtension);
    }
    api.encoderExtension = encoderExtension;
    api.decoderExtension = decoderExtension;
    api.configBeforeFrozen = cfg;
    return new frozenConfigжAPI(api);
}

internal static ж<frozenConfig> frozeWithCacheReuse⁔(/*this*/ Config cfg, slice<Extension> extraExtensions) {
    var api = getFrozenConfigFromCache(cfg);
    if (api != nil) {
        return api;
    }
    api = cfg.Froze()._<ж<frozenConfig>>();
    foreach (var (_, extension) in range(extraExtensions)) {
        api.RegisterExtension(extension);
    }
    addFrozenConfigToCache(cfg, api);
    return api;
}

internal static void validateJsonRawMessage⁔(/*this*/ ж<frozenConfig> Ꮡcfg, EncoderExtension extension) {
    var encoder = Ꮡ(new funcEncoder([GoFunc("(*frozenConfig).validateJsonRawMessage.func1")] (@unsafe.Pointer ptr, ж<Stream> stream) => { GoFrame ᒐ = default; try {
        var rawMessage = ~@unsafe.Pointer.To<json.RawMessage>(ptr);
        var iter = Ꮡcfg.Value.BorrowIterator((slice<byte>)rawMessage);
        defer(Ꮡcfg.ReturnIterator, iter, ref ᒐ);
        iter.Read();
        if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
            stream.WriteRaw("null");
        } else {
            stream.WriteRaw((@string)(slice<byte>)rawMessage);
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }, [GoFunc("(*frozenConfig).validateJsonRawMessage.func2")] (@unsafe.Pointer ptr) => len((@unsafe.Pointer.To<json.RawMessage>(ptr)).ValueSlot) == 0
    ));
    extension[reflect2.TypeOfPtr((ж<json.RawMessage>)nil).Elem()] = new funcEncoderжValEncoder(encoder);
    extension[reflect2.TypeOfPtr((ж<RawMessage>)nil).Elem()] = new funcEncoderжValEncoder(encoder);
}

internal static void useNumber⁔(/*this*/ ref frozenConfig cfg, DecoderExtension extension) {
    extension[reflect2.TypeOfPtr((ж<any>)nil).Elem()] = new funcDecoderжValDecoder(Ꮡ(new funcDecoder([GoFunc("(*frozenConfig).useNumber.func1")] (@unsafe.Pointer ptr, ж<Iterator> iter) => {
        var exitingValue = (@unsafe.Pointer.To<any>(ptr)).ValueSlot;
        if (exitingValue != nil && reflect.TypeOf(exitingValue).Kind() == reflect.Ptr) {
            iter.ReadVal(exitingValue);
            return;
        }
        if (iter.WhatIsNext() == NumberValue) {
            (@unsafe.Pointer.To<any>(ptr)).ValueSlot = (json.Number)iter.readNumberAsString();
        } else {
            (@unsafe.Pointer.To<any>(ptr)).ValueSlot = iter.Read();
        }
    }
    )));
}
internal static @string getTagKey⁔(/*this*/ ref frozenConfig cfg) {
    @string tagKey = cfg.configBeforeFrozen.TagKey;
    if (tagKey == ""u8) {
        return "json";
    }
    return tagKey;
}

internal static void RegisterExtension⁔(/*this*/ ref frozenConfig cfg, Extension extension) {
    cfg.extraExtensions = append(cfg.extraExtensions, extension);
    var copied = cfg.configBeforeFrozen;
    cfg.configBeforeFrozen = copied;
}

partial struct lossyFloat32Encoder {
}

internal static void Encode⁔(/*this*/ ref lossyFloat32Encoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteFloat32Lossy((@unsafe.Pointer.To<float32>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref lossyFloat32Encoder encoder, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<float32>(ptr)).Value == 0F;
}

partial struct lossyFloat64Encoder {
}

internal static void Encode⁔(/*this*/ ref lossyFloat64Encoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteFloat64Lossy((@unsafe.Pointer.To<float64>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref lossyFloat64Encoder encoder, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<float64>(ptr)).Value == 0D;
}

internal static partial void marshalFloatWith6Digits⁔(/*this*/ ref frozenConfig cfg, EncoderExtension extension) {
    extension[reflect2.TypeOfPtr((ж<float32>)nil).Elem()] = new lossyFloat32EncoderжValEncoder(Ꮡ(new lossyFloat32Encoder()));
    extension[reflect2.TypeOfPtr((ж<float64>)nil).Elem()] = new lossyFloat64EncoderжValEncoder(Ꮡ(new lossyFloat64Encoder()));
}

partial struct htmlEscapedStringEncoder {
}

internal static void Encode⁔(/*this*/ ref htmlEscapedStringEncoder encoder, @unsafe.Pointer ptr, ж<Stream> stream) {
    @string str = (@unsafe.Pointer.To<@string>(ptr)).Value;
    stream.WriteStringWithHTMLEscaped(str);
}

internal static bool IsEmpty⁔(/*this*/ ref htmlEscapedStringEncoder encoder, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<@string>(ptr)).Value == ""u8;
}

internal static partial void escapeHTML⁔(/*this*/ ref frozenConfig cfg, EncoderExtension encoderExtension) {
    encoderExtension[reflect2.TypeOfPtr((ж<@string>)nil).Elem()] = new htmlEscapedStringEncoderжValEncoder(Ꮡ(new htmlEscapedStringEncoder()));
}

internal static void cleanDecoders⁔(/*this*/ ref frozenConfig cfg) {
    typeDecoders = new map<@string, ValDecoder>{};
    fieldDecoders = new map<@string, ValDecoder>{};
    cfg = (cfg.configBeforeFrozen.Froze()._<ж<frozenConfig>>()).Value;
}

internal static void cleanEncoders⁔(/*this*/ ref frozenConfig cfg) {
    typeEncoders = new map<@string, ValEncoder>{};
    fieldEncoders = new map<@string, ValEncoder>{};
    cfg = (cfg.configBeforeFrozen.Froze()._<ж<frozenConfig>>()).Value;
}

internal static (@string, error) MarshalToString⁔(/*this*/ ж<frozenConfig> Ꮡcfg, any v) { GoFrame ᒐ = default; try {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var stream = cfg.BorrowStream(default);
    defer(Ꮡcfg.ReturnStream, stream, ref ᒐ);
    stream.WriteVal(v);
    if (stream.Error != nil) {
        return ("", stream.Error);
    }
    return ((@string)stream.Buffer(), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<byte>, error) Marshal⁔(/*this*/ ж<frozenConfig> Ꮡcfg, any v) { GoFrame ᒐ = default; try {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var stream = cfg.BorrowStream(default);
    defer(Ꮡcfg.ReturnStream, stream, ref ᒐ);
    stream.WriteVal(v);
    if (stream.Error != nil) {
        return (default, stream.Error);
    }
    var result = stream.Buffer();
    var copied = new slice<byte>(len(result));
    copy(copied, result);
    return (copied, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<byte>, error) MarshalIndent⁔(/*this*/ ref frozenConfig cfg, any v, @string prefix, @string indent) {
    if (prefix != ""u8) {
        throw panic("prefix is not supported");
    }
    foreach (var (_, r) in indent) {
        if (r != ' ') {
            throw panic("indent can only be space");
        }
    }
    var newCfg = cfg.configBeforeFrozen;
    newCfg.IndentionStep = len(indent);
    return newCfg.frozeWithCacheReuse(cfg.extraExtensions).Marshal(v);
}

internal static error UnmarshalFromString⁔(/*this*/ ж<frozenConfig> Ꮡcfg, @string str, any v) { GoFrame ᒐ = default; try {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var data = slice<byte>(str);
    var iter = cfg.BorrowIterator(data);
    defer(Ꮡcfg.ReturnIterator, iter, ref ᒐ);
    iter.ReadVal(v);
    var c = iter.nextToken();
    if (c == 0) {
        if (AreEqual(iter.Error, io.EOF)) {
            return default;
        }
        return iter.Error;
    }
    iter.ReportError("Unmarshal", "there are bytes left after unmarshal");
    return iter.Error;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static Any Get⁔(/*this*/ ж<frozenConfig> Ꮡcfg, slice<byte> data, params ꓸꓸꓸany pathʗp) { GoFrame ᒐ = default; try {
    var path = pathʗp.slice();
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var iter = cfg.BorrowIterator(data);
    defer(Ꮡcfg.ReturnIterator, iter, ref ᒐ);
    return locatePath(iter, path);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Unmarshal⁔(/*this*/ ж<frozenConfig> Ꮡcfg, slice<byte> data, any v) { GoFrame ᒐ = default; try {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var iter = cfg.BorrowIterator(data);
    defer(Ꮡcfg.ReturnIterator, iter, ref ᒐ);
    iter.ReadVal(v);
    var c = iter.nextToken();
    if (c == 0) {
        if (AreEqual(iter.Error, io.EOF)) {
            return default;
        }
        return iter.Error;
    }
    iter.ReportError("Unmarshal", "there are bytes left after unmarshal");
    return iter.Error;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<Encoder> NewEncoder⁔(/*this*/ ж<frozenConfig> Ꮡcfg, io.Writer writer) {
    var stream = NewStream(new frozenConfigжAPI(Ꮡcfg), writer, 512);
    return Ꮡ(new Encoder(stream));
}

internal static ж<Decoder> NewDecoder⁔(/*this*/ ж<frozenConfig> Ꮡcfg, io.Reader reader) {
    var iter = Parse(new frozenConfigжAPI(Ꮡcfg), reader, 512);
    return Ꮡ(new Decoder(iter));
}

internal static bool Valid⁔(/*this*/ ж<frozenConfig> Ꮡcfg, slice<byte> data) { GoFrame ᒐ = default; try {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var iter = cfg.BorrowIterator(data);
    defer(Ꮡcfg.ReturnIterator, iter, ref ᒐ);
    iter.Skip();
    return iter.Error == nil;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end jsoniter_package
