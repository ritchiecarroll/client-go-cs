namespace go.github.com.json_iterator.go;

using json = global::go.encoding.json_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using @unsafe = unsafe_package;
using global::go.encoding;
using global::go.github.com.modern_go;

partial class jsoniter_package {

internal static reflect2.Type jsonRawMessageType;
internal static void initᴛjsonRawMessageType() { jsonRawMessageType = reflect2.TypeOfPtr((ж<json.RawMessage>)nil).Elem(); }
internal static reflect2.Type jsoniterRawMessageType;
internal static void initᴛjsoniterRawMessageType() { jsoniterRawMessageType = reflect2.TypeOfPtr((ж<RawMessage>)nil).Elem(); }

internal static ValEncoder createEncoderOfJsonRawMessage(ref ctx ctx, reflect2.Type typ) {
    if (AreEqual(typ, jsonRawMessageType)) {
        return new jsonRawMessageCodecжValEncoder(Ꮡ(new jsonRawMessageCodec()));
    }
    if (AreEqual(typ, jsoniterRawMessageType)) {
        return new jsoniterRawMessageCodecжValEncoder(Ꮡ(new jsoniterRawMessageCodec()));
    }
    return default;
}

internal static ValDecoder createDecoderOfJsonRawMessage(ref ctx ctx, reflect2.Type typ) {
    if (AreEqual(typ, jsonRawMessageType)) {
        return new jsonRawMessageCodecжValDecoder(Ꮡ(new jsonRawMessageCodec()));
    }
    if (AreEqual(typ, jsoniterRawMessageType)) {
        return new jsoniterRawMessageCodecжValDecoder(Ꮡ(new jsoniterRawMessageCodec()));
    }
    return default;
}

partial struct jsonRawMessageCodec {
}

internal static void Decode⁔(/*this*/ ref jsonRawMessageCodec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (iter.ReadNil()) {
        (@unsafe.Pointer.To<json.RawMessage>(ptr)).ValueSlot = default;
    } else {
        (@unsafe.Pointer.To<json.RawMessage>(ptr)).ValueSlot = Ꮡiter.SkipAndReturnBytes();
    }
}

internal static void Encode⁔(/*this*/ ref jsonRawMessageCodec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if ((@unsafe.Pointer.To<json.RawMessage>(ptr)).ValueSlot == nil) {
        stream.WriteNil();
    } else {
        stream.WriteRaw((@string)(slice<byte>)(@unsafe.Pointer.To<json.RawMessage>(ptr)).ValueSlot);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref jsonRawMessageCodec codec, @unsafe.Pointer ptr) {
    return len((@unsafe.Pointer.To<json.RawMessage>(ptr)).ValueSlot) == 0;
}

partial struct jsoniterRawMessageCodec {
}

internal static void Decode⁔(/*this*/ ref jsoniterRawMessageCodec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (iter.ReadNil()) {
        (@unsafe.Pointer.To<RawMessage>(ptr)).ValueSlot = default;
    } else {
        (@unsafe.Pointer.To<RawMessage>(ptr)).ValueSlot = Ꮡiter.SkipAndReturnBytes();
    }
}

internal static void Encode⁔(/*this*/ ref jsoniterRawMessageCodec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    if ((@unsafe.Pointer.To<RawMessage>(ptr)).ValueSlot == nil) {
        stream.WriteNil();
    } else {
        stream.WriteRaw((@string)(slice<byte>)(@unsafe.Pointer.To<RawMessage>(ptr)).ValueSlot);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref jsoniterRawMessageCodec codec, @unsafe.Pointer ptr) {
    return len((@unsafe.Pointer.To<RawMessage>(ptr)).ValueSlot) == 0;
}

} // end jsoniter_package
