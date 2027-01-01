// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.modern_go.reflect2_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<UnsafeArrayType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<UnsafeEFaceType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<UnsafeIFaceType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<UnsafeMapIterator, MapIterator>(Pointer = true)]
[assembly: GoImplement<UnsafeMapType, MapType>(Pointer = true)]
[assembly: GoImplement<UnsafePtrType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<UnsafeSliceType, SliceType>(Pointer = true)]
[assembly: GoImplement<UnsafeStructField, StructField>(Pointer = true)]
[assembly: GoImplement<UnsafeStructType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<safeField, StructField>(Pointer = true)]
[assembly: GoImplement<safeMapIterator, MapIterator>(Pointer = true)]
[assembly: GoImplement<safeMapType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<safeSliceType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<safeStructType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<safeType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
[assembly: GoImplement<unsafeType, go.github.com.modern_go.reflect2_package.Type>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(UnsafeStructType))]
[assembly: GoFieldAccess(typeof(eface))]
[assembly: GoFieldAccess(typeof(emptyInterface))]
[assembly: GoFieldAccess(typeof(iface))]
[assembly: GoFieldAccess(typeof(itab))]
[assembly: GoFieldAccess(typeof(reflect_package.SliceHeader))]
[assembly: GoFieldAccess(typeof(reflect_package.StringHeader))]
[assembly: GoFieldAccess(typeof(sliceHeader))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/go_above_118.go", "go_above_118.cs", "AAYatIKCgg==")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/go_above_19.go", "go_above_19.cs", "AAYUlrSC")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/reflect2.go", "reflect2.cs", "AH+CAoLugtyigoKClKaigpSCgoKUgoKmooKUgpSkgpSkgpSkgpSkgpSkgpSClKSClMiCpoKmgoKUpoKmgqaCpoKClKaClKSmgpSkpoKClIKClJSCgpSUAAIShKaigoKCgoKCgg==")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/reflect2_kind.go", "reflect2_kind.cs", "AAcSgrY=", "", "", "13=TypeOf/1/16/1,TypeOf/2/16/2,TypeOf/3/16/3,TypeOf/4/16/4,TypeOf/5/16/5,TypeOf/6/16/6,TypeOf/7/16/7,TypeOf/8/16/8,TypeOf/9/16/9,TypeOf/10/16/10,TypeOf/11/16/11,TypeOf/12/16/12,TypeOf/13/16/13,TypeOf/14/16/14,TypeOf/15/16/15,TypeOf/16/16/16")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/safe_field.go", "safe_field.cs", "AAsYgqaCpoKmgqaCpoKmgqaCgqaCpoKCgoKmgg==")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/safe_map.go", "safe_map.cs", "AAsYgraCgoKmgqaCgoKCpoKmgoKClIKClKaCgoKCgoKUgoKmgqaCgtyCAAgSgqaCgoKCgoKCgqaC", "", "", "69=MapKeys/1/1/2")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/safe_slice.go", "safe_slice.cs", "AAsYgoKCpoKmgoKCgoKmgqaCgoKCpoKmgoKCgoKCpoKmgoKCgqaCpoKCpoKmgqaCpoKmgg==")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/safe_struct.go", "safe_struct.cs", "AAoOgpKClKaCpoKmgpKClA==")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/safe_type.go", "safe_type.cs", "AAwalIKmgqaCpoKmgqaCpoK2gqaCpoK2gqaCpoKmgqaCpoKClKaCpoKmgqaC")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/type_map.go", "type_map.cs", "AAgaAAoSgoKUpoKigoKCgqKCgoKSgoKkkgAKGIKCqIKCgoKU")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_array.go", "unsafe_array.cs", "AA8gggAREoKmgoKCpoKClKaCgoKCgqaCgqaCgoKCpoI=", "", "", "17=newUnsafeType/1/1/1,Elem/1/3/2,unpackEFace/1/2/2,Elem/2/3/3,PtrTo/1/1/3,unpackEFace/2/2/3,Elem/3/3/4,Size/1/1/4,likePtrType/1/1/5")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_eface.go", "unsafe_eface.cs", "AAwaoqaCgoKSku6CyoKClIKCpoKClKaCgoKmgg==", "", "", "34=newUnsafeType/1/1/1")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_field.go", "unsafe_field.cs", "AA4eggAKEIKmgqaCpoKmgqaCpoKmgoKCgoKmgoKmgoKCgqaC", "", "", "16=unpackEFace/1/2/2,PtrTo/1/1/3,unpackEFace/2/2/3")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_iface.go", "unsafe_iface.cs", "ABEkgoKClO6CyoKCgqaCpoKClIKCpoKClIKClA==", "", "", "31=newUnsafeType/1/1/1")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_link.go", "unsafe_link.cs", "7La2vLi4uLYAEzyCAAIUgg==")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_map.go", "unsafe_map.cs", "AA0cggANDoKClIKCpoKClKaCpoKCgqaCpoK2graCgqaCgoKCgoKCpoKmgoKCgoKCgpSmgoKCgoKCpoKmgoKCAAgSgqaCgqaCgoKC", "", "", "15=newUnsafeType/1/1/1,Key/1/1/2,PtrTo/1/2/2,unpackEFace/1/2/2,Elem/1/1/3,PtrTo/2/2/3,unpackEFace/2/2/3")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_ptr.go", "unsafe_ptr.cs", "AAsYgsqCgpSCgqaCgpSmgqaCgoKmgg==", "", "", "13=newUnsafeType/1/1/1")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_slice.go", "unsafe_slice.cs", "ABQsgoIADBCCgoKCgqaCpoKClIKCpoKClKaCgoKmgoKCgqaCtoKCpoKCgqaCgqaCgoKCgqaCgoKmgoKCgqaCgqaCgoKCgqaCgoKCpoKCgqaCpoKCgqaCgoKClIKCgoKCpoKClIKClLg=", "", "", "23=newUnsafeType/1/1/1,PtrTo/1/1/2,unpackEFace/1/2/2,unpackEFace/2/2/3,Size/1/1/4")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_struct.go", "unsafe_struct.cs", "AAwagvyCpoKCgqaCgpSmooKClKaipqKmooKClA==", "", "", "14=newUnsafeType/1/1/1,likePtrType/1/1/2")]
[assembly: GoPositionMap("github.com/modern-go/reflect2@v1.0.3-0.20250322232337-35a7c28c31ee/unsafe_type.go", "unsafe_type.cs", "AA0cggAMFIKCgoKCpoKmgoKCpoKmgqaCtoKmgqaCgoKmgqaCpoKCgqKCog==", "", "", "15=unpackEFace/1/2/5,PtrTo/1/1/6,unpackEFace/2/2/6")]
// </GoSourcePositionMaps>

