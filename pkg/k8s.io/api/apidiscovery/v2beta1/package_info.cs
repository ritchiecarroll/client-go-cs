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
using static go.k8s.io.api.apidiscovery.v2beta1_package;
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
[assembly: GoImplement<APIGroupDiscovery, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
[assembly: GoImplement<APIGroupDiscoveryList, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(APIGroupDiscovery))]
[assembly: GoFieldAccess(typeof(APIGroupDiscoveryList))]
[assembly: GoFieldAccess(typeof(APIResourceDiscovery))]
[assembly: GoFieldAccess(typeof(APISubresourceDiscovery))]
[assembly: GoFieldAccess(typeof(APIVersionDiscovery))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apidiscovery/v2beta1/generated.pb.go", "generated.pb.cs", "ABxElJSUlJSygoKCgpSmgoKmooKCgoKCgoKCgpSClIKmgoKClIKUgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKUgpSCpoKCgpSClIKCpsKCgoKClKaigqaCgoKCgoKCgoKClIKUgqaCgoKCgoKmgoKCgoKCpoKCgoKCgqaCgoKCgoKCgoKCgoKCgpSClIKUgoKCgoKmwoKCgoKUpqKCpoKCgoKCgoKCgoKCpoKCgoKClIKUgqaCgoKClIKUgpSCgoKCgqbCgoKCgpSmooKmgoKCgoKCgoKCgoKCgoKClIKUgqaCgoKCgqaCgoKCgoKUgpSygpSCgoKCgrKCpqaygpSCgoKCgrKCpqaygpSCgoKCgoKUgoKCgoKCgqaCgoKmgoKCpoKygqamsoKUgoKCgoKClIKygqaCgoKmprKClIKCgoKCsoKmgoKmgpSClKKClIKylILKlKKClIKylILKlKKClIKylIIAChaUooKUgoKUgu6UooKUgrKUgtyUgoKClIKUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgpSCgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKCgpSClJSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgpSAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSClIKCgpSClIKCgoKmgoKUgoKUgpSCtIKUgoKClIKUgoKCgqaClIKClIKUgoCCpLSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSClICCpLSClIKCgpSClIKCgoKmgpSCgpSClIKAgqS0gpSCgoKUgpSCgoKCpoKClIKClIKUgrSCgoKUgpSClNiClJSCgoKCgoKCgpSClIKCgoKmgoKClIKUlIKUgoKClIKUgoKCgqaCgpSCgpSClIK0gpSCgoKUgpSCgoKCpoKUgoKUgpSCgIKktIKUgoKClIKUgoKCgqaCgpSCgpSClIK0goKClIKUgpTYgpSUgoKCgoKCgoKUgpSCgoKCpoKUgoKUgpSCgti0goKClIKUgoKCgqaClLS0gpS0tKSClIKmqIKC", "", "", "547=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;568=Sprintf/1/1/1,Replace/1/2/1,Replace/2/2/1;589=Sprintf/1/7/1,Sprintf/2/7/2,Replace/1/1/2,Sprintf/3/7/3,Sprintf/4/7/4,Sprintf/5/7/5,Sprintf/6/7/6,Sprintf/7/7/7;613=Sprintf/1/3/1,Sprintf/2/3/2,Replace/1/1/2,Sprintf/3/3/4;636=Sprintf/1/2/1,Sprintf/2/2/3")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apidiscovery/v2beta1/register.go", "register.cs", "ABw6poKogsqkmKKogg==")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apidiscovery/v2beta1/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABg8soKCgoKCgoKmqIKClIKCqIKClKiygoKCgoKCgqaogoKUgoKogoKUqLKCgoKClIKCgpSCgoKUgoKClIKCgoKmqIKClIKCqLKCgoKClIKCgpSCgoKUqIKClIKCqLKCgoKCgqaogoKUgoI=")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apidiscovery/v2beta1/zz_generated.model_name.go", "zz_generated.model_name.cs", "ABQygqiCqIKogqiC")]
[assembly: GoPositionMap("k8s.io/api@v0.37.0/apidiscovery/v2beta1/zz_generated.prerelease-lifecycle.go", "zz_generated.prerelease-lifecycle.cs", "ABQ0gqqCqoKqgqqCqoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.api.apidiscovery;

using static global::go.k8s.io.api.apidiscovery.v2beta1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("v2beta1", ImportPath = "k8s.io/api/apidiscovery/v2beta1")]
public static partial class v2beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] public partial struct APIGroupDiscovery {}
    [GoBoxViews] public partial struct APIGroupDiscoveryList {}
    [GoBoxViews] public partial struct APIResourceDiscovery {}
    [GoBoxViews] public partial struct APISubresourceDiscovery {}
    [GoBoxViews] public partial struct APIVersionDiscovery {}
    public partial struct DiscoveryFreshness {}
    public partial struct ResourceScope {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v2beta1_package.APIGroupDiscovery)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2beta1ᴛAPIGroupDiscovery;
