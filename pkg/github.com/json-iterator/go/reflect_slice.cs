namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using io = io_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static ValDecoder decoderOfSlice(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var sliceType = typ._<ж<reflect2.UnsafeSliceType>>();
    var decoder = decoderOfType(ctx.append("[sliceElem]"), sliceType.Elem());
    return new sliceDecoderжValDecoder(Ꮡ(new sliceDecoder(sliceType, decoder)));
}

internal static ValEncoder encoderOfSlice(ж<ctx> Ꮡctx, reflect2.Type typ) {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var sliceType = typ._<ж<reflect2.UnsafeSliceType>>();
    var encoder = encoderOfType(ctx.append("[sliceElem]"), sliceType.Elem());
    return new sliceEncoderжValEncoder(Ꮡ(new sliceEncoder(sliceType, encoder)));
}

partial struct sliceEncoder {
    internal ж<reflect2.UnsafeSliceType> sliceType;
    internal ValEncoder elemEncoder;
}

internal static void Encode⁔(/*this*/ ref sliceEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (encoder.sliceType.UnsafeIsNil(ptr)) {
        stream.WriteNil();
        return;
    }
    nint length = encoder.sliceType.UnsafeLengthOf(ptr);
    if (length == 0) {
        stream.WriteEmptyArray();
        return;
    }
    stream.WriteArrayStart();
    var evalᴛ1 = encoder.sliceType.UnsafeGetIndex(ptr, 0);
    encoder.elemEncoder.Encode(evalᴛ1, Ꮡstream);
    for (nint i = 1; i < length; i++) {
        stream.WriteMore();
        @unsafe.Pointer elemPtr = encoder.sliceType.UnsafeGetIndex(ptr, i);
        encoder.elemEncoder.Encode(elemPtr, Ꮡstream);
    }
    stream.WriteArrayEnd();
    if (stream.Error != nil && !AreEqual(stream.Error, io.EOF)) {
        var evalᴛ2 = stream.Error.Error();
        stream.Error = fmt.Errorf("%v: %s"u8, encoder.sliceType.OrTypedNil(), evalᴛ2);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref sliceEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.sliceType.UnsafeLengthOf(ptr) == 0;
}

partial struct sliceDecoder {
    internal ж<reflect2.UnsafeSliceType> sliceType;
    internal ValDecoder elemDecoder;
}

internal static partial void Decode⁔(/*this*/ ref sliceDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    decoder.doDecode(ptr, Ꮡiter);
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        var evalᴛ1 = iter.Error.Error();
        iter.Error = fmt.Errorf("%v: %s"u8, decoder.sliceType.OrTypedNil(), evalᴛ1);
    }
}

internal static void doDecode⁔(/*this*/ ref sliceDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    var sliceType = decoder.sliceType;
    if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        sliceType.UnsafeSetNil(ptr);
        return;
    }
    if (c != '[') {
        iter.ReportError("decode slice", "expect [ or n, but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
    c = iter.nextToken();
    if (c == ']') {
        sliceType.UnsafeSet(ptr, sliceType.UnsafeMakeSlice(0, 0));
        return;
    }
    iter.unreadByte();
    sliceType.UnsafeGrow(ptr, 1);
    @unsafe.Pointer elemPtr = sliceType.UnsafeGetIndex(ptr, 0);
    decoder.elemDecoder.Decode(elemPtr, Ꮡiter);
    nint length = 1;
    for (c = iter.nextToken(); c == ','; c = iter.nextToken()) {
        nint idx = length;
        length += 1;
        sliceType.UnsafeGrow(ptr, length);
        elemPtr = sliceType.UnsafeGetIndex(ptr, idx);
        decoder.elemDecoder.Decode(elemPtr, Ꮡiter);
    }
    if (c != ']') {
        iter.ReportError("decode slice", "expect ], but found "u8 + ((sstring)slice<byte>([c])));
        return;
    }
}

} // end jsoniter_package
