namespace go.github.com.json_iterator.go;

partial class jsoniter_package {

partial struct trueAny {
    /*embed*/ internal baseAny baseAny;
}

internal static error LastError⁔(/*this*/ ref trueAny any) {
    return default;
}

internal static bool ToBool⁔(/*this*/ ref trueAny any) {
    return true;
}

internal static nint ToInt⁔(/*this*/ ref trueAny any) {
    return 1;
}

internal static int32 ToInt32⁔(/*this*/ ref trueAny any) {
    return 1;
}

internal static int64 ToInt64⁔(/*this*/ ref trueAny any) {
    return 1;
}

internal static nuint ToUint⁔(/*this*/ ref trueAny any) {
    return 1;
}

internal static uint32 ToUint32⁔(/*this*/ ref trueAny any) {
    return 1;
}

internal static uint64 ToUint64⁔(/*this*/ ref trueAny any) {
    return 1;
}

internal static float32 ToFloat32⁔(/*this*/ ref trueAny any) {
    return 1F;
}

internal static float64 ToFloat64⁔(/*this*/ ref trueAny any) {
    return 1D;
}

internal static @string ΔToString⁔(/*this*/ ref trueAny any) {
    return "true";
}

internal static void WriteTo⁔(/*this*/ ref trueAny any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteTrue();
}

internal static ж<Iterator> Parse⁔(/*this*/ ref trueAny any) {
    return default;
}

internal static any GetInterface⁔(/*this*/ ref trueAny any) {
    return true;
}

internal static ValueType ValueType⁔(/*this*/ ref trueAny any) {
    return BoolValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<trueAny> Ꮡany) {
    return new trueAnyжAny(Ꮡany);
}

partial struct falseAny {
    /*embed*/ internal baseAny baseAny;
}

internal static error LastError⁔(/*this*/ ref falseAny any) {
    return default;
}

internal static bool ToBool⁔(/*this*/ ref falseAny any) {
    return false;
}

internal static nint ToInt⁔(/*this*/ ref falseAny any) {
    return 0;
}

internal static int32 ToInt32⁔(/*this*/ ref falseAny any) {
    return 0;
}

internal static int64 ToInt64⁔(/*this*/ ref falseAny any) {
    return 0;
}

internal static nuint ToUint⁔(/*this*/ ref falseAny any) {
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ref falseAny any) {
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ref falseAny any) {
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ref falseAny any) {
    return 0F;
}

internal static float64 ToFloat64⁔(/*this*/ ref falseAny any) {
    return 0D;
}

internal static @string ΔToString⁔(/*this*/ ref falseAny any) {
    return "false";
}

internal static void WriteTo⁔(/*this*/ ref falseAny any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteFalse();
}

internal static ж<Iterator> Parse⁔(/*this*/ ref falseAny any) {
    return default;
}

internal static any GetInterface⁔(/*this*/ ref falseAny any) {
    return false;
}

internal static ValueType ValueType⁔(/*this*/ ref falseAny any) {
    return BoolValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<falseAny> Ꮡany) {
    return new falseAnyжAny(Ꮡany);
}

} // end jsoniter_package
