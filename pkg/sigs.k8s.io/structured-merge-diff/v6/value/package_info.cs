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
using json = go.encoding.json_package;
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.sigs.k8s.io.structured_merge_diff.v6.value_package;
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
[assembly: GoImplement<bytes_package.Buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<emptyRange, ListRange>(Pointer = true)]
[assembly: GoImplement<freelistAllocator, Allocator>(Pointer = true)]
[assembly: GoImplement<heapAllocator, Allocator>(Pointer = true)]
[assembly: GoImplement<listReflect, List>(Pointer = true)]
[assembly: GoImplement<listReflect, List>]
[assembly: GoImplement<listReflectRange, ListRange>(Pointer = true)]
[assembly: GoImplement<listUnstructured, List>(Pointer = true)]
[assembly: GoImplement<listUnstructured, List>]
[assembly: GoImplement<listUnstructuredRange, ListRange>(Pointer = true)]
[assembly: GoImplement<mapReflect, Map>(Pointer = true)]
[assembly: GoImplement<mapReflect, Map>]
[assembly: GoImplement<mapReflect, Value>]
[assembly: GoImplement<mapUnstructuredInterface, Map>]
[assembly: GoImplement<mapUnstructuredString, Map>]
[assembly: GoImplement<structReflect, Map>(Pointer = true)]
[assembly: GoImplement<structReflect, Map>]
[assembly: GoImplement<structReflect, Value>]
[assembly: GoImplement<unstructuredConverterWithNilError, UnstructuredConverter>(Promoted = true)]
[assembly: GoImplement<unstructuredConverterWithNilError, UnstructuredConverter>]
[assembly: GoImplement<unstructuredConverterWithNilError, UnstructuredConverterWithError>]
[assembly: GoImplement<valueReflect, Value>(Pointer = true)]
[assembly: GoImplement<valueReflect, Value>]
[assembly: GoImplement<valueUnstructured, Value>(Pointer = true)]
[assembly: GoImplement<valueUnstructured, Value>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(FieldCacheEntry))]
[assembly: GoFieldAccess(typeof(TypeReflectCacheEntry))]
[assembly: GoFieldAccess(typeof(listReflectRange))]
[assembly: GoFieldAccess(typeof(listUnstructuredRange))]
[assembly: GoFieldAccess(typeof(mapReflect))]
[assembly: GoFieldAccess(typeof(structReflect))]
[assembly: GoFieldAccess(typeof(typeReflectCache))]
[assembly: GoFieldAccess(typeof(valueReflect))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/allocator.go", "allocator.cs", "ACFeyIKmgqaCpoKmgqaCpoKmAAEaggAiWoKCgpSUpoKCuIKUgrSCgrSCgoK0goKCtIKCgrSCtIKCgoKCyIKmgqaCpoKmgqaCpoI=", "94-96:1;97-99:2;100-102:3;103-105:4;106-108:5;109-111:6;112-114:7")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/fields.go", "fields.cs", "AB5IgoKCqIKClIKClJS8gqqCgoKElISUhJSAgqSAgqa6goKUgoKUgqY=", "53-55:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/jsontagutil.go", "jsontagutil.cs", "ABw6lIKshpQAAhCqqIKEgoKUuM7EgpSCgpSCgoKmgqamgpSkpKSkpKS0zoKClKyCgpSCgoKCgpSClJQ=", "43-49:1;51-54:2;56-58:3;60-68:4")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/list.go", "list.cs", "ACN0yIKmgqqCqoKCpoKCgpSCgoKCpqiCqoKqgoKCgpSCgoKElISUhJSCgoI=")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/listreflect.go", "listreflect.cs", "ABo2goKmgoKmgoKmgoKCgpSmgqaCgoKUgoKCgqaClKKClAAJFIKCtoKClJKUgg==")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/listunstructured.go", "listunstructured.cs", "ABYqgqaCpoKmgqaipoKmgoKUgoKCAAgSgoKmgoKUgpQ=")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/map.go", "map.cs", "ACugAYKugoKUgpiqgpSkpNiCgqaCgoKCgIKCtpSCpoKCgpSmpoKCgoKClIKCgqaCpoKCgoKmgoKClKaCgoKClIKUgoKUgpSCpqiCqIKogoKCgpSClIKUgoKUtLS0tLSClK6CroKClIKUgpSCgpQ=", "93-95:1;119-128:1;134-139:2;163-166:1;169-174:2;223-238:1;264-269:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/mapreflect.go", "mapreflect.cs", "ABo2goKmgoKmgqaikoKUpoKCgqaCgoKClKaCpoKCqIKCpoKmooKUgoKiuIKCgoKCgpSCpqaCgpKClKaCpoKCgoKUgpSCgoKygoKUuIKmooKUqKKCpoKWlIKClIKCgpSCgoKCgpSCgoKClILKgoKCgpSCgpSCpg==", "89-91:1;111-114:1;134-140:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/mapunstructured.go", "mapunstructured.cs", "ABYqgqaCpoKClLiCgqaCpoKmgoKUgoKCgpSCuKaCpoKmgqaCgoKClIKUgoKigoKUuIKmgsqCpoKUgoKUuIKCpoKmgqaCgpSCgoKCpqaCpoKmgoKCgpSClIKCooKClLiCpoKmgg==", "91-97:1;171-177:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/reflectcache.go", "reflectcache.cs", "AEKuAYKClIKUqISChJSUtpKSkpKWgoKClIKCgpSqgoCCpICCpAAIEoKCgoKCgoKClJaqlIKCpqaCgoKigpSCgoKUgpSUgrqCqIKogqiKhJiAgqaAgoKClJSopqamgoKClKaCgoKUpoKCgpSmqoKCgIKUAAgKqIKohoKCgpSClKiCgpaCgpSEgoKmpoKClO6CpoKUpqSmpAAHGIKCgsyCqKKClJSCgoKCpoamgoKUgpSCAAMUhISEgIKkgoCCgriUpqa2uIKClLS0pKqCgqaCgpS0tKSCpqqCgqaCgpS0tKSCpqiEgpg=", "158-160:1", "", "122=Implements/1/7/1,PointerTo/1/4/2,Implements/2/7/2,PointerTo/2/4/3,Implements/3/7/3,Implements/4/7/4,PointerTo/3/4/5,Implements/5/7/5,Implements/6/7/6,PointerTo/4/4/7,Implements/7/7/7")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/scalar.go", "scalar.cs", "ABQqgoKCgpSqgoKCgpSqgoKCgpQ=")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/structreflect.go", "structreflect.cs", "ABs4goKCgpSmgqqCpoKClKaCgqaCgoKUgoKmgoKClIKClKaigoKqgoKUgoKCqqaCpoKCgrqCgoKElIKCpqaEgpKClKaCpqSmgoKClIKmooKClIKmgqaigIKCgoKkqqKClIKCgoKCgpSCgpSClIKm", "30-33:1;38-40:1;111-113:1;134-137:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/value.go", "value.cs", "AB0+kgAUbIKogoKCqIKCgoKCgoqCrKKCgpSEgpSsgqiCqIKogoKCgoKClJSCgoKClJSUgoKUgoKUgoKUgoKUgoKUgoKUgoKCgoKClIKClIKCgoKCgpSCgpSCgpSCgpaogoKUlKSkpKSCgoKUpIKCopSmqoKsgq6CgoSClJSChIKUpoKClIKCpoKClIKCpoKClIKCpoKClIKCgoKCgpSCgpSCgoKCgoKUgoKUgoKo", "250-253:1")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/valuereflect.go", "valuereflect.cs", "ABs8goKUgoSUqoKCqoKCgpS4mLKClIKCgpSClKaCgoKCqoKCgpSmgoKClAAJFIKmgqaCpoKmgqaCpoIADSSCgoKUgpSkpKakpKSkgpSCgpSkgpS02oKClKSmgqaClIKCpIKCpNiCpoKCgoKUpoKClKaCgpSCpqaCgpSmgpSktKaCgpSkpKSkpKSkpA==")]
[assembly: GoPositionMap("sigs.k8s.io/structured-merge-diff/v6@v6.4.2/value/valueunstructured.go", "valueunstructured.cs", "ABY2ggAGEKKCpoKClIKUpoKmgoKUlKSUpoKClIKmgqaCpoKCgoKCgpSmgoKUpoKCgoKCgoKCgoKCgoKCgoKCgoKClKaCgoKCgoKCgoKCgoKCgoKClKaCgpSCpoKmgoKUgqaCpoKmgg==")]
// </GoSourcePositionMaps>

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using static global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using json = global::go.encoding.json_package;
using reflect = global::go.reflect_package;

