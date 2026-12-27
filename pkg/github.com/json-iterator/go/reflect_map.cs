namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using io = io_package;
using reflect = reflect_package;
using sort = sort_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static ValDecoder decoderOfMap(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var mapType = typ._<ж<reflect2.UnsafeMapType>>();
    var keyDecoder = decoderOfMapKey(ctx.append("[mapKey]"), mapType.Key());
    var elemDecoder = decoderOfType(ctx.append("[mapElem]"), mapType.Elem());
    return new mapDecoderжValDecoder(Ꮡ(new mapDecoder(
        mapType: mapType,
        keyType: mapType.Key(),
        elemType: mapType.Elem(),
        keyDecoder: keyDecoder,
        elemDecoder: elemDecoder
    )));
}

internal static ValEncoder encoderOfMap(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var mapType = typ._<ж<reflect2.UnsafeMapType>>();
    if (ctx.sortMapKeys) {
        return new sortKeysMapEncoderжValEncoder(Ꮡ(new sortKeysMapEncoder(
            mapType: mapType,
            keyEncoder: encoderOfMapKey(ctx.append("[mapKey]"), mapType.Key()),
            elemEncoder: encoderOfType(ctx.append("[mapElem]"), mapType.Elem())
        )));
    }
    return new mapEncoderжValEncoder(Ꮡ(new mapEncoder(
        mapType: mapType,
        keyEncoder: encoderOfMapKey(ctx.append("[mapKey]"), mapType.Key()),
        elemEncoder: encoderOfType(ctx.append("[mapElem]"), mapType.Elem())
    )));
}

internal static ValDecoder decoderOfMapKey(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var decoder = ctx.decoderExtension.CreateMapKeyDecoder(typ);
    if (decoder != nil) {
        return decoder;
    }
    foreach (var (_, extension) in range(ctx.extraExtensions)) {
        var decoderΔ1 = extension.CreateMapKeyDecoder(typ);
        if (decoderΔ1 != nil) {
            return decoderΔ1;
        }
    }

    var ptrType = reflect2.PtrTo(typ);
    if (ptrType.Implements(unmarshalerType)) {
        return new referenceDecoderжValDecoder(Ꮡ(new referenceDecoder(
            new unmarshalerDecoderжValDecoder(Ꮡ(new unmarshalerDecoder(
                valType: ptrType
            )))
        )));
    }
    if (typ.Implements(unmarshalerType)) {
        return new unmarshalerDecoderжValDecoder(Ꮡ(new unmarshalerDecoder(
            valType: typ
        )));
    }
    if (ptrType.Implements(textUnmarshalerType)) {
        return new referenceDecoderжValDecoder(Ꮡ(new referenceDecoder(
            new textUnmarshalerDecoderжValDecoder(Ꮡ(new textUnmarshalerDecoder(
                valType: ptrType
            )))
        )));
    }
    if (typ.Implements(textUnmarshalerType)) {
        return new textUnmarshalerDecoderжValDecoder(Ꮡ(new textUnmarshalerDecoder(
            valType: typ
        )));
    }

    switch (typ.Kind()) {
    case var ᴛ when ᴛ == reflect.String: {
        return decoderOfType(Ꮡctx, reflect2.DefaultTypeOfKind(reflect.String));
    }
    case var ᴛ when ᴛ == reflect.Bool || ᴛ == reflect.Uint8 || ᴛ == reflect.Int8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Int16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Int32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint || ᴛ == reflect.Int || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.Uintptr: {
        typ = reflect2.DefaultTypeOfKind(typ.Kind());
        return new numericMapKeyDecoderжValDecoder(Ꮡ(new numericMapKeyDecoder(decoderOfType(Ꮡctx, typ))));
    }
    default: {
        return new lazyErrorDecoderжValDecoder(Ꮡ(new lazyErrorDecoder(err: fmt.Errorf("unsupported map key type: %v"u8, typ))));
    }}

}

