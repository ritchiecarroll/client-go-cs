namespace go.github.com.json_iterator.go;

using strconv = strconv_package;
using System.Runtime.InteropServices;

partial class jsoniter_package {

[StructLayout(LayoutKind.Explicit, Size = 4)] partial struct uint32Any {
    [FieldOffset(0)] /*embed*/ internal readonly baseAny baseAny;
    [FieldOffset(0)] internal uint32 val;
}

internal static error LastError⁔(/*this*/ ref uint32Any any) {
    return default;
}

internal static ValueType ValueType⁔(/*this*/ ref uint32Any any) {
    return NumberValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<uint32Any> Ꮡany) {
    return new uint32AnyжAny(Ꮡany);
}

internal static bool ToBool⁔(/*this*/ ref uint32Any any) {
    return any.val != 0;
}

internal static nint ToInt⁔(/*this*/ ref uint32Any any) {
    return (nint)any.val;
}

internal static int32 ToInt32⁔(/*this*/ ref uint32Any any) {
    return (int32)any.val;
}

internal static int64 ToInt64⁔(/*this*/ ref uint32Any any) {
    return (int64)any.val;
}

internal static nuint ToUint⁔(/*this*/ ref uint32Any any) {
    return (nuint)any.val;
}

internal static uint32 ToUint32⁔(/*this*/ ref uint32Any any) {
    return any.val;
}

internal static uint64 ToUint64⁔(/*this*/ ref uint32Any any) {
    return (uint64)any.val;
}

internal static float32 ToFloat32⁔(/*this*/ ref uint32Any any) {
    return (float32)any.val;
}

internal static float64 ToFloat64⁔(/*this*/ ref uint32Any any) {
    return (float64)any.val;
}

internal static @string ΔToString⁔(/*this*/ ref uint32Any any) {
    return strconv.FormatInt((int64)any.val, 10);
}

internal static void WriteTo⁔(/*this*/ ref uint32Any any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.WriteUint32(any.val);
}

internal static ж<Iterator> Parse⁔(/*this*/ ref uint32Any any) {
    return default;
}

internal static any GetInterface⁔(/*this*/ ref uint32Any any) {
    return any.val;
}

} // end jsoniter_package
