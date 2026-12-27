namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using reflect = reflect_package;
using sort = sort_package;
using strings = strings_package;
using unicode = unicode_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static map<@string, ValDecoder> typeDecoders = new map<@string, ValDecoder>{};
internal static map<@string, ValDecoder> fieldDecoders = new map<@string, ValDecoder>{};
internal static map<@string, ValEncoder> typeEncoders = new map<@string, ValEncoder>{};
internal static map<@string, ValEncoder> fieldEncoders = new map<@string, ValEncoder>{};
internal static slice<Extension> extensions = [];

partial struct StructDescriptor {
    public reflect2.Type Type;
    public slice<ж<Binding>> Fields;
}

internal static ж<Binding> GetField⁔(/*this*/ ref StructDescriptor structDescriptor, @string fieldName) {
    foreach (var (_, binding) in range(structDescriptor.Fields)) {
        if (binding.Field.Name() == fieldName) {
            return binding;
        }
    }
    return default;
}

partial struct Binding {
    internal slice<nint> levels;
    public reflect2.StructField Field;
    public slice<@string> FromNames;
    public slice<@string> ToNames;
    public ValEncoder Encoder;
    public ValDecoder Decoder;
}

partial interface Extension {
    void UpdateStructDescriptor(ж<StructDescriptor> structDescriptor);
    ValDecoder CreateMapKeyDecoder(reflect2.Type typ);
    ValEncoder CreateMapKeyEncoder(reflect2.Type typ);
    ValDecoder CreateDecoder(reflect2.Type typ);
    ValEncoder CreateEncoder(reflect2.Type typ);
    ValDecoder DecorateDecoder(reflect2.Type typ, ValDecoder decoder);
    ValEncoder DecorateEncoder(reflect2.Type typ, ValEncoder encoder);
}

partial struct DummyExtension {
}

internal static void UpdateStructDescriptor⁔(/*this*/ ref DummyExtension extension, ж<StructDescriptor> structDescriptor) {
}