internal static ValEncoder encoderOfMapKey(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var encoder = ctx.encoderExtension.CreateMapKeyEncoder(typ);
    if (encoder != nil) {
        return encoder;
    }
    foreach (var (_, extension) in range(ctx.extraExtensions)) {
        var encoderΔ1 = extension.CreateMapKeyEncoder(typ);
        if (encoderΔ1 != nil) {
            return encoderΔ1;
        }
    }

    if (AreEqual(typ, textMarshalerType)) {
        return new directTextMarshalerEncoderжValEncoder(Ꮡ(new directTextMarshalerEncoder(
            stringEncoder: Ꮡctx.EncoderOf(reflect2.TypeOf(""))
        )));
    }
    if (typ.Implements(textMarshalerType)) {
        return new textMarshalerEncoderжValEncoder(Ꮡ(new textMarshalerEncoder(
            valType: typ,
            stringEncoder: Ꮡctx.EncoderOf(reflect2.TypeOf(""))
        )));
    }

    switch (typ.Kind()) {
    case var ᴛ when ᴛ == reflect.String: {
        return encoderOfType(Ꮡctx, reflect2.DefaultTypeOfKind(reflect.String));
    }
    case var ᴛ when ᴛ == reflect.Bool || ᴛ == reflect.Uint8 || ᴛ == reflect.Int8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Int16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Int32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint || ᴛ == reflect.Int || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.Uintptr: {
        typ = reflect2.DefaultTypeOfKind(typ.Kind());
        return new numericMapKeyEncoderжValEncoder(Ꮡ(new numericMapKeyEncoder(encoderOfType(Ꮡctx, typ))));
    }
    default: {
        if (typ.Kind() == reflect.Interface) {
            return new dynamicMapKeyEncoderжValEncoder(Ꮡ(new dynamicMapKeyEncoder(Ꮡctx, typ)));
        }
        return new lazyErrorEncoderжValEncoder(Ꮡ(new lazyErrorEncoder(err: fmt.Errorf("unsupported map key type: %v"u8, typ))));
    }}

}

partial struct mapDecoder {
    internal ж<reflect2.UnsafeMapType> mapType;
    internal reflect2.Type keyType;
    internal reflect2.Type elemType;
    internal ValDecoder keyDecoder;
    internal ValDecoder elemDecoder;
}

