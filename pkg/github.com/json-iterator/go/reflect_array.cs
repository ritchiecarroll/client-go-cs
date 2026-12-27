namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using io = io_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static ValDecoder decoderOfArray(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var arrayType = typ._<ж<reflect2.UnsafeArrayType>>();
    var decoder = decoderOfType(ctx.append("[arrayElem]"), arrayType.Elem());
    return new arrayDecoderжValDecoder(Ꮡ(new arrayDecoder(arrayType, decoder)));
}

internal static ValEncoder encoderOfArray(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var arrayType = typ._<ж<reflect2.UnsafeArrayType>>();
    if (arrayType.Len() == 0) {
        return new emptyArrayEncoder();
    }
    var encoder = encoderOfType(ctx.append("[arrayElem]"), arrayType.Elem());
    return new arrayEncoderжValEncoder(Ꮡ(new arrayEncoder(arrayType, encoder)));
}

partial struct emptyArrayEncoder {
}

internal static void Encode⁔(/*this*/ emptyArrayEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteEmptyArray();
}

internal static bool IsEmpty⁔(/*this*/ emptyArrayEncoder encoder, @unsafe.Pointer ptr) {
    return true;
}

partial struct arrayEncoder {
    internal ж<reflect2.UnsafeArrayType> arrayType;
    internal ValEncoder elemEncoder;
}

internal static void Encode⁔(/*this*/ ref arrayEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteArrayStart();
    @unsafe.Pointer elemPtr = (@unsafe.Pointer)ptr;
    encoder.elemEncoder.Encode(elemPtr, Ꮡstream);
    for (nint i = 1; i < encoder.arrayType.Len(); i++) {
        stream.WriteMore();
        elemPtr = encoder.arrayType.UnsafeGetIndex(ptr, i);
        encoder.elemEncoder.Encode(elemPtr, Ꮡstream);
    }
    stream.WriteArrayEnd();
    if (stream.Error != nil && !AreEqual(stream.Error, io.EOF)) {
        var evalᴛ1 = stream.Error.Error();
        stream.Error = fmt.Errorf("%v: %s"u8, encoder.arrayType.OrTypedNil(), evalᴛ1);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref arrayEncoder encoder, @unsafe.Pointer ptr) {
    return false;
}

partial struct arrayDecoder {
    internal ж<reflect2.UnsafeArrayType> arrayType;
    internal ValDecoder elemDecoder;
}

internal static partial void Decode⁔(/*this*/ ref arrayDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    decoder.doDecode(ptr, Ꮡiter);
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v: %s"u8, decoder.arrayType.OrTypedNil(), evalᴛ1);
    }
}

internal static void doDecode⁔(/*this*/ ref arrayDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    var arrayType = decoder.arrayType;
    if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return;
    }
    if (c != '[') {
        iter.ReportError("decode array", "expect [ or n, but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
    c = iter.nextToken();
    if (c == ']') {
        return;
    }
    iter.unreadByte();
    @unsafe.Pointer elemPtr = arrayType.UnsafeGetIndex(ptr, 0);
    decoder.elemDecoder.Decode(elemPtr, Ꮡiter);
    nint length = 1;
    for (c = iter.nextToken(); c == ','; c = iter.nextToken()) {
        if (length >= arrayType.Len()) {
            Ꮡiter.Skip();
            continue;
        }
        nint idx = length;
        length += 1;
        elemPtr = arrayType.UnsafeGetIndex(ptr, idx);
        decoder.elemDecoder.Decode(elemPtr, Ꮡiter);
    }
    if (c != ']') {
        iter.ReportError("decode array", "expect ], but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
}

} // end jsoniter_package
