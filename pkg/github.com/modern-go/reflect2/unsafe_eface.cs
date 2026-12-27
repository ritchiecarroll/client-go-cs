namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct eface {
    internal @unsafe.Pointer rtype;
    internal @unsafe.Pointer data;
}

internal static ж<eface> unpackEFace(any objʗp) {
    ref var obj = ref heap(objʗp, out var Ꮡobj);

    return Ꮡobj.Reinterpret<any, eface>();
}

internal static any packEFace(@unsafe.Pointer rtype, @unsafe.Pointer data) {
    ref var i = ref heap<any>(out var Ꮡi);
    var e = Ꮡi.Reinterpret<any, eface>();
    e.rtype = rtype;
    global::go.golib.HeaderStore.Commit(e);
    e.data = data;
    global::go.golib.HeaderStore.Commit(e);
    return i;
}

partial struct UnsafeEFaceType {
    /*embed*/ internal unsafeType unsafeType;
}

internal static ж<UnsafeEFaceType> newUnsafeEFaceType(ж<frozenConfig> cfg, reflect.Type type1) {
    return Ꮡ(new UnsafeEFaceType(
        unsafeType: newUnsafeType(cfg, type1).Value
    ));
}

internal static bool IsNil⁔(/*this*/ ref UnsafeEFaceType type2, any obj) {
    if (obj == nil) {
        return true;
    }
    var objEFace = unpackEFace(obj);
    assertType("Type.IsNil argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIsNil(objEFace.data);
}

internal static bool UnsafeIsNil⁔(/*this*/ ref UnsafeEFaceType type2, @unsafe.Pointer ptr) {
    if (ptr == nil) {
        return true;
    }
    return unpackEFace((@unsafe.Pointer.To<any>(ptr)).ValueSlot).data == nil;
}

internal static any Indirect⁔(/*this*/ ref UnsafeEFaceType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Indirect argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIndirect(objEFace.data);
}

internal static any UnsafeIndirect⁔(/*this*/ ref UnsafeEFaceType type2, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<any>(ptr)).ValueSlot;
}

} // end reflect2_package
