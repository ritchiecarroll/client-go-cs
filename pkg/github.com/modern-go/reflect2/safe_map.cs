namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct safeMapType {
    /*embed*/ internal safeType safeType;
}

internal static partial Type Key⁔(/*this*/ ref safeMapType type2) {
    var evalᴛ1 = type2.Type.Key();
    return type2.safeType.cfg.Type2(evalᴛ1);
}

internal static any MakeMap⁔(/*this*/ ref safeMapType type2, nint cap) {
    var ptr = reflect.New(type2.Type);
    ptr.Elem().Set(reflect.MakeMap(type2.Type));
    return ptr.Interface();
}

internal static @unsafe.Pointer UnsafeMakeMap⁔(/*this*/ ref safeMapType type2, nint cap) {
    throw panic("does not support unsafe operation");
}

internal static void SetIndex⁔(/*this*/ ref safeMapType type2, any obj, any key, any elem) {
    var keyVal = reflect.ValueOf(key);
    var elemVal = reflect.ValueOf(elem);
    var val = reflect.ValueOf(obj);
    val.Elem().SetMapIndex(keyVal.Elem(), elemVal.Elem());
}

internal static void UnsafeSetIndex⁔(/*this*/ ref safeMapType type2, @unsafe.Pointer obj, @unsafe.Pointer key, @unsafe.Pointer elem) {
    throw panic("does not support unsafe operation");
}

internal static partial (any, bool) TryGetIndex⁔(/*this*/ ref safeMapType type2, any obj, any key) {
    var keyVal = reflect.ValueOf(key);
    if (key == nil) {
        keyVal = reflect.New(type2.Type.Key()).Elem();
    }
    var val = reflect.ValueOf(obj).MapIndex(keyVal);
    if (!val.IsValid()) {
        return (default, false);
    }
    return (val.Interface(), true);
}

internal static partial any GetIndex⁔(/*this*/ ref safeMapType type2, any obj, any key) {
    var val = reflect.ValueOf(obj).Elem();
    var keyVal = reflect.ValueOf(key).Elem();
    var elemVal = val.MapIndex(keyVal);
    if (!elemVal.IsValid()) {
        var ptrΔ1 = reflect.New(reflect.PtrTo(val.Type().Elem()));
        return ptrΔ1.Elem().Interface();
    }
    var ptr = reflect.New(elemVal.Type());
    ptr.Elem().Set(elemVal);
    return ptr.Interface();
}

internal static @unsafe.Pointer UnsafeGetIndex⁔(/*this*/ ref safeMapType type2, @unsafe.Pointer obj, @unsafe.Pointer key) {
    throw panic("does not support unsafe operation");
}

internal static MapIterator Iterate⁔(/*this*/ ref safeMapType type2, any obj) {
    ref var m = ref heap<reflect.Value>(reflect.ValueOf(obj).Elem(), out var Ꮡm);
    return new safeMapIteratorжMapIterator(Ꮡ(new safeMapIterator(
        m: m,
        keys: m.MapKeys()
    )));
}

internal static MapIterator UnsafeIterate⁔(/*this*/ ref safeMapType type2, @unsafe.Pointer obj) {
    throw panic("does not support unsafe operation");
}

partial struct safeMapIterator {
    internal nint i;
    internal reflect.Value m;
    internal slice<reflect.Value> keys;
}

internal static bool HasNext⁔(/*this*/ ref safeMapIterator iter) {
    return iter.i != len(iter.keys);
}

internal static (any, any) Next⁔(/*this*/ ref safeMapIterator iter) {
    var key = iter.keys[iter.i];
    var elem = iter.m.MapIndex(key);
    iter.i += 1;
    var keyPtr = reflect.New(key.Type());
    keyPtr.Elem().Set(key);
    var elemPtr = reflect.New(elem.Type());
    elemPtr.Elem().Set(elem);
    return (keyPtr.Interface(), elemPtr.Interface());
}

internal static (@unsafe.Pointer, @unsafe.Pointer) UnsafeNext⁔(/*this*/ ref safeMapIterator iter) {
    throw panic("does not support unsafe operation");
}

} // end reflect2_package
