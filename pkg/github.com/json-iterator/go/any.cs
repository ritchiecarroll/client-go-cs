namespace go.github.com.json_iterator.go;

using errors = errors_package;
using fmt = fmt_package;
using reflect2 = global::go.github.com.modern_go.reflect2_package;
using io = io_package;
using reflect = reflect_package;
using strconv = strconv_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;
using ꓸꓸꓸany = variadic<any>;

partial class jsoniter_package {

partial interface Any {
    error LastError();
    ValueType ValueType();
    Any MustBeValid();
    bool ToBool();
    nint ToInt();
    int32 ToInt32();
    int64 ToInt64();
    nuint ToUint();
    uint32 ToUint32();
    uint64 ToUint64();
    float32 ToFloat32();
    float64 ToFloat64();
    @string ΔToString();
    void ToVal(any val);
    Any Get(params ꓸꓸꓸany pathʗp);
    nint Size();
    slice<@string> Keys();
    any GetInterface();
    void WriteTo(ж<Stream> stream);
}

partial struct baseAny {
}

internal static Any Get⁔(/*this*/ ref baseAny any, params ꓸꓸꓸany pathʗp) {
    var path = pathʗp.slice();

    return new invalidAnyжAny(Ꮡ(new invalidAny(new baseAny(), fmt.Errorf("GetIndex %v from simple value"u8, (any)(path)))));
}

internal static nint Size⁔(/*this*/ ref baseAny any) {
    return 0;
}

internal static slice<@string> Keys⁔(/*this*/ ref baseAny any) {
    return [];
}

internal static void ToVal⁔(/*this*/ ref baseAny any, any obj) {
    throw panic("not implemented");
}

public static Any WrapInt32(int32 val) {
    return new int32AnyжAny(Ꮡ(new int32Any(new baseAny(), val)));
}

public static Any WrapInt64(int64 val) {
    return new int64AnyжAny(Ꮡ(new int64Any(new baseAny(), val)));
}

public static Any WrapUint32(uint32 val) {
    return new uint32AnyжAny(Ꮡ(new uint32Any(new baseAny(), val)));
}

public static Any WrapUint64(uint64 val) {
    return new uint64AnyжAny(Ꮡ(new uint64Any(new baseAny(), val)));
}

public static Any WrapFloat64(float64 val) {
    return new floatAnyжAny(Ꮡ(new floatAny(new baseAny(), val)));
}

public static Any WrapString(@string val) {
    return new stringAnyжAny(Ꮡ(new stringAny(new baseAny(), val)));
}

public static Any Wrap(any val) {
    if (val == nil) {
        return new nilAnyжAny(Ꮡ(new nilAny()));
    }
    var (asAny, isAny) = val._<Any>(ᐧ);
    if (isAny) {
        return asAny;
    }
    var typ = reflect2.TypeOf(val);
    switch (typ.Kind()) {
    case var ᴛ when ᴛ == reflect.Slice: {
        return new arrayAnyжAny(wrapArray(val));
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return new objectAnyжAny(wrapStruct(val));
    }
    case var ᴛ when ᴛ == reflect.Map: {
        return new mapAnyжAny(wrapMap(val));
    }
    case var ᴛ when ᴛ == reflect.String: {
        return WrapString(val._<@string>());
    }
    case var ᴛ when ᴛ == reflect.Int: {
        if (strconv.IntSize == 32) {
            return WrapInt32((int32)(val._<nint>()));
        }
        return WrapInt64((int64)(val._<nint>()));
    }
    case var ᴛ when ᴛ == reflect.Int8: {
        return WrapInt32((int32)(val._<int8>()));
    }
    case var ᴛ when ᴛ == reflect.Int16: {
        return WrapInt32((int32)(val._<int16>()));
    }
    case var ᴛ when ᴛ == reflect.Int32: {
        return WrapInt32(val._<int32>());
    }
    case var ᴛ when ᴛ == reflect.Int64: {
        return WrapInt64(val._<int64>());
    }
    case var ᴛ when ᴛ == reflect.Uint: {
        if (strconv.IntSize == 32) {
            return WrapUint32((uint32)(val._<nuint>()));
        }
        return WrapUint64((uint64)(val._<nuint>()));
    }
    case var ᴛ when ᴛ == reflect.Uintptr: {
        if (ptrSize == 32) {
            return WrapUint32((uint32)(val._<uintptr>()));
        }
        return WrapUint64((uint64)(val._<uintptr>()));
    }
    case var ᴛ when ᴛ == reflect.Uint8: {
        return WrapUint32((uint32)(val._<uint8>()));
    }
    case var ᴛ when ᴛ == reflect.Uint16: {
        return WrapUint32((uint32)(val._<uint16>()));
    }
    case var ᴛ when ᴛ == reflect.Uint32: {
        return WrapUint32((uint32)(val._<uint32>()));
    }
    case var ᴛ when ᴛ == reflect.Uint64: {
        return WrapUint64(val._<uint64>());
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        return WrapFloat64((float64)(val._<float32>()));
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        return WrapFloat64(val._<float64>());
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        if (val._<bool>() == true) {
            return new trueAnyжAny(Ꮡ(new trueAny()));
        }
        return new falseAnyжAny(Ꮡ(new falseAny()));
    }}

    return new invalidAnyжAny(Ꮡ(new invalidAny(new baseAny(), fmt.Errorf("unsupported type: %v"u8, typ))));
}

internal static Any ReadAny⁔(/*this*/ ж<Iterator> Ꮡiter) {
    return Ꮡiter.readAny();
}

internal static Any readAny⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    switch (c) {
    case (byte)'"': {
        iter.unreadByte();
        return new stringAnyжAny(Ꮡ(new stringAny(new baseAny(), iter.ReadString())));
    }
    case (byte)'n': {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return new nilAnyжAny(Ꮡ(new nilAny()));
    }
    case (byte)'t': {
        iter.skipThreeBytes((byte)'r', (byte)'u', (byte)'e');
        return new trueAnyжAny(Ꮡ(new trueAny()));
    }
    case (byte)'f': {
        iter.skipFourBytes((byte)'a', (byte)'l', (byte)'s', (byte)'e');
        return new falseAnyжAny(Ꮡ(new falseAny()));
    }
    case (byte)'{': {
        return Ꮡiter.readObjectAny();
    }
    case (byte)'[': {
        return Ꮡiter.readArrayAny();
    }
    case (byte)'-': {
        return iter.readNumberAny(false);
    }
    case 0: {
        return new invalidAnyжAny(Ꮡ(new invalidAny(new baseAny(), errors.New("input is empty"))));
    }
    default: {
        return iter.readNumberAny(true);
    }}

}

