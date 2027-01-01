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
using http = go.net.http_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = go.k8s.io.client_go.openapi_package;
using openapi_v2 = go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = go.k8s.io.client_go.rest_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using version = go.k8s.io.apimachinery.pkg.version_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.discovery.cached.disk_package;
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
[assembly: GoDynamicTypeLift("6b38732e696f2f636c69656e742d676f2f646973636f766572792f6361636865642f6469736b2e63616e63656c6572", "CancelRequest_canceler")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<CachedDiscoveryClient, go.k8s.io.client_go.discovery_package.CachedDiscoveryInterface>(Pointer = true)]
[assembly: GoImplement<CachedDiscoveryClient, go.k8s.io.client_go.discovery_package.CachedDiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<CachedDiscoveryClient, go.k8s.io.client_go.discovery_package.DiscoveryInterface>(Pointer = true)]
[assembly: GoImplement<CachedDiscoveryClient, go.k8s.io.client_go.discovery_package.DiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<cacheRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<os_package.File, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<sumDiskCache, go.k8s.io.client_go.third_party.forked.httpcache_package.Cache>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CachedDiscoveryClient))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIGroupList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIResourceList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.third_party.forked.httpcache_package.Transport))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/discovery/cached/disk/cached_discovery.go", "cached_discovery.cs", "AESMAYIAARCC6KKChIKCgoK4goKClIKCpoKmAAIQgqiCAAISgqqigoSCgoKCuIKCgpSCgqaCpqakgoKCgpSUgoKUpIKCpoKogoKmgoKUpqKCpoKCpoKClIKCgqaCgqaCgoKogoKCgpSqggACEoKqggACEoKqggACEIKoggACEIKogqiCqIKmpIKUhqYAAhKCqqKClAACEIKoooKUgoKCgoKEgoKmgpSYgqqCAAIYooaCqoKCrKiC", "413-415:1", "", "", "168:17")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/discovery/cached/disk/round_tripper.go", "round_tripper.cs", "ACxOgtyClKaCAAkGooiUuAAFIIKSgqaCgoKCpqyCgraCvog=", "", "", "46=Join/1/1/4")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.discovery.cached;

using static global::go.k8s.io.client_go.discovery.cached.disk_package;
using cachedopenapi = global::go.k8s.io.client_go.openapi.cached_package;
using context = global::go.context_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using http = global::go.net.http_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using openapi_v2 = global::go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;

[GoPackage("disk", ImportPath = "k8s.io/client-go/discovery/cached/disk")]
public static partial class disk_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("canceler")] internal partial interface CancelRequest_canceler {}
    internal partial struct cacheRoundTripper {}
    internal partial struct sumDiskCache {}
    [GoBoxViews] public partial struct CachedDiscoveryClient {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha256() => builtin.initPackage(typeof(crypto.sha256_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv2() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv2.openapi_v2_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸpeterbourgonꓸdiskv() => builtin.initPackage(typeof(github.com.peterbourgon.diskv_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscovery() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸdiscoveryꓸcachedꓸmemory() => builtin.initPackage(typeof(global::go.k8s.io.client_go.discovery.cached.memory_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.openapi_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapiꓸcached() => builtin.initPackage(typeof(global::go.k8s.io.client_go.openapi.cached_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸthird_partyꓸforkedꓸhttpcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.third_party.forked.httpcache_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(disk_package.CachedDiscoveryClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskᴛCachedDiscoveryClient;
[GoMethodHost(typeof(disk_package.cacheRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskᴛcacheRoundTripper;
[GoMethodHost(typeof(disk_package.sumDiskCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class diskᴛsumDiskCache;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class diskᴛCachedDiscoveryClient {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersion(this ж<CachedDiscoveryClient> Ꮡd, @string groupVersion) => disk_package.ServerResourcesForGroupVersion⁔(Ꮡd, groupVersion);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx, @string groupVersion) => disk_package.ServerResourcesForGroupVersionWithContext⁔(Ꮡd, ctx, groupVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.ServerGroupsAndResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.ServerGroupsAndResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<metav1.APIGroupList>, error) ServerGroups(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.ServerGroups⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.ServerGroupsWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) getCachedFile(this ж<CachedDiscoveryClient> Ꮡd, @string filename) => disk_package.getCachedFile⁔(Ꮡd, filename);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error writeCachedFile(this ж<CachedDiscoveryClient> Ꮡd, @string filename, runtime.Object obj) => disk_package.writeCachedFile⁔(Ꮡd, filename, obj);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static restclient.Interface RESTClient(this ref CachedDiscoveryClient d) => disk_package.RESTClient⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.ServerPreferredResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.ServerPreferredResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.ServerPreferredNamespacedResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.ServerPreferredNamespacedResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<version.Info>, error) ServerVersion(this ref CachedDiscoveryClient d) => disk_package.ServerVersion⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<version.Info>, error) ServerVersionWithContext(this ref CachedDiscoveryClient d, context.Context ctx) => disk_package.ServerVersionWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<openapi_v2.Document>, error) OpenAPISchema(this ref CachedDiscoveryClient d) => disk_package.OpenAPISchema⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext(this ref CachedDiscoveryClient d, context.Context ctx) => disk_package.OpenAPISchemaWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static openapi.Client OpenAPIV3(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.OpenAPIV3⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static openapi.ClientWithContext OpenAPIV3WithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.OpenAPIV3WithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<cachedopenapi.Client> openAPIV3(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.openAPIV3⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Fresh(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.Fresh⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool FreshWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.FreshWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Invalidate(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.Invalidate⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void InvalidateWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.InvalidateWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discovery.DiscoveryInterface WithLegacy(this ж<CachedDiscoveryClient> Ꮡd) => disk_package.WithLegacy⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static discovery.DiscoveryInterfaceWithContext WithLegacyWithContext(this ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) => disk_package.WithLegacyWithContext⁔(Ꮡd, ctx);
}
partial class diskᴛcacheRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Response>, error) RoundTrip(this ref cacheRoundTripper rt, ж<http.Request> Ꮡreq) => disk_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void CancelRequest(this ref cacheRoundTripper rt, ж<http.Request> Ꮡreq) => disk_package.CancelRequest⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref cacheRoundTripper rt) => disk_package.WrappedRoundTripper⁔(ref rt);
}
partial class diskᴛsumDiskCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, bool) Get(this ref sumDiskCache c, @string key) => disk_package.Get⁔(ref c, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this ref sumDiskCache c, @string key, slice<byte> response) => disk_package.Set⁔(ref c, key, response);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Delete(this ref sumDiskCache c, @string key) => disk_package.Delete⁔(ref c, key);
}
// </MethodForwarders>
