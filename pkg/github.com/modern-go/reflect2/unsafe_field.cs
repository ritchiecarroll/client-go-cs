namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct UnsafeStructField {
    /*embed*/ public reflect_package.StructField StructField;
    internal ж<UnsafeStructType> structType;
    internal @unsafe.Pointer rtype;
    internal @unsafe.Pointer ptrRType;
}

internal static ж<UnsafeStructField> newUnsafeStructField(ж<UnsafeStructType> structType, reflect.StructField structField) {
    var evalᴛ1 = unpackEFace(structField.Type);
    var evalᴛ2 = reflect.PtrTo(structField.Type);
    var evalᴛ3 = unpackEFace(evalᴛ2);
    return Ꮡ(new UnsafeStructField(
        StructField: structField,
        rtype: evalᴛ1.data,
        ptrRType: evalᴛ3.data,
        structType: structType
    ));
}

internal static uintptr Offset⁔(/*this*/ ref UnsafeStructField field) {
    return field.StructField.Offset;
}

internal static @string Name⁔(/*this*/ ref UnsafeStructField field) {
    return field.StructField.Name;
}

internal static @string PkgPath⁔(/*this*/ ref UnsafeStructField field) {
    return field.StructField.PkgPath;
}

internal static Type Type⁔(/*this*/ ref UnsafeStructField field) {
    return field.structType.cfg.Type2(field.StructField.Type);
}

internal static reflect.StructTag Tag⁔(/*this*/ ref UnsafeStructField field) {
    return field.StructField.Tag;
}

internal static slice<nint> Index⁔(/*this*/ ref UnsafeStructField field) {
    return field.StructField.Index;
}

internal static bool Anonymous⁔(/*this*/ ref UnsafeStructField field) {
    return field.StructField.Anonymous;
}

internal static void Set⁔(/*this*/ ref UnsafeStructField field, any obj, any value) {
    var objEFace = unpackEFace(obj);
    assertType("StructField.SetIndex argument 1", field.structType.ptrRType, objEFace.rtype);
    var valueEFace = unpackEFace(value);
    assertType("StructField.SetIndex argument 2", field.ptrRType, valueEFace.rtype);
    field.UnsafeSet(objEFace.data, valueEFace.data);
}

internal static void UnsafeSet⁔(/*this*/ ref UnsafeStructField field, @unsafe.Pointer obj, @unsafe.Pointer value) {
    @unsafe.Pointer fieldPtr = add(obj, field.StructField.Offset, "same as non-reflect &v.field");
    typedmemmove(field.rtype, fieldPtr, value);
}

internal static any Get⁔(/*this*/ ref UnsafeStructField field, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("StructField.GetIndex argument 1", field.structType.ptrRType, objEFace.rtype);
    @unsafe.Pointer value = field.UnsafeGet(objEFace.data);
    return packEFace(field.ptrRType, value);
}

internal static @unsafe.Pointer UnsafeGet⁔(/*this*/ ref UnsafeStructField field, @unsafe.Pointer obj) {
    return add(obj, field.StructField.Offset, "same as non-reflect &v.field");
}

} // end reflect2_package
