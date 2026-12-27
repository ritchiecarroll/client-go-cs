namespace go.github.com.json_iterator.go;

using base64 = global::go.encoding.base64_package;
using reflect = reflect_package;
using strconv = strconv_package;
using @unsafe = unsafe_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using global::go.encoding;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static UntypedInt ptrSize => /* 32 << uintptr(^uintptr(0)>>63) */ 64;

internal static ValEncoder createEncoderOfNative(ж<ctx> ctx, reflect2.Type typ) {
    if (typ.Kind() == reflect.Slice && typ._<reflect2.SliceType>().Elem().Kind() == reflect.Uint8) {
        var sliceDecoder = decoderOfSlice(ctx, typ);
        return new base64CodecжValEncoder(Ꮡ(new base64Codec(sliceDecoder: sliceDecoder)));
    }
    @string typeName = typ.String();
    reflect.Kind kind = typ.Kind();
    switch (kind) {
    case var ᴛ when ᴛ == reflect.String: {
        if (typeName != "string"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<@string>)nil).Elem());
        }
        return new stringCodecжValEncoder(Ꮡ(new stringCodec()));
    }
    case var ᴛ when ᴛ == reflect.Int: {
        if (typeName != "int"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<nint>)nil).Elem());
        }
        if (strconv.IntSize == 32) {
            return new int32CodecжValEncoder(Ꮡ(new int32Codec()));
        }
        return new int64CodecжValEncoder(Ꮡ(new int64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int8: {
        if (typeName != "int8"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<int8>)nil).Elem());
        }
        return new int8CodecжValEncoder(Ꮡ(new int8Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int16: {
        if (typeName != "int16"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<int16>)nil).Elem());
        }
        return new int16CodecжValEncoder(Ꮡ(new int16Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int32: {
        if (typeName != "int32"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<int32>)nil).Elem());
        }
        return new int32CodecжValEncoder(Ꮡ(new int32Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int64: {
        if (typeName != "int64"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<int64>)nil).Elem());
        }
        return new int64CodecжValEncoder(Ꮡ(new int64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint: {
        if (typeName != "uint"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<nuint>)nil).Elem());
        }
        if (strconv.IntSize == 32) {
            return new uint32CodecжValEncoder(Ꮡ(new uint32Codec()));
        }
        return new uint64CodecжValEncoder(Ꮡ(new uint64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint8: {
        if (typeName != "uint8"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<uint8>)nil).Elem());
        }
        return new uint8CodecжValEncoder(Ꮡ(new uint8Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint16: {
        if (typeName != "uint16"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<uint16>)nil).Elem());
        }
        return new uint16CodecжValEncoder(Ꮡ(new uint16Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint32: {
        if (typeName != "uint32"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<uint32>)nil).Elem());
        }
        return new uint32CodecжValEncoder(Ꮡ(new uint32Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uintptr: {
        if (typeName != "uintptr"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<uintptr>)nil).Elem());
        }
        if (ptrSize == 32) {
            return new uint32CodecжValEncoder(Ꮡ(new uint32Codec()));
        }
        return new uint64CodecжValEncoder(Ꮡ(new uint64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint64: {
        if (typeName != "uint64"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<uint64>)nil).Elem());
        }
        return new uint64CodecжValEncoder(Ꮡ(new uint64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        if (typeName != "float32"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<float32>)nil).Elem());
        }
        return new float32CodecжValEncoder(Ꮡ(new float32Codec()));
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        if (typeName != "float64"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<float64>)nil).Elem());
        }
        return new float64CodecжValEncoder(Ꮡ(new float64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        if (typeName != "bool"u8) {
            return encoderOfType(ctx, reflect2.TypeOfPtr((ж<bool>)nil).Elem());
        }
        return new boolCodecжValEncoder(Ꮡ(new boolCodec()));
    }}

    return default;
}

