namespace go.github.com.json_iterator.go;

using reflect2 = global::go.github.com.modern_go.reflect2_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static ValDecoder decoderOfOptional(ж<ctx> ctx, reflect2.Type typ) {
    var ptrType = typ._<ж<reflect2.UnsafePtrType>>();
    var elemType = ptrType.Elem();
    var decoder = decoderOfType(ctx, elemType);
    return new OptionalDecoderжValDecoder(Ꮡ(new OptionalDecoder(elemType, decoder)));
}

internal static ValEncoder encoderOfOptional(ж<ctx> ctx, reflect2.Type typ) {
    var ptrType = typ._<ж<reflect2.UnsafePtrType>>();
    var elemType = ptrType.Elem();
    var elemEncoder = encoderOfType(ctx, elemType);
    var encoder = Ꮡ(new OptionalEncoder(elemEncoder));
    return new OptionalEncoderжValEncoder(encoder);
}

partial struct OptionalDecoder {
    public reflect2.Type ValueType;
    public ValDecoder ValueDecoder;
}

internal static partial void Decode⁔(/*this*/ ref OptionalDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (iter.ReadNil()) {
        @unsafe.Pointer.StoreWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr)), default);
    } else {
        if (@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))) == nil) {
            @unsafe.Pointer newPtr = decoder.ValueType.UnsafeNew();
            decoder.ValueDecoder.Decode(newPtr, Ꮡiter);
            @unsafe.Pointer.StoreWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr)), newPtr);
        } else {
            decoder.ValueDecoder.Decode(@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))), Ꮡiter);
        }
    }
}

partial struct dereferenceDecoder {
    internal reflect2.Type valueType;
    internal ValDecoder valueDecoder;
}

internal static partial void Decode⁔(/*this*/ ref dereferenceDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> iter) {
    if (@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))) == nil) {
        @unsafe.Pointer newPtr = decoder.valueType.UnsafeNew();
        decoder.valueDecoder.Decode(newPtr, iter);
        @unsafe.Pointer.StoreWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr)), newPtr);
    } else {
        decoder.valueDecoder.Decode(@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))), iter);
    }
}

partial struct OptionalEncoder {
    public ValEncoder ValueEncoder;
}

internal static partial void Encode⁔(/*this*/ ref OptionalEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))) == nil) {
        stream.WriteNil();
    } else {
        encoder.ValueEncoder.Encode(@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))), Ꮡstream);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref OptionalEncoder encoder, @unsafe.Pointer ptr) {
    return @unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))) == nil;
}

partial struct dereferenceEncoder {
    public ValEncoder ValueEncoder;
}

internal static partial void Encode⁔(/*this*/ ref dereferenceEncoder encoder, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))) == nil) {
        stream.WriteNil();
    } else {
        encoder.ValueEncoder.Encode(@unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr))), Ꮡstream);
    }
}

internal static partial bool IsEmpty⁔(/*this*/ ref dereferenceEncoder encoder, @unsafe.Pointer ptr) {
    @unsafe.Pointer dePtr = @unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr)));
    if (dePtr == nil) {
        return true;
    }
    return encoder.ValueEncoder.IsEmpty(dePtr);
}

internal static partial bool IsEmbeddedPtrNil⁔(/*this*/ ref dereferenceEncoder encoder, @unsafe.Pointer ptr) {
    @unsafe.Pointer deReferenced = @unsafe.Pointer.LoadWord((@unsafe.Pointer.To<@unsafe.Pointer>(ptr)));
    if (deReferenced == nil) {
        return true;
    }
    var (isEmbeddedPtrNil, converted) = encoder.ValueEncoder._<IsEmbeddedPtrNil>(ᐧ);
    if (!converted) {
        return false;
    }
    @unsafe.Pointer fieldPtr = (@unsafe.Pointer)deReferenced;
    return isEmbeddedPtrNil.IsEmbeddedPtrNil(fieldPtr);
}

partial struct referenceEncoder {
    internal ValEncoder encoder;
}

internal static partial void Encode⁔(/*this*/ ref referenceEncoder encoder, @unsafe.Pointer ptrʗp, ж<Stream> stream) {
    ref var ptr = ref heap(ptrʗp, out var Ꮡptr);

    encoder.encoder.Encode(@unsafe.Pointer.FromBox(Ꮡptr), stream);
}

internal static partial bool IsEmpty⁔(/*this*/ ref referenceEncoder encoder, @unsafe.Pointer ptrʗp) {
    ref var ptr = ref heap(ptrʗp, out var Ꮡptr);

    return encoder.encoder.IsEmpty(@unsafe.Pointer.FromBox(Ꮡptr));
}

partial struct referenceDecoder {
    internal ValDecoder decoder;
}

internal static partial void Decode⁔(/*this*/ ref referenceDecoder decoder, @unsafe.Pointer ptrʗp, ж<Iterator> iter) {
    ref var ptr = ref heap(ptrʗp, out var Ꮡptr);

    decoder.decoder.Decode(@unsafe.Pointer.FromBox(Ꮡptr), iter);
}

} // end jsoniter_package