internal static ValDecoder CreateMapKeyDecoder⁔(/*this*/ ref DummyExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValEncoder CreateMapKeyEncoder⁔(/*this*/ ref DummyExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValDecoder CreateDecoder⁔(/*this*/ ref DummyExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValEncoder CreateEncoder⁔(/*this*/ ref DummyExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValDecoder DecorateDecoder⁔(/*this*/ ref DummyExtension extension, reflect2.Type typ, ValDecoder decoder) {
    return decoder;
}

internal static ValEncoder DecorateEncoder⁔(/*this*/ ref DummyExtension extension, reflect2.Type typ, ValEncoder encoder) {
    return encoder;
}

partial struct EncoderExtension /*map[reflect2.Type, ValEncoder]*/;

internal static void UpdateStructDescriptor⁔(/*this*/ EncoderExtension extension, ж<StructDescriptor> structDescriptor) {
}

internal static ValDecoder CreateDecoder⁔(/*this*/ EncoderExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValEncoder CreateEncoder⁔(/*this*/ EncoderExtension extension, reflect2.Type typ) {
    return extension[typ];
}

internal static ValDecoder CreateMapKeyDecoder⁔(/*this*/ EncoderExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValEncoder CreateMapKeyEncoder⁔(/*this*/ EncoderExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValDecoder DecorateDecoder⁔(/*this*/ EncoderExtension extension, reflect2.Type typ, ValDecoder decoder) {
    return decoder;
}

internal static ValEncoder DecorateEncoder⁔(/*this*/ EncoderExtension extension, reflect2.Type typ, ValEncoder encoder) {
    return encoder;
}

partial struct DecoderExtension /*map[reflect2.Type, ValDecoder]*/;

internal static void UpdateStructDescriptor⁔(/*this*/ DecoderExtension extension, ж<StructDescriptor> structDescriptor) {
}

internal static ValDecoder CreateMapKeyDecoder⁔(/*this*/ DecoderExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValEncoder CreateMapKeyEncoder⁔(/*this*/ DecoderExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValDecoder CreateDecoder⁔(/*this*/ DecoderExtension extension, reflect2.Type typ) {
    return extension[typ];
}

internal static ValEncoder CreateEncoder⁔(/*this*/ DecoderExtension extension, reflect2.Type typ) {
    return default;
}

internal static ValDecoder DecorateDecoder⁔(/*this*/ DecoderExtension extension, reflect2.Type typ, ValDecoder decoder) {
    return decoder;
}

internal static ValEncoder DecorateEncoder⁔(/*this*/ DecoderExtension extension, reflect2.Type typ, ValEncoder encoder) {
    return encoder;
}

partial struct funcDecoder {
    internal DecoderFunc fun;
}

internal static partial void Decode⁔(/*this*/ ref funcDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> iter) {
    decoder.fun(ptr, iter);
}

partial struct funcEncoder {
    internal EncoderFunc fun;
    internal Func<@unsafe.Pointer, bool> isEmptyFunc;
}

internal static partial void Encode⁔(/*this*/ ref funcEncoder encoder, @unsafe.Pointer ptr, ж<Stream> stream) {
    encoder.fun(ptr, stream);
}

internal static partial bool IsEmpty⁔(/*this*/ ref funcEncoder encoder, @unsafe.Pointer ptr) {
    if (encoder.isEmptyFunc == nil) {
        return false;
    }
    return encoder.isEmptyFunc(ptr);
}

public delegate void DecoderFunc(@unsafe.Pointer ptr, ж<Iterator> iter);

public delegate void EncoderFunc(@unsafe.Pointer ptr, ж<Stream> stream);

public static void RegisterTypeDecoderFunc(@string typ, DecoderFunc fun) {
    typeDecoders[typ] = new funcDecoderжValDecoder(Ꮡ(new funcDecoder(fun)));
}

public static void RegisterTypeDecoder(@string typ, ValDecoder decoder) {
    typeDecoders[typ] = decoder;
}

public static void RegisterFieldDecoderFunc(@string typ, @string field, DecoderFunc fun) {
    RegisterFieldDecoder(typ, field, new funcDecoderжValDecoder(Ꮡ(new funcDecoder(fun))));
}

public static void RegisterFieldDecoder(@string typ, @string field, ValDecoder decoder) {
    var evalᴛ1 = fmt.Sprintf("%s/%s"u8, typ, field);
    fieldDecoders[evalᴛ1] = decoder;
}

public static void RegisterTypeEncoderFunc(@string typ, EncoderFunc fun, Func<@unsafe.Pointer, bool> isEmptyFunc) {
    typeEncoders[typ] = new funcEncoderжValEncoder(Ꮡ(new funcEncoder(fun, isEmptyFunc)));
}

public static void RegisterTypeEncoder(@string typ, ValEncoder encoder) {
    typeEncoders[typ] = encoder;
}

public static void RegisterFieldEncoderFunc(@string typ, @string field, EncoderFunc fun, Func<@unsafe.Pointer, bool> isEmptyFunc) {
    RegisterFieldEncoder(typ, field, new funcEncoderжValEncoder(Ꮡ(new funcEncoder(fun, isEmptyFunc))));
}

public static void RegisterFieldEncoder(@string typ, @string field, ValEncoder encoder) {
    var evalᴛ1 = fmt.Sprintf("%s/%s"u8, typ, field);
    fieldEncoders[evalᴛ1] = encoder;
}

public static void RegisterExtension(Extension extension) {
    extensions = append(extensions, extension);
}

internal static ValDecoder getTypeDecoderFromExtension(ref ctx ctx, reflect2.Type typ) {
    var decoder = _getTypeDecoderFromExtension(ref ctx, typ);
    if (decoder != nil) {
        foreach (var (_, extension) in range(extensions)) {
            decoder = extension.DecorateDecoder(typ, decoder);
        }
        decoder = ctx.decoderExtension.DecorateDecoder(typ, decoder);
        foreach (var (_, extension) in range(ctx.extraExtensions)) {
            decoder = extension.DecorateDecoder(typ, decoder);
        }
    }
    return decoder;
}
internal static ValDecoder _getTypeDecoderFromExtension(ref ctx ctx, reflect2.Type typ) {
    foreach (var (_, extension) in range(extensions)) {
        var decoderΔ1 = extension.CreateDecoder(typ);
        if (decoderΔ1 != nil) {
            return decoderΔ1;
        }
    }
    var decoder = ctx.decoderExtension.CreateDecoder(typ);
    if (decoder != nil) {
        return decoder;
    }
    foreach (var (_, extension) in range(ctx.extraExtensions)) {
        var decoderΔ2 = extension.CreateDecoder(typ);
        if (decoderΔ2 != nil) {
            return decoderΔ2;
        }
    }
    @string typeName = typ.String();
    decoder = typeDecoders[typeName];
    if (decoder != nil) {
        return decoder;
    }
    if (typ.Kind() == reflect.Ptr) {
        var ptrType = typ._<ж<reflect2.UnsafePtrType>>();
        var evalᴛ1 = ptrType.Elem();
        var evalᴛ2 = evalᴛ1.String();
        var decoderΔ3 = typeDecoders[evalᴛ2];
        if (decoderΔ3 != nil) {
            return new OptionalDecoderжValDecoder(Ꮡ(new OptionalDecoder(ptrType.Elem(), decoderΔ3)));
        }
    }
    return default;
}

internal static ValEncoder getTypeEncoderFromExtension(ref ctx ctx, reflect2.Type typ) {
    var encoder = _getTypeEncoderFromExtension(ref ctx, typ);
    if (encoder != nil) {
        foreach (var (_, extension) in range(extensions)) {
            encoder = extension.DecorateEncoder(typ, encoder);
        }
        encoder = ctx.encoderExtension.DecorateEncoder(typ, encoder);
        foreach (var (_, extension) in range(ctx.extraExtensions)) {
            encoder = extension.DecorateEncoder(typ, encoder);
        }
    }
    return encoder;
}

internal static ValEncoder _getTypeEncoderFromExtension(ref ctx ctx, reflect2.Type typ) {
    foreach (var (_, extension) in range(extensions)) {
        var encoderΔ1 = extension.CreateEncoder(typ);
        if (encoderΔ1 != nil) {
            return encoderΔ1;
        }
    }
    var encoder = ctx.encoderExtension.CreateEncoder(typ);
    if (encoder != nil) {
        return encoder;
    }
    foreach (var (_, extension) in range(ctx.extraExtensions)) {
        var encoderΔ2 = extension.CreateEncoder(typ);
        if (encoderΔ2 != nil) {
            return encoderΔ2;
        }
    }
    @string typeName = typ.String();
    encoder = typeEncoders[typeName];
    if (encoder != nil) {
        return encoder;
    }
    if (typ.Kind() == reflect.Ptr) {
        var typePtr = typ._<ж<reflect2.UnsafePtrType>>();
        var evalᴛ1 = typePtr.Elem();
        var evalᴛ2 = evalᴛ1.String();
        var encoderΔ3 = typeEncoders[evalᴛ2];
        if (encoderΔ3 != nil) {
            return new OptionalEncoderжValEncoder(Ꮡ(new OptionalEncoder(encoderΔ3)));
        }
    }
    return default;
}

internal static ж<StructDescriptor> describeStruct(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var structType = typ._<ж<reflect2.UnsafeStructType>>();
    var embeddedBindings = slice<ж<Binding>>([]);
    var bindings = slice<ж<Binding>>([]);
    for (nint i = 0; i < structType.NumField(); i++) {
        var field = structType.Field(i);
        var (tag, hastag) = field.Tag().Lookup(ctx.getTagKey());
        if (ctx.onlyTaggedField && !hastag && !field.Anonymous()) {
            continue;
        }
        if (tag == "-"u8 || field.Name() == "_"u8) {
            continue;
        }
        var tagParts = strings.Split(tag, ",");
        if (field.Anonymous() && (tag == ""u8 || tagParts[0] == "")) {
            if (field.Type().Kind() == reflect.Struct) {
                var structDescriptor = describeStruct(Ꮡctx, field.Type());
                foreach (var (_, bindingΔ1) in range(structDescriptor.Fields)) {
                    bindingΔ1.levels = appendꓸꓸꓸ(slice<nint>([i]), bindingΔ1.levels);
                    ref var omitempty = ref heap<bool>(bindingΔ1.Encoder._<ж<structFieldEncoder>>().omitempty, out var Ꮡomitempty);
                    bindingΔ1.Encoder = new structFieldEncoderжValEncoder(Ꮡ(new structFieldEncoder(field, bindingΔ1.Encoder, omitempty)));
                    bindingΔ1.Decoder = new structFieldDecoderжValDecoder(Ꮡ(new structFieldDecoder(field, bindingΔ1.Decoder)));
                    embeddedBindings = append(embeddedBindings, bindingΔ1);
                }
                continue;
            } else if (field.Type().Kind() == reflect.Ptr) {
                var ptrType = field.Type()._<ж<reflect2.UnsafePtrType>>();
                if (ptrType.Elem().Kind() == reflect.Struct) {
                    var structDescriptor = describeStruct(Ꮡctx, ptrType.Elem());
                    foreach (var (_, bindingΔ2) in range(structDescriptor.Fields)) {
                        bindingΔ2.levels = appendꓸꓸꓸ(slice<nint>([i]), bindingΔ2.levels);
                        ref var omitempty = ref heap<bool>(bindingΔ2.Encoder._<ж<structFieldEncoder>>().omitempty, out var Ꮡomitempty);
                        bindingΔ2.Encoder = new dereferenceEncoderжValEncoder(Ꮡ(new dereferenceEncoder(bindingΔ2.Encoder)));
                        bindingΔ2.Encoder = new structFieldEncoderжValEncoder(Ꮡ(new structFieldEncoder(field, bindingΔ2.Encoder, omitempty)));
                        bindingΔ2.Decoder = new dereferenceDecoderжValDecoder(Ꮡ(new dereferenceDecoder(ptrType.Elem(), bindingΔ2.Decoder)));
                        bindingΔ2.Decoder = new structFieldDecoderжValDecoder(Ꮡ(new structFieldDecoder(field, bindingΔ2.Decoder)));
                        embeddedBindings = append(embeddedBindings, bindingΔ2);
                    }
                    continue;
                }
            }
        }
        var fieldNames = calcFieldNames(field.Name(), tagParts[0], tag);
        @string fieldCacheKey = fmt.Sprintf("%s/%s"u8, typ.String(), field.Name());
        var decoder = fieldDecoders[fieldCacheKey];
        if (decoder == nil) {
            decoder = decoderOfType(ctx.append(field.Name()), field.Type());
        }
        var encoder = fieldEncoders[fieldCacheKey];
        if (encoder == nil) {
            encoder = encoderOfType(ctx.append(field.Name()), field.Type());
        }
        var binding = Ꮡ(new Binding(
            Field: field,
            FromNames: fieldNames,
            ToNames: fieldNames,
            Decoder: decoder,
            Encoder: encoder
        ));
        binding.levels = [i];
        bindings = append(bindings, binding);
    }
    return createStructDescriptor(ref (Ꮡctx).DerefOrNull(), typ, bindings, embeddedBindings);
}
internal static ж<StructDescriptor> createStructDescriptor(ref ctx ctx, reflect2.Type typ, slice<ж<Binding>> bindings, slice<ж<Binding>> embeddedBindings) {
    var structDescriptor = Ꮡ(new StructDescriptor(
        Type: typ,
        Fields: bindings
    ));
    foreach (var (_, extension) in range(extensions)) {
        extension.UpdateStructDescriptor(structDescriptor);
    }
    ctx.encoderExtension.UpdateStructDescriptor(structDescriptor);
    ctx.decoderExtension.UpdateStructDescriptor(structDescriptor);
    foreach (var (_, extension) in range(ctx.extraExtensions)) {
        extension.UpdateStructDescriptor(structDescriptor);
    }
    processTags(ref (structDescriptor).DerefOrNull(), ctx.frozenConfig);
    var allBindings = (sortableBindings)appendꓸꓸꓸ(embeddedBindings, structDescriptor.Fields);
    sort.Sort(allBindings);
    structDescriptor.Fields = allBindings;
    return structDescriptor;
}

partial struct sortableBindings /*[]ж<Binding>*/;

internal static nint Len⁔(/*this*/ sortableBindings bindings) {
    return len(bindings);
}

internal static bool Less⁔(/*this*/ sortableBindings bindings, nint i, nint j) {
    var left = bindings[i].levels;
    var right = bindings[j].levels;
    nint k = 0;
    for (;;) {
        if (left[k] < right[k]) {
            return true;
        } else if (left[k] > right[k]) {
            return false;
        }
        k++;
    }
}

internal static void Swap⁔(/*this*/ sortableBindings bindings, nint i, nint j) {
    (bindings[i], bindings[j]) = (bindings[j], bindings[i]);
}

internal static void processTags(ref StructDescriptor structDescriptor, ж<frozenConfig> Ꮡcfg) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    foreach (var (_, binding) in range(structDescriptor.Fields)) {
        ref var shouldOmitEmpty = ref heap<bool>(false, out var ᏑshouldOmitEmpty);
        var tagParts = strings.Split(binding.Field.Tag().Get(cfg.getTagKey()), ",");
        foreach (var (_, tagPart) in range(tagParts[1..])) {
            if (tagPart == "omitempty"u8) {
                shouldOmitEmpty = true;
            } else if (tagPart == "string"u8) {
                if (binding.Field.Type().Kind() == reflect.String) {
                    binding.Decoder = new stringModeStringDecoderжValDecoder(Ꮡ(new stringModeStringDecoder(binding.Decoder, Ꮡcfg)));
                    binding.Encoder = new stringModeStringEncoderжValEncoder(Ꮡ(new stringModeStringEncoder(binding.Encoder, Ꮡcfg)));
                } else {
                    binding.Decoder = new stringModeNumberDecoderжValDecoder(Ꮡ(new stringModeNumberDecoder(binding.Decoder)));
                    binding.Encoder = new stringModeNumberEncoderжValEncoder(Ꮡ(new stringModeNumberEncoder(binding.Encoder)));
                }
            }
        }
        binding.Decoder = new structFieldDecoderжValDecoder(Ꮡ(new structFieldDecoder(binding.Field, binding.Decoder)));
        binding.Encoder = new structFieldEncoderжValEncoder(Ꮡ(new structFieldEncoder(binding.Field, binding.Encoder, shouldOmitEmpty)));
    }
}

internal static slice<@string> calcFieldNames(@string originalFieldName, @string tagProvidedFieldName, @string wholeTag) {
    if (wholeTag == "-"u8) {
        return [];
    }
    slice<@string> fieldNames = default;
    if (tagProvidedFieldName == ""u8) {
        fieldNames = [originalFieldName];
    } else {
        fieldNames = [tagProvidedFieldName];
    }
    var isNotExported = unicode.IsLower((rune)originalFieldName[0]) || originalFieldName[0] == '_';
    if (isNotExported) {
        fieldNames = [];
    }
    return fieldNames;
}

} // end jsoniter_package