internal static void Decode⁔(/*this*/ ref mapDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var mapType = decoder.mapType;
    var c = iter.nextToken();
    if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        @unsafe.Pointer.StoreWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr), default);
        mapType.UnsafeSet(ptr, mapType.UnsafeNew());
        return;
    }
    if (mapType.UnsafeIsNil(ptr)) {
        mapType.UnsafeSet(ptr, mapType.UnsafeMakeMap(0));
    }
    if (c != '{') {
        iter.ReportError("ReadMapCB", @"expect { or n, but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
    c = iter.nextToken();
    if (c == '}') {
        return;
    }
    iter.unreadByte();
    @unsafe.Pointer key = decoder.keyType.UnsafeNew();
    decoder.keyDecoder.Decode(key, Ꮡiter);
    c = iter.nextToken();
    if (c != ':') {
        iter.ReportError("ReadMapCB", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
    @unsafe.Pointer elem = decoder.elemType.UnsafeNew();
    decoder.elemDecoder.Decode(elem, Ꮡiter);
    decoder.mapType.UnsafeSetIndex(ptr, key, elem);
    for (c = iter.nextToken(); c == ','; c = iter.nextToken()) {
        @unsafe.Pointer keyΔ1 = decoder.keyType.UnsafeNew();
        decoder.keyDecoder.Decode(keyΔ1, Ꮡiter);
        c = iter.nextToken();
        if (c != ':') {
            iter.ReportError("ReadMapCB", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
            return;
        }
        @unsafe.Pointer elemΔ1 = decoder.elemType.UnsafeNew();
        decoder.elemDecoder.Decode(elemΔ1, Ꮡiter);
        decoder.mapType.UnsafeSetIndex(ptr, keyΔ1, elemΔ1);
    }
    if (c != '}') {
        iter.ReportError("ReadMapCB", @"expect }, but found "u8 + ((sstring)slice<byte>([c])));
    }
}

partial struct numericMapKeyDecoder {
    internal ValDecoder decoder;
}

internal static partial void Decode⁔(/*this*/ ref numericMapKeyDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    if (c != '"') {
        iter.ReportError("ReadMapCB", @"expect "", but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
    decoder.decoder.Decode(ptr, Ꮡiter);
    c = iter.nextToken();
    if (c != '"') {
        iter.ReportError("ReadMapCB", @"expect "", but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
}

partial struct numericMapKeyEncoder {
    internal ValEncoder encoder;
}

internal static partial void Encode⁔(/*this*/ ref numericMapKeyEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.writeByte((byte)'"');
    encoder.encoder.Encode(ptr, Ꮡstream);
    stream.writeByte((byte)'"');
}

internal static bool IsEmpty⁔(/*this*/ ref numericMapKeyEncoder encoder, @unsafe.Pointer ptr) {
    return false;
}

partial struct dynamicMapKeyEncoder {
    internal ж<ctx> ctx;
    internal reflect2.Type valType;
}

internal static partial void Encode⁔(/*this*/ ref dynamicMapKeyEncoder encoder, @unsafe.Pointer ptr, ж<Stream> stream) {
    var obj = encoder.valType.UnsafeIndirect(ptr);
    var evalᴛ1 = reflect2.TypeOf(obj);
    encoderOfMapKey(encoder.ctx, evalᴛ1).Encode(reflect2.PtrOf(obj), stream);
}

internal static partial bool IsEmpty⁔(/*this*/ ref dynamicMapKeyEncoder encoder, @unsafe.Pointer ptr) {
    var obj = encoder.valType.UnsafeIndirect(ptr);
    var evalᴛ1 = reflect2.TypeOf(obj);
    return encoderOfMapKey(encoder.ctx, evalᴛ1).IsEmpty(reflect2.PtrOf(obj));
}

partial struct mapEncoder {
    internal ж<reflect2.UnsafeMapType> mapType;
    internal ValEncoder keyEncoder;
    internal ValEncoder elemEncoder;
}

internal static void Encode⁔(/*this*/ ref mapEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (@unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)) == nil) {
        stream.WriteNil();
        return;
    }
    stream.WriteObjectStart();
    var iter = encoder.mapType.UnsafeIterate(ptr);
    for (nint i = 0; iter.HasNext(); i++) {
        if (i != 0) {
            stream.WriteMore();
        }
        var (key, elem) = iter.UnsafeNext();
        encoder.keyEncoder.Encode(key, Ꮡstream);
        if (stream.indention > 0) {
            stream.writeTwoBytes((byte)':', (byte)' ');
        } else {
            stream.writeByte((byte)':');
        }
        encoder.elemEncoder.Encode(elem, Ꮡstream);
    }
    stream.WriteObjectEnd();
}

internal static partial bool IsEmpty⁔(/*this*/ ref mapEncoder encoder, @unsafe.Pointer ptr) {
    var iter = encoder.mapType.UnsafeIterate(ptr);
    return !iter.HasNext();
}

partial struct sortKeysMapEncoder {
    internal ж<reflect2.UnsafeMapType> mapType;
    internal ValEncoder keyEncoder;
    internal ValEncoder elemEncoder;
}

internal static void Encode⁔(/*this*/ ref sortKeysMapEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (@unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)) == nil) {
        stream.WriteNil();
        return;
    }
    stream.WriteObjectStart();
    var mapIter = encoder.mapType.UnsafeIterate(ptr);
    var subStream = stream.cfg.BorrowStream(default);
    subStream.Attachment = stream.Attachment;
    var subIter = stream.cfg.BorrowIterator(default);
    var keyValues = new encodedKeyValues(new encodedKV[]{}.slice());
    while (mapIter.HasNext()) {
        var (key, elem) = mapIter.UnsafeNext();
        nint subStreamIndex = subStream.Buffered();
        encoder.keyEncoder.Encode(key, subStream);
        if (subStream.Error != nil && !AreEqual(subStream.Error, io.EOF) && stream.Error == nil) {
            stream.Error = subStream.Error;
        }
        var encodedKey = subStream.Buffer().slice(subStreamIndex);
        subIter.ResetBytes(encodedKey);
        @string decodedKey = subIter.ReadString();
        if (stream.indention > 0) {
            subStream.writeTwoBytes((byte)':', (byte)' ');
        } else {
            subStream.writeByte((byte)':');
        }
        encoder.elemEncoder.Encode(elem, subStream);
        keyValues = append(keyValues, new encodedKV(
            key: decodedKey,
            keyValue: subStream.Buffer().slice(subStreamIndex)
        ));
    }
    sort.Sort(keyValues);
    foreach (var (i, keyValue) in range<encodedKV>(keyValues)) {
        if (i != 0) {
            stream.WriteMore();
        }
        stream.Write(keyValue.keyValue);
    }
    if (subStream.Error != nil && stream.Error == nil) {
        stream.Error = subStream.Error;
    }
    stream.WriteObjectEnd();
    stream.cfg.ReturnStream(subStream);
    stream.cfg.ReturnIterator(subIter);
}

internal static partial bool IsEmpty⁔(/*this*/ ref sortKeysMapEncoder encoder, @unsafe.Pointer ptr) {
    var iter = encoder.mapType.UnsafeIterate(ptr);
    return !iter.HasNext();
}

partial struct encodedKeyValues /*[]encodedKV*/;

partial struct encodedKV {
    internal @string key;
    internal slice<byte> keyValue;
}

internal static nint Len⁔(/*this*/ encodedKeyValues sv) { return len(sv); }
internal static void Swap⁔(/*this*/ encodedKeyValues sv, nint i, nint j) { (sv[i], sv[j]) = (sv[j], sv[i]); }
internal static bool Less⁔(/*this*/ encodedKeyValues sv, nint i, nint j) { return sv[i].key < sv[j].key; }

} // end jsoniter_package
