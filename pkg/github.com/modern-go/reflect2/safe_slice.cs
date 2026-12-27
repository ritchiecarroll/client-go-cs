namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct safeSliceType {
    /*embed*/ internal safeType safeType;
}

internal static void SetIndex⁔(/*this*/ ref safeSliceType type2, any obj, nint index, any value) {
    var val = reflect.ValueOf(obj).Elem();
    var elem = reflect.ValueOf(value).Elem();
    val.Index(index).Set(elem);
}

internal static void UnsafeSetIndex⁔(/*this*/ ref safeSliceType type2, @unsafe.Pointer obj, nint index, @unsafe.Pointer value) {
    throw panic("does not support unsafe operation");
}

internal static any GetIndex⁔(/*this*/ ref safeSliceType type2, any obj, nint index) {
    var val = reflect.ValueOf(obj).Elem();
    var elem = val.Index(index);
    var ptr = reflect.New(elem.Type());
    ptr.Elem().Set(elem);
    return ptr.Interface();
}

internal static @unsafe.Pointer UnsafeGetIndex⁔(/*this*/ ref safeSliceType type2, @unsafe.Pointer obj, nint index) {
    throw panic("does not support unsafe operation");
}

internal static any MakeSlice⁔(/*this*/ ref safeSliceType type2, nint length, nint cap) {
    var val = reflect.MakeSlice(type2.Type, length, cap);
    var ptr = reflect.New(val.Type());
    ptr.Elem().Set(val);
    return ptr.Interface();
}

internal static @unsafe.Pointer UnsafeMakeSlice⁔(/*this*/ ref safeSliceType type2, nint length, nint cap) {
    throw panic("does not support unsafe operation");
}

internal static void Grow⁔(/*this*/ ref safeSliceType type2, any obj, nint newLength) {
    nint oldCap = type2.Cap(obj);
    var oldSlice = reflect.ValueOf(obj).Elem();
    nint delta = newLength - oldCap;
    var deltaVals = new slice<reflect.Value>(delta, () => new(nil));
    var newSlice = reflect.Append(oldSlice, deltaVals.ꓸꓸꓸ);
    oldSlice.Set(newSlice);
}

internal static void UnsafeGrow⁔(/*this*/ ref safeSliceType type2, @unsafe.Pointer ptr, nint newLength) {
    throw panic("does not support unsafe operation");
}

internal static void Append⁔(/*this*/ ref safeSliceType type2, any obj, any elem) {
    var val = reflect.ValueOf(obj).Elem();
    var elemVal = reflect.ValueOf(elem).Elem();
    var newVal = reflect.Append(val, elemVal);
    val.Set(newVal);
}

internal static void UnsafeAppend⁔(/*this*/ ref safeSliceType type2, @unsafe.Pointer obj, @unsafe.Pointer elem) {
    throw panic("does not support unsafe operation");
}

internal static void SetNil⁔(/*this*/ ref safeSliceType type2, any obj) {
    var val = reflect.ValueOf(obj).Elem();
    val.Set(reflect.Zero(val.Type()));
}

internal static void UnsafeSetNil⁔(/*this*/ ref safeSliceType type2, @unsafe.Pointer ptr) {
    throw panic("does not support unsafe operation");
}

internal static nint LengthOf⁔(/*this*/ ref safeSliceType type2, any obj) {
    return reflect.ValueOf(obj).Elem().Len();
}

internal static nint UnsafeLengthOf⁔(/*this*/ ref safeSliceType type2, @unsafe.Pointer ptr) {
    throw panic("does not support unsafe operation");
}

internal static nint Cap⁔(/*this*/ ref safeSliceType type2, any obj) {
    return reflect.ValueOf(obj).Elem().Cap();
}

internal static nint UnsafeCap⁔(/*this*/ ref safeSliceType type2, @unsafe.Pointer ptr) {
    throw panic("does not support unsafe operation");
}

} // end reflect2_package