internal static ValDecoder createDecoderOfNative(ж<ctx> ctx, reflect2.Type typ) {
    if (typ.Kind() == reflect.Slice && typ._<reflect2.SliceType>().Elem().Kind() == reflect.Uint8) {
        var sliceDecoder = decoderOfSlice(ctx, typ);
        return new base64CodecжValDecoder(Ꮡ(new base64Codec(sliceDecoder: sliceDecoder)));
    }
    @string typeName = typ.String();
    switch (typ.Kind()) {
    case var ᴛ when ᴛ == reflect.String: {
        if (typeName != "string"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<@string>)nil).Elem());
        }
        return new stringCodecжValDecoder(Ꮡ(new stringCodec()));
    }
    case var ᴛ when ᴛ == reflect.Int: {
        if (typeName != "int"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<nint>)nil).Elem());
        }
        if (strconv.IntSize == 32) {
            return new int32CodecжValDecoder(Ꮡ(new int32Codec()));
        }
        return new int64CodecжValDecoder(Ꮡ(new int64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int8: {
        if (typeName != "int8"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<int8>)nil).Elem());
        }
        return new int8CodecжValDecoder(Ꮡ(new int8Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int16: {
        if (typeName != "int16"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<int16>)nil).Elem());
        }
        return new int16CodecжValDecoder(Ꮡ(new int16Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int32: {
        if (typeName != "int32"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<int32>)nil).Elem());
        }
        return new int32CodecжValDecoder(Ꮡ(new int32Codec()));
    }
    case var ᴛ when ᴛ == reflect.Int64: {
        if (typeName != "int64"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<int64>)nil).Elem());
        }
        return new int64CodecжValDecoder(Ꮡ(new int64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint: {
        if (typeName != "uint"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<nuint>)nil).Elem());
        }
        if (strconv.IntSize == 32) {
            return new uint32CodecжValDecoder(Ꮡ(new uint32Codec()));
        }
        return new uint64CodecжValDecoder(Ꮡ(new uint64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint8: {
        if (typeName != "uint8"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<uint8>)nil).Elem());
        }
        return new uint8CodecжValDecoder(Ꮡ(new uint8Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint16: {
        if (typeName != "uint16"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<uint16>)nil).Elem());
        }
        return new uint16CodecжValDecoder(Ꮡ(new uint16Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint32: {
        if (typeName != "uint32"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<uint32>)nil).Elem());
        }
        return new uint32CodecжValDecoder(Ꮡ(new uint32Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uintptr: {
        if (typeName != "uintptr"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<uintptr>)nil).Elem());
        }
        if (ptrSize == 32) {
            return new uint32CodecжValDecoder(Ꮡ(new uint32Codec()));
        }
        return new uint64CodecжValDecoder(Ꮡ(new uint64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Uint64: {
        if (typeName != "uint64"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<uint64>)nil).Elem());
        }
        return new uint64CodecжValDecoder(Ꮡ(new uint64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        if (typeName != "float32"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<float32>)nil).Elem());
        }
        return new float32CodecжValDecoder(Ꮡ(new float32Codec()));
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        if (typeName != "float64"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<float64>)nil).Elem());
        }
        return new float64CodecжValDecoder(Ꮡ(new float64Codec()));
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        if (typeName != "bool"u8) {
            return decoderOfType(ctx, reflect2.TypeOfPtr((ж<bool>)nil).Elem());
        }
        return new boolCodecжValDecoder(Ꮡ(new boolCodec()));
    }}

    return default;
}

partial struct stringCodec {
}

internal static void Decode⁔(/*this*/ ref stringCodec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    (@unsafe.Pointer.To<@string>(ptr)).Value = iter.ReadString();
}

internal static void Encode⁔(/*this*/ ref stringCodec codec, @unsafe.Pointer ptr, ж<Stream> stream) {
    @string str = (@unsafe.Pointer.To<@string>(ptr)).Value;
    stream.WriteString(str);
}

internal static bool IsEmpty⁔(/*this*/ ref stringCodec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<@string>(ptr)).Value == ""u8;
}

partial struct int8Codec {
}

internal static void Decode⁔(/*this*/ ref int8Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<int8>(ptr)).Value = iter.ReadInt8();
    }
}

internal static void Encode⁔(/*this*/ ref int8Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteInt8((@unsafe.Pointer.To<int8>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref int8Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<int8>(ptr)).Value == 0;
}

partial struct int16Codec {
}

internal static void Decode⁔(/*this*/ ref int16Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<int16>(ptr)).Value = iter.ReadInt16();
    }
}

internal static void Encode⁔(/*this*/ ref int16Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteInt16((@unsafe.Pointer.To<int16>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref int16Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<int16>(ptr)).Value == 0;
}

partial struct int32Codec {
}

internal static void Decode⁔(/*this*/ ref int32Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<int32>(ptr)).Value = iter.ReadInt32();
    }
}

internal static void Encode⁔(/*this*/ ref int32Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteInt32((@unsafe.Pointer.To<int32>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref int32Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<int32>(ptr)).Value == 0;
}

partial struct int64Codec {
}

internal static void Decode⁔(/*this*/ ref int64Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<int64>(ptr)).Value = iter.ReadInt64();
    }
}

internal static void Encode⁔(/*this*/ ref int64Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteInt64((@unsafe.Pointer.To<int64>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref int64Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<int64>(ptr)).Value == 0;
}

partial struct uint8Codec {
}

internal static void Decode⁔(/*this*/ ref uint8Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<uint8>(ptr)).Value = iter.ReadUint8();
    }
}

