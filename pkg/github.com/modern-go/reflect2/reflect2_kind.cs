namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

public static Type DefaultTypeOfKind(reflect.Kind kind) {
    return kindTypes[kind];
}

internal static map<reflect.Kind, Type> kindTypes;
internal static void initᴛkindTypes() { kindTypes = new map<reflect.Kind, Type>{[reflect.Bool] = TypeOf(true), [reflect.Uint8] = TypeOf((uint8)0), [reflect.Int8] = TypeOf((int8)0), [reflect.Uint16] = TypeOf((uint16)0), [reflect.Int16] = TypeOf((int16)0), [reflect.Uint32] = TypeOf((uint32)0), [reflect.Int32] = TypeOf((int32)0), [reflect.Uint64] = TypeOf((uint64)0), [reflect.Int64] = TypeOf((int64)0), [reflect.Uint] = TypeOf((nuint)0), [reflect.Int] = TypeOf((nint)0), [reflect.Float32] = TypeOf((float32)0F), [reflect.Float64] = TypeOf((float64)0D), [reflect.Uintptr] = TypeOf((uintptr)0), [reflect.String] = TypeOf(""), [reflect.UnsafePointer] = TypeOf(@unsafe.Pointer.OrTypedNil((@unsafe.Pointer)default))
}; }

} // end reflect2_package
