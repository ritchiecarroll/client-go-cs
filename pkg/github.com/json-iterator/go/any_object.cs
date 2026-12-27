namespace go.github.com.json_iterator.go;

using reflect = reflect_package;
using @unsafe = unsafe_package;
using ꓸꓸꓸany = variadic<any>;

partial class jsoniter_package {

partial struct objectLazyAny {
    /*embed*/ internal baseAny baseAny;
    internal ж<frozenConfig> cfg;
    internal slice<byte> buf;
    internal error err;
}

internal static ValueType ValueType⁔(/*this*/ ref objectLazyAny any) {
    return ObjectValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<objectLazyAny> Ꮡany) {
    return new objectLazyAnyжAny(Ꮡany);
}

internal static error LastError⁔(/*this*/ ref objectLazyAny any) {
    return any.err;
}

internal static bool ToBool⁔(/*this*/ ref objectLazyAny any) {
    return true;
}

internal static nint ToInt⁔(/*this*/ ref objectLazyAny any) {
    return 0;
}

internal static int32 ToInt32⁔(/*this*/ ref objectLazyAny any) {
    return 0;
}

internal static int64 ToInt64⁔(/*this*/ ref objectLazyAny any) {
    return 0;
}

internal static nuint ToUint⁔(/*this*/ ref objectLazyAny any) {
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ref objectLazyAny any) {
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ref objectLazyAny any) {
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ref objectLazyAny any) {
    return 0F;
}

internal static float64 ToFloat64⁔(/*this*/ ref objectLazyAny any) {
    return 0D;
}

internal static @string ΔToString⁔(/*this*/ ж<objectLazyAny> Ꮡany) {
    return ~Ꮡany.Ꮡbuf.Reinterpret<slice<byte>, @string>();
}

internal static void ToVal⁔(/*this*/ ж<objectLazyAny> Ꮡany, any obj) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    iter.ReadVal(obj);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static Any Get⁔(/*this*/ ж<objectLazyAny> Ꮡany, params ꓸꓸꓸany pathʗp) { GoFrame ᒐ = default; try {
    var path = pathʗp.slice();
    ref var any = ref Ꮡany.DerefOrNull();

    if (len(path) == 0) {
        return new objectLazyAnyжAny(Ꮡany);
    }
    switch (path[0].type()) {
    case @string firstPath: {
        var iter = any.cfg.BorrowIterator(any.buf);
        defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
        var valueBytes = locateObjectField(iter, firstPath);
        if (valueBytes == nil) {
            return new invalidAnyжAny(newInvalidAny(path));
        }
        iter.ResetBytes(valueBytes);
        return locatePath(iter, path[1..]);
    }
    case int32 firstPath: {
        if ('*' == firstPath) {
            var mappedAll = new map<@string, Any>{};
            var iter = any.cfg.BorrowIterator(any.buf);
            defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
            var mappedAllʗ1 = mappedAll;
            var pathʗ1 = path;
            iter.ReadMapCB([GoFunc("(*objectLazyAny).Get.func1")] (ж<Iterator> iterΔ1, @string field) => {
                var mapped = locatePath(iterΔ1, pathʗ1[1..]);
                if (mapped.ValueType() != InvalidValue) {
                    mappedAllʗ1[field] = mapped;
                }
                return true;
            });
            return new mapAnyжAny(wrapMap(mappedAll));
        }
        return new invalidAnyжAny(newInvalidAny(path));
    }
    default: {
        var firstPath = path[0];
        return new invalidAnyжAny(newInvalidAny(path));
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<@string> Keys⁔(/*this*/ ж<objectLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    ref var keys = ref heap<slice<@string>>(slice<@string>([]), out var Ꮡkeys);
    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    iter.ReadMapCB([GoFunc("(*objectLazyAny).Keys.func1")] (ж<Iterator> iterΔ1, @string field) => {
        iterΔ1.Skip();
        Ꮡkeys.ValueSlot = append(Ꮡkeys.ValueSlot, field);
        return true;
    });
    return keys;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint Size⁔(/*this*/ ж<objectLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    nint size = 0;
    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    iter.ReadObjectCB([GoFunc("(*objectLazyAny).Size.func1")] (ж<Iterator> iterΔ1, @string field) => {
        iterΔ1.Skip();
        size++;
        return true;
    });
    return size;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial void WriteTo⁔(/*this*/ ref objectLazyAny any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.Write(any.buf);
}

internal static any GetInterface⁔(/*this*/ ж<objectLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    return iter.Read();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct objectAny {
    /*embed*/ internal baseAny baseAny;
    internal error err;
    internal reflect.Value val;
}

internal static ж<objectAny> wrapStruct(any val) {
    return Ꮡ(new objectAny(new baseAny(), default, reflect.ValueOf(val)));
}

internal static ValueType ValueType⁔(/*this*/ ref objectAny any) {
    return ObjectValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<objectAny> Ꮡany) {
    return new objectAnyжAny(Ꮡany);
}

internal static ж<Iterator> Parse⁔(/*this*/ ref objectAny any) {
    return default;
}

internal static error LastError⁔(/*this*/ ref objectAny any) {
    return any.err;
}

internal static bool ToBool⁔(/*this*/ ref objectAny any) {
    return any.val.NumField() != 0;
}

internal static nint ToInt⁔(/*this*/ ref objectAny any) {
    return 0;
}

internal static int32 ToInt32⁔(/*this*/ ref objectAny any) {
    return 0;
}

internal static int64 ToInt64⁔(/*this*/ ref objectAny any) {
    return 0;
}

internal static nuint ToUint⁔(/*this*/ ref objectAny any) {
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ref objectAny any) {
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ref objectAny any) {
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ref objectAny any) {
    return 0F;
}

internal static float64 ToFloat64⁔(/*this*/ ref objectAny any) {
    return 0D;
}

internal static @string ΔToString⁔(/*this*/ ref objectAny any) {
    var (str, err) = MarshalToString(any.val.Interface());
    any.err = err;
    return str;
}

internal static Any Get⁔(/*this*/ ж<objectAny> Ꮡany, params ꓸꓸꓸany pathʗp) {
    var path = pathʗp.slice();
    ref var any = ref Ꮡany.DerefOrNull();

    if (len(path) == 0) {
        return new objectAnyжAny(Ꮡany);
    }
    switch (path[0].type()) {
    case @string firstPath: {
        var field = any.val.FieldByName(firstPath);
        if (!field.IsValid()) {
            return new invalidAnyжAny(newInvalidAny(path));
        }
        return Wrap(field.Interface());
    }
    case int32 firstPath: {
        if ('*' == firstPath) {
            var mappedAll = new map<@string, Any>{};
            for (nint i = 0; i < any.val.NumField(); i++) {
                var field = any.val.Field(i);
                if (field.CanInterface()) {
                    var mapped = Wrap(field.Interface()).Get(path[1..].ꓸꓸꓸ);
                    if (mapped.ValueType() != InvalidValue) {
                        mappedAll[any.val.Type().Field(i).Name] = mapped;
                    }
                }
            }
            return new mapAnyжAny(wrapMap(mappedAll));
        }
        return new invalidAnyжAny(newInvalidAny(path));
    }
    default: {
        var firstPath = path[0];
        return new invalidAnyжAny(newInvalidAny(path));
    }}
}

internal static slice<@string> Keys⁔(/*this*/ ref objectAny any) {
    var keys = new slice<@string>(0, any.val.NumField());
    for (nint i = 0; i < any.val.NumField(); i++) {
        keys = append(keys, any.val.Type().Field(i).Name);
    }
    return keys;
}

internal static nint Size⁔(/*this*/ ref objectAny any) {
    return any.val.NumField();
}

internal static partial void WriteTo⁔(/*this*/ ref objectAny any, ж<Stream> stream) {
    stream.WriteVal(any.val);
}

internal static any GetInterface⁔(/*this*/ ref objectAny any) {
    return any.val.Interface();
}

partial struct mapAny {
    /*embed*/ internal baseAny baseAny;
    internal error err;
    internal reflect.Value val;
}

internal static ж<mapAny> wrapMap(any val) {
    return Ꮡ(new mapAny(new baseAny(), default, reflect.ValueOf(val)));
}

internal static ValueType ValueType⁔(/*this*/ ref mapAny any) {
    return ObjectValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<mapAny> Ꮡany) {
    return new mapAnyжAny(Ꮡany);
}

internal static ж<Iterator> Parse⁔(/*this*/ ref mapAny any) {
    return default;
}

internal static error LastError⁔(/*this*/ ref mapAny any) {
    return any.err;
}

internal static bool ToBool⁔(/*this*/ ref mapAny any) {
    return true;
}

internal static nint ToInt⁔(/*this*/ ref mapAny any) {
    return 0;
}

internal static int32 ToInt32⁔(/*this*/ ref mapAny any) {
    return 0;
}

internal static int64 ToInt64⁔(/*this*/ ref mapAny any) {
    return 0;
}

internal static nuint ToUint⁔(/*this*/ ref mapAny any) {
    return 0;
}

internal static uint32 ToUint32⁔(/*this*/ ref mapAny any) {
    return 0;
}

internal static uint64 ToUint64⁔(/*this*/ ref mapAny any) {
    return 0;
}

internal static float32 ToFloat32⁔(/*this*/ ref mapAny any) {
    return 0F;
}

internal static float64 ToFloat64⁔(/*this*/ ref mapAny any) {
    return 0D;
}

internal static @string ΔToString⁔(/*this*/ ref mapAny any) {
    var (str, err) = MarshalToString(any.val.Interface());
    any.err = err;
    return str;
}

internal static Any Get⁔(/*this*/ ж<mapAny> Ꮡany, params ꓸꓸꓸany pathʗp) {
    var path = pathʗp.slice();
    ref var any = ref Ꮡany.DerefOrNull();

    if (len(path) == 0) {
        return new mapAnyжAny(Ꮡany);
    }
    switch (path[0].type()) {
    case int32 firstPath: {
        if ('*' == firstPath) {
            var mappedAll = new map<@string, Any>{};
            foreach (var (_, key) in range(any.val.MapKeys())) {
                @string keyAsStr = key.String();
                var element = Wrap(any.val.MapIndex(key).Interface());
                var mapped = element.Get(path[1..].ꓸꓸꓸ);
                if (mapped.ValueType() != InvalidValue) {
                    mappedAll[keyAsStr] = mapped;
                }
            }
            return new mapAnyжAny(wrapMap(mappedAll));
        }
        return new invalidAnyжAny(newInvalidAny(path));
    }
    default: {
        var firstPath = path[0];
        var evalᴛ1 = reflect.ValueOf(firstPath);
        var value = any.val.MapIndex(evalᴛ1);
        if (!value.IsValid()) {
            return new invalidAnyжAny(newInvalidAny(path));
        }
        return Wrap(value.Interface());
    }}
}

internal static slice<@string> Keys⁔(/*this*/ ref mapAny any) {
    var keys = new slice<@string>(0, any.val.Len());
    foreach (var (_, key) in range(any.val.MapKeys())) {
        keys = append(keys, key.String());
    }
    return keys;
}

internal static nint Size⁔(/*this*/ ref mapAny any) {
    return any.val.Len();
}

internal static partial void WriteTo⁔(/*this*/ ref mapAny any, ж<Stream> stream) {
    stream.WriteVal(any.val);
}

internal static any GetInterface⁔(/*this*/ ref mapAny any) {
    return any.val.Interface();
}

} // end jsoniter_package
