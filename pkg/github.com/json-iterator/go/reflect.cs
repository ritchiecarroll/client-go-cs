namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using reflect = reflect_package;
using @unsafe = unsafe_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

partial interface ValDecoder {
    void Decode(@unsafe.Pointer ptr, ж<Iterator> iter);
}

partial interface ValEncoder {
    bool IsEmpty(@unsafe.Pointer ptr);
    void Encode(@unsafe.Pointer ptr, ж<Stream> stream);
}

partial interface checkIsEmpty {
    bool IsEmpty(@unsafe.Pointer ptr);
}

partial struct ctx {
    /*embed*/ internal ж<frozenConfig> frozenConfig;
    internal @string prefix;
    internal map<reflect2.Type, ValEncoder> encoders;
    internal map<reflect2.Type, ValDecoder> decoders;
}

internal static bool caseSensitive⁔(/*this*/ ref ctx b) {
    if (b.frozenConfig == nil) {
        return false;
    }
    return b.frozenConfig.caseSensitive;
}

internal static ж<ctx> append⁔(/*this*/ ref ctx b, @string prefix) {
    return Ꮡ(new ctx(
        frozenConfig: b.frozenConfig,
        prefix: b.prefix + " "u8 + prefix,
        encoders: b.encoders,
        decoders: b.decoders
    ));
}

internal static partial void ReadVal⁔(/*this*/ ж<Iterator> Ꮡiter, any obj) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    nint depth = iter.depth;
    var cacheKey = reflect2.RTypeOf(obj);
    var decoder = iter.cfg.getDecoderFromCache(cacheKey);
    if (decoder == nil) {
        var typ = reflect2.TypeOf(obj);
        if (typ == nil || typ.Kind() != reflect.Ptr) {
            iter.ReportError("ReadVal", "can only unmarshal into pointer");
            return;
        }
        decoder = iter.cfg.DecoderOf(typ);
    }
    @unsafe.Pointer ptr = reflect2.PtrOf(obj);
    if (ptr == nil) {
        iter.ReportError("ReadVal", "can not read into nil pointer");
        return;
    }
    decoder.Decode(ptr, Ꮡiter);
    if (iter.depth != depth) {
        iter.ReportError("ReadVal", "unexpected mismatched nesting");
        return;
    }
}

internal static partial void WriteVal⁔(/*this*/ ж<Stream> Ꮡstream, any val) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (nil == val) {
        stream.WriteNil();
        return;
    }
    var cacheKey = reflect2.RTypeOf(val);
    var encoder = stream.cfg.getEncoderFromCache(cacheKey);
    if (encoder == nil) {
        var typ = reflect2.TypeOf(val);
        encoder = stream.cfg.EncoderOf(typ);
    }
    encoder.Encode(reflect2.PtrOf(val), Ꮡstream);
}

internal static partial ValDecoder DecoderOf⁔(/*this*/ ж<frozenConfig> Ꮡcfg, reflect2.Type typ) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var cacheKey = typ.RType();
    var decoder = cfg.getDecoderFromCache(cacheKey);
    if (decoder != nil) {
        return decoder;
    }
    var ctx = Ꮡ(new ctx(
        frozenConfig: Ꮡcfg,
        prefix: "",
        decoders: new map<reflect2.Type, ValDecoder>{},
        encoders: new map<reflect2.Type, ValEncoder>{}
    ));
    var ptrType = typ._<ж<reflect2.UnsafePtrType>>();
    decoder = decoderOfType(ctx, ptrType.Elem());
    cfg.addDecoderToCache(cacheKey, decoder);
    return decoder;
}

internal static ValDecoder decoderOfType(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var decoder = getTypeDecoderFromExtension(ref (Ꮡctx).DerefOrNull(), typ);
    if (decoder != nil) {
        return decoder;
    }
    decoder = createDecoderOfType(Ꮡctx, typ);
    foreach (var (_, extension) in range(extensions)) {
        decoder = extension.DecorateDecoder(typ, decoder);
    }
    decoder = ctx.decoderExtension.DecorateDecoder(typ, decoder);
    foreach (var (_, extension) in range(ctx.extraExtensions)) {
        decoder = extension.DecorateDecoder(typ, decoder);
    }
    return decoder;
}

