namespace go.github.com.modern_go;

using reflect = reflect_package;
using runtime = runtime_package;
using sync = sync_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial interface Type {
    reflect.Kind Kind();
    any New();
    @unsafe.Pointer UnsafeNew();
    any PackEFace(@unsafe.Pointer ptr);
    any Indirect(any obj);
    any UnsafeIndirect(@unsafe.Pointer ptr);
    reflect.Type Type1();
    bool Implements(Type thatType);
    @string String();
    uintptr RType();
    bool LikePtr();
    bool IsNullable();
    bool IsNil(any obj);
    bool UnsafeIsNil(@unsafe.Pointer ptr);
    void Set(any obj, any val);
    void UnsafeSet(@unsafe.Pointer ptr, @unsafe.Pointer val);
    bool AssignableTo(Type anotherType);
}

partial interface ListType :
    Type
{
    Type Elem();
    void SetIndex(any obj, nint index, any elem);
    void UnsafeSetIndex(@unsafe.Pointer obj, nint index, @unsafe.Pointer elem);
    any GetIndex(any obj, nint index);
    @unsafe.Pointer UnsafeGetIndex(@unsafe.Pointer obj, nint index);
}

partial interface ArrayType :
    ListType
{
    nint Len();
}

partial interface SliceType :
    ListType
{
    any MakeSlice(nint length, nint cap);
    @unsafe.Pointer UnsafeMakeSlice(nint length, nint cap);
    void Grow(any obj, nint newLength);
    void UnsafeGrow(@unsafe.Pointer ptr, nint newLength);
    void Append(any obj, any elem);
    void UnsafeAppend(@unsafe.Pointer obj, @unsafe.Pointer elem);
    nint LengthOf(any obj);
    nint UnsafeLengthOf(@unsafe.Pointer ptr);
    void SetNil(any obj);
    void UnsafeSetNil(@unsafe.Pointer ptr);
    nint Cap(any obj);
    nint UnsafeCap(@unsafe.Pointer ptr);
}

partial interface StructType :
    Type
{
    nint NumField();
    StructField Field(nint i);
    StructField FieldByName(@string name);
    StructField FieldByIndex(slice<nint> index);
    StructField FieldByNameFunc(Func<@string, bool> match);
}

partial interface StructField {
    uintptr Offset();
    @string Name();
    @string PkgPath();
    Type Type();
    reflect.StructTag Tag();
    slice<nint> Index();
    bool Anonymous();
    void Set(any obj, any value);
    void UnsafeSet(@unsafe.Pointer obj, @unsafe.Pointer value);
    any Get(any obj);
    @unsafe.Pointer UnsafeGet(@unsafe.Pointer obj);
}

partial interface MapType :
    Type
{
    Type Key();
    Type Elem();
    any MakeMap(nint cap);
    @unsafe.Pointer UnsafeMakeMap(nint cap);
    void SetIndex(any obj, any key, any elem);
    void UnsafeSetIndex(@unsafe.Pointer obj, @unsafe.Pointer key, @unsafe.Pointer elem);
    (any, bool) TryGetIndex(any obj, any key);
    any GetIndex(any obj, any key);
    @unsafe.Pointer UnsafeGetIndex(@unsafe.Pointer obj, @unsafe.Pointer key);
    MapIterator Iterate(any obj);
    MapIterator UnsafeIterate(@unsafe.Pointer obj);
}

partial interface MapIterator {
    bool HasNext();
    (any key, any elem) Next();
    (@unsafe.Pointer key, @unsafe.Pointer elem) UnsafeNext();
}

partial interface PtrType :
    Type
{
    Type Elem();
}

partial interface InterfaceType {
    nint NumMethod();
}

partial struct Config {
    public bool UseSafeImplementation;
}

partial interface API {
    Type TypeOf(any obj);
    Type Type2(reflect.Type type1);
}

public static ж<frozenConfig> ConfigUnsafe = new Config(UseSafeImplementation: false).Froze();
public static ж<frozenConfig> ConfigSafe = new Config(UseSafeImplementation: true).Froze();

public partial struct frozenConfig {
    internal bool useSafeImplementation;
    internal ж<sync.Map> cache;
}

internal static ж<frozenConfig> Froze⁔(/*this*/ Config cfg) {
    return Ꮡ(new frozenConfig(
        useSafeImplementation: cfg.UseSafeImplementation,
        cache: @new<sync.Map>()
    ));
}

internal static Type TypeOf⁔(/*this*/ ж<frozenConfig> Ꮡcfg, any obj) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    var cacheKey = (uintptr)unpackEFace(obj).rtype;
    var (typeObj, found) = cfg.cache.Load(cacheKey);
    if (found) {
        return typeObj._<Type>();
    }
    return Ꮡcfg.Type2(reflect.TypeOf(obj));
}

internal static Type Type2⁔(/*this*/ ж<frozenConfig> Ꮡcfg, reflect.Type type1) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    if (type1 == nil) {
        return default;
    }
    var cacheKey = (uintptr)unpackEFace(type1).data;
    var (typeObj, found) = cfg.cache.Load(cacheKey);
    if (found) {
        return typeObj._<Type>();
    }
    var type2 = Ꮡcfg.wrapType(type1);
    cfg.cache.Store(cacheKey, type2);
    return type2;
}

