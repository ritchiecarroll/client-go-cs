namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct unsafeType {
    /*embed*/ internal safeType safeType;
    internal @unsafe.Pointer rtype;
    internal @unsafe.Pointer ptrRType;
}

internal static ж<unsafeType> newUnsafeType(ж<frozenConfig> cfg, reflect.Type type1) {
    var evalᴛ1 = unpackEFace(type1);
    var evalᴛ2 = reflect.PtrTo(type1);
    var evalᴛ3 = unpackEFace(evalᴛ2);
    return Ꮡ(new unsafeType(
        safeType: new safeType(
            Type: type1,
            cfg: cfg
        ),
        rtype: evalᴛ1.data,
        ptrRType: evalᴛ3.data
    ));
}

internal static void Set⁔(/*this*/ ref unsafeType type2, any obj, any val) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Set argument 1", type2.ptrRType, objEFace.rtype);
    var valEFace = unpackEFace(val);
    assertType("Type.Set argument 2", type2.ptrRType, valEFace.rtype);
    type2.UnsafeSet(objEFace.data, valEFace.data);
}

internal static void UnsafeSet⁔(/*this*/ ref unsafeType type2, @unsafe.Pointer ptr, @unsafe.Pointer val) {
    typedmemmove(type2.rtype, ptr, val);
}

internal static bool IsNil⁔(/*this*/ ref unsafeType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("Type.IsNil argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIsNil(objEFace.data);
}

internal static bool UnsafeIsNil⁔(/*this*/ ref unsafeType type2, @unsafe.Pointer ptr) {
    return ptr == nil;
}

internal static @unsafe.Pointer UnsafeNew⁔(/*this*/ ref unsafeType type2) {
    return unsafe_New(type2.rtype);
}

internal static any New⁔(/*this*/ ref unsafeType type2) {
    var evalᴛ1 = type2.UnsafeNew();
    return packEFace(type2.ptrRType, evalᴛ1);
}

internal static any PackEFace⁔(/*this*/ ref unsafeType type2, @unsafe.Pointer ptr) {
    return packEFace(type2.ptrRType, ptr);
}

internal static uintptr RType⁔(/*this*/ ref unsafeType type2) {
    return (uintptr)type2.rtype;
}

internal static any Indirect⁔(/*this*/ ref unsafeType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Indirect argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIndirect(objEFace.data);
}

internal static any UnsafeIndirect⁔(/*this*/ ref unsafeType type2, @unsafe.Pointer obj) {
    return packEFace(type2.rtype, obj);
}

internal static bool LikePtr⁔(/*this*/ ref unsafeType type2) {
    return false;
}

internal static partial void assertType(@string where, @unsafe.Pointer expectRType, @unsafe.Pointer actualRType) {
    if (expectRType != actualRType) {
        ref var expectType = ref heap<reflect.Type>(reflect.TypeOf((nint)0), out var ᏑexpectType);
        var headerᴛ1 = ᏑexpectType.Reinterpret<reflect.Type, iface>();
        headerᴛ1.data = expectRType;
        global::go.golib.HeaderStore.Commit(headerᴛ1);
        ref var actualType = ref heap<reflect.Type>(reflect.TypeOf((nint)0), out var ᏑactualType);
        var headerᴛ2 = ᏑactualType.Reinterpret<reflect.Type, iface>();
        headerᴛ2.data = actualRType;
        global::go.golib.HeaderStore.Commit(headerᴛ2);
        throw panic(where + ": expect " + expectType.String() + ", actual " + actualType.String());
    }
}

} // end reflect2_package
