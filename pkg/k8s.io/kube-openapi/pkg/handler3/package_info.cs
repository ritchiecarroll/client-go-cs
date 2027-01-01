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
using cached = go.k8s.io.kube_openapi.pkg.cached_package;
using common = go.k8s.io.kube_openapi.pkg.common_package;
using http = go.net.http_package;
using spec3 = go.k8s.io.kube_openapi.pkg.spec3_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.kube_openapi.pkg.handler3_package;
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
[assembly: GoImplement(typeof(go.k8s.io.kube_openapi.pkg.cached_package.LastSuccess<>), typeof(go.k8s.io.kube_openapi.pkg.cached_package.Value<>), Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.ReadSeeker>(Pointer = true)]
[assembly: GoImplement<go.net.http_package.HandlerFunc, go.net.http_package.Handler>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(OpenAPIService))]
[assembly: GoFieldAccess(typeof(OpenAPIV3Discovery))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(openAPIV3Group))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/kube-openapi@v0.0.0-20260721132016-d427ff9ee9ad/pkg/handler3/handler.go", "handler.cs", "AD58goKClAANHoKCgoKUgoKUlIKClIKClJSmggAIGoKClKaCgoKCgqiCgoSCpoKCgpSCgoKClMiCgpS4ooKCgoKUlIKkgqTKooKCgpSUgpSCpqKCgoSClIKCgoKClIKCAAgGooKUgoKUgpSCpgAFFIKCgpSClIKClpaUgoKCgpqWhpSCpoKmgoKC", "84-93:1;94-103:2;150-165:1", "", "150=constructServerRelativeURL/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.kube_openapi.pkg;

using static global::go.k8s.io.kube_openapi.pkg.handler3_package;
using cached = global::go.k8s.io.kube_openapi.pkg.cached_package;
using common = global::go.k8s.io.kube_openapi.pkg.common_package;
using http = global::go.net.http_package;
using spec3 = global::go.k8s.io.kube_openapi.pkg.spec3_package;
using time = global::go.time_package;

[GoPackage("handler3", ImportPath = "k8s.io/kube-openapi/pkg/handler3")]
public static partial class handler3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct HandleGroupVersion_accepted {}
    [GoBoxViews] internal partial struct openAPIV3Group {}
    internal partial struct timedSpec {}
    [GoBoxViews] public partial struct OpenAPIService {}
    public partial struct OpenAPIV3Discovery {}
    public partial struct OpenAPIV3DiscoveryGroupVersion {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha512() => builtin.initPackage(typeof(crypto.sha512_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv3() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv3.openapi_v3_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸuuid() => builtin.initPackage(typeof(github.com.google.uuid_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmunnerzꓸgoautoneg() => builtin.initPackage(typeof(github.com.munnerz.goautoneg_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸproto() => builtin.initPackage(typeof(google.golang.org.protobuf.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸcached() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.cached_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸcommon() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.common_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸspec3() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.spec3_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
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
[GoMethodHost(typeof(handler3_package.OpenAPIService)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class handler3ᴛOpenAPIService;
[GoMethodHost(typeof(handler3_package.openAPIV3Group)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class handler3ᴛopenAPIV3Group;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class handler3ᴛOpenAPIService {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static cached.Value<timedSpec> buildDiscoveryCacheLocked(this ref OpenAPIService o) => handler3_package.buildDiscoveryCacheLocked⁔(ref o);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, @string, time.Time, error) getSingleGroupBytes(this ж<OpenAPIService> Ꮡo, @string getType, @string group) => handler3_package.getSingleGroupBytes⁔(Ꮡo, getType, group);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UpdateGroupVersionLazy(this ж<OpenAPIService> Ꮡo, @string group, cached.Value<ж<spec3.OpenAPI>> openapi) => handler3_package.UpdateGroupVersionLazy⁔(Ꮡo, group, openapi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UpdateGroupVersion(this ж<OpenAPIService> Ꮡo, @string group, ж<spec3.OpenAPI> Ꮡopenapi) => handler3_package.UpdateGroupVersion⁔(Ꮡo, group, Ꮡopenapi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeleteGroupVersion(this ж<OpenAPIService> Ꮡo, @string group) => handler3_package.DeleteGroupVersion⁔(Ꮡo, group);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void HandleDiscovery(this ж<OpenAPIService> Ꮡo, http.ResponseWriter w, ж<http.Request> Ꮡr) => handler3_package.HandleDiscovery⁔(Ꮡo, w, Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void HandleGroupVersion(this ж<OpenAPIService> Ꮡo, http.ResponseWriter w, ж<http.Request> Ꮡr) => handler3_package.HandleGroupVersion⁔(Ꮡo, w, Ꮡr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error RegisterOpenAPIV3VersionedService(this ж<OpenAPIService> Ꮡo, @string servePath, common.PathHandlerByGroupVersion handler) => handler3_package.RegisterOpenAPIV3VersionedService⁔(Ꮡo, servePath, handler);
}
partial class handler3ᴛopenAPIV3Group {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UpdateSpec(this ж<openAPIV3Group> Ꮡo, cached.Value<ж<spec3.OpenAPI>> openapi) => handler3_package.UpdateSpec⁔(Ꮡo, openapi);
}
// </MethodForwarders>
