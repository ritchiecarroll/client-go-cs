namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using ꓸꓸꓸany = variadic<any>;

partial class jsoniter_package {

partial struct invalidAny {
    /*embed*/ internal baseAny baseAny;
    internal error err;
}

internal static ж<invalidAny> newInvalidAny(slice<any> path) {
    return Ꮡ(new invalidAny(new baseAny(), fmt.Errorf("%v not found"u8, (any)(path))));
}

internal static error LastError⁔(/*this*/ ref invalidAny any) {
    return any.err;
}

internal static ValueType ValueType⁔(/*this*/ ref invalidAny any) {
    return InvalidValue;
}

internal static Any MustBeValid⁔(/*this*/ ref invalidAny any) {
    throw panic(any.err);
}

internal static bool ToBool⁔(/*this*/ ref invalidAny any) {
    return false;
}

internal static nint ToInt⁔(/*this*/ ref invalidAny any) {
    return 0;
}

internal static int32 ToInt32⁔(/*this*/ ref invalidAny any) {
    return 0;
}

internal static int64 ToInt64⁔(/*this*/ ref invalidAny any) {
    return 0;
}

internal static nuint ToUint⁔(/*this*/ ref invalidAny any) {
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ref invalidAny any) {
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ref invalidAny any) {
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ref invalidAny any) {
    return 0F;
}

internal static float64 ToFloat64⁔(/*this*/ ref invalidAny any) {
    return 0D;
}

internal static @string ΔToString⁔(/*this*/ ref invalidAny any) {
    return "";
}

internal static void WriteTo⁔(/*this*/ ref invalidAny any, ж<Stream> stream) {
}

internal static Any Get⁔(/*this*/ ref invalidAny any, params ꓸꓸꓸany pathʗp) {
    var path = pathʗp.slice();

    if (any.err == nil) {
        return new invalidAnyжAny(Ꮡ(new invalidAny(new baseAny(), fmt.Errorf("get %v from invalid"u8, (any)(path)))));
    }
    return new invalidAnyжAny(Ꮡ(new invalidAny(new baseAny(), fmt.Errorf("%v, get %v from invalid"u8, any.err, path))));
}

internal static ж<Iterator> Parse⁔(/*this*/ ref invalidAny any) {
    return default;
}

internal static any GetInterface⁔(/*this*/ ref invalidAny any) {
    return default;
}

} // end jsoniter_package
