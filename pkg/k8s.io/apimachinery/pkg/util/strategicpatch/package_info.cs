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
using openapi = go.k8s.io.kube_openapi.pkg.util.proto_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.strategicpatch_package;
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
[assembly: GoImplement<FieldNotFoundError, error>]
[assembly: GoImplement<PatchMetaFromOpenAPI, LookupPatchMeta>(Pointer = true)]
[assembly: GoImplement<PatchMetaFromOpenAPI, LookupPatchMeta>]
[assembly: GoImplement<PatchMetaFromOpenAPIV3, LookupPatchMeta>(Pointer = true)]
[assembly: GoImplement<PatchMetaFromOpenAPIV3, LookupPatchMeta>]
[assembly: GoImplement<PatchMetaFromStruct, LookupPatchMeta>(Pointer = true)]
[assembly: GoImplement<PatchMetaFromStruct, LookupPatchMeta>]
[assembly: GoImplement<SortableSliceOfMaps, sort_package.Interface>]
[assembly: GoImplement<SortableSliceOfScalars, sort_package.Interface>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.util.mergepatch_package.ErrConflict, error>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.util.mergepatch_package.ErrPreconditionFailed, error>]
[assembly: GoImplement<kindItem, LookupPatchItem>(Pointer = true)]
[assembly: GoImplement<kindItem, go.k8s.io.kube_openapi.pkg.util.proto_package.SchemaVisitor>(Pointer = true)]
[assembly: GoImplement<sliceItem, LookupPatchItem>(Pointer = true)]
[assembly: GoImplement<sliceItem, go.k8s.io.kube_openapi.pkg.util.proto_package.SchemaVisitor>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.Schema))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.validation.spec_package.SchemaOrArray))]
[assembly: GoFieldAccess(typeof(kindItem))]
[assembly: GoFieldAccess(typeof(sliceItem))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/strategicpatch/errors.go", "errors.cs", "ABs4ggAHEIIACBKC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/strategicpatch/meta.go", "meta.cs", "ACtOgoKUpoKmgqaCAAwggoKmlIKCgqbegoKClIKUgpqCgs6CgpS0pqaCpoKCpoSCpoKmpoKCgpQABxKCgpSClJKClKaigpSCgoKClKamgpKClIKCgpSCgqaCpoKSgpSCgoKUgoKUgpSCpoKCgpTugqaUgoKUgpSCgpSogoKUgpSCgpSogoI=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/strategicpatch/patch.go", "patch.cs", "ADe8AaKCgqampIKCgriCgoK4goKmrKKCgqamoqaCgqiCgrgAAhqClpaEgqaChIKUqoKClIKmhIKUqJSCtILEpIK4ioSUqIKCgoKUgoKUgpSUAAIShJSGgpaUgoKUgpaCxoKCloLGAAIShIKGgpaUgoKUloKCgpSCloKClIKCxrSuhISUhJaugoSWgoLMooKCgoKUgrgAAhSCgoKUgoKUlAACGIaSgoKClLqCkpSChIKChIKWgoKClIK4qoKIlIKCgpSCxrqCgqaqgoKCgoKmgoKUpqiCgoSCgpSCgriSgoKmlIKugoSCqKaCgqaCgpSCgpSCgpSCgpaChIiCgoL+pIKClISExqiCgpSCgoKmroKChIKUkoKUgoKCgpqCgoKClIKCpoKUgrSClLSClLTIqoKClqampqak3oKClIKClIKCppKCgoKCgqaCgoKCgoKUlIKCgpSmloKClIKClIKmpoKUpqaElMiogoKCpoKClKyCgoKmpoKCgpSCgqaCgqamgoKmgoKClK6CgoIAAhKCpqaCuAACFKK4goKCgoKmqIKIgqaGpqaCgoKCpqaCgpSCgpSCgpSCgpSCgpSogoKClKSktqyCgoKUgoKUgqaCgoKCgqamkoKCgpSCgpSClJiClKqIgoKCgpSClAACEIKCgpaUhoKChKaUpoKCqoKClIKEmIK6goKmAAIWgoSCpoaCgoSCqKaUzoKCloKCloKCgoKCpoKCgqaCgpSCgpaCgqaWtoKEprSUgsa4goSYgoK4goKUiIKClISUqIKCgoKClIKClKaogoKCgoKClIKClIKClIKUpqyCgoKCgqaCgoKCpoKCgoSUgoKmlAADFoKCqoKmgoKugoKoooKClIKUggACFoKCgriCgoSClIKCpqaCgoKCgpSCgqaWlIKClIKClLSCgpSCgpTEgoTGgqaqgpSCgpTYgt6EgoKmgpS8hIKCqIKUvoKCqIKCpoKEgoKYgpaCpoKCpoKCuoKClIKCpqyCgoKCgoKClJSCgoKCgqbGtqTIgpSogoKCgqaClpSqgoKCgoKqgoKmgoKEgoKmlKaogoKCgpSCgqaogoKCgqaCgriugoKCgqaCgqaogoKigoKClIKCgoKUgoKCgpSElIKClIKCxoKClIKClIKCgoLspqiCgqiCgqiEqoKCgoKCgqaUuoKmgoKCgoKmgoKCgqamgoKCpgAHEIKmgoKCpoKmgoKmgoKCpoSCgoKCgoKCyu6CpoKCgqaCqqKChIKCgoSCpoKUyoKmroKmipSCgpSCiIiCmIKmgpamgoKU9LS4goKCgoKCgoKUgoKUgoLGgoKUgoLIlNymioKCpoaCqIKCpoKCpqiCqoKCqoKCuKaCgoKCgqaCgqampoKCgoLKAAIcooKCgriCgoK4goKCAAMQuIKClLiCgqaCgoKogoK8goKCgqaCgqaCuKaUlJSCpoKCgpSCgpSmgoKClIKClKyClKSClKTWlKSk1sqCgoKUgqY=", "430-438:1;478-485:1;487-489:2;535-542:1", "", "178=hasAdditionalNewField/1/1/1;490=DeepEqual/1/1/1;917=HasPrefix/2/2/1;1007=GetPatchMergeKey/1/1/1;1742=GetPatchMergeKey/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/strategicpatch/types.go", "types.cs", "ADBggtyUgqaCpoKmgqaCpqKCuKKCgoKmgoKClLgACxiC3JSCpoKmgqaigpSCpoKmooKUuLKCgoKmgoKClLiCpoKCgoKCgoKClKaCgoKCpg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static global::go.k8s.io.apimachinery.pkg.util.strategicpatch_package;
using openapi = global::go.k8s.io.kube_openapi.pkg.util.proto_package;

[GoPackage("strategicpatch", ImportPath = "k8s.io/apimachinery/pkg/util/strategicpatch")]
public static partial class strategicpatch_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface LookupPatchItem {}
    public partial interface LookupPatchMeta {}
    public partial struct DiffOptions {}
    public partial struct FieldNotFoundError {}
    public partial struct InvalidTypeError {}
    public partial struct JSONMap {}
    public partial struct LookupPatchMetaError {}
    public partial struct MergeOptions {}
    public partial struct PatchMeta {}
    public partial struct PatchMetaFromOpenAPI {}
    public partial struct PatchMetaFromOpenAPIV3 {}
    public partial struct PatchMetaFromStruct {}
    public partial struct SortableSliceOfMaps {}
    public partial struct SortableSliceOfScalars {}
    public partial struct kindItem {}
    public partial struct sliceItem {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(global::go.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmergepatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.mergepatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸthird_partyꓸforkedꓸgolangꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.third_party.forked.golang.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸutilꓸproto() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.util.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸvalidationꓸspec() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.validation.spec_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(strategicpatch_package.FieldNotFoundError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛFieldNotFoundError;
[GoMethodHost(typeof(strategicpatch_package.InvalidTypeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛInvalidTypeError;
[GoMethodHost(typeof(strategicpatch_package.LookupPatchMetaError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛLookupPatchMetaError;
[GoMethodHost(typeof(strategicpatch_package.PatchMeta)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛPatchMeta;
[GoMethodHost(typeof(strategicpatch_package.PatchMetaFromOpenAPI)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛPatchMetaFromOpenAPI;
[GoMethodHost(typeof(strategicpatch_package.PatchMetaFromOpenAPIV3)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛPatchMetaFromOpenAPIV3;
[GoMethodHost(typeof(strategicpatch_package.PatchMetaFromStruct)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛPatchMetaFromStruct;
[GoMethodHost(typeof(strategicpatch_package.SortableSliceOfMaps)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛSortableSliceOfMaps;
[GoMethodHost(typeof(strategicpatch_package.SortableSliceOfScalars)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛSortableSliceOfScalars;
[GoMethodHost(typeof(strategicpatch_package.kindItem)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛkindItem;
[GoMethodHost(typeof(strategicpatch_package.sliceItem)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class strategicpatchᴛsliceItem;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class strategicpatchᴛFieldNotFoundError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this FieldNotFoundError e) => strategicpatch_package.Error⁔(e);
}
partial class strategicpatchᴛInvalidTypeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this InvalidTypeError e) => strategicpatch_package.Error⁔(e);
}
partial class strategicpatchᴛLookupPatchMetaError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this LookupPatchMetaError e) => strategicpatch_package.Error⁔(e);
}
partial class strategicpatchᴛPatchMeta {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> GetPatchStrategies(this ref PatchMeta pm) => strategicpatch_package.GetPatchStrategies⁔(ref pm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPatchStrategies(this ref PatchMeta pm, slice<@string> ps) => strategicpatch_package.SetPatchStrategies⁔(ref pm, ps);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetPatchMergeKey(this ref PatchMeta pm) => strategicpatch_package.GetPatchMergeKey⁔(ref pm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPatchMergeKey(this ref PatchMeta pm, @string pmk) => strategicpatch_package.SetPatchMergeKey⁔(ref pm, pmk);
}
partial class strategicpatchᴛPatchMetaFromOpenAPI {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForStruct(this PatchMetaFromOpenAPI s, @string key) => strategicpatch_package.LookupPatchMetadataForStruct⁔(s, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForSlice(this PatchMetaFromOpenAPI s, @string key) => strategicpatch_package.LookupPatchMetadataForSlice⁔(s, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Name(this PatchMetaFromOpenAPI s) => strategicpatch_package.Name⁔(s);
}
partial class strategicpatchᴛPatchMetaFromOpenAPIV3 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (PatchMetaFromOpenAPIV3, error) traverse(this PatchMetaFromOpenAPIV3 s, @string key) => strategicpatch_package.traverse⁔(s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForStruct(this PatchMetaFromOpenAPIV3 s, @string key) => strategicpatch_package.LookupPatchMetadataForStruct⁔(s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForSlice(this PatchMetaFromOpenAPIV3 s, @string key) => strategicpatch_package.LookupPatchMetadataForSlice⁔(s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this PatchMetaFromOpenAPIV3 s) => strategicpatch_package.Name⁔(s);
}
partial class strategicpatchᴛPatchMetaFromStruct {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForStruct(this PatchMetaFromStruct s, @string key) => strategicpatch_package.LookupPatchMetadataForStruct⁔(s, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForSlice(this PatchMetaFromStruct s, @string key) => strategicpatch_package.LookupPatchMetadataForSlice⁔(s, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Name(this PatchMetaFromStruct s) => strategicpatch_package.Name⁔(s);
}
partial class strategicpatchᴛSortableSliceOfMaps {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this SortableSliceOfMaps ss) => strategicpatch_package.Len⁔(ss);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Less(this SortableSliceOfMaps ss, nint i, nint j) => strategicpatch_package.Less⁔(ss, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Swap(this SortableSliceOfMaps ss, nint i, nint j) => strategicpatch_package.Swap⁔(ss, i, j);
}
partial class strategicpatchᴛSortableSliceOfScalars {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this SortableSliceOfScalars ss) => strategicpatch_package.Len⁔(ss);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Less(this SortableSliceOfScalars ss, nint i, nint j) => strategicpatch_package.Less⁔(ss, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Swap(this SortableSliceOfScalars ss, nint i, nint j) => strategicpatch_package.Swap⁔(ss, i, j);
}
partial class strategicpatchᴛkindItem {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Error(this ref kindItem item) => strategicpatch_package.Error⁔(ref item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<openapi.Path> Path(this ref kindItem item) => strategicpatch_package.Path⁔(ref item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void VisitPrimitive(this ref kindItem item, ж<openapi.Primitive> Ꮡschema) => strategicpatch_package.VisitPrimitive⁔(ref item, Ꮡschema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void VisitArray(this ref kindItem item, ж<openapi.Array> Ꮡschema) => strategicpatch_package.VisitArray⁔(ref item, Ꮡschema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void VisitMap(this ref kindItem item, ж<openapi.Map> Ꮡschema) => strategicpatch_package.VisitMap⁔(ref item, Ꮡschema);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void VisitReference(this ж<kindItem> Ꮡitem, openapi.Reference schema) => strategicpatch_package.VisitReference⁔(Ꮡitem, schema);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void VisitKind(this ref kindItem item, ж<openapi.Kind> Ꮡschema) => strategicpatch_package.VisitKind⁔(ref item, Ꮡschema);
}
partial class strategicpatchᴛsliceItem {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Error(this ref sliceItem item) => strategicpatch_package.Error⁔(ref item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<openapi.Path> Path(this ref sliceItem item) => strategicpatch_package.Path⁔(ref item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void VisitPrimitive(this ref sliceItem item, ж<openapi.Primitive> Ꮡschema) => strategicpatch_package.VisitPrimitive⁔(ref item, Ꮡschema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void VisitArray(this ref sliceItem item, ж<openapi.Array> Ꮡschema) => strategicpatch_package.VisitArray⁔(ref item, Ꮡschema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void VisitMap(this ref sliceItem item, ж<openapi.Map> Ꮡschema) => strategicpatch_package.VisitMap⁔(ref item, Ꮡschema);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void VisitReference(this ж<sliceItem> Ꮡitem, openapi.Reference schema) => strategicpatch_package.VisitReference⁔(Ꮡitem, schema);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void VisitKind(this ж<sliceItem> Ꮡitem, ж<openapi.Kind> Ꮡschema) => strategicpatch_package.VisitKind⁔(Ꮡitem, Ꮡschema);
}
// </MethodForwarders>
