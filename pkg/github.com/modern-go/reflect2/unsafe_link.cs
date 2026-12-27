namespace go.github.com.modern_go;

using @unsafe = unsafe_package;

partial class reflect2_package {

/*linkname*/ internal static partial @unsafe.Pointer unsafe_New(@unsafe.Pointer rtype) {
    return go.reflect_package.GoLinknameUnsafeNew(rtype);
}

/*linkname*/ internal static partial void typedmemmove(@unsafe.Pointer rtype, @unsafe.Pointer dst, @unsafe.Pointer src) {
    go.reflect_package.GoLinknameTypedmemmove(rtype, dst, src);
}

/*linkname*/ internal static partial @unsafe.Pointer unsafe_NewArray(@unsafe.Pointer rtype, nint length) {
    return go.reflect_package.GoLinknameUnsafeNewArray(rtype, length);
}

/*linkname*/ internal static partial nint typedslicecopy(@unsafe.Pointer elemType, sliceHeader dst, sliceHeader src) {
    return go.reflect_package.GoLinknameTypedslicecopy(elemType, dst.Data, dst.Len, src.Data, src.Len);
}

/*linkname*/ internal static partial void mapassign(@unsafe.Pointer rtype, @unsafe.Pointer m, @unsafe.Pointer key, @unsafe.Pointer val) {
    go.reflect_package.GoLinknameMapassign(rtype, m, key, val);
}

/*linkname*/ internal static partial @unsafe.Pointer /*val*/ mapaccess(@unsafe.Pointer rtype, @unsafe.Pointer m, @unsafe.Pointer key) {
    return go.reflect_package.GoLinknameMapaccess(rtype, m, key);
}

/*linkname*/ internal static partial void mapiternext(ж<hiter> it) {
    go.reflect_package.GoLinknameMapiternext(it, ref it.Value.key, ref it.Value.value);
}

internal static partial void ifaceE2I(@unsafe.Pointer rtype, any src, @unsafe.Pointer dst);

partial struct hiter {
    internal @unsafe.Pointer key;
    internal @unsafe.Pointer value;
    internal @unsafe.Pointer t;
    internal @unsafe.Pointer h;
    internal @unsafe.Pointer buckets;
    internal @unsafe.Pointer bptr;
    internal ж<slice<@unsafe.Pointer>> overflow;
    internal ж<slice<@unsafe.Pointer>> oldoverflow;
    internal uintptr startBucket;
    internal uint8 offset;
    internal bool wrapped;
    public uint8 B;
    internal uint8 i;
    internal uintptr bucket;
    internal uintptr checkBucket;
}

internal static @unsafe.Pointer add(@unsafe.Pointer p, uintptr x, @string whySafe) {
    return @unsafe.Add(p, x);
}

internal static @unsafe.Pointer arrayAt(@unsafe.Pointer p, nint i, uintptr eltSize, @string whySafe) {
    return add(p, (uintptr)i * eltSize, "i < len");
}

} // end reflect2_package
