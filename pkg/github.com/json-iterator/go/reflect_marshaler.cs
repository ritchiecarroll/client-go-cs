namespace go.github.com.json_iterator.go;

using encoding = encoding_package;
using json = global::go.encoding.json_package;
using @unsafe = unsafe_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using global::go.encoding;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static reflect2.Type marshalerType;
internal static void initᴛmarshalerType() { marshalerType = reflect2.TypeOfPtr((ж<json.Marshaler>)nil).Elem(); }
internal static reflect2.Type unmarshalerType;
internal static void initᴛunmarshalerType() { unmarshalerType = reflect2.TypeOfPtr((ж<json.Unmarshaler>)nil).Elem(); }
internal static reflect2.Type textMarshalerType;
internal static void initᴛtextMarshalerType() { textMarshalerType = reflect2.TypeOfPtr((ж<encoding.TextMarshaler>)nil).Elem(); }
internal static reflect2.Type textUnmarshalerType;
internal static void initᴛtextUnmarshalerType() { textUnmarshalerType = reflect2.TypeOfPtr((ж<encoding.TextUnmarshaler>)nil).Elem(); }

internal static partial ValDecoder createDecoderOfMarshaler(ref ctx ctx, reflect2.Type typ) {
    var ptrType = reflect2.PtrTo(typ);
    if (ptrType.Implements(unmarshalerType)) {
        return new referenceDecoderжValDecoder(Ꮡ(new referenceDecoder(
            new unmarshalerDecoderжValDecoder(Ꮡ(new unmarshalerDecoder(ptrType)))
        )));
    }
    if (ptrType.Implements(textUnmarshalerType)) {
        return new referenceDecoderжValDecoder(Ꮡ(new referenceDecoder(
            new textUnmarshalerDecoderжValDecoder(Ꮡ(new textUnmarshalerDecoder(ptrType)))
        )));
    }
    return default;
}

internal static partial ValEncoder createEncoderOfMarshaler(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    if (AreEqual(typ, marshalerType)) {
        var checkIsEmpty = createCheckIsEmpty(Ꮡctx, typ);
        ValEncoder encoder = new directMarshalerEncoderжValEncoder(Ꮡ(new directMarshalerEncoder(
            checkIsEmpty: checkIsEmpty
        )));
        return encoder;
    }
    if (typ.Implements(marshalerType)) {
        var checkIsEmpty = createCheckIsEmpty(Ꮡctx, typ);
        ValEncoder encoder = new marshalerEncoderжValEncoder(Ꮡ(new marshalerEncoder(
            valType: typ,
            checkIsEmpty: checkIsEmpty
        )));
        return encoder;
    }
    var ptrType = reflect2.PtrTo(typ);
    if (ctx.prefix != ""u8 && ptrType.Implements(marshalerType)) {
        var checkIsEmpty = createCheckIsEmpty(Ꮡctx, ptrType);
        ValEncoder encoder = new marshalerEncoderжValEncoder(Ꮡ(new marshalerEncoder(
            valType: ptrType,
            checkIsEmpty: checkIsEmpty
        )));
        return new referenceEncoderжValEncoder(Ꮡ(new referenceEncoder(encoder)));
    }
    if (AreEqual(typ, textMarshalerType)) {
        var checkIsEmpty = createCheckIsEmpty(Ꮡctx, typ);
        ValEncoder encoder = new directTextMarshalerEncoderжValEncoder(Ꮡ(new directTextMarshalerEncoder(
            checkIsEmpty: checkIsEmpty,
            stringEncoder: Ꮡctx.EncoderOf(reflect2.TypeOf(""))
        )));
        return encoder;
    }
    if (typ.Implements(textMarshalerType)) {
        var checkIsEmpty = createCheckIsEmpty(Ꮡctx, typ);
        ValEncoder encoder = new textMarshalerEncoderжValEncoder(Ꮡ(new textMarshalerEncoder(
            valType: typ,
            stringEncoder: Ꮡctx.EncoderOf(reflect2.TypeOf("")),
            checkIsEmpty: checkIsEmpty
        )));
        return encoder;
    }
    if (ctx.prefix != ""u8 && ptrType.Implements(textMarshalerType)) {
        var checkIsEmpty = createCheckIsEmpty(Ꮡctx, ptrType);
        ValEncoder encoder = new textMarshalerEncoderжValEncoder(Ꮡ(new textMarshalerEncoder(
            valType: ptrType,
            stringEncoder: Ꮡctx.EncoderOf(reflect2.TypeOf("")),
            checkIsEmpty: checkIsEmpty
        )));
        return new referenceEncoderжValEncoder(Ꮡ(new referenceEncoder(encoder)));
    }
    return default;
}

partial struct marshalerEncoder {
    internal checkIsEmpty checkIsEmpty;
    internal reflect2.Type valType;
}

