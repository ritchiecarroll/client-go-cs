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
using context = go.context_package;
using discovery = go.k8s.io.client_go.discovery_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = go.k8s.io.client_go.openapi_package;
using openapi_v2 = go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = go.k8s.io.client_go.rest_package;
using version = go.k8s.io.apimachinery.pkg.version_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.discovery.fake_package;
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
[assembly: GoImplement<FakeDiscovery, go.k8s.io.client_go.discovery_package.DiscoveryInterface>(Pointer = true)]
[assembly: GoImplement<FakeDiscovery, go.k8s.io.client_go.discovery_package.DiscoveryInterfaceWithContext>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIGroup))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIGroupList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIResourceList))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/discovery/fake/discovery.go", "discovery.cs", "AC9eggABEoKqoriClIKCpgAJHIKoooKClIKCpriClAACEoKqggACEoKqggACEoKqoriAgraUgoKClIKC7qbcgoKmAAISgqiigoKCgoKmgqaCAAIQgqiCrIKmgqqCrIKmgg==", "", "", "70=Sprintf/1/1/5")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.discovery;

using static global::go.k8s.io.client_go.discovery.fake_package;
using context = global::go.context_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using openapi_v2 = global::go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;

[GoPackage("fake", ImportPath = "k8s.io/client-go/discovery/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct FakeDiscovery {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv2() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv2.openapi_v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.openapi_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸversion() => builtin.initPackage(typeof(global::go.k8s.io.client_go.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtesting() => builtin.initPackage(typeof(global::go.k8s.io.client_go.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(fake_package.FakeDiscovery)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛFakeDiscovery;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛFakeDiscovery {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersion(this ж<FakeDiscovery> Ꮡc, @string groupVersion) => fake_package.ServerResourcesForGroupVersion⁔(Ꮡc, groupVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext(this ж<FakeDiscovery> Ꮡc, context.Context ctx, @string groupVersion) => fake_package.ServerResourcesForGroupVersionWithContext⁔(Ꮡc, ctx, groupVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources(this ж<FakeDiscovery> Ꮡc) => fake_package.ServerGroupsAndResources⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext(this ж<FakeDiscovery> Ꮡc, context.Context ctx) => fake_package.ServerGroupsAndResourcesWithContext⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources(this ref FakeDiscovery c) => fake_package.ServerPreferredResources⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext(this ref FakeDiscovery c, context.Context ctx) => fake_package.ServerPreferredResourcesWithContext⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources(this ref FakeDiscovery c) => fake_package.ServerPreferredNamespacedResources⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext(this ref FakeDiscovery c, context.Context ctx) => fake_package.ServerPreferredNamespacedResourcesWithContext⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIGroupList>, error) ServerGroups(this ж<FakeDiscovery> Ꮡc) => fake_package.ServerGroups⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext(this ж<FakeDiscovery> Ꮡc, context.Context ctx) => fake_package.ServerGroupsWithContext⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<version.Info>, error) ServerVersion(this ж<FakeDiscovery> Ꮡc) => fake_package.ServerVersion⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<version.Info>, error) ServerVersionWithContext(this ж<FakeDiscovery> Ꮡc, context.Context ctx) => fake_package.ServerVersionWithContext⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<openapi_v2.Document>, error) OpenAPISchema(this ref FakeDiscovery c) => fake_package.OpenAPISchema⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext(this ref FakeDiscovery c, context.Context ctx) => fake_package.OpenAPISchemaWithContext⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static openapi.Client OpenAPIV3(this ref FakeDiscovery c) => fake_package.OpenAPIV3⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static openapi.ClientWithContext OpenAPIV3WithContext(this ref FakeDiscovery c, context.Context ctx) => fake_package.OpenAPIV3WithContext⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static restclient.Interface RESTClient(this ref FakeDiscovery c) => fake_package.RESTClient⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discovery.DiscoveryInterface WithLegacy(this ref FakeDiscovery c) => fake_package.WithLegacy⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discovery.DiscoveryInterfaceWithContext WithLegacyWithContext(this ref FakeDiscovery c, context.Context ctx) => fake_package.WithLegacyWithContext⁔(ref c, ctx);
}
// </MethodForwarders>
