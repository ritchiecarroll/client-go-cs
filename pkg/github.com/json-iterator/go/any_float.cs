namespace go.github.com.json_iterator.go;

using strconv = strconv_package;
using System.Runtime.InteropServices;

partial class jsoniter_package {

[StructLayout(LayoutKind.Explicit, Size = 8)] partial struct floatAny {
    [FieldOffset(0)] /*embed*/ internal readonly baseAny baseAny;
    [FieldOffset(0)] internal float64 val;
}

internal static ж<Iterator> Parse⁔(/*this*/ ref floatAny any) {
    return default;
}

internal static ValueType ValueType⁔(/*this*/ ref floatAny any) {
    return NumberValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<floatAny> Ꮡany) {
    return new floatAnyжAny(Ꮡany);
}

internal static error LastError⁔(/*this*/ ref floatAny any) {
    return default;
}

internal static bool ToBool⁔(/*this*/ ref floatAny any) {
    return any.ToFloat64() != 0D;
}

internal static nint ToInt⁔(/*this*/ ref floatAny any) {
    return trunc<nint>(any.val);
}

internal static int32 ToInt32⁔(/*this*/ ref floatAny any) {
    return trunc<int32>(any.val);
}

internal static int64 ToInt64⁔(/*this*/ ref floatAny any) {
    return trunc<int64>(any.val);
}

internal static nuint ToUint⁔(/*this*/ ref floatAny any) {
    if (any.val > 0D) {
        return trunc<nuint>(any.val);
    }
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ref floatAny any) {
    if (any.val > 0D) {
        return trunc<uint32>(any.val);
    }
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ref floatAny any) {
    if (any.val > 0D) {
        return trunc<uint64>(any.val);
    }
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ref floatAny any) {
    return (float32)any.val;
}

internal static float64 ToFloat64⁔(/*this*/ ref floatAny any) {
    return any.val;
}

internal static @string ΔToString⁔(/*this*/ ref floatAny any) {
    return strconv.FormatFloat(any.val, (byte)'E', -1, 64);
}

internal static void WriteTo⁔(/*this*/ ref floatAny any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteFloat64(any.val);
}

internal static any GetInterface⁔(/*this*/ ref floatAny any) {
    return any.val;
}

} // end jsoniter_package
