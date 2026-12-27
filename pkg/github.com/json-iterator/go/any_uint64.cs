namespace go.github.com.json_iterator.go;

using strconv = strconv_package;
using System.Runtime.InteropServices;

partial class jsoniter_package {

[StructLayout(LayoutKind.Explicit, Size = 8)] partial struct uint64Any {
    [FieldOffset(0)] /*embed*/ internal readonly baseAny baseAny;
    [FieldOffset(0)] internal uint64 val;
}

internal static error LastError⁔(/*this*/ ref uint64Any any) {
    return default;
}

internal static ValueType ValueType⁔(/*this*/ ref uint64Any any) {
    return NumberValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<uint64Any> Ꮡany) {
    return new uint64AnyжAny(Ꮡany);
}

internal static bool ToBool⁔(/*this*/ ref uint64Any any) {
    return any.val != 0;
}

internal static nint ToInt⁔(/*this*/ ref uint64Any any) {
    return (nint)any.val;
}

internal static int32 ToInt32⁔(/*this*/ ref uint64Any any) {
    return (int32)any.val;
}

internal static int64 ToInt64⁔(/*this*/ ref uint64Any any) {
    return (int64)any.val;
}

internal static nuint ToUint⁔(/*this*/ ref uint64Any any) {
    return (nuint)any.val;
}

internal static uint32 ToUint32⁔(/*this*/ ref uint64Any any) {
    return (uint32)any.val;
}

internal static uint64 ToUint64⁔(/*this*/ ref uint64Any any) {
    return any.val;
}

internal static float32 ToFloat32⁔(/*this*/ ref uint64Any any) {
    return (float32)any.val;
}

internal static float64 ToFloat64⁔(/*this*/ ref uint64Any any) {
    return (float64)any.val;
}

internal static @string ΔToString⁔(/*this*/ ref uint64Any any) {
    return strconv.FormatUint(any.val, 10);
}

internal static void WriteTo⁔(/*this*/ ref uint64Any any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteUint64(any.val);
}

internal static ж<Iterator> Parse⁔(/*this*/ ref uint64Any any) {
    return default;
}

internal static any GetInterface⁔(/*this*/ ref uint64Any any) {
    return any.val;
}

} // end jsoniter_package
