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
using cachedopenapi = go.k8s.io.client_go.openapi.cached_package;
using context = go.context_package;
using discovery = go.k8s.io.client_go.discovery_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = go.k8s.io.client_go.openapi_package;
using openapi_v2 = go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = go.k8s.io.client_go.rest_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using version = go.k8s.io.apimachinery.pkg.version_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.discovery.cached.memory_package;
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
[assembly: GoImplement<emptyResponseError, error>(Pointer = true)]
[assembly: GoImplement<memCacheClient, go.k8s.io.client_go.discovery_package.CachedDiscoveryInterface>(Pointer = true)]
[assembly: GoImplement<memCacheClient, go.k8s.io.client_go.discovery_package.CachedDiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<memCacheClient, go.k8s.io.client_go.discovery_package.DiscoveryInterface>(Pointer = true)]
[assembly: GoImplement<memCacheClient, go.k8s.io.client_go.discovery_package.DiscoveryInterfaceWithContext>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(cacheEntry))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIGroupList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIResourceList))]
[assembly: GoFieldAccess(typeof(memCacheClient))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/discovery/cached/memory/memcache.go", "memcache.cs", "AD5+AAUQgqaCmoKCgpSmhIKmgqaCpqiCqKKCgoKCpoKCpoKChISUpoKmAAIQgqiCAAIUgqyigIK2gpSCgqiCgoKCgoKCgpSClLisgqaCgoKUpoKsgqaCrIKmgqyCpoKsgqaCrIKmgqakgpSCpqyCpqKCiAACEoKqooKCgoKCgoKChIKCgqaClJiogpSChIKCpoKCgoKEgoKCpoKkgoKmlIKCpoKCgoKCgoKykpSChISUuIKSgqaUgoKmgoKClIKUAAISgqqCAAIYggACEIKmgg==", "392-410:1", "", "", "345:29")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.discovery.cached;

using static global::go.k8s.io.client_go.discovery.cached.memory_package;
using cachedopenapi = global::go.k8s.io.client_go.openapi.cached_package;
using context = global::go.context_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using openapi_v2 = global::go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;

[GoPackage("memory", ImportPath = "k8s.io/client-go/discovery/cached/memory")]
public static partial class memory_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct cacheEntry {}
    internal partial struct emptyResponseError {}
    [GoBoxViews] internal partial struct memCacheClient {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv2() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv2.openapi_v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.openapi_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapiꓸcached() => builtin.initPackage(typeof(global::go.k8s.io.client_go.openapi.cached_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyscall() => builtin.initPackage(typeof(syscall_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(memory_package.emptyResponseError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class memoryᴛemptyResponseError;
[GoMethodHost(typeof(memory_package.memCacheClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class memoryᴛmemCacheClient;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class memoryᴛemptyResponseError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref emptyResponseError e) => memory_package.Error⁔(ref e);
}
partial class memoryᴛmemCacheClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersion(this ж<memCacheClient> Ꮡd, @string groupVersion) => memory_package.ServerResourcesForGroupVersion⁔(Ꮡd, groupVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx, @string groupVersion) => memory_package.ServerResourcesForGroupVersionWithContext⁔(Ꮡd, ctx, groupVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources(this ж<memCacheClient> Ꮡd) => memory_package.ServerGroupsAndResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.ServerGroupsAndResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResources(this ж<memCacheClient> Ꮡd) => memory_package.GroupsAndMaybeResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResourcesWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.GroupsAndMaybeResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.APIGroupList>, error) ServerGroups(this ж<memCacheClient> Ꮡd) => memory_package.ServerGroups⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.ServerGroupsWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static restclient.Interface RESTClient(this ref memCacheClient d) => memory_package.RESTClient⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources(this ж<memCacheClient> Ꮡd) => memory_package.ServerPreferredResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.ServerPreferredResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources(this ж<memCacheClient> Ꮡd) => memory_package.ServerPreferredNamespacedResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.ServerPreferredNamespacedResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<version.Info>, error) ServerVersion(this ref memCacheClient d) => memory_package.ServerVersion⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<version.Info>, error) ServerVersionWithContext(this ref memCacheClient d, context.Context ctx) => memory_package.ServerVersionWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<openapi_v2.Document>, error) OpenAPISchema(this ref memCacheClient d) => memory_package.OpenAPISchema⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext(this ref memCacheClient d, context.Context ctx) => memory_package.OpenAPISchemaWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static openapi.Client OpenAPIV3(this ж<memCacheClient> Ꮡd) => memory_package.OpenAPIV3⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static openapi.ClientWithContext OpenAPIV3WithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.OpenAPIV3WithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<cachedopenapi.Client> openAPIV3(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.openAPIV3⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Fresh(this ж<memCacheClient> Ꮡd) => memory_package.Fresh⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool FreshWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.FreshWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Invalidate(this ж<memCacheClient> Ꮡd) => memory_package.Invalidate⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void InvalidateWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.InvalidateWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error refreshLocked(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.refreshLocked⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<metav1.APIResourceList>, error) serverResourcesForGroupVersion(this ref memCacheClient d, context.Context ctx, @string groupVersion) => memory_package.serverResourcesForGroupVersion⁔(ref d, ctx, groupVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static discovery.DiscoveryInterface WithLegacy(this ж<memCacheClient> Ꮡd) => memory_package.WithLegacy⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static discovery.DiscoveryInterfaceWithContext WithLegacyWithContext(this ж<memCacheClient> Ꮡd, context.Context ctx) => memory_package.WithLegacyWithContext⁔(Ꮡd, ctx);
}
// </MethodForwarders>
