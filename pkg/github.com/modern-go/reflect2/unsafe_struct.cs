namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct UnsafeStructType {
    /*embed*/ internal unsafeType unsafeType;
    internal bool likePtr;
}

internal static ж<UnsafeStructType> newUnsafeStructType(ж<frozenConfig> cfg, reflect.Type type1) {
    var evalᴛ1 = newUnsafeType(cfg, type1);
    var evalᴛ2 = likePtrType(type1);
    return Ꮡ(new UnsafeStructType(
        unsafeType: evalᴛ1.Value,
        likePtr: evalᴛ2
    ));
}

internal static bool LikePtr⁔(/*this*/ ref UnsafeStructType type2) {
    return type2.likePtr;
}

internal static any Indirect⁔(/*this*/ ref UnsafeStructType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Indirect argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIndirect(objEFace.data);
}

internal static any UnsafeIndirect⁔(/*this*/ ref UnsafeStructType type2, @unsafe.Pointer ptr) {
    if (type2.likePtr) {
        return packEFace(type2.rtype, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(ptr)));
    }
    return packEFace(type2.rtype, ptr);
}

internal static partial StructField FieldByName⁔(/*this*/ ж<UnsafeStructType> Ꮡtype2, @string name) {
    ref var type2 = ref Ꮡtype2.DerefOrNull();

    var (structField, found) = type2.Type.FieldByName(name);
    if (!found) {
        return default;
    }
    return new UnsafeStructFieldжStructField(newUnsafeStructField(Ꮡtype2, structField));
}

internal static partial StructField Field⁔(/*this*/ ж<UnsafeStructType> Ꮡtype2, nint i) {
    ref var type2 = ref Ꮡtype2.DerefOrNull();

    return new UnsafeStructFieldжStructField(newUnsafeStructField(Ꮡtype2, type2.Type.Field(i)));
}

internal static partial StructField FieldByIndex⁔(/*this*/ ж<UnsafeStructType> Ꮡtype2, slice<nint> index) {
    ref var type2 = ref Ꮡtype2.DerefOrNull();

    return new UnsafeStructFieldжStructField(newUnsafeStructField(Ꮡtype2, type2.Type.FieldByIndex(index)));
}

internal static partial StructField FieldByNameFunc⁔(/*this*/ ж<UnsafeStructType> Ꮡtype2, Func<@string, bool> match) {
    ref var type2 = ref Ꮡtype2.DerefOrNull();

    var (structField, found) = type2.Type.FieldByNameFunc(match);
    if (!found) {
        throw panic("field match condition not found in " + type2.Type.String());
    }
    return new UnsafeStructFieldжStructField(newUnsafeStructField(Ꮡtype2, structField));
}

} // end reflect2_package
