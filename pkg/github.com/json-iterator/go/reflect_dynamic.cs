namespace go.github.com.json_iterator.go;

using reflect2 = global::go.github.com.modern_go.reflect2_package;
using reflect = reflect_package;
using @unsafe = unsafe_package;
using global::go.github.com.modern_go;

partial class jsoniter_package {

partial struct dynamicEncoder {
    internal reflect2.Type valType;
}

internal static partial void Encode⁔(/*this*/ ref dynamicEncoder encoder, @unsafe.Pointer ptr, ж<Stream> stream) {
    var obj = encoder.valType.UnsafeIndirect(ptr);
    stream.WriteVal(obj);
}

internal static partial bool IsEmpty⁔(/*this*/ ref dynamicEncoder encoder, @unsafe.Pointer ptr) {
    return encoder.valType.UnsafeIndirect(ptr) == nil;
}

partial struct efaceDecoder {
}

internal static partial void Decode⁔(/*this*/ ref efaceDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var pObj = @unsafe.Pointer.To<any>(ptr);
    var obj = pObj.ValueSlot;
    if (obj == nil) {
        pObj.ValueSlot = Ꮡiter.Read();
        return;
    }
    var typ = reflect2.TypeOf(obj);
    if (typ.Kind() != reflect.Ptr) {
        pObj.ValueSlot = Ꮡiter.Read();
        return;
    }
    var ptrType = typ._<ж<reflect2.UnsafePtrType>>();
    var ptrElemType = ptrType.Elem();
    if (iter.WhatIsNext() == NilValue) {
        if (ptrElemType.Kind() != reflect.Ptr) {
            iter.skipFourBytes((byte)'n', (byte)'u', (byte)'l', (byte)'l');
            pObj.ValueSlot = default;
            return;
        }
    }
    if (reflect2.IsNil(obj)) {
        var objΔ1 = ptrElemType.New();
        Ꮡiter.ReadVal(objΔ1);
        pObj.ValueSlot = objΔ1;
        return;
    }
    Ꮡiter.ReadVal(obj);
}

partial struct ifaceDecoder {
    internal ж<reflect2.UnsafeIFaceType> valType;
}

internal static void Decode⁔(/*this*/ ref ifaceDecoder decoder, @unsafe.Pointer ptr, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    if (iter.ReadNil()) {
        var evalᴛ1 = decoder.valType.UnsafeNew();
        decoder.valType.UnsafeSet(ptr, evalᴛ1);
        return;
    }
    var obj = decoder.valType.UnsafeIndirect(ptr);
    if (reflect2.IsNil(obj)) {
        iter.ReportError("decode non empty interface", "can not unmarshal into nil");
        return;
    }
    Ꮡiter.ReadVal(obj);
}

} // end jsoniter_package
