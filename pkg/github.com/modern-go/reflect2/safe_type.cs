namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct safeType {
    public reflect.Type Type;
    internal ж<frozenConfig> cfg;
}

internal static Type _ᴛ1ʗ = new safeTypeжType(Ꮡ(new safeType()));

internal static any New⁔(/*this*/ ref safeType type2) {
    return reflect.New(type2.Type).Interface();
}

internal static @unsafe.Pointer UnsafeNew⁔(/*this*/ ref safeType type2) {
    throw panic("does not support unsafe operation");
}

internal static partial reflect.Kind Kind⁔(/*this*/ ref safeType type2) {
    return type2.Type.Kind();
}

internal static partial nint Len⁔(/*this*/ ref safeType type2) {
    return type2.Type.Len();
}

internal static partial nint NumField⁔(/*this*/ ref safeType type2) {
    return type2.Type.NumField();
}

internal static partial @string String⁔(/*this*/ ref safeType type2) {
    return type2.Type.String();
}

internal static partial Type Elem⁔(/*this*/ ref safeType type2) {
    var evalᴛ1 = type2.Type.Elem();
    return type2.cfg.Type2(evalᴛ1);
}

internal static reflect.Type Type1⁔(/*this*/ ref safeType type2) {
    return type2.Type;
}

internal static any PackEFace⁔(/*this*/ ref safeType type2, @unsafe.Pointer ptr) {
    throw panic("does not support unsafe operation");
}

internal static partial bool Implements⁔(/*this*/ ref safeType type2, Type thatType) {
    var evalᴛ1 = thatType.Type1();
    return type2.Type.Implements(evalᴛ1);
}

internal static uintptr RType⁔(/*this*/ ref safeType type2) {
    throw panic("does not support unsafe operation");
}

internal static any Indirect⁔(/*this*/ ref safeType type2, any obj) {
    return reflect.Indirect(reflect.ValueOf(obj)).Interface();
}

internal static any UnsafeIndirect⁔(/*this*/ ref safeType type2, @unsafe.Pointer ptr) {
    throw panic("does not support unsafe operation");
}

internal static bool LikePtr⁔(/*this*/ ref safeType type2) {
    throw panic("does not support unsafe operation");
}

internal static bool IsNullable⁔(/*this*/ ref safeType type2) {
    return IsNullable(type2.Kind());
}

internal static bool IsNil⁔(/*this*/ ref safeType type2, any obj) {
    if (obj == nil) {
        return true;
    }
    return reflect.ValueOf(obj).Elem().IsNil();
}

internal static bool UnsafeIsNil⁔(/*this*/ ref safeType type2, @unsafe.Pointer ptr) {
    throw panic("does not support unsafe operation");
}

internal static void Set⁔(/*this*/ ref safeType type2, any obj, any val) {
    reflect.ValueOf(obj).Elem().Set(reflect.ValueOf(val).Elem());
}

internal static void UnsafeSet⁔(/*this*/ ref safeType type2, @unsafe.Pointer ptr, @unsafe.Pointer val) {
    throw panic("does not support unsafe operation");
}

internal static partial bool AssignableTo⁔(/*this*/ ref safeType type2, Type anotherType) {
    return type2.Type1().AssignableTo(anotherType.Type1());
}

} // end reflect2_package
