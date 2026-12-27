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
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.api.node.v1alpha1_package;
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
[assembly: GoImplement<RuntimeClass, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<RuntimeClassList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Overhead))]
[assembly: GoFieldAccess(typeof(RuntimeClass))]
[assembly: GoFieldAccess(typeof(RuntimeClassList))]
[assembly: GoFieldAccess(typeof(RuntimeClassSpec))]
[assembly: GoFieldAccess(typeof(Scheduling))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/node/v1alpha1/generated.pb.go", "generated.pb.cs", "ACNMlJSUlJTCgoKCgpSmooKmgoKCgoKCgoKUgoKCgoKCgpSClIKCgoKCgoKCgqamsoKCgoKUpoKCpqKCgoKCgoKClIKUgoKCgoKUgpSCgqbCgoKCgpSmooKmgoKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgpSClIKUgoKCgpSClIKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSCgoKCgoKCgoKCgoKCgoKCpqaCgoKCgoKUgpSygpSCgoKygoKCgqamooKUgoKCgoKCprKClIKCgoKCsoKmprKClIKCgoKCgpSCgpSmsoKUgoKCgoKCgqaCsoKmpoKUgpSigpSCgpSCgoKUgriUooKUypSigpSCspSCypSigpTclKKClIKClIKCgpSCgoKUgsqUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClIKUgoKCgoKCgpSClIKCgoKmgoKCgoKUgpSCgoKCpoKClIKClIKUgoKCgoKClIKUgoKCgqaClIKClIKUgoKUlIKCgpSClIKUpoK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClICCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaClIKClIKUgIKktIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKUgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaCgoKUgpSUgpSCgoKUgpSCgoKCpoKUgoKUgpSClIKCgoKCgoKUgpSCgoKCpoKCgoKClIKUgoKCgqaCgpSCgpSClIKCgoKCgpSClIKCgoKmgoKUgoKUgpSClIKCgpSClIKUpoK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKCgpSClIKU2IKUlIKCgoKCgoKClIKUgoKCgqaClIKClIKUgoLYtIKCgpSClIKCgoKmgpS0tIKUtLSkgpSCpqiCgg==", "", "", "488=Sprintf/1/1/1,Replace/1/4/1,Replace/2/4/1,String/1/1/2,Replace/3/4/2,Replace/4/4/2;509=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;522=Sprintf/1/1/1,String/1/2/2,Replace/1/2/2,String/2/2/3,Replace/2/2/3")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/node/v1alpha1/register.go", "register.cs", "ABw6poLKpJiiuoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/node/v1alpha1/types_swagger_doc_generated.go", "types_swagger_doc_generated.cs", "ABQ8yoKm3IKm3IKm7oKm3II=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/node/v1alpha1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABs8soKCgoKCtqiCgpSCgqiygoKCgqiCgpSCgqiCgpSosoKCgoKCgoKmqIKClIKCqIKClKiygoKCgpSCgoKUqIKClIKCqLKCgoKCgqaCgoKCpqiCgpSCgg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/node/v1alpha1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.node;

using static global::go.k8s.io.api.node.v1alpha1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/api/node/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct Overhead {}
    [GoBoxViews] public partial struct RuntimeClass {}
    [GoBoxViews] public partial struct RuntimeClassList {}
    [GoBoxViews] public partial struct RuntimeClassSpec {}
    [GoBoxViews] public partial struct Scheduling {}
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
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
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
[GoMethodHost(typeof(v1alpha1_package.Overhead)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛOverhead;
[GoMethodHost(typeof(v1alpha1_package.RuntimeClass)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRuntimeClass;
[GoMethodHost(typeof(v1alpha1_package.RuntimeClassList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRuntimeClassList;
[GoMethodHost(typeof(v1alpha1_package.RuntimeClassSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRuntimeClassSpec;
[GoMethodHost(typeof(v1alpha1_package.Scheduling)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛScheduling;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛOverhead {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Overhead m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Overhead> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Overhead> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Overhead m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Overhead> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Overhead> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Overhead m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Overhead _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Overhead> Ꮡin, ж<Overhead> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Overhead> DeepCopy(this ж<Overhead> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Overhead @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha1ᴛRuntimeClass {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RuntimeClass m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RuntimeClass> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RuntimeClass> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<RuntimeClass> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RuntimeClass> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RuntimeClass> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RuntimeClass m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this RuntimeClass _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<RuntimeClass> Ꮡin, ж<RuntimeClass> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuntimeClass> DeepCopy(this ж<RuntimeClass> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<RuntimeClass> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RuntimeClass @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha1ᴛRuntimeClassList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RuntimeClassList m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RuntimeClassList> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RuntimeClassList> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref RuntimeClassList m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RuntimeClassList> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RuntimeClassList> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RuntimeClassList m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this RuntimeClassList _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<RuntimeClassList> Ꮡin, ж<RuntimeClassList> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuntimeClassList> DeepCopy(this ж<RuntimeClassList> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<RuntimeClassList> Ꮡin) => v1alpha1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RuntimeClassList @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha1ᴛRuntimeClassSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref RuntimeClassSpec m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<RuntimeClassSpec> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<RuntimeClassSpec> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref RuntimeClassSpec m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<RuntimeClassSpec> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<RuntimeClassSpec> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref RuntimeClassSpec m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this RuntimeClassSpec _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<RuntimeClassSpec> Ꮡin, ж<RuntimeClassSpec> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RuntimeClassSpec> DeepCopy(this ж<RuntimeClassSpec> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this RuntimeClassSpec @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
partial class v1alpha1ᴛScheduling {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref Scheduling m) => v1alpha1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<Scheduling> Ꮡm) => v1alpha1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<Scheduling> Ꮡm, slice<byte> dAtA) => v1alpha1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref Scheduling m, slice<byte> dAtA) => v1alpha1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<Scheduling> Ꮡm) => v1alpha1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Scheduling> Ꮡthis) => v1alpha1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref Scheduling m, slice<byte> dAtA) => v1alpha1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<@string, @string> SwaggerDoc(this Scheduling _) => v1alpha1_package.SwaggerDoc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<Scheduling> Ꮡin, ж<Scheduling> Ꮡout) => v1alpha1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Scheduling> DeepCopy(this ж<Scheduling> Ꮡin) => v1alpha1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this Scheduling @in) => v1alpha1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
