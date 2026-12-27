namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct UnsafeArrayType {
    /*embed*/ internal unsafeType unsafeType;
    internal @unsafe.Pointer elemRType;
    internal @unsafe.Pointer pElemRType;
    internal uintptr elemSize;
    internal bool likePtr;
}

internal static partial ж<UnsafeArrayType> newUnsafeArrayType(ж<frozenConfig> cfg, reflect.Type type1) {
    var evalᴛ1 = newUnsafeType(cfg, type1);
    var evalᴛ2 = type1.Elem();
    var evalᴛ3 = unpackEFace(evalᴛ2);
    var evalᴛ4 = type1.Elem();
    var evalᴛ5 = reflect.PtrTo(evalᴛ4);
    var evalᴛ6 = unpackEFace(evalᴛ5);
    var evalᴛ7 = type1.Elem();
    var evalᴛ8 = evalᴛ7.Size();
    var evalᴛ9 = likePtrType(type1);
    return Ꮡ(new UnsafeArrayType(
        unsafeType: evalᴛ1.Value,
        elemRType: evalᴛ3.data,
        pElemRType: evalᴛ6.data,
        elemSize: evalᴛ8,
        likePtr: evalᴛ9
    ));
}

internal static bool LikePtr⁔(/*this*/ ref UnsafeArrayType type2) {
    return type2.likePtr;
}

internal static any Indirect⁔(/*this*/ ref UnsafeArrayType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Indirect argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIndirect(objEFace.data);
}

internal static any UnsafeIndirect⁔(/*this*/ ref UnsafeArrayType type2, @unsafe.Pointer ptr) {
    if (type2.likePtr) {
        return packEFace(type2.rtype, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)));
    }
    return packEFace(type2.rtype, ptr);
}

internal static void SetIndex⁔(/*this*/ ref UnsafeArrayType type2, any obj, nint index, any elem) {
    var objEFace = unpackEFace(obj);
    assertType("ArrayType.SetIndex argument 1", type2.ptrRType, objEFace.rtype);
    var elemEFace = unpackEFace(elem);
    assertType("ArrayType.SetIndex argument 3", type2.pElemRType, elemEFace.rtype);
    type2.UnsafeSetIndex(objEFace.data, index, elemEFace.data);
}

internal static void UnsafeSetIndex⁔(/*this*/ ref UnsafeArrayType type2, @unsafe.Pointer obj, nint index, @unsafe.Pointer elem) {
    @unsafe.Pointer elemPtr = arrayAt(obj, index, type2.elemSize, "i < s.Len");
    typedmemmove(type2.elemRType, elemPtr, elem);
}

internal static any GetIndex⁔(/*this*/ ref UnsafeArrayType type2, any obj, nint index) {
    var objEFace = unpackEFace(obj);
    assertType("ArrayType.GetIndex argument 1", type2.ptrRType, objEFace.rtype);
    @unsafe.Pointer elemPtr = type2.UnsafeGetIndex(objEFace.data, index);
    return packEFace(type2.pElemRType, elemPtr);
}

internal static @unsafe.Pointer UnsafeGetIndex⁔(/*this*/ ref UnsafeArrayType type2, @unsafe.Pointer obj, nint index) {
    return arrayAt(obj, index, type2.elemSize, "i < s.Len");
}

} // end reflect2_package