internal static Any readNumberAny⁔(/*this*/ ref Iterator iter, bool positive) {
    iter.startCapture(iter.head - 1);
    iter.skipNumber();
    var lazyBuf = iter.stopCapture();
    return new numberLazyAnyжAny(Ꮡ(new numberLazyAny(new baseAny(), iter.cfg, lazyBuf, default)));
}

internal static Any readObjectAny⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.startCapture(iter.head - 1);
    Ꮡiter.skipObject();
    var lazyBuf = iter.stopCapture();
    return new objectLazyAnyжAny(Ꮡ(new objectLazyAny(new baseAny(), iter.cfg, lazyBuf, default)));
}

internal static Any readArrayAny⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.startCapture(iter.head - 1);
    Ꮡiter.skipArray();
    var lazyBuf = iter.stopCapture();
    return new arrayLazyAnyжAny(Ꮡ(new arrayLazyAny(new baseAny(), iter.cfg, lazyBuf, default)));
}

internal static slice<byte> locateObjectField(ж<Iterator> iter, @string target) {
    ref var found = ref heap<slice<byte>>(out var Ꮡfound);
    iter.ReadObjectCB([GoFunc("locateObjectField.func1")] (ж<Iterator> iterΔ1, @string field) => {
        if (field == target) {
            Ꮡfound.ValueSlot = iterΔ1.SkipAndReturnBytes();
            return false;
        }
        iterΔ1.Skip();
        return true;
    });
    return found;
}

