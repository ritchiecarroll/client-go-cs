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
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using typed = go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.managedfields_package;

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
[assembly: GoTypeAlias("FieldManager", "go.k8s.io.apimachinery.pkg.util.managedfields.internal_package.FieldManager")]
[assembly: GoTypeAlias("TypeConverter", "go.k8s.io.apimachinery.pkg.util.managedfields.internal_package.TypeConverter")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(GvkParser))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package.Unstructured))]
[assembly: GoFieldAccess(typeof(go.sigs.k8s.io.structured_merge_diff.v6.schema_package.Schema))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/extract.go", "extract.cs", "ACZogoKCpoKClIKClIKCgqaCgoKqgoKUgpSmgoKCgqamgpS0")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/fieldmanager.go", "fieldmanager.cs", "ACJIgoKClKyigoKUpoKC")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/gvkparser.go", "gvkparser.cs", "ACZUooKClIKsgoKClKaCgoKClIKCgoKClLj4gpSWgoKogoKmhoKClIKClIKClIKCpu4=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/scalehandler.go", "scalehandler.cs", "ACQ+ggAJIIIABhqCgoKmgoKClIKmgsyCuKqCgoKUlIKClJSClISUgqyCgoKmhJSCuoKogoK4goKUyoKmpoKCgpSCgpQ=", "", "", "72=NewSet/1/1/1,String/1/1/2,Applied/1/1/3;118=APIVersion/1/1/2,Applied/1/1/3;136=String/1/2/1,NewSet/1/1/1,String/2/2/2,Applied/1/1/3")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/managedfields/typeconverter.go", "typeconverter.cs", "AB9IggACFoKqgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using typed = global::go.sigs.k8s.io.structured_merge_diff.v6.typed_package;

[GoPackage("managedfields", ImportPath = "k8s.io/apimachinery/pkg/util/managedfields")]
public static partial class managedfields_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct GvkParser {}
    public partial struct ResourcePathMappings {}
    public partial struct ScaleHandler {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1ꓸunstructured() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸmeta() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.meta_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfieldsꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸschemaconv() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.schemaconv_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸutilꓸproto() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.util.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸvalidationꓸspec() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.validation.spec_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸfieldpath() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.fieldpath_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸschema() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸstructured_merge_diffꓸv6ꓸtyped() => builtin.initPackage(typeof(sigs.k8s.io.structured_merge_diff.v6.typed_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(managedfields_package.GvkParser)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class managedfieldsᴛGvkParser;
[GoMethodHost(typeof(managedfields_package.ScaleHandler)), global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] public static partial class managedfieldsᴛScaleHandler;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class managedfieldsᴛGvkParser {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static ж<typed.ParseableType> Type(this ж<GvkParser> Ꮡp, schema.GroupVersionKind gvk) => managedfields_package.Type⁔(Ꮡp, gvk);
}
partial class managedfieldsᴛScaleHandler {
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<metav1.ManagedFieldsEntry>, error) ToSubresource(this ref ScaleHandler h) => managedfields_package.ToSubresource⁔(ref h);
    [global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining), global::System.Diagnostics.StackTraceHidden, global::System.Diagnostics.DebuggerStepThrough] public static (slice<metav1.ManagedFieldsEntry>, error) ToParent(this ref ScaleHandler h, slice<metav1.ManagedFieldsEntry> scaleEntries) => managedfields_package.ToParent⁔(ref h, scaleEntries);
}
// </MethodForwarders>
