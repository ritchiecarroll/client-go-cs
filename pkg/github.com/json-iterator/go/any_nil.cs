namespace go.github.com.json_iterator.go;

partial class jsoniter_package {

partial struct nilAny {
    /*embed*/ internal baseAny baseAny;
}

internal static error LastError⁔(/*this*/ ref nilAny any) {
    return default;
}

internal static ValueType ValueType⁔(/*this*/ ref nilAny any) {
    return NilValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<nilAny> Ꮡany) {
    return new nilAnyжAny(Ꮡany);
}

internal static bool ToBool⁔(/*this*/ ref nilAny any) {
    return false;
}

internal static nint ToInt⁔(/*this*/ ref nilAny any) {
    return 0;
}

internal static int32 ToInt32⁔(/*this*/ ref nilAny any) {
    return 0;
}

internal static int64 ToInt64⁔(/*this*/ ref nilAny any) {
    return 0;
}

internal static nuint ToUint⁔(/*this*/ ref nilAny any) {
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ref nilAny any) {
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ref nilAny any) {
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ref nilAny any) {
    return 0F;
}

internal static float64 ToFloat64⁔(/*this*/ ref nilAny any) {
    return 0D;
}

internal static @string ΔToString⁔(/*this*/ ref nilAny any) {
    return "";
}

internal static void WriteTo⁔(/*this*/ ref nilAny any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteNil();
}

internal static ж<Iterator> Parse⁔(/*this*/ ref nilAny any) {
    return default;
}

internal static any GetInterface⁔(/*this*/ ref nilAny any) {
    return default;
}

} // end jsoniter_package