[GoMethodHost(typeof(v2beta1_package.APIGroupDiscoveryList)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2beta1ᴛAPIGroupDiscoveryList;
[GoMethodHost(typeof(v2beta1_package.APIResourceDiscovery)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2beta1ᴛAPIResourceDiscovery;
[GoMethodHost(typeof(v2beta1_package.APISubresourceDiscovery)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2beta1ᴛAPISubresourceDiscovery;
[GoMethodHost(typeof(v2beta1_package.APIVersionDiscovery)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2beta1ᴛAPIVersionDiscovery;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v2beta1ᴛAPIGroupDiscovery {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIGroupDiscovery m) => v2beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIGroupDiscovery> Ꮡm) => v2beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIGroupDiscovery> Ꮡm, slice<byte> dAtA) => v2beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ж<APIGroupDiscovery> Ꮡm, slice<byte> dAtA) => v2beta1_package.MarshalToSizedBuffer⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIGroupDiscovery> Ꮡm) => v2beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIGroupDiscovery> Ꮡthis) => v2beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIGroupDiscovery m, slice<byte> dAtA) => v2beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIGroupDiscovery> Ꮡin, ж<APIGroupDiscovery> Ꮡout) => v2beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIGroupDiscovery> DeepCopy(this ж<APIGroupDiscovery> Ꮡin) => v2beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<APIGroupDiscovery> Ꮡin) => v2beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIGroupDiscovery @in) => v2beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref APIGroupDiscovery @in) => v2beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref APIGroupDiscovery @in) => v2beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref APIGroupDiscovery @in) => v2beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v2beta1ᴛAPIGroupDiscoveryList {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIGroupDiscoveryList m) => v2beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIGroupDiscoveryList> Ꮡm) => v2beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIGroupDiscoveryList> Ꮡm, slice<byte> dAtA) => v2beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIGroupDiscoveryList m, slice<byte> dAtA) => v2beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIGroupDiscoveryList> Ꮡm) => v2beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIGroupDiscoveryList> Ꮡthis) => v2beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIGroupDiscoveryList m, slice<byte> dAtA) => v2beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIGroupDiscoveryList> Ꮡin, ж<APIGroupDiscoveryList> Ꮡout) => v2beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIGroupDiscoveryList> DeepCopy(this ж<APIGroupDiscoveryList> Ꮡin) => v2beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static runtime.Object DeepCopyObject(this ж<APIGroupDiscoveryList> Ꮡin) => v2beta1_package.DeepCopyObject⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIGroupDiscoveryList @in) => v2beta1_package.OpenAPIModelName⁔(@in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleIntroduced(this ref APIGroupDiscoveryList @in) => v2beta1_package.APILifecycleIntroduced⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleDeprecated(this ref APIGroupDiscoveryList @in) => v2beta1_package.APILifecycleDeprecated⁔(ref @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint major, nint minor) APILifecycleRemoved(this ref APIGroupDiscoveryList @in) => v2beta1_package.APILifecycleRemoved⁔(ref @in);
}
partial class v2beta1ᴛAPIResourceDiscovery {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIResourceDiscovery m) => v2beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIResourceDiscovery> Ꮡm) => v2beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIResourceDiscovery> Ꮡm, slice<byte> dAtA) => v2beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIResourceDiscovery m, slice<byte> dAtA) => v2beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIResourceDiscovery> Ꮡm) => v2beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIResourceDiscovery> Ꮡthis) => v2beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIResourceDiscovery m, slice<byte> dAtA) => v2beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIResourceDiscovery> Ꮡin, ж<APIResourceDiscovery> Ꮡout) => v2beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIResourceDiscovery> DeepCopy(this ж<APIResourceDiscovery> Ꮡin) => v2beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIResourceDiscovery @in) => v2beta1_package.OpenAPIModelName⁔(@in);
}
partial class v2beta1ᴛAPISubresourceDiscovery {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APISubresourceDiscovery m) => v2beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APISubresourceDiscovery> Ꮡm) => v2beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APISubresourceDiscovery> Ꮡm, slice<byte> dAtA) => v2beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APISubresourceDiscovery m, slice<byte> dAtA) => v2beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APISubresourceDiscovery> Ꮡm) => v2beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APISubresourceDiscovery> Ꮡthis) => v2beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APISubresourceDiscovery m, slice<byte> dAtA) => v2beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APISubresourceDiscovery> Ꮡin, ж<APISubresourceDiscovery> Ꮡout) => v2beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APISubresourceDiscovery> DeepCopy(this ж<APISubresourceDiscovery> Ꮡin) => v2beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APISubresourceDiscovery @in) => v2beta1_package.OpenAPIModelName⁔(@in);
}
partial class v2beta1ᴛAPIVersionDiscovery {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ref APIVersionDiscovery m) => v2beta1_package.Reset⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> dAtA, error err) Marshal(this ж<APIVersionDiscovery> Ꮡm) => v2beta1_package.Marshal⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalTo(this ж<APIVersionDiscovery> Ꮡm, slice<byte> dAtA) => v2beta1_package.MarshalTo⁔(Ꮡm, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) MarshalToSizedBuffer(this ref APIVersionDiscovery m, slice<byte> dAtA) => v2beta1_package.MarshalToSizedBuffer⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Size(this ж<APIVersionDiscovery> Ꮡm) => v2beta1_package.Size⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<APIVersionDiscovery> Ꮡthis) => v2beta1_package.String⁔(Ꮡthis);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Unmarshal(this ref APIVersionDiscovery m, slice<byte> dAtA) => v2beta1_package.Unmarshal⁔(ref m, dAtA);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<APIVersionDiscovery> Ꮡin, ж<APIVersionDiscovery> Ꮡout) => v2beta1_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<APIVersionDiscovery> DeepCopy(this ж<APIVersionDiscovery> Ꮡin) => v2beta1_package.DeepCopy⁔(Ꮡin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string OpenAPIModelName(this APIVersionDiscovery @in) => v2beta1_package.OpenAPIModelName⁔(@in);
}
// </MethodForwarders>
