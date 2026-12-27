namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct safeField {
    /*embed*/ public reflect_package.StructField StructField;
}

internal static uintptr Offset⁔(/*this*/ ref safeField field) {
    return field.StructField.Offset;
}

internal static @string Name⁔(/*this*/ ref safeField field) {
    return field.StructField.Name;
}

internal static @string PkgPath⁔(/*this*/ ref safeField field) {
    return field.StructField.PkgPath;
}

internal static Type Type⁔(/*this*/ ref safeField field) {
    throw panic("not implemented");
}

internal static reflect.StructTag Tag⁔(/*this*/ ref safeField field) {
    return field.StructField.Tag;
}

internal static slice<nint> Index⁔(/*this*/ ref safeField field) {
    return field.StructField.Index;
}

internal static bool Anonymous⁔(/*this*/ ref safeField field) {
    return field.StructField.Anonymous;
}

internal static void Set⁔(/*this*/ ref safeField field, any obj, any value) {
    var val = reflect.ValueOf(obj).Elem();
    val.FieldByIndex(field.Index()).Set(reflect.ValueOf(value).Elem());
}

internal static void UnsafeSet⁔(/*this*/ ref safeField field, @unsafe.Pointer obj, @unsafe.Pointer value) {
    throw panic("unsafe operation is not supported");
}

internal static any Get⁔(/*this*/ ref safeField field, any obj) {
    var val = reflect.ValueOf(obj).Elem().FieldByIndex(field.Index());
    var ptr = reflect.New(val.Type());
    ptr.Elem().Set(val);
    return ptr.Interface();
}

internal static @unsafe.Pointer UnsafeGet⁔(/*this*/ ref safeField field, @unsafe.Pointer obj) {
    throw panic("does not support unsafe operation");
}

} // end reflect2_package