internal static ValDecoder createDecoderOfType(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var decoder = ctx.decoders[typ];
    if (decoder != nil) {
        return decoder;
    }
    var placeholder = Ꮡ(new placeholderDecoder());
    ctx.decoders[typ] = new placeholderDecoderжValDecoder(placeholder);
    decoder = _createDecoderOfType(Ꮡctx, typ);
    placeholder.decoder = decoder;
    return decoder;
}

internal static ValDecoder _createDecoderOfType(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var decoder = createDecoderOfJsonRawMessage(ref (Ꮡctx).DerefOrNull(), typ);
    if (decoder != nil) {
        return decoder;
    }
    decoder = createDecoderOfJsonNumber(ref (Ꮡctx).DerefOrNull(), typ);
    if (decoder != nil) {
        return decoder;
    }
    decoder = createDecoderOfMarshaler(ref (Ꮡctx).DerefOrNull(), typ);
    if (decoder != nil) {
        return decoder;
    }
    decoder = createDecoderOfAny(ref (Ꮡctx).DerefOrNull(), typ);
    if (decoder != nil) {
        return decoder;
    }
    decoder = createDecoderOfNative(Ꮡctx, typ);
    if (decoder != nil) {
        return decoder;
    }
    switch (typ.Kind()) {
    case var ᴛ when ᴛ == reflect.Interface: {
        var (ifaceType, isIFace) = typ._<ж<reflect2.UnsafeIFaceType>>(ᐧ);
        if (isIFace) {
            return new ifaceDecoderжValDecoder(Ꮡ(new ifaceDecoder(valType: ifaceType)));
        }
        return new efaceDecoderжValDecoder(Ꮡ(new efaceDecoder()));
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return decoderOfStruct(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Array: {
        return decoderOfArray(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return decoderOfSlice(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        return decoderOfMap(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Ptr: {
        return decoderOfOptional(Ꮡctx, typ);
    }
    default: {
        var evalᴛ1 = typ.String();
        return new lazyErrorDecoderжValDecoder(Ꮡ(new lazyErrorDecoder(err: fmt.Errorf("%s%s is unsupported type"u8, ctx.prefix, evalᴛ1))));
    }}

}

internal static partial ValEncoder EncoderOf⁔(/*this*/ ж<frozenConfig> Ꮡcfg, reflect2.Type typ) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var cacheKey = typ.RType();
    var encoder = cfg.getEncoderFromCache(cacheKey);
    if (encoder != nil) {
        return encoder;
    }
    var ctx = Ꮡ(new ctx(
        frozenConfig: Ꮡcfg,
        prefix: "",
        decoders: new map<reflect2.Type, ValDecoder>{},
        encoders: new map<reflect2.Type, ValEncoder>{}
    ));
    encoder = encoderOfType(ctx, typ);
    if (typ.LikePtr()) {
        encoder = new onePtrEncoderжValEncoder(Ꮡ(new onePtrEncoder(encoder)));
    }
    cfg.addEncoderToCache(cacheKey, encoder);
    return encoder;
}

partial struct onePtrEncoder {
    internal ValEncoder encoder;
}

internal static partial bool IsEmpty⁔(/*this*/ ref onePtrEncoder encoder, @unsafe.Pointer ptrʗp) {
    ref var ptr = ref heap(ptrʗp, out var Ꮡptr);

    return encoder.encoder.IsEmpty(@unsafe.Pointer.FromBox(Ꮡptr));
}

internal static partial void Encode⁔(/*this*/ ref onePtrEncoder encoder, @unsafe.Pointer ptrʗp, ж<Stream> stream) {
    ref var ptr = ref heap(ptrʗp, out var Ꮡptr);

    encoder.encoder.Encode(@unsafe.Pointer.FromBox(Ꮡptr), stream);
}

internal static ValEncoder encoderOfType(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var encoder = getTypeEncoderFromExtension(ref (Ꮡctx).DerefOrNull(), typ);
    if (encoder != nil) {
        return encoder;
    }
    encoder = createEncoderOfType(Ꮡctx, typ);
    foreach (var (_, extension) in range(extensions)) {
        encoder = extension.DecorateEncoder(typ, encoder);
    }
    encoder = ctx.encoderExtension.DecorateEncoder(typ, encoder);
    foreach (var (_, extension) in range(ctx.extraExtensions)) {
        encoder = extension.DecorateEncoder(typ, encoder);
    }
    return encoder;
}

internal static ValEncoder createEncoderOfType(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var encoder = ctx.encoders[typ];
    if (encoder != nil) {
        return encoder;
    }
    var placeholder = Ꮡ(new placeholderEncoder());
    ctx.encoders[typ] = new placeholderEncoderжValEncoder(placeholder);
    encoder = _createEncoderOfType(Ꮡctx, typ);
    placeholder.encoder = encoder;
    return encoder;
}
internal static ValEncoder _createEncoderOfType(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var encoder = createEncoderOfJsonRawMessage(ref (Ꮡctx).DerefOrNull(), typ);
    if (encoder != nil) {
        return encoder;
    }
    encoder = createEncoderOfJsonNumber(ref (Ꮡctx).DerefOrNull(), typ);
    if (encoder != nil) {
        return encoder;
    }
    encoder = createEncoderOfMarshaler(Ꮡctx, typ);
    if (encoder != nil) {
        return encoder;
    }
    encoder = createEncoderOfAny(ref (Ꮡctx).DerefOrNull(), typ);
    if (encoder != nil) {
        return encoder;
    }
    encoder = createEncoderOfNative(Ꮡctx, typ);
    if (encoder != nil) {
        return encoder;
    }
    reflect.Kind kind = typ.Kind();
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Interface: {
        return new dynamicEncoderжValEncoder(Ꮡ(new dynamicEncoder(typ)));
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return encoderOfStruct(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Array: {
        return encoderOfArray(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return encoderOfSlice(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        return encoderOfMap(Ꮡctx, typ);
    }
    case var ᴛ when ᴛ == reflect.Ptr: {
        return encoderOfOptional(Ꮡctx, typ);
    }
    default: {
        var evalᴛ1 = typ.String();
        return new lazyErrorEncoderжValEncoder(Ꮡ(new lazyErrorEncoder(err: fmt.Errorf("%s%s is unsupported type"u8, ctx.prefix, evalᴛ1))));
    }}

}

partial struct lazyErrorDecoder {
    internal error err;
}

internal static void Decode⁔(/*this*/ ref lazyErrorDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (iter.WhatIsNext() != NilValue) {
        if (iter.Error == nil) {
            iter.Error = decoder.err;
        }
    } else {
        Ꮡiter.Skip();
    }
}

partial struct lazyErrorEncoder {
    internal error err;
}

internal static void Encode⁔(/*this*/ ref lazyErrorEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (ptr == nil) {
        stream.WriteNil();
    } else if (stream.Error == nil) {
        stream.Error = encoder.err;
    }
}

internal static bool IsEmpty⁔(/*this*/ ref lazyErrorEncoder encoder, @unsafe.Pointer ptr) {
    return false;
}

partial struct placeholderDecoder {
    internal ValDecoder decoder;
}

internal static partial void Decode⁔(/*this*/ ref placeholderDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> iter) {
    decoder.decoder.Decode(ptr, iter);
}

partial struct placeholderEncoder {
    internal ValEncoder encoder;
}

internal static partial void Encode⁔(/*this*/ ref placeholderEncoder encoder, @unsafe.Pointer ptr, ж<Stream> stream) {
    encoder.encoder.Encode(ptr, stream);
}

internal static partial bool IsEmpty⁔(/*this*/ ref placeholderEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.encoder.IsEmpty(ptr);
}

} // end jsoniter_package
