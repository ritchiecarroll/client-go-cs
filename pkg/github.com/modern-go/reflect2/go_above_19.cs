namespace go.github.com.modern_go;

using @unsafe = unsafe_package;

partial class reflect2_package {

internal static partial @unsafe.Pointer resolveTypeOff(@unsafe.Pointer rtype, int32 off);

/*linkname*/ internal static partial @unsafe.Pointer /*m*/ makemap(@unsafe.Pointer rtype, nint cap) {
    return go.reflect_package.GoLinknameMakemap(rtype, cap);
}

internal static @unsafe.Pointer makeMapWithSize(@unsafe.Pointer rtype, nint cap) {
    return makemap(rtype, cap);
}

} // end reflect2_package
