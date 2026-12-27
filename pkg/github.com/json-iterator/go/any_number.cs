namespace go.github.com.json_iterator.go;

using io = io_package;
using @unsafe = unsafe_package;

partial class jsoniter_package {

partial struct numberLazyAny {
    /*embed*/ internal baseAny baseAny;
    internal ж<frozenConfig> cfg;
    internal slice<byte> buf;
    internal error err;
}

internal static ValueType ValueType⁔(/*this*/ ref numberLazyAny any) {
    return NumberValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<numberLazyAny> Ꮡany) {
    return new numberLazyAnyжAny(Ꮡany);
}

internal static error LastError⁔(/*this*/ ref numberLazyAny any) {
    return any.err;
}

internal static bool ToBool⁔(/*this*/ ж<numberLazyAny> Ꮡany) {
    return Ꮡany.ToFloat64() != 0D;
}

internal static nint ToInt⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    nint val = iter.ReadInt();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static int32 ToInt32⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    var val = iter.ReadInt32();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static int64 ToInt64⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    var val = iter.ReadInt64();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nuint ToUint⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    nuint val = iter.ReadUint();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static uint32 ToUint32⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    var val = iter.ReadUint32();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static uint64 ToUint64⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    var val = iter.ReadUint64();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static float32 ToFloat32⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    var val = iter.ReadFloat32();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static float64 ToFloat64⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    var val = iter.ReadFloat64();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        any.err = iter.Error;
    }
    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static @string ΔToString⁔(/*this*/ ж<numberLazyAny> Ꮡany) {
    return ~Ꮡany.Ꮡbuf.Reinterpret<slice<byte>, @string>();
}

internal static partial void WriteTo⁔(/*this*/ ref numberLazyAny any, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.Write(any.buf);
}

internal static any GetInterface⁔(/*this*/ ж<numberLazyAny> Ꮡany) { GoFrame ᒐ = default; try {
    ref var any = ref Ꮡany.DerefOrNull();

    var iter = any.cfg.BorrowIterator(any.buf);
    defer(Ꮡany.Value.cfg.ReturnIterator, iter, ref ᒐ);
    return iter.Read();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end jsoniter_package