internal static void Encode⁔(/*this*/ ref uint8Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteUint8((@unsafe.Pointer.To<uint8>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref uint8Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<uint8>(ptr)).Value == 0;
}

partial struct uint16Codec {
}

internal static void Decode⁔(/*this*/ ref uint16Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<uint16>(ptr)).Value = iter.ReadUint16();
    }
}

internal static void Encode⁔(/*this*/ ref uint16Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteUint16((@unsafe.Pointer.To<uint16>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref uint16Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<uint16>(ptr)).Value == 0;
}

partial struct uint32Codec {
}

internal static void Decode⁔(/*this*/ ref uint32Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<uint32>(ptr)).Value = iter.ReadUint32();
    }
}

internal static void Encode⁔(/*this*/ ref uint32Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteUint32((@unsafe.Pointer.To<uint32>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref uint32Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<uint32>(ptr)).Value == 0;
}

partial struct uint64Codec {
}

internal static void Decode⁔(/*this*/ ref uint64Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<uint64>(ptr)).Value = iter.ReadUint64();
    }
}

internal static void Encode⁔(/*this*/ ref uint64Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteUint64((@unsafe.Pointer.To<uint64>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref uint64Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<uint64>(ptr)).Value == 0;
}

partial struct float32Codec {
}

internal static void Decode⁔(/*this*/ ref float32Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<float32>(ptr)).Value = iter.ReadFloat32();
    }
}

internal static void Encode⁔(/*this*/ ref float32Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteFloat32((@unsafe.Pointer.To<float32>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref float32Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<float32>(ptr)).Value == 0F;
}

partial struct float64Codec {
}

internal static void Decode⁔(/*this*/ ref float64Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<float64>(ptr)).Value = iter.ReadFloat64();
    }
}

internal static void Encode⁔(/*this*/ ref float64Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteFloat64((@unsafe.Pointer.To<float64>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref float64Codec codec, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<float64>(ptr)).Value == 0D;
}

partial struct boolCodec {
}

internal static void Decode⁔(/*this*/ ref boolCodec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (!iter.ReadNil()) {
        (@unsafe.Pointer.To<bool>(ptr)).Value = iter.ReadBool();
    }
}

internal static void Encode⁔(/*this*/ ref boolCodec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteBool((@unsafe.Pointer.To<bool>(ptr)).Value);
}

internal static bool IsEmpty⁔(/*this*/ ref boolCodec codec, @unsafe.Pointer ptr) {
    return !((@unsafe.Pointer.To<bool>(ptr)).Value);
}

partial struct base64Codec {
    internal ж<reflect2.UnsafeSliceType> sliceType;
    internal ValDecoder sliceDecoder;
}

internal static void Decode⁔(/*this*/ ref base64Codec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (iter.ReadNil()) {
        codec.sliceType.UnsafeSetNil(ptr);
        return;
    }
    switch (iter.WhatIsNext()) {
    case var ᴛ when ᴛ == StringValue: {
        @string src = iter.ReadString();
        ref var dst = ref heap<slice<byte>>(out var Ꮡdst);
        (dst, var err) = base64.StdEncoding.DecodeString(src);
        if (err != nil) {
            iter.ReportError("decode base64", err.Error());
        } else {
            codec.sliceType.UnsafeSet(ptr, @unsafe.Pointer.FromPinnedBox(Ꮡdst));
        }
        break;
    }
    case var ᴛ when ᴛ == ArrayValue: {
        codec.sliceDecoder.Decode(ptr, Ꮡiter);
        break;
    }
    default: {
        iter.ReportError("base64Codec", "invalid input");
        break;
    }}

}

internal static void Encode⁔(/*this*/ ref base64Codec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if (codec.sliceType.UnsafeIsNil(ptr)) {
        stream.WriteNil();
        return;
    }
    var src = (@unsafe.Pointer.To<slice<byte>>(ptr)).ValueSlot;
    var encoding = base64.StdEncoding;
    stream.writeByte((byte)'"');
    if (len(src) != 0) {
        nint size = encoding.EncodedLen(len(src));
        var buf = new slice<byte>(size);
        encoding.Encode(buf, src);
        stream.buf = appendꓸꓸꓸ(stream.buf, buf);
    }
    stream.writeByte((byte)'"');
}

internal static bool IsEmpty⁔(/*this*/ ref base64Codec codec, @unsafe.Pointer ptr) {
    return len((@unsafe.Pointer.To<slice<byte>>(ptr)).ValueSlot) == 0;
}

} // end jsoniter_package
