namespace go.github.com.json_iterator.go;

using reflect = reflect_package;
using @unsafe = unsafe_package;
using ꓸꓸꓸany = variadic<any>;

partial class jsoniter_package {

partial struct arrayLazyAny {
    /*embed*/ internal baseAny baseAny;
    internal ж<frozenConfig> cfg;
    internal slice<byte> buf;
    internal error err;
}

internal static ValueType ValueType⁔(/*this*/ ref arrayLazyAny any) {
    return ArrayValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    return new arrayLazyAnyжAny(Ꮡany);
}

internal static error LastError⁔(/*this*/ ref arrayLazyAny any) {
    return any.err;
}

internal static bool ToBool⁔(/*this*/ ж<arrayLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    return iter.ReadArray();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint ToInt⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1;
    }
    return 0;
}

internal static int32 ToInt32⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1;
    }
    return 0;
}

internal static int64 ToInt64⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1;
    }
    return 0;
}

internal static nuint ToUint⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1;
    }
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1;
    }
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1;
    }
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1F;
    }
    return 0F;
}

internal static float64 ToFloat64⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    if (Ꮡany.ToBool()) {
        return 1D;
    }
    return 0D;
}

internal static @string ΔToString⁔(/*this*/ ж<arrayLazyAny> Ꮡany) {
    return ~Ꮡany.Ꮡbuf.Reinterpret<slice<byte>, @string>();
}

internal static void ToVal⁔(/*this*/ ж<arrayLazyAny> Ꮡany, any val) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    iter.ReadVal(val);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static Any Get⁔(/*this*/ ж<arrayLazyAny> Ꮡany, params ꓸꓸꓸany pathʗp) { GoFrame ᒐ = default; try {
    var path = pathʗp.slice();
    ref var any = ref Ꮡany.DerefOrNull();

    if (len(path) == 0) {
        return new arrayLazyAnyжAny(Ꮡany);
    }
    switch (path[0].type()) {
    case nint firstPath: {
        var iter = any.cfg.BorrowIterator(any.buf);
        defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
        var valueBytes = locateArrayElement(iter, firstPath);
        if (valueBytes == nil) {
            return new invalidAnyжAny(newInvalidAny(path));
        }
        iter.ResetBytes(valueBytes);
        return locatePath(iter, path[1..]);
    }
    case int32 firstPath: {
        if ('*' == firstPath) {
            var iter = any.cfg.BorrowIterator(any.buf);
            defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
            ref var arr = ref heap<slice<Any>>(new slice<Any>(0), out var Ꮡarr);
            var pathʗ1 = path;
            iter.ReadArrayCB([GoFunc("(*arrayLazyAny).Get.func1")] (ж<Iterator> iterΔ1) => {
                var found = iterΔ1.readAny().Get(pathʗ1[1..].ꓸꓸꓸ);
                if (found.ValueType() != InvalidValue) {
                    Ꮡarr.ValueSlot = append(Ꮡarr.ValueSlot, found);
                }
                return true;
            });
            return new arrayAnyжAny(wrapArray(arr));
        }
        return new invalidAnyжAny(newInvalidAny(path));
    }
    default: {
        var firstPath = path[0];
        return new invalidAnyжAny(newInvalidAny(path));
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint Size⁔(/*this*/ ж<arrayLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    nint size = 0;
    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    iter.ReadArrayCB([GoFunc("(*arrayLazyAny).Size.func1")] (ж<Iterator> iterΔ1) => {
        size++;
        iterΔ1.Skip();
        return true;
    });
    return size;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial void WriteTo⁔(/*this*/ ref arrayLazyAny any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.Write(any.buf);
}

internal static any GetInterface⁔(/*this*/ ж<arrayLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    return iter.Read();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct arrayAny {
    /*embed*/ internal baseAny baseAny;
    internal reflect.Value val;
}

internal static ж<arrayAny> wrapArray(any val) {
    return Ꮡ(new arrayAny(new baseAny(), reflect.ValueOf(val)));
}

internal static ValueType ValueType⁔(/*this*/ ref arrayAny any) {
    return ArrayValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<arrayAny> Ꮡany) {
    return new arrayAnyжAny(Ꮡany);
}

internal static error LastError⁔(/*this*/ ref arrayAny any) {
    return default;
}

internal static bool ToBool⁔(/*this*/ ref arrayAny any) {
    return any.val.Len() != 0;
}

internal static nint ToInt⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0;
    }
    return 1;
}

internal static int32 ToInt32⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0;
    }
    return 1;
}

internal static int64 ToInt64⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0;
    }
    return 1;
}

internal static nuint ToUint⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0;
    }
    return 1;
}

internal static uint32 ToUint32⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0;
    }
    return 1;
}

internal static uint64 ToUint64⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0;
    }
    return 1;
}

internal static float32 ToFloat32⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0F;
    }
    return 1F;
}

internal static float64 ToFloat64⁔(/*this*/ ref arrayAny any) {
    if (any.val.Len() == 0) {
        return 0D;
    }
    return 1D;
}

internal static @string ΔToString⁔(/*this*/ ref arrayAny any) {
    var (str, _) = MarshalToString(any.val.Interface());
    return str;
}

internal static Any Get⁔(/*this*/ ж<arrayAny> Ꮡany, params ꓸꓸꓸany pathʗp) {
    var path = pathʗp.slice();
    ref var any = ref Ꮡany.DerefOrNull();

    if (len(path) == 0) {
        return new arrayAnyжAny(Ꮡany);
    }
    switch (path[0].type()) {
    case nint firstPath: {
        if (firstPath < 0 || firstPath >= any.val.Len()) {
            return new invalidAnyжAny(newInvalidAny(path));
        }
        return Wrap(any.val.Index(firstPath).Interface());
    }
    case int32 firstPath: {
        if ('*' == firstPath) {
            var mappedAll = new slice<Any>(0);
            for (nint i = 0; i < any.val.Len(); i++) {
                var mapped = Wrap(any.val.Index(i).Interface()).Get(path[1..].ꓸꓸꓸ);
                if (mapped.ValueType() != InvalidValue) {
                    mappedAll = append(mappedAll, mapped);
                }
            }
            return new arrayAnyжAny(wrapArray(mappedAll));
        }
        return new invalidAnyжAny(newInvalidAny(path));
    }
    default: {
        var firstPath = path[0];
        return new invalidAnyжAny(newInvalidAny(path));
    }}
}

internal static nint Size⁔(/*this*/ ref arrayAny any) {
    return any.val.Len();
}

internal static partial void WriteTo⁔(/*this*/ ref arrayAny any, ж<Stream> stream) {
    stream.WriteVal(any.val);
}

internal static any GetInterface⁔(/*this*/ ref arrayAny any) {
    return any.val.Interface();
}

} // end jsoniter_package