[GoPackage("value", ImportPath = "sigs.k8s.io/structured-merge-diff/v6/value")]
public static partial class value_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface isZeroer {}
    internal partial struct freelist<T> {}
    internal partial struct freelistAllocator {}
    internal partial struct listUnstructured {}
    internal partial struct mapUnstructuredInterface {}
    internal partial struct mapUnstructuredString {}
    internal partial struct reflectCacheMap {}
    internal partial struct tagOptions {}
    internal partial struct typeReflectCache {}
    internal partial struct unstructuredConverterWithNilError {}
    public partial interface Allocator {}
    public partial interface List {}
    public partial interface ListRange {}
    public partial interface Map {}
    public partial interface UnstructuredConverter {}
    public partial interface UnstructuredConverterWithError {}
    public partial interface Value {}
    public partial struct Field {}
    public partial struct FieldCacheEntry {}
    public partial struct FieldList {}
    public partial struct MapTraverseOrder {}
    public partial struct TypeReflectCacheEntry {}
    public partial struct emptyRange {}
    public partial struct heapAllocator {}
    public partial struct listReflect {}
    public partial struct listReflectRange {}
    public partial struct listUnstructuredRange {}
    [GoBoxViews] public partial struct mapReflect {}
    public partial struct structReflect {}
    public partial struct valueReflect {}
    public partial struct valueUnstructured {}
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
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸjson_iteratorꓸgo() => builtin.initPackage(typeof(github.com.json_iterator.go.jsoniter_package));
    [GoInit] internal static void initᴛᴛimportꓸgo_yaml_inꓸyamlꓸv2() => builtin.initPackage(typeof(global::go.go.yaml.@in.yaml.v2.yaml_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(global::go.sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(value_package.FieldCacheEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛFieldCacheEntry;
[GoMethodHost(typeof(value_package.FieldList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛFieldList;
[GoMethodHost(typeof(value_package.TypeReflectCacheEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛTypeReflectCacheEntry;
[GoMethodHost(typeof(value_package.emptyRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛemptyRange;
[GoMethodHost(typeof(value_package.freelist<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛfreelist;
[GoMethodHost(typeof(value_package.freelistAllocator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛfreelistAllocator;
[GoMethodHost(typeof(value_package.heapAllocator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛheapAllocator;
[GoMethodHost(typeof(value_package.listReflect)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛlistReflect;
[GoMethodHost(typeof(value_package.listReflectRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛlistReflectRange;
[GoMethodHost(typeof(value_package.listUnstructured)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛlistUnstructured;
[GoMethodHost(typeof(value_package.listUnstructuredRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛlistUnstructuredRange;
[GoMethodHost(typeof(value_package.mapReflect)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛmapReflect;
[GoMethodHost(typeof(value_package.mapUnstructuredInterface)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛmapUnstructuredInterface;
[GoMethodHost(typeof(value_package.mapUnstructuredString)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛmapUnstructuredString;
[GoMethodHost(typeof(value_package.structReflect)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛstructReflect;
[GoMethodHost(typeof(value_package.tagOptions)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛtagOptions;
[GoMethodHost(typeof(value_package.typeReflectCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛtypeReflectCache;
[GoMethodHost(typeof(value_package.unstructuredConverterWithNilError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛunstructuredConverterWithNilError;
[GoMethodHost(typeof(value_package.valueReflect)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛvalueReflect;
[GoMethodHost(typeof(value_package.valueUnstructured)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class valueᴛvalueUnstructured;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class valueᴛFieldCacheEntry {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool CanOmit(this ref FieldCacheEntry f, reflect.Value fieldVal) => value_package.CanOmit⁔(ref f, fieldVal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static reflect.Value GetFrom(this ref FieldCacheEntry f, reflect.Value structVal) => value_package.GetFrom⁔(ref f, structVal);
}
partial class valueᴛFieldList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static FieldList Copy(this FieldList f) => value_package.Copy⁔(f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Sort(this FieldList f) => value_package.Sort⁔(f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Less(this FieldList f, FieldList rhs) => value_package.Less⁔(f, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Compare(this FieldList f, FieldList rhs) => value_package.Compare⁔(f, rhs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this FieldList f, FieldList rhs) => value_package.ΔEquals⁔(f, rhs);
}
partial class valueᴛTypeReflectCacheEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, ж<FieldCacheEntry>> Fields(this TypeReflectCacheEntry e) => value_package.Fields⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<ж<FieldCacheEntry>> OrderedFields(this TypeReflectCacheEntry e) => value_package.OrderedFields⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool CanConvertToUnstructured(this TypeReflectCacheEntry e) => value_package.CanConvertToUnstructured⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (any, error) ToUnstructured(this TypeReflectCacheEntry e, reflect.Value sv) => value_package.ToUnstructured⁔(e, sv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool CanConvertFromUnstructured(this TypeReflectCacheEntry e) => value_package.CanConvertFromUnstructured⁔(e);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error FromUnstructured(this TypeReflectCacheEntry e, reflect.Value sv, reflect.Value dv) => value_package.FromUnstructured⁔(e, sv, dv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (json.Marshaler, bool) getJsonMarshaler(this TypeReflectCacheEntry e, reflect.Value v) => value_package.getJsonMarshaler⁔(e, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (json.Unmarshaler, bool) getJsonUnmarshaler(this TypeReflectCacheEntry e, reflect.Value v) => value_package.getJsonUnmarshaler⁔(e, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (UnstructuredConverterWithError, bool) getUnstructuredConverter(this TypeReflectCacheEntry e, reflect.Value v) => value_package.getUnstructuredConverter⁔(e, v);
}
partial class valueᴛemptyRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Next(this ref emptyRange _) => value_package.Next⁔(ref _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint index, Value value) Item(this ref emptyRange _) => value_package.Item⁔(ref _);
}
partial class valueᴛfreelist {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static T allocate<T>(this ref freelist<T> f) => value_package.allocate⁔<T>(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void free<T>(this ref freelist<T> f, T v) => value_package.free⁔<T>(ref f, v);
}
partial class valueᴛfreelistAllocator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Free(this ref freelistAllocator w, any value) => value_package.Free⁔(ref w, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<valueUnstructured> allocValueUnstructured(this ref freelistAllocator w) => value_package.allocValueUnstructured⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<listUnstructuredRange> allocListUnstructuredRange(this ref freelistAllocator w) => value_package.allocListUnstructuredRange⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<valueReflect> allocValueReflect(this ref freelistAllocator w) => value_package.allocValueReflect⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<structReflect> allocStructReflect(this ref freelistAllocator w) => value_package.allocStructReflect⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<mapReflect> allocMapReflect(this ref freelistAllocator w) => value_package.allocMapReflect⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<listReflect> allocListReflect(this ref freelistAllocator w) => value_package.allocListReflect⁔(ref w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<listReflectRange> allocListReflectRange(this ref freelistAllocator w) => value_package.allocListReflectRange⁔(ref w);
}
partial class valueᴛheapAllocator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<valueUnstructured> allocValueUnstructured(this ref heapAllocator p) => value_package.allocValueUnstructured⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<listUnstructuredRange> allocListUnstructuredRange(this ref heapAllocator p) => value_package.allocListUnstructuredRange⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<valueReflect> allocValueReflect(this ref heapAllocator p) => value_package.allocValueReflect⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<structReflect> allocStructReflect(this ref heapAllocator p) => value_package.allocStructReflect⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<mapReflect> allocMapReflect(this ref heapAllocator p) => value_package.allocMapReflect⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<listReflect> allocListReflect(this ref heapAllocator p) => value_package.allocListReflect⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<listReflectRange> allocListReflectRange(this ref heapAllocator p) => value_package.allocListReflectRange⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Free(this ref heapAllocator p, any _) => value_package.Free⁔(ref p, _);
}
partial class valueᴛlistReflect {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Length(this listReflect r) => value_package.Length⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Value At(this listReflect r, nint i) => value_package.At⁔(r, i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Value AtUsing(this listReflect r, Allocator a, nint i) => value_package.AtUsing⁔(r, a, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Unstructured(this listReflect r) => value_package.Unstructured⁔(r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ListRange Range(this listReflect r) => value_package.Range⁔(r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ListRange RangeUsing(this listReflect r, Allocator a) => value_package.RangeUsing⁔(r, a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this listReflect r, List other) => value_package.ΔEquals⁔(r, other);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool EqualsUsing(this listReflect rʗp, Allocator a, List other) => value_package.EqualsUsing⁔(rʗp, a, other);
}
partial class valueᴛlistReflectRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Next(this ref listReflectRange r) => value_package.Next⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint index, Value value) Item(this ref listReflectRange r) => value_package.Item⁔(ref r);
}
partial class valueᴛlistUnstructured {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Length(this listUnstructured l) => value_package.Length⁔(l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Value At(this listUnstructured l, nint i) => value_package.At⁔(l, i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static Value AtUsing(this listUnstructured l, Allocator a, nint i) => value_package.AtUsing⁔(l, a, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ΔEquals(this listUnstructured l, List other) => value_package.ΔEquals⁔(l, other);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool EqualsUsing(this listUnstructured lʗp, Allocator a, List other) => value_package.EqualsUsing⁔(lʗp, a, other);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ListRange Range(this listUnstructured l) => value_package.Range⁔(l);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ListRange RangeUsing(this listUnstructured l, Allocator a) => value_package.RangeUsing⁔(l, a);
}
partial class valueᴛlistUnstructuredRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Next(this ref listUnstructuredRange r) => value_package.Next⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint index, Value value) Item(this ref listUnstructuredRange r) => value_package.Item⁔(ref r);
}
partial class valueᴛmapReflect {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Length(this mapReflect r) => value_package.Length⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this mapReflect r) => value_package.Empty⁔(r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (Value, bool) Get(this mapReflect r, @string key) => value_package.Get⁔(r, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (Value, bool) GetUsing(this mapReflect rʗp, Allocator a, @string key) => value_package.GetUsing⁔(rʗp, a, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (reflect.Value key, reflect.Value value, bool ok) get(this mapReflect r, @string k) => value_package.get⁔(r, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this mapReflect r, @string key) => value_package.Has⁔(r, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Set(this mapReflect r, @string key, Value val) => value_package.Set⁔(r, key, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this mapReflect r, @string key) => value_package.Delete⁔(r, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static reflect.Value toMapKey(this mapReflect r, @string key) => value_package.toMapKey⁔(r, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Iterate(this mapReflect r, Func<@string, Value, bool> fn) => value_package.Iterate⁔(r, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IterateUsing(this mapReflect rʗp, Allocator a, Func<@string, Value, bool> fn) => value_package.IterateUsing⁔(rʗp, a, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Unstructured(this mapReflect r) => value_package.Unstructured⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this mapReflect r, Map m) => value_package.ΔEquals⁔(r, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool EqualsUsing(this mapReflect r, Allocator a, Map m) => value_package.EqualsUsing⁔(r, a, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Zip(this mapReflect r, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.Zip⁔(r, other, order, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ZipUsing(this mapReflect rʗp, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.ZipUsing⁔(rʗp, a, other, order, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool unorderedReflectZip(this mapReflect r, Allocator a, ж<mapReflect> Ꮡother, Func<@string, Value, Value, bool> fn) => value_package.unorderedReflectZip⁔(r, a, Ꮡother, fn);
}
partial class valueᴛmapUnstructuredInterface {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Set(this mapUnstructuredInterface m, @string key, Value val) => value_package.Set⁔(m, key, val);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Value, bool) Get(this mapUnstructuredInterface m, @string key) => value_package.Get⁔(m, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Value, bool) GetUsing(this mapUnstructuredInterface m, Allocator a, @string key) => value_package.GetUsing⁔(m, a, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Has(this mapUnstructuredInterface m, @string key) => value_package.Has⁔(m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Delete(this mapUnstructuredInterface m, @string key) => value_package.Delete⁔(m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Iterate(this mapUnstructuredInterface m, Func<@string, Value, bool> fn) => value_package.Iterate⁔(m, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IterateUsing(this mapUnstructuredInterface m, Allocator a, Func<@string, Value, bool> fn) => value_package.IterateUsing⁔(m, a, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Length(this mapUnstructuredInterface m) => value_package.Length⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this mapUnstructuredInterface m) => value_package.Empty⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ΔEquals(this mapUnstructuredInterface m, Map other) => value_package.ΔEquals⁔(m, other);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool EqualsUsing(this mapUnstructuredInterface m, Allocator a, Map other) => value_package.EqualsUsing⁔(m, a, other);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Zip(this mapUnstructuredInterface m, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.Zip⁔(m, other, order, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ZipUsing(this mapUnstructuredInterface m, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.ZipUsing⁔(m, a, other, order, fn);
}
partial class valueᴛmapUnstructuredString {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Set(this mapUnstructuredString m, @string key, Value val) => value_package.Set⁔(m, key, val);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Value, bool) Get(this mapUnstructuredString m, @string key) => value_package.Get⁔(m, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Value, bool) GetUsing(this mapUnstructuredString m, Allocator a, @string key) => value_package.GetUsing⁔(m, a, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Has(this mapUnstructuredString m, @string key) => value_package.Has⁔(m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Delete(this mapUnstructuredString m, @string key) => value_package.Delete⁔(m, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Iterate(this mapUnstructuredString m, Func<@string, Value, bool> fn) => value_package.Iterate⁔(m, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IterateUsing(this mapUnstructuredString m, Allocator a, Func<@string, Value, bool> fn) => value_package.IterateUsing⁔(m, a, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Length(this mapUnstructuredString m) => value_package.Length⁔(m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ΔEquals(this mapUnstructuredString m, Map other) => value_package.ΔEquals⁔(m, other);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool EqualsUsing(this mapUnstructuredString m, Allocator a, Map other) => value_package.EqualsUsing⁔(m, a, other);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Zip(this mapUnstructuredString m, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.Zip⁔(m, other, order, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ZipUsing(this mapUnstructuredString m, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.ZipUsing⁔(m, a, other, order, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Empty(this mapUnstructuredString m) => value_package.Empty⁔(m);
}
partial class valueᴛstructReflect {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Length(this structReflect r) => value_package.Length⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Empty(this structReflect r) => value_package.Empty⁔(r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (Value, bool) Get(this structReflect r, @string key) => value_package.Get⁔(r, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (Value, bool) GetUsing(this structReflect r, Allocator a, @string key) => value_package.GetUsing⁔(r, a, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this structReflect r, @string key) => value_package.Has⁔(r, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Set(this structReflect r, @string key, Value val) => value_package.Set⁔(r, key, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this structReflect r, @string key) => value_package.Delete⁔(r, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void update(this structReflect r, ж<FieldCacheEntry> ᏑfieldEntry, @string key, reflect.Value oldVal, reflect.Value newVal) => value_package.update⁔(r, ᏑfieldEntry, key, oldVal, newVal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Iterate(this structReflect r, Func<@string, Value, bool> fn) => value_package.Iterate⁔(r, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IterateUsing(this structReflect r, Allocator a, Func<@string, Value, bool> fn) => value_package.IterateUsing⁔(r, a, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Unstructured(this structReflect r) => value_package.Unstructured⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ΔEquals(this structReflect r, Map m) => value_package.ΔEquals⁔(r, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool EqualsUsing(this structReflect rʗp, Allocator a, Map m) => value_package.EqualsUsing⁔(rʗp, a, m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (reflect.Value, bool) findJsonNameFieldAndNotEmpty(this structReflect r, @string jsonName) => value_package.findJsonNameFieldAndNotEmpty⁔(r, jsonName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (reflect.Value val, bool ok) findJsonNameField(this structReflect r, @string jsonName) => value_package.findJsonNameField⁔(r, jsonName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Zip(this structReflect r, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.Zip⁔(r, other, order, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ZipUsing(this structReflect rʗp, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) => value_package.ZipUsing⁔(rʗp, a, other, order, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool structZip(this structReflect r, ж<structReflect> Ꮡother, ж<valueReflect> Ꮡlhsvr, ж<valueReflect> Ꮡrhsvr, Func<@string, Value, Value, bool> fn) => value_package.structZip⁔(r, Ꮡother, Ꮡlhsvr, Ꮡrhsvr, fn);
}
partial class valueᴛtagOptions {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Contains(this tagOptions o, @string optionName) => value_package.Contains⁔(o, optionName);
}
partial class valueᴛtypeReflectCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflectCacheMap get(this ж<typeReflectCache> Ꮡc) => value_package.get⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void update(this ж<typeReflectCache> Ꮡc, reflectCacheMap updates) => value_package.update⁔(Ꮡc, updates);
}
partial class valueᴛunstructuredConverterWithNilError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (any, error) ToUnstructuredWithError(this unstructuredConverterWithNilError c) => value_package.ToUnstructuredWithError⁔(c);
}
partial class valueᴛvalueReflect {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Value, error) reuse(this ж<valueReflect> Ꮡr, reflect.Value value, ж<TypeReflectCacheEntry> ᏑcacheEntry, ж<reflect.Value> ᏑparentMap, ж<reflect.Value> ᏑparentMapKey) => value_package.reuse⁔(Ꮡr, value, ᏑcacheEntry, ᏑparentMap, ᏑparentMapKey);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Value mustReuse(this ж<valueReflect> Ꮡr, reflect.Value value, ж<TypeReflectCacheEntry> ᏑcacheEntry, ж<reflect.Value> ᏑparentMap, ж<reflect.Value> ᏑparentMapKey) => value_package.mustReuse⁔(Ꮡr, value, ᏑcacheEntry, ᏑparentMap, ᏑparentMapKey);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsMap(this valueReflect r) => value_package.IsMap⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsList(this valueReflect r) => value_package.IsList⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsBool(this valueReflect r) => value_package.IsBool⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsInt(this valueReflect r) => value_package.IsInt⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsFloat(this valueReflect r) => value_package.IsFloat⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsString(this valueReflect r) => value_package.IsString⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNull(this valueReflect r) => value_package.IsNull⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Map AsMap(this valueReflect r) => value_package.AsMap⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Map AsMapUsing(this valueReflect r, Allocator a) => value_package.AsMapUsing⁔(r, a);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static List AsList(this valueReflect r) => value_package.AsList⁔(r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static List AsListUsing(this valueReflect r, Allocator a) => value_package.AsListUsing⁔(r, a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AsBool(this valueReflect r) => value_package.AsBool⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 AsInt(this valueReflect r) => value_package.AsInt⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static float64 AsFloat(this valueReflect r) => value_package.AsFloat⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string AsString(this valueReflect r) => value_package.AsString⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Unstructured(this valueReflect r) => value_package.Unstructured⁔(r);
}
partial class valueᴛvalueUnstructured {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Value reuse(this ж<valueUnstructured> Ꮡvi, any value) => value_package.reuse⁔(Ꮡvi, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsMap(this valueUnstructured v) => value_package.IsMap⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Map AsMap(this valueUnstructured v) => value_package.AsMap⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Map AsMapUsing(this valueUnstructured v, Allocator _) => value_package.AsMapUsing⁔(v, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsList(this valueUnstructured v) => value_package.IsList⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static List AsList(this valueUnstructured v) => value_package.AsList⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static List AsListUsing(this valueUnstructured v, Allocator _) => value_package.AsListUsing⁔(v, _);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsFloat(this valueUnstructured v) => value_package.IsFloat⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static float64 AsFloat(this valueUnstructured v) => value_package.AsFloat⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsInt(this valueUnstructured v) => value_package.IsInt⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 AsInt(this valueUnstructured v) => value_package.AsInt⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsString(this valueUnstructured v) => value_package.IsString⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string AsString(this valueUnstructured v) => value_package.AsString⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsBool(this valueUnstructured v) => value_package.IsBool⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AsBool(this valueUnstructured v) => value_package.AsBool⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsNull(this valueUnstructured v) => value_package.IsNull⁔(v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Unstructured(this valueUnstructured v) => value_package.Unstructured⁔(v);
}
// </MethodForwarders>
