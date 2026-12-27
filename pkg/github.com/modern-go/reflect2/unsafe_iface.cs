namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct iface {
    internal ж<itab> itab;
    internal @unsafe.Pointer data;
}

partial struct itab {
    internal @unsafe.Pointer ignore;
    internal @unsafe.Pointer rtype;
}

public static any IFaceToEFace(@unsafe.Pointer ptr) {
    var iface = @unsafe.Pointer.To<iface>(ptr);
    if (iface.itab == nil) {
        return default;
    }
    return packEFace(iface.itab.rtype, iface.data);
}

partial struct UnsafeIFaceType {
    /*embed*/ internal unsafeType unsafeType;
}

internal static ж<UnsafeIFaceType> newUnsafeIFaceType(ж<frozenConfig> cfg, reflect.Type type1) {
    return Ꮡ(new UnsafeIFaceType(
        unsafeType: newUnsafeType(cfg, type1).Value
    ));
}

internal static any Indirect⁔(/*this*/ ref UnsafeIFaceType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Indirect argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIndirect(objEFace.data);
}

internal static any UnsafeIndirect⁔(/*this*/ ref UnsafeIFaceType type2, @unsafe.Pointer ptr) {
    return IFaceToEFace(ptr);
}

internal static bool IsNil⁔(/*this*/ ref UnsafeIFaceType type2, any obj) {
    if (obj == nil) {
        return true;
    }
    var objEFace = unpackEFace(obj);
    assertType("Type.IsNil argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIsNil(objEFace.data);
}

internal static bool UnsafeIsNil⁔(/*this*/ ref UnsafeIFaceType type2, @unsafe.Pointer ptr) {
    if (ptr == nil) {
        return true;
    }
    var iface = @unsafe.Pointer.To<iface>(ptr);
    if (iface.itab == nil) {
        return true;
    }
    return false;
}

} // end reflect2_package
