namespace go.github.com.json_iterator.go;

using json = global::go.encoding.json_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using strconv = strconv_package;
using @unsafe = unsafe_package;
using global::go.encoding;
using global::go.github.com.modern_go;

partial class jsoniter_package {

partial struct Number /*@string*/;

internal static @string String⁔(/*this*/ Number n) { return (@string)n; }

internal static (float64, error) Float64⁔(/*this*/ Number n) {
    return strconv.ParseFloat((@string)n, 64);
}

internal static (int64, error) Int64⁔(/*this*/ Number n) {
    return strconv.ParseInt((@string)n, 10, 64);
}

public static (@string, bool) CastJsonNumber(any val) {
    switch (val.type()) {
    case json.Number typedVal: {
        return ((@string)typedVal, true);
    }
    case Number typedVal: {
        return ((@string)typedVal, true);
    }}
    return ("", false);
}

internal static reflect2.Type jsonNumberType;
internal static void initᴛjsonNumberType() { jsonNumberType = reflect2.TypeOfPtr((ж<json.Number>)nil).Elem(); }
internal static reflect2.Type jsoniterNumberType;
internal static void initᴛjsoniterNumberType() { jsoniterNumberType = reflect2.TypeOfPtr((ж<Number>)nil).Elem(); }

internal static partial ValDecoder createDecoderOfJsonNumber(ref ctx ctx, reflect2.Type typ) {
    if (typ.AssignableTo(jsonNumberType)) {
        return new jsonNumberCodecжValDecoder(Ꮡ(new jsonNumberCodec()));
    }
    if (typ.AssignableTo(jsoniterNumberType)) {
        return new jsoniterNumberCodecжValDecoder(Ꮡ(new jsoniterNumberCodec()));
    }
    return default;
}

internal static partial ValEncoder createEncoderOfJsonNumber(ref ctx ctx, reflect2.Type typ) {
    if (typ.AssignableTo(jsonNumberType)) {
        return new jsonNumberCodecжValEncoder(Ꮡ(new jsonNumberCodec()));
    }
    if (typ.AssignableTo(jsoniterNumberType)) {
        return new jsoniterNumberCodecжValEncoder(Ꮡ(new jsoniterNumberCodec()));
    }
    return default;
}

partial struct jsonNumberCodec {
}

internal static void Decode⁔(/*this*/ ref jsonNumberCodec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    switch (iter.WhatIsNext()) {
    case var ᴛ when ᴛ == StringValue: {
        (@unsafe.Pointer.To<json.Number>(ptr)).Value = (json.Number)iter.ReadString();
        break;
    }
    case var ᴛ when ᴛ == NilValue: {
        iter.skipFourBytes((byte)'n', (byte)'u', (byte)'l', (byte)'l');
        (@unsafe.Pointer.To<json.Number>(ptr)).Value = ""u8;
        break;
    }
    default: {
        (@unsafe.Pointer.To<json.Number>(ptr)).Value = (json.Number)slice<byte>(iter.readNumberAsString());
        break;
    }}

}

internal static void Encode⁔(/*this*/ ref jsonNumberCodec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    json.Number number = (@unsafe.Pointer.To<json.Number>(ptr)).Value;
    if (len(number) == 0) {
        stream.writeByte((byte)'0');
    } else {
        stream.WriteRaw((@string)number);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref jsonNumberCodec codec, @unsafe.Pointer ptr) {
    return len((@unsafe.Pointer.To<json.Number>(ptr)).Value) == 0;
}

partial struct jsoniterNumberCodec {
}

internal static void Decode⁔(/*this*/ ref jsoniterNumberCodec codec, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    switch (iter.WhatIsNext()) {
    case var ᴛ when ᴛ == StringValue: {
        (@unsafe.Pointer.To<Number>(ptr)).Value = (Number)iter.ReadString();
        break;
    }
    case var ᴛ when ᴛ == NilValue: {
        iter.skipFourBytes((byte)'n', (byte)'u', (byte)'l', (byte)'l');
        (@unsafe.Pointer.To<Number>(ptr)).Value = ""u8;
        break;
    }
    default: {
        (@unsafe.Pointer.To<Number>(ptr)).Value = (Number)slice<byte>(iter.readNumberAsString());
        break;
    }}

}

internal static void Encode⁔(/*this*/ ref jsoniterNumberCodec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    Number number = (@unsafe.Pointer.To<Number>(ptr)).Value;
    if (len(number) == 0) {
        stream.writeByte((byte)'0');
    } else {
        stream.WriteRaw((@string)number);
    }
}

internal static bool IsEmpty⁔(/*this*/ ref jsoniterNumberCodec codec, @unsafe.Pointer ptr) {
    return len((@unsafe.Pointer.To<Number>(ptr)).Value) == 0;
}

} // end jsoniter_package