internal static Type wrapType⁔(/*this*/ ж<frozenConfig> Ꮡcfg, reflect.Type type1) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    ref var safeType = ref heap<safeType>(new safeType(Type: type1, cfg: Ꮡcfg), out var ᏑsafeType);
    switch (type1.Kind()) {
    case var ᴛ when ᴛ == reflect.Struct: {
        if (cfg.useSafeImplementation) {
            return new safeStructTypeжType(Ꮡ(new safeStructType(safeType)));
        }
        return new UnsafeStructTypeжType(newUnsafeStructType(Ꮡcfg, type1));
    }
    case var ᴛ when ᴛ == reflect.Array: {
        if (cfg.useSafeImplementation) {
            return new safeSliceTypeжType(Ꮡ(new safeSliceType(safeType)));
        }
        return new UnsafeArrayTypeжType(newUnsafeArrayType(Ꮡcfg, type1));
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (cfg.useSafeImplementation) {
            return new safeSliceTypeжType(Ꮡ(new safeSliceType(safeType)));
        }
        return newUnsafeSliceType(Ꮡcfg, type1);
    }
    case var ᴛ when ᴛ == reflect.Map: {
        if (cfg.useSafeImplementation) {
            return new safeMapTypeжType(Ꮡ(new safeMapType(safeType)));
        }
        return newUnsafeMapType(Ꮡcfg, type1);
    }
    case var ᴛ when ᴛ == reflect.Ptr || ᴛ == reflect.Chan || ᴛ == reflect.Func: {
        if (cfg.useSafeImplementation) {
            return new safeMapTypeжType(Ꮡ(new safeMapType(safeType)));
        }
        return new UnsafePtrTypeжType(newUnsafePtrType(Ꮡcfg, type1));
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        if (cfg.useSafeImplementation) {
            return new safeMapTypeжType(Ꮡ(new safeMapType(safeType)));
        }
        if (type1.NumMethod() == 0) {
            return new UnsafeEFaceTypeжType(newUnsafeEFaceType(Ꮡcfg, type1));
        }
        return new UnsafeIFaceTypeжType(newUnsafeIFaceType(Ꮡcfg, type1));
    }
    default: {
        if (cfg.useSafeImplementation) {
            return new safeTypeжType(ᏑsafeType);
        }
        return new unsafeTypeжType(newUnsafeType(Ꮡcfg, type1));
    }}

}

public static Type TypeOf(any obj) {
    return ConfigUnsafe.TypeOf(obj);
}

public static PtrType TypeOfPtr(any obj) {
    return TypeOf(obj)._<PtrType>();
}

public static Type Type2(reflect.Type type1) {
    if (type1 == nil) {
        return default;
    }
    return ConfigUnsafe.Type2(type1);
}

public static partial Type PtrTo(Type typ) {
    return Type2(reflect.PtrTo(typ.Type1()));
}

public static @unsafe.Pointer PtrOf(any obj) {
    return unpackEFace(obj).data;
}

public static uintptr RTypeOf(any obj) {
    return (uintptr)unpackEFace(obj).rtype;
}

public static bool IsNil(any obj) {
    if (obj == nil) {
        return true;
    }
    return unpackEFace(obj).data == nil;
}

public static bool IsNullable(reflect.Kind kind) {
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Ptr || ᴛ == reflect.Map || ᴛ == reflect.Chan || ᴛ == reflect.Func || ᴛ == reflect.Slice || ᴛ == reflect.Interface: {
        return true;
    }}

    return false;
}

internal static bool likePtrKind(reflect.Kind kind) {
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Ptr || ᴛ == reflect.Map || ᴛ == reflect.Chan || ᴛ == reflect.Func: {
        return true;
    }}

    return false;
}

internal static partial bool likePtrType(reflect.Type typ) {
    if (likePtrKind(typ.Kind())) {
        return true;
    }
    if (typ.Kind() == reflect.Struct) {
        if (typ.NumField() != 1) {
            return false;
        }
        return likePtrType(typ.Field(0).Type);
    }
    if (typ.Kind() == reflect.Array) {
        if (typ.Len() != 1) {
            return false;
        }
        return likePtrType(typ.Elem());
    }
    return false;
}

public static @unsafe.Pointer NoEscape(@unsafe.Pointer p) {
    var x = (uintptr)p;
    return (@unsafe.Pointer)((uintptr)(x ^ 0));
}

public static slice<byte> UnsafeCastString(@string strʗp) {
    ref var str = ref heap(strʗp, out var Ꮡstr);

    ref var bytes = ref heap<slice<byte>>(new slice<byte>(0), out var Ꮡbytes);
    var stringHeader = Ꮡstr.Reinterpret<@string, reflect.StringHeader>();
    var sliceHeader = Ꮡbytes.Reinterpret<slice<byte>, reflect.SliceHeader>();
    sliceHeader.Data = stringHeader.Data;
    sliceHeader.Cap = stringHeader.Len;
    sliceHeader.Len = stringHeader.Len;
    runtime.KeepAlive(str);
    return bytes;
}

} // end reflect2_package