internal static slice<byte> locateArrayElement(ж<Iterator> iter, nint target) {
    ref var found = ref heap<slice<byte>>(out var Ꮡfound);
    nint n = 0;
    iter.ReadArrayCB([GoFunc("locateArrayElement.func1")] (ж<Iterator> iterΔ1) => {
        if (n == target) {
            Ꮡfound.ValueSlot = iterΔ1.SkipAndReturnBytes();
            return false;
        }
        iterΔ1.Skip();
        n++;
        return true;
    });
    return found;
}

internal static Any locatePath(ж<Iterator> Ꮡiter, slice<any> path) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    foreach (var (i, pathKeyObj) in range(path)) {
        switch (pathKeyObj.type()) {
        case @string pathKey: {
            var valueBytes = locateObjectField(Ꮡiter, pathKey);
            if (valueBytes == nil) {
                return new invalidAnyжAny(newInvalidAny(path.slice(i)));
            }
            Ꮡiter.ResetBytes(valueBytes);
            break;
        }
        case nint pathKey: {
            var valueBytes = locateArrayElement(Ꮡiter, pathKey);
            if (valueBytes == nil) {
                return new invalidAnyжAny(newInvalidAny(path.slice(i)));
            }
            Ꮡiter.ResetBytes(valueBytes);
            break;
        }
        case int32 pathKey: {
            if ('*' == pathKey) {
                return Ꮡiter.readAny().Get(path.slice(i).ꓸꓸꓸ);
            }
            return new invalidAnyжAny(newInvalidAny(path.slice(i)));
        }
        default: {
            var pathKey = pathKeyObj;
            return new invalidAnyжAny(newInvalidAny(path.slice(i)));
        }}
    }
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return new invalidAnyжAny(Ꮡ(new invalidAny(new baseAny(), iter.Error)));
    }
    return Ꮡiter.readAny();
}

internal static reflect2.Type anyType = reflect2.TypeOfPtr((ж<Any>)nil).Elem();

internal static partial ValDecoder createDecoderOfAny(ref ctx ctx, reflect2.Type typ) {
    if (AreEqual(typ, anyType)) {
        return new directAnyCodecжValDecoder(Ꮡ(new directAnyCodec()));
    }
    if (typ.Implements(anyType)) {
        return new anyCodecжValDecoder(Ꮡ(new anyCodec(
            valType: typ
        )));
    }
    return default;
}

internal static partial ValEncoder createEncoderOfAny(ref ctx ctx, reflect2.Type typ) {
    if (AreEqual(typ, anyType)) {
        return new directAnyCodecжValEncoder(Ꮡ(new directAnyCodec()));
    }
    if (typ.Implements(anyType)) {
        return new anyCodecжValEncoder(Ꮡ(new anyCodec(
            valType: typ
        )));
    }
    return default;
}

partial struct anyCodec {
    internal reflect2.Type valType;
}

internal static void Decode⁔(/*this*/ ref anyCodec codec, @unsafe.Pointer ptr, ж<Iterator> iter) {
    throw panic("not implemented");
}

internal static partial void Encode⁔(/*this*/ ref anyCodec codec, @unsafe.Pointer ptr, ж<Stream> stream) {
    var obj = codec.valType.UnsafeIndirect(ptr);
    var any = obj._<Any>();
    any.WriteTo(stream);
}

internal static partial bool IsEmpty⁔(/*this*/ ref anyCodec codec, @unsafe.Pointer ptr) {
    var obj = codec.valType.UnsafeIndirect(ptr);
    var any = obj._<Any>();
    return any.Size() == 0;
}

partial struct directAnyCodec {
}

internal static void Decode⁔(/*this*/ ref directAnyCodec codec, @unsafe.Pointer ptr, ж<Iterator> iter) {
    (@unsafe.Pointer.To<Any>(ptr)).ValueSlot = iter.readAny();
}

internal static partial void Encode⁔(/*this*/ ref directAnyCodec codec, @unsafe.Pointer ptr, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    var any = ~@unsafe.Pointer.To<Any>(ptr);
    if (any == nil) {
        stream.WriteNil();
        return;
    }
    any.WriteTo(Ꮡstream);
}

internal static partial bool IsEmpty⁔(/*this*/ ref directAnyCodec codec, @unsafe.Pointer ptr) {
    var any = ~@unsafe.Pointer.To<Any>(ptr);
    return any.Size() == 0;
}

} // end jsoniter_package
