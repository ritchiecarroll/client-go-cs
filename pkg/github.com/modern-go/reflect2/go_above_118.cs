namespace go.github.com.modern_go;

using @unsafe = unsafe_package;

partial class reflect2_package {

/*linkname*/ internal static partial void mapiterinit(@unsafe.Pointer rtype, @unsafe.Pointer m, ж<hiter> it) {
    go.reflect_package.GoLinknameMapiterinit(rtype, m, it, ref it.Value.key, ref it.Value.value);
}

internal static MapIterator UnsafeIterate⁔(/*this*/ ref UnsafeMapType type2, @unsafe.Pointer obj) {
    ref var it = ref heap(new hiter(), out var Ꮡit);
    mapiterinit(type2.rtype, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(obj)), Ꮡit);
    return new UnsafeMapIteratorжMapIterator(Ꮡ(new UnsafeMapIterator(
        hiter: Ꮡit,
        pKeyRType: type2.pKeyRType,
        pElemRType: type2.pElemRType
    )));
}

} // end reflect2_package
