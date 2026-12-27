namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct UnsafePtrType {
    /*embed*/ internal unsafeType unsafeType;
}

internal static ж<UnsafePtrType> newUnsafePtrType(ж<frozenConfig> cfg, reflect.Type type1) {
    return Ꮡ(new UnsafePtrType(
        unsafeType: newUnsafeType(cfg, type1).Value
    ));
}

internal static bool IsNil⁔(/*this*/ ref UnsafePtrType type2, any obj) {
    if (obj == nil) {
        return true;
    }
    var objEFace = unpackEFace(obj);
    assertType("Type.IsNil argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIsNil(objEFace.data);
}

internal static bool UnsafeIsNil⁔(/*this*/ ref UnsafePtrType type2, @unsafe.Pointer ptr) {
    if (ptr == nil) {
        return true;
    }
    return @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)) == nil;
}

internal static bool LikePtr⁔(/*this*/ ref UnsafePtrType type2) {
    return true;
}

internal static any Indirect⁔(/*this*/ ref UnsafePtrType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Indirect argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIndirect(objEFace.data);
}

internal static any UnsafeIndirect⁔(/*this*/ ref UnsafePtrType type2, @unsafe.Pointer ptr) {
    return packEFace(type2.rtype, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)));
}

} // end reflect2_package