namespace go.github.com.modern_go;

using static go.github.com.modern_go.reflect2_package;
using reflect = go.reflect_package;

[GoPackage("reflect2", ImportPath = "github.com/modern-go/reflect2")]
public static partial class reflect2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct eface {}
    internal partial struct emptyInterface {}
    internal partial struct hiter {}
    internal partial struct iface {}
    internal partial struct itab {}
    internal partial struct safeField {}
    internal partial struct safeMapIterator {}
    internal partial struct safeMapType {}
    internal partial struct safeSliceType {}
    internal partial struct safeStructType {}
    internal partial struct safeType {}
    internal partial struct sliceHeader {}
    internal partial struct unsafeType {}
    public partial interface API {}
    public partial interface ArrayType {}
    public partial interface InterfaceType {}
    public partial interface ListType {}
    public partial interface MapIterator {}
    public partial interface MapType {}
    public partial interface PtrType {}
    public partial interface SliceType {}
    public partial interface StructField {}
    public partial interface StructType {}
    public partial interface Type {}
    public partial struct Config {}
    public partial struct UnsafeArrayType {}
    public partial struct UnsafeEFaceType {}
    public partial struct UnsafeIFaceType {}
    public partial struct UnsafeMapIterator {}
    public partial struct UnsafeMapType {}
    public partial struct UnsafePtrType {}
    public partial struct UnsafeSliceType {}
    public partial struct UnsafeStructField {}
    [GoBoxViews] public partial struct UnsafeStructType {}
    public partial struct frozenConfig {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(reflect2_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛConfig;
[GoMethodHost(typeof(reflect2_package.UnsafeArrayType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeArrayType;
[GoMethodHost(typeof(reflect2_package.UnsafeEFaceType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeEFaceType;
[GoMethodHost(typeof(reflect2_package.UnsafeIFaceType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeIFaceType;
[GoMethodHost(typeof(reflect2_package.UnsafeMapIterator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeMapIterator;
[GoMethodHost(typeof(reflect2_package.UnsafeMapType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeMapType;
[GoMethodHost(typeof(reflect2_package.UnsafePtrType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafePtrType;
[GoMethodHost(typeof(reflect2_package.UnsafeSliceType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeSliceType;
[GoMethodHost(typeof(reflect2_package.UnsafeStructField)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeStructField;
[GoMethodHost(typeof(reflect2_package.UnsafeStructType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛUnsafeStructType;
[GoMethodHost(typeof(reflect2_package.frozenConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛfrozenConfig;
[GoMethodHost(typeof(reflect2_package.safeField)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛsafeField;
[GoMethodHost(typeof(reflect2_package.safeMapIterator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛsafeMapIterator;
[GoMethodHost(typeof(reflect2_package.safeMapType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛsafeMapType;
[GoMethodHost(typeof(reflect2_package.safeSliceType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛsafeSliceType;
[GoMethodHost(typeof(reflect2_package.safeStructType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛsafeStructType;
[GoMethodHost(typeof(reflect2_package.safeType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛsafeType;
[GoMethodHost(typeof(reflect2_package.unsafeType)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class reflect2ᴛunsafeType;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class reflect2ᴛConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<frozenConfig> Froze(this Config cfg) => reflect2_package.Froze⁔(cfg);
}
partial class reflect2ᴛUnsafeArrayType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool LikePtr(this ref UnsafeArrayType type2) => reflect2_package.LikePtr⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Indirect(this ref UnsafeArrayType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any UnsafeIndirect(this ref UnsafeArrayType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIndirect⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIndex(this ref UnsafeArrayType type2, any obj, nint index, any elem) => reflect2_package.SetIndex⁔(ref type2, obj, index, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeSetIndex(this ref UnsafeArrayType type2, unsafe_package.Pointer obj, nint index, unsafe_package.Pointer elem) => reflect2_package.UnsafeSetIndex⁔(ref type2, obj, index, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any GetIndex(this ref UnsafeArrayType type2, any obj, nint index) => reflect2_package.GetIndex⁔(ref type2, obj, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static unsafe_package.Pointer UnsafeGetIndex(this ref UnsafeArrayType type2, unsafe_package.Pointer obj, nint index) => reflect2_package.UnsafeGetIndex⁔(ref type2, obj, index);
}
partial class reflect2ᴛUnsafeEFaceType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNil(this ref UnsafeEFaceType type2, any obj) => reflect2_package.IsNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UnsafeIsNil(this ref UnsafeEFaceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIsNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Indirect(this ref UnsafeEFaceType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any UnsafeIndirect(this ref UnsafeEFaceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIndirect⁔(ref type2, ptr);
}
partial class reflect2ᴛUnsafeIFaceType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Indirect(this ref UnsafeIFaceType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any UnsafeIndirect(this ref UnsafeIFaceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIndirect⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNil(this ref UnsafeIFaceType type2, any obj) => reflect2_package.IsNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UnsafeIsNil(this ref UnsafeIFaceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIsNil⁔(ref type2, ptr);
}
partial class reflect2ᴛUnsafeMapIterator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasNext(this ref UnsafeMapIterator iter) => reflect2_package.HasNext⁔(ref iter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, any) Next(this ref UnsafeMapIterator iter) => reflect2_package.Next⁔(ref iter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (unsafe_package.Pointer, unsafe_package.Pointer) UnsafeNext(this ref UnsafeMapIterator iter) => reflect2_package.UnsafeNext⁔(ref iter);
}
partial class reflect2ᴛUnsafeMapType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static MapIterator UnsafeIterate(this ref UnsafeMapType type2, unsafe_package.Pointer obj) => reflect2_package.UnsafeIterate⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNil(this ref UnsafeMapType type2, any obj) => reflect2_package.IsNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UnsafeIsNil(this ref UnsafeMapType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIsNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool LikePtr(this ref UnsafeMapType type2) => reflect2_package.LikePtr⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Indirect(this ref UnsafeMapType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any UnsafeIndirect(this ref UnsafeMapType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIndirect⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Type Key(this ref UnsafeMapType type2) => reflect2_package.Key⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any MakeMap(this ref UnsafeMapType type2, nint cap) => reflect2_package.MakeMap⁔(ref type2, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static unsafe_package.Pointer UnsafeMakeMap(this ref UnsafeMapType type2, nint cap) => reflect2_package.UnsafeMakeMap⁔(ref type2, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIndex(this ref UnsafeMapType type2, any obj, any key, any elem) => reflect2_package.SetIndex⁔(ref type2, obj, key, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeSetIndex(this ref UnsafeMapType type2, unsafe_package.Pointer obj, unsafe_package.Pointer key, unsafe_package.Pointer elem) => reflect2_package.UnsafeSetIndex⁔(ref type2, obj, key, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, bool) TryGetIndex(this ref UnsafeMapType type2, any obj, any key) => reflect2_package.TryGetIndex⁔(ref type2, obj, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any GetIndex(this ref UnsafeMapType type2, any obj, any key) => reflect2_package.GetIndex⁔(ref type2, obj, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static unsafe_package.Pointer UnsafeGetIndex(this ref UnsafeMapType type2, unsafe_package.Pointer obj, unsafe_package.Pointer key) => reflect2_package.UnsafeGetIndex⁔(ref type2, obj, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static MapIterator Iterate(this ref UnsafeMapType type2, any obj) => reflect2_package.Iterate⁔(ref type2, obj);
}
partial class reflect2ᴛUnsafePtrType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNil(this ref UnsafePtrType type2, any obj) => reflect2_package.IsNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UnsafeIsNil(this ref UnsafePtrType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIsNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool LikePtr(this ref UnsafePtrType type2) => reflect2_package.LikePtr⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Indirect(this ref UnsafePtrType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any UnsafeIndirect(this ref UnsafePtrType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIndirect⁔(ref type2, ptr);
}
partial class reflect2ᴛUnsafeSliceType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set(this ref UnsafeSliceType type2, any obj, any val) => reflect2_package.Set⁔(ref type2, obj, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeSet(this ref UnsafeSliceType type2, unsafe_package.Pointer ptr, unsafe_package.Pointer val) => reflect2_package.UnsafeSet⁔(ref type2, ptr, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNil(this ref UnsafeSliceType type2, any obj) => reflect2_package.IsNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool UnsafeIsNil(this ref UnsafeSliceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIsNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetNil(this ref UnsafeSliceType type2, any obj) => reflect2_package.SetNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeSetNil(this ref UnsafeSliceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeSetNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any MakeSlice(this ref UnsafeSliceType type2, nint length, nint cap) => reflect2_package.MakeSlice⁔(ref type2, length, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static unsafe_package.Pointer UnsafeMakeSlice(this ref UnsafeSliceType type2, nint length, nint cap) => reflect2_package.UnsafeMakeSlice⁔(ref type2, length, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint LengthOf(this ref UnsafeSliceType type2, any obj) => reflect2_package.LengthOf⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint UnsafeLengthOf(this ref UnsafeSliceType type2, unsafe_package.Pointer obj) => reflect2_package.UnsafeLengthOf⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIndex(this ref UnsafeSliceType type2, any obj, nint index, any elem) => reflect2_package.SetIndex⁔(ref type2, obj, index, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeSetIndex(this ref UnsafeSliceType type2, unsafe_package.Pointer obj, nint index, unsafe_package.Pointer elem) => reflect2_package.UnsafeSetIndex⁔(ref type2, obj, index, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any GetIndex(this ref UnsafeSliceType type2, any obj, nint index) => reflect2_package.GetIndex⁔(ref type2, obj, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static unsafe_package.Pointer UnsafeGetIndex(this ref UnsafeSliceType type2, unsafe_package.Pointer obj, nint index) => reflect2_package.UnsafeGetIndex⁔(ref type2, obj, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Append(this ref UnsafeSliceType type2, any obj, any elem) => reflect2_package.Append⁔(ref type2, obj, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeAppend(this ref UnsafeSliceType type2, unsafe_package.Pointer obj, unsafe_package.Pointer elem) => reflect2_package.UnsafeAppend⁔(ref type2, obj, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cap(this ref UnsafeSliceType type2, any obj) => reflect2_package.Cap⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint UnsafeCap(this ref UnsafeSliceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeCap⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Grow(this ref UnsafeSliceType type2, any obj, nint newLength) => reflect2_package.Grow⁔(ref type2, obj, newLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeGrow(this ref UnsafeSliceType type2, unsafe_package.Pointer obj, nint newLength) => reflect2_package.UnsafeGrow⁔(ref type2, obj, newLength);
}
partial class reflect2ᴛUnsafeStructField {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uintptr Offset(this ref UnsafeStructField field) => reflect2_package.Offset⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref UnsafeStructField field) => reflect2_package.Name⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string PkgPath(this ref UnsafeStructField field) => reflect2_package.PkgPath⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Type Type(this ref UnsafeStructField field) => reflect2_package.Type⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static reflect.StructTag Tag(this ref UnsafeStructField field) => reflect2_package.Tag⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<nint> Index(this ref UnsafeStructField field) => reflect2_package.Index⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Anonymous(this ref UnsafeStructField field) => reflect2_package.Anonymous⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set(this ref UnsafeStructField field, any obj, any value) => reflect2_package.Set⁔(ref field, obj, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UnsafeSet(this ref UnsafeStructField field, unsafe_package.Pointer obj, unsafe_package.Pointer value) => reflect2_package.UnsafeSet⁔(ref field, obj, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Get(this ref UnsafeStructField field, any obj) => reflect2_package.Get⁔(ref field, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static unsafe_package.Pointer UnsafeGet(this ref UnsafeStructField field, unsafe_package.Pointer obj) => reflect2_package.UnsafeGet⁔(ref field, obj);
}
partial class reflect2ᴛUnsafeStructType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool LikePtr(this ref UnsafeStructType type2) => reflect2_package.LikePtr⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Indirect(this ref UnsafeStructType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any UnsafeIndirect(this ref UnsafeStructType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIndirect⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static StructField FieldByName(this ж<UnsafeStructType> Ꮡtype2, @string name) => reflect2_package.FieldByName⁔(Ꮡtype2, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static StructField Field(this ж<UnsafeStructType> Ꮡtype2, nint i) => reflect2_package.Field⁔(Ꮡtype2, i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static StructField FieldByIndex(this ж<UnsafeStructType> Ꮡtype2, slice<nint> index) => reflect2_package.FieldByIndex⁔(Ꮡtype2, index);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static StructField FieldByNameFunc(this ж<UnsafeStructType> Ꮡtype2, Func<@string, bool> match) => reflect2_package.FieldByNameFunc⁔(Ꮡtype2, match);
}
partial class reflect2ᴛfrozenConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Type TypeOf(this ж<frozenConfig> Ꮡcfg, any obj) => reflect2_package.TypeOf⁔(Ꮡcfg, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Type Type2(this ж<frozenConfig> Ꮡcfg, reflect.Type type1) => reflect2_package.Type2⁔(Ꮡcfg, type1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Type wrapType(this ж<frozenConfig> Ꮡcfg, reflect.Type type1) => reflect2_package.wrapType⁔(Ꮡcfg, type1);
}
partial class reflect2ᴛsafeField {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uintptr Offset(this ref safeField field) => reflect2_package.Offset⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Name(this ref safeField field) => reflect2_package.Name⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string PkgPath(this ref safeField field) => reflect2_package.PkgPath⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Type Type(this ref safeField field) => reflect2_package.Type⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.StructTag Tag(this ref safeField field) => reflect2_package.Tag⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<nint> Index(this ref safeField field) => reflect2_package.Index⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Anonymous(this ref safeField field) => reflect2_package.Anonymous⁔(ref field);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this ref safeField field, any obj, any value) => reflect2_package.Set⁔(ref field, obj, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeSet(this ref safeField field, unsafe_package.Pointer obj, unsafe_package.Pointer value) => reflect2_package.UnsafeSet⁔(ref field, obj, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Get(this ref safeField field, any obj) => reflect2_package.Get⁔(ref field, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static unsafe_package.Pointer UnsafeGet(this ref safeField field, unsafe_package.Pointer obj) => reflect2_package.UnsafeGet⁔(ref field, obj);
}
partial class reflect2ᴛsafeMapIterator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool HasNext(this ref safeMapIterator iter) => reflect2_package.HasNext⁔(ref iter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, any) Next(this ref safeMapIterator iter) => reflect2_package.Next⁔(ref iter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (unsafe_package.Pointer, unsafe_package.Pointer) UnsafeNext(this ref safeMapIterator iter) => reflect2_package.UnsafeNext⁔(ref iter);
}
partial class reflect2ᴛsafeMapType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static Type Key(this ref safeMapType type2) => reflect2_package.Key⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any MakeMap(this ref safeMapType type2, nint cap) => reflect2_package.MakeMap⁔(ref type2, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static unsafe_package.Pointer UnsafeMakeMap(this ref safeMapType type2, nint cap) => reflect2_package.UnsafeMakeMap⁔(ref type2, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetIndex(this ref safeMapType type2, any obj, any key, any elem) => reflect2_package.SetIndex⁔(ref type2, obj, key, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeSetIndex(this ref safeMapType type2, unsafe_package.Pointer obj, unsafe_package.Pointer key, unsafe_package.Pointer elem) => reflect2_package.UnsafeSetIndex⁔(ref type2, obj, key, elem);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (any, bool) TryGetIndex(this ref safeMapType type2, any obj, any key) => reflect2_package.TryGetIndex⁔(ref type2, obj, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static any GetIndex(this ref safeMapType type2, any obj, any key) => reflect2_package.GetIndex⁔(ref type2, obj, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static unsafe_package.Pointer UnsafeGetIndex(this ref safeMapType type2, unsafe_package.Pointer obj, unsafe_package.Pointer key) => reflect2_package.UnsafeGetIndex⁔(ref type2, obj, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static MapIterator Iterate(this ref safeMapType type2, any obj) => reflect2_package.Iterate⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static MapIterator UnsafeIterate(this ref safeMapType type2, unsafe_package.Pointer obj) => reflect2_package.UnsafeIterate⁔(ref type2, obj);
}
partial class reflect2ᴛsafeSliceType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetIndex(this ref safeSliceType type2, any obj, nint index, any value) => reflect2_package.SetIndex⁔(ref type2, obj, index, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeSetIndex(this ref safeSliceType type2, unsafe_package.Pointer obj, nint index, unsafe_package.Pointer value) => reflect2_package.UnsafeSetIndex⁔(ref type2, obj, index, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any GetIndex(this ref safeSliceType type2, any obj, nint index) => reflect2_package.GetIndex⁔(ref type2, obj, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static unsafe_package.Pointer UnsafeGetIndex(this ref safeSliceType type2, unsafe_package.Pointer obj, nint index) => reflect2_package.UnsafeGetIndex⁔(ref type2, obj, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any MakeSlice(this ref safeSliceType type2, nint length, nint cap) => reflect2_package.MakeSlice⁔(ref type2, length, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static unsafe_package.Pointer UnsafeMakeSlice(this ref safeSliceType type2, nint length, nint cap) => reflect2_package.UnsafeMakeSlice⁔(ref type2, length, cap);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Grow(this ref safeSliceType type2, any obj, nint newLength) => reflect2_package.Grow⁔(ref type2, obj, newLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeGrow(this ref safeSliceType type2, unsafe_package.Pointer ptr, nint newLength) => reflect2_package.UnsafeGrow⁔(ref type2, ptr, newLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Append(this ref safeSliceType type2, any obj, any elem) => reflect2_package.Append⁔(ref type2, obj, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeAppend(this ref safeSliceType type2, unsafe_package.Pointer obj, unsafe_package.Pointer elem) => reflect2_package.UnsafeAppend⁔(ref type2, obj, elem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetNil(this ref safeSliceType type2, any obj) => reflect2_package.SetNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeSetNil(this ref safeSliceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeSetNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint LengthOf(this ref safeSliceType type2, any obj) => reflect2_package.LengthOf⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint UnsafeLengthOf(this ref safeSliceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeLengthOf⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Cap(this ref safeSliceType type2, any obj) => reflect2_package.Cap⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint UnsafeCap(this ref safeSliceType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeCap⁔(ref type2, ptr);
}
partial class reflect2ᴛsafeStructType {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static StructField FieldByName(this ref safeStructType type2, @string name) => reflect2_package.FieldByName⁔(ref type2, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static StructField Field(this ref safeStructType type2, nint i) => reflect2_package.Field⁔(ref type2, i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static StructField FieldByIndex(this ref safeStructType type2, slice<nint> index) => reflect2_package.FieldByIndex⁔(ref type2, index);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static StructField FieldByNameFunc(this ref safeStructType type2, Func<@string, bool> match) => reflect2_package.FieldByNameFunc⁔(ref type2, match);
}
partial class reflect2ᴛsafeType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any New(this ref safeType type2) => reflect2_package.New⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static unsafe_package.Pointer UnsafeNew(this ref safeType type2) => reflect2_package.UnsafeNew⁔(ref type2);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static reflect.Kind Kind(this ref safeType type2) => reflect2_package.Kind⁔(ref type2);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static nint Len(this ref safeType type2) => reflect2_package.Len⁔(ref type2);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static nint NumField(this ref safeType type2) => reflect2_package.NumField⁔(ref type2);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string String(this ref safeType type2) => reflect2_package.String⁔(ref type2);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static Type Elem(this ref safeType type2) => reflect2_package.Elem⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Type Type1(this ref safeType type2) => reflect2_package.Type1⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any PackEFace(this ref safeType type2, unsafe_package.Pointer ptr) => reflect2_package.PackEFace⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Implements(this ref safeType type2, Type thatType) => reflect2_package.Implements⁔(ref type2, thatType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uintptr RType(this ref safeType type2) => reflect2_package.RType⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Indirect(this ref safeType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any UnsafeIndirect(this ref safeType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIndirect⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool LikePtr(this ref safeType type2) => reflect2_package.LikePtr⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsNullable(this ref safeType type2) => reflect2_package.IsNullable⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsNil(this ref safeType type2, any obj) => reflect2_package.IsNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool UnsafeIsNil(this ref safeType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIsNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this ref safeType type2, any obj, any val) => reflect2_package.Set⁔(ref type2, obj, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeSet(this ref safeType type2, unsafe_package.Pointer ptr, unsafe_package.Pointer val) => reflect2_package.UnsafeSet⁔(ref type2, ptr, val);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool AssignableTo(this ref safeType type2, Type anotherType) => reflect2_package.AssignableTo⁔(ref type2, anotherType);
}
partial class reflect2ᴛunsafeType {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this ref unsafeType type2, any obj, any val) => reflect2_package.Set⁔(ref type2, obj, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsafeSet(this ref unsafeType type2, unsafe_package.Pointer ptr, unsafe_package.Pointer val) => reflect2_package.UnsafeSet⁔(ref type2, ptr, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsNil(this ref unsafeType type2, any obj) => reflect2_package.IsNil⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool UnsafeIsNil(this ref unsafeType type2, unsafe_package.Pointer ptr) => reflect2_package.UnsafeIsNil⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static unsafe_package.Pointer UnsafeNew(this ref unsafeType type2) => reflect2_package.UnsafeNew⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any New(this ref unsafeType type2) => reflect2_package.New⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any PackEFace(this ref unsafeType type2, unsafe_package.Pointer ptr) => reflect2_package.PackEFace⁔(ref type2, ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uintptr RType(this ref unsafeType type2) => reflect2_package.RType⁔(ref type2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Indirect(this ref unsafeType type2, any obj) => reflect2_package.Indirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any UnsafeIndirect(this ref unsafeType type2, unsafe_package.Pointer obj) => reflect2_package.UnsafeIndirect⁔(ref type2, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool LikePtr(this ref unsafeType type2) => reflect2_package.LikePtr⁔(ref type2);
}
// </MethodForwarders>
