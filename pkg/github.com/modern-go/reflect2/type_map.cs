namespace go.github.com.modern_go;

using reflect = reflect_package;
using sync = sync_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

/*linkname*/ internal static partial (slice<@unsafe.Pointer> sections, slice<slice<int32>> offset) typelinks2() {
    var (ᴛ1, ᴛ2) = reflect.GoLinknameTypelinks();
    return (ᴛ1, ᴛ2);
}

internal static readonly ж<sync.Once> ᏑinitOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once initOnce => ref ((StaticBox<sync.Once>)ᏑinitOnce).ValueSlot;

internal static map<@string, reflect.Type> types;
internal static map<@string, map<@string, reflect.Type>> packages;

internal static void discoverTypes() {
    types = new map<@string, reflect.Type>();
    packages = new map<@string, map<@string, reflect.Type>>();

    loadGoTypes();
}

internal static void loadGoTypes() {
    ref var obj = ref heap<any>(out var Ꮡobj);

    obj = reflect.TypeOf((nint)0);
    var (sections, offset) = typelinks2();
    foreach (var (i, offs) in range(offset)) {
        @unsafe.Pointer rodata = sections[i];
        foreach (var (_, off) in range(offs)) {
            var headerᴛ1 = Ꮡobj.Reinterpret<any, emptyInterface>();
            headerᴛ1.word = resolveTypeOff((@unsafe.Pointer)rodata, off);
            global::go.golib.HeaderStore.Commit(headerᴛ1);
            var typ = obj._<reflect.Type>();
            if (typ.Kind() == reflect.Ptr && typ.Elem().Kind() == reflect.Struct) {
                var loadedType = typ.Elem();
                var evalᴛ1 = loadedType.PkgPath();
                var pkgTypes = packages[evalᴛ1];
                if (pkgTypes == nil) {
                    pkgTypes = new map<@string, reflect.Type>{};
                    var evalᴛ2 = loadedType.PkgPath();
                    packages[evalᴛ2] = pkgTypes;
                }
                var evalᴛ3 = loadedType.String();
                types[evalᴛ3] = loadedType;
                pkgTypes[loadedType.Name()] = loadedType;
            }
        }
    }
}

partial struct emptyInterface {
    internal @unsafe.Pointer typ;
    internal @unsafe.Pointer word;
}

public static Type TypeByName(@string typeName) {
    ᏑinitOnce.Do(discoverTypes);
    return Type2(types[typeName]);
}

public static Type TypeByPackageName(@string pkgPath, @string name) {
    ᏑinitOnce.Do(discoverTypes);
    var pkgTypes = packages[pkgPath];
    if (pkgTypes == nil) {
        return default;
    }
    return Type2(pkgTypes[name]);
}

} // end reflect2_package
