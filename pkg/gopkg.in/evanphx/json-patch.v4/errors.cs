namespace go.gopkg.@in.evanphx.json_patch.v4;

using fmt = fmt_package;

partial class jsonpatch_package {

partial struct AccumulatedCopySizeError {
    internal int64 limit;
    internal int64 accumulated;
}

public static ж<AccumulatedCopySizeError> NewAccumulatedCopySizeError(int64 l, int64 a) {
    return Ꮡ(new AccumulatedCopySizeError(limit: l, accumulated: a));
}

internal static @string Error⁔(/*this*/ ref AccumulatedCopySizeError a) {
    return fmt.Sprintf("Unable to complete the copy, the accumulated size increase of copy is %d, exceeding the limit %d"u8, a.accumulated, a.limit);
}

partial struct ArraySizeError {
    internal nint limit;
    internal nint size;
}

public static ж<ArraySizeError> NewArraySizeError(nint l, nint s) {
    return Ꮡ(new ArraySizeError(limit: l, size: s));
}

internal static @string Error⁔(/*this*/ ref ArraySizeError a) {
    return fmt.Sprintf("Unable to create array of size %d, limit is %d"u8, a.size, a.limit);
}

} // end jsonpatch_package
