namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct UnsafeMapType {
    /*embed*/ internal unsafeType unsafeType;
    internal @unsafe.Pointer pKeyRType;
    internal @unsafe.Pointer pElemRType;
}

internal static partial MapType newUnsafeMapType(ж<frozenConfig> cfg, reflect.Type type1) {
    var evalᴛ1 = newUnsafeType(cfg, type1);
    var evalᴛ2 = type1.Key();
    var evalᴛ3 = reflect.PtrTo(evalᴛ2);
    var evalᴛ4 = unpackEFace(evalᴛ3);
    var evalᴛ5 = type1.Elem();
    var evalᴛ6 = reflect.PtrTo(evalᴛ5);
    var evalᴛ7 = unpackEFace(evalᴛ6);
    return new UnsafeMapTypeжMapType(Ꮡ(new UnsafeMapType(
        unsafeType: evalᴛ1.Value,
        pKeyRType: evalᴛ4.data,
        pElemRType: evalᴛ7.data
    )));
}

internal static bool IsNil⁔(/*this*/ ref UnsafeMapType type2, any obj) {
    if (obj == nil) {
        return true;
    }
    var objEFace = unpackEFace(obj);
    assertType("Type.IsNil argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIsNil(objEFace.data);
}

internal static bool UnsafeIsNil⁔(/*this*/ ref UnsafeMapType type2, @unsafe.Pointer ptr) {
    if (ptr == nil) {
        return true;
    }
    return @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)) == nil;
}

internal static bool LikePtr⁔(/*this*/ ref UnsafeMapType type2) {
    return true;
}

internal static any Indirect⁔(/*this*/ ref UnsafeMapType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("MapType.Indirect argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIndirect(objEFace.data);
}

internal static any UnsafeIndirect⁔(/*this*/ ref UnsafeMapType type2, @unsafe.Pointer ptr) {
    return packEFace(type2.rtype, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)));
}

internal static partial Type Key⁔(/*this*/ ref UnsafeMapType type2) {
    var evalᴛ1 = type2.Type.Key();
    return type2.cfg.Type2(evalᴛ1);
}

internal static any MakeMap⁔(/*this*/ ref UnsafeMapType type2, nint cap) {
    var evalᴛ1 = type2.UnsafeMakeMap(cap);
    return packEFace(type2.ptrRType, evalᴛ1);
}

internal static @unsafe.Pointer UnsafeMakeMap⁔(/*this*/ ref UnsafeMapType type2, nint cap) {
    ref var m = ref heap<@unsafe.Pointer>(makeMapWithSize(type2.rtype, cap), out var Ꮡm);
    return @unsafe.Pointer.FromBox(Ꮡm);
}

internal static void SetIndex⁔(/*this*/ ref UnsafeMapType type2, any obj, any key, any elem) {
    var objEFace = unpackEFace(obj);
    assertType("MapType.SetIndex argument 1", type2.ptrRType, objEFace.rtype);
    var keyEFace = unpackEFace(key);
    assertType("MapType.SetIndex argument 2", type2.pKeyRType, keyEFace.rtype);
    var elemEFace = unpackEFace(elem);
    assertType("MapType.SetIndex argument 3", type2.pElemRType, elemEFace.rtype);
    type2.UnsafeSetIndex(objEFace.data, keyEFace.data, elemEFace.data);
}

internal static void UnsafeSetIndex⁔(/*this*/ ref UnsafeMapType type2, @unsafe.Pointer obj, @unsafe.Pointer key, @unsafe.Pointer elem) {
    mapassign(type2.rtype, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(obj)), key, elem);
}

internal static (any, bool) TryGetIndex⁔(/*this*/ ref UnsafeMapType type2, any obj, any key) {
    var objEFace = unpackEFace(obj);
    assertType("MapType.TryGetIndex argument 1", type2.ptrRType, objEFace.rtype);
    var keyEFace = unpackEFace(key);
    assertType("MapType.TryGetIndex argument 2", type2.pKeyRType, keyEFace.rtype);
    @unsafe.Pointer elemPtr = type2.UnsafeGetIndex(objEFace.data, keyEFace.data);
    if (elemPtr == nil) {
        return (default, false);
    }
    return (packEFace(type2.pElemRType, elemPtr), true);
}

internal static any GetIndex⁔(/*this*/ ref UnsafeMapType type2, any obj, any key) {
    var objEFace = unpackEFace(obj);
    assertType("MapType.GetIndex argument 1", type2.ptrRType, objEFace.rtype);
    var keyEFace = unpackEFace(key);
    assertType("MapType.GetIndex argument 2", type2.pKeyRType, keyEFace.rtype);
    @unsafe.Pointer elemPtr = type2.UnsafeGetIndex(objEFace.data, keyEFace.data);
    return packEFace(type2.pElemRType, elemPtr);
}

internal static @unsafe.Pointer UnsafeGetIndex⁔(/*this*/ ref UnsafeMapType type2, @unsafe.Pointer obj, @unsafe.Pointer key) {
    return mapaccess(type2.rtype, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(obj)), key);
}

internal static MapIterator Iterate⁔(/*this*/ ref UnsafeMapType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("MapType.Iterate argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIterate(objEFace.data);
}

partial struct UnsafeMapIterator {
    /*embed*/ internal ж<hiter> hiter;
    internal @unsafe.Pointer pKeyRType;
    internal @unsafe.Pointer pElemRType;
}

internal static bool HasNext⁔(/*this*/ ref UnsafeMapIterator iter) {
    return iter.key != nil;
}

internal static (any, any) Next⁔(/*this*/ ref UnsafeMapIterator iter) {
    var (key, elem) = iter.UnsafeNext();
    return (packEFace(iter.pKeyRType, key), packEFace(iter.pElemRType, elem));
}

internal static (@unsafe.Pointer, @unsafe.Pointer) UnsafeNext⁔(/*this*/ ref UnsafeMapIterator iter) {
    @unsafe.Pointer key = iter.key;
    @unsafe.Pointer elem = iter.value;
    mapiternext(iter.hiter);
    return (key, elem);
}

} // end reflect2_package