internal static partial void Encode⁔(/*this*/ ref marshalerEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    var obj = encoder.valType.UnsafeIndirect(ptr);
    if (encoder.valType.IsNullable() && reflect2.IsNil(obj)) {
        stream.WriteNil();
        return;
    }
    var marshaler = obj._<json.Marshaler>();
    var (bytes, err) = marshaler.MarshalJSON();
    if (err != nil) {
        stream.Error = err;
    } else {
        nint l = len(bytes);
        if (l > 0 && bytes[l - 1] == '\n') {
            bytes = bytes.slice(0, l - 1);
        }
        stream.Write(bytes);
    }
}

internal static partial bool IsEmpty⁔(/*this*/ ref marshalerEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.checkIsEmpty.IsEmpty(ptr);
}

partial struct directMarshalerEncoder {
    internal checkIsEmpty checkIsEmpty;
}

internal static partial void Encode⁔(/*this*/ ref directMarshalerEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    var marshaler = ~@unsafe.Pointer.To<json.Marshaler>(ptr);
    if (marshaler == nil) {
        stream.WriteNil();
        return;
    }
    var (bytes, err) = marshaler.MarshalJSON();
    if (err != nil) {
        stream.Error = err;
    } else {
        stream.Write(bytes);
    }
}

internal static partial bool IsEmpty⁔(/*this*/ ref directMarshalerEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.checkIsEmpty.IsEmpty(ptr);
}

partial struct textMarshalerEncoder {
    internal reflect2.Type valType;
    internal ValEncoder stringEncoder;
    internal checkIsEmpty checkIsEmpty;
}

internal static partial void Encode⁔(/*this*/ ref textMarshalerEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    var obj = encoder.valType.UnsafeIndirect(ptr);
    if (encoder.valType.IsNullable() && reflect2.IsNil(obj)) {
        stream.WriteNil();
        return;
    }
    var marshaler = (obj)._<encoding.TextMarshaler>();
    var (bytes, err) = marshaler.MarshalText();
    if (err != nil) {
        stream.Error = err;
    } else {
        ref var str = ref heap<@string>((@string)bytes, out var Ꮡstr);
        encoder.stringEncoder.Encode(@unsafe.Pointer.FromPinnedBox(Ꮡstr), Ꮡstream);
    }
}

internal static partial bool IsEmpty⁔(/*this*/ ref textMarshalerEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.checkIsEmpty.IsEmpty(ptr);
}

partial struct directTextMarshalerEncoder {
    internal ValEncoder stringEncoder;
    internal checkIsEmpty checkIsEmpty;
}

internal static partial void Encode⁔(/*this*/ ref directTextMarshalerEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    var marshaler = ~@unsafe.Pointer.To<encoding.TextMarshaler>(ptr);
    if (marshaler == nil) {
        stream.WriteNil();
        return;
    }
    var (bytes, err) = marshaler.MarshalText();
    if (err != nil) {
        stream.Error = err;
    } else {
        ref var str = ref heap<@string>((@string)bytes, out var Ꮡstr);
        encoder.stringEncoder.Encode(@unsafe.Pointer.FromPinnedBox(Ꮡstr), Ꮡstream);
    }
}

internal static partial bool IsEmpty⁔(/*this*/ ref directTextMarshalerEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.checkIsEmpty.IsEmpty(ptr);
}

partial struct unmarshalerDecoder {
    internal reflect2.Type valType;
}

internal static partial void Decode⁔(/*this*/ ref unmarshalerDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var valType = decoder.valType;
    var obj = valType.UnsafeIndirect(ptr);
    var unmarshaler = obj._<json.Unmarshaler>();
    iter.nextToken();
    iter.unreadByte();
    var bytes = Ꮡiter.SkipAndReturnBytes();
    var err = unmarshaler.UnmarshalJSON(bytes);
    if (err != nil) {
        iter.ReportError("unmarshalerDecoder", err.Error());
    }
}

partial struct textUnmarshalerDecoder {
    internal reflect2.Type valType;
}

internal static partial void Decode⁔(/*this*/ ref textUnmarshalerDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var valType = decoder.valType;
    var obj = valType.UnsafeIndirect(ptr);
    if (reflect2.IsNil(obj)) {
        var ptrType = valType._<ж<reflect2.UnsafePtrType>>();
        var elemType = ptrType.Elem();
        ref var elem = ref heap<@unsafe.Pointer>(elemType.UnsafeNew(), out var Ꮡelem);
        ptrType.UnsafeSet(ptr, @unsafe.Pointer.FromBox(Ꮡelem));
        obj = valType.UnsafeIndirect(ptr);
    }
    var unmarshaler = (obj)._<encoding.TextUnmarshaler>();
    @string str = iter.ReadString();
    var err = unmarshaler.UnmarshalText(slice<byte>(str));
    if (err != nil) {
        iter.ReportError("textUnmarshalerDecoder", err.Error());
    }
}

} // end jsoniter_package
