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
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = go.k8s.io.client_go.openapi_package;
using openapi_v2 = go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = go.k8s.io.client_go.rest_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using version = go.k8s.io.apimachinery.pkg.version_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.discovery_package;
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
[assembly: GoImplement<DiscoveryClient, AggregatedDiscoveryInterface>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, AggregatedDiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, DiscoveryInterface>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, DiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, DiscoveryInterfaces>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, OpenAPISchemaInterface>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, OpenAPISchemaInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, OpenAPIV3SchemaInterface>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, OpenAPIV3SchemaInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, ServerGroupsInterface>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, ServerGroupsInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, ServerResourcesInterface>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, ServerResourcesInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, ServerVersionInterface>(Pointer = true)]
[assembly: GoImplement<DiscoveryClient, ServerVersionInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<ErrGroupDiscoveryFailed, error>(Pointer = true)]
[assembly: GoImplement<ResourcePredicateFunc, ResourcePredicate>]
[assembly: GoImplement<StaleGroupVersionError, error>]
[assembly: GoImplement<SupportsAllVerbs, ResourcePredicate>(Pointer = true)]
[assembly: GoImplement<SupportsAllVerbs, ResourcePredicate>]
[assembly: GoImplement<aggregatedDiscoveryInterfaceWrapper, AggregatedDiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<aggregatedDiscoveryInterfaceWrapper, DiscoveryInterfaceWithContext>(Promoted = true)]
[assembly: GoImplement<aggregatedDiscoveryInterfaceWrapper, DiscoveryInterfaceWithContext>]
[assembly: GoImplement<cachedDiscoveryInterfaceWrapper, CachedDiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<cachedDiscoveryInterfaceWrapper, DiscoveryInterfaceWithContext>(Promoted = true)]
[assembly: GoImplement<cachedDiscoveryInterfaceWrapper, DiscoveryInterfaceWithContext>]
[assembly: GoImplement<discoveryInterfaceWrapper, DiscoveryInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<discoveryInterfaceWrapper, OpenAPISchemaInterfaceWithContext>(Promoted = true)]
[assembly: GoImplement<discoveryInterfaceWrapper, OpenAPISchemaInterfaceWithContext>]
[assembly: GoImplement<discoveryInterfaceWrapper, OpenAPIV3SchemaInterfaceWithContext>(Promoted = true)]
[assembly: GoImplement<discoveryInterfaceWrapper, OpenAPIV3SchemaInterfaceWithContext>]
[assembly: GoImplement<discoveryInterfaceWrapper, ServerGroupsInterfaceWithContext>(Promoted = true)]
[assembly: GoImplement<discoveryInterfaceWrapper, ServerGroupsInterfaceWithContext>]
[assembly: GoImplement<discoveryInterfaceWrapper, ServerResourcesInterfaceWithContext>(Promoted = true)]
[assembly: GoImplement<discoveryInterfaceWrapper, ServerResourcesInterfaceWithContext>]
[assembly: GoImplement<discoveryInterfaceWrapper, ServerVersionInterfaceWithContext>(Promoted = true)]
[assembly: GoImplement<discoveryInterfaceWrapper, ServerVersionInterfaceWithContext>]
[assembly: GoImplement<openAPIClientWrapper, go.k8s.io.client_go.openapi_package.ClientWithContext>(Pointer = true)]
[assembly: GoImplement<openAPISchemaInterfaceWrapper, OpenAPISchemaInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<openAPIV3SchemaInterfaceWrapper, OpenAPIV3SchemaInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<serverGroupsInterfaceWrapper, ServerGroupsInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<serverResourcesInterfaceWrapper, ServerResourcesInterfaceWithContext>(Pointer = true)]
[assembly: GoImplement<serverVersionInterfaceWrapper, ServerVersionInterfaceWithContext>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ErrGroupDiscoveryFailed))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIGroup))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIGroupList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIResource))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.APIResourceList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.GroupVersionKind))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.version_package.Info))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/discovery/aggregated_discovery.go", "aggregated_discovery.cs", "ACBCgqqMgoKCgoKCgpSCqIKCgpSqioKCgoKCgoKClIKCgoSClIKCgoKCmoKCgriUppyCAAcQgoKCgpSYqIKCgpSCgoKCgoKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/discovery/discovery_client.go", "discovery_client.cs", "AEKQAQAeXIKClIKUABImgqaCAA44goKUgpQAChaCABBigoKUgpQAChaCpoIACjKCgpSClAAIEoIAEIoBgoKUgpQACBKCpoKmgqaCAAougoKUgpQACBKCAAougoKUgpQACBKCAAoigoKUgpQACBKCpoKClIKUAAgUgoKCgpQACSSYooKCuJSEggACHIoAAhSKgqqCgpaCgpaCloKClIKWgpQAAhCKgoKMgoKEhIKUuISCgoKClJaCgoKUgoKUpq6KgoKMgqaCgoSCgoKClJaCgrimgoKUgpQAAiCCgoKUiAACEoKqgoKClAACEIKosoKClIKUlKaCiIKUlKiCqIIABhiCgoKUgqiCgqqCgqqCgoKUrIKmgoKmgoKCmIKCgoKmgoKCgqamgpSCgpaGgoKUppaCgoKCgsqCpgACEIKogoKmgoKCmoKCgoKmgpSUgpaCpoKCgpSCgpSCgqimgpSCgoKUgoSUgsyCgoKCpoKmqIKClIKCgoKCgtKSlJaCpISUhJSmlAACEoKCgpSqgoKClAACEoKqggACEIKogoKsgqiCgoKUgoKClKiCqIKCgpSCgoKUrIKmggACEoKCgqqCgoKqgoKCgoKCgpSClISmpoKCgoKWipSCgoKUrqKCgpSCgpSsooKClIKqgoKClKqCqqKClA==", "848-850:1;1072-1090:1;1105-1108:1;1115-1118:1;1150-1152:1", "", "105=ToServerGroupsInterfaceWithContext/1/1/1,ToServerResourcesInterfaceWithContext/1/1/2,ToServerVersionInterfaceWithContext/1/1/3,ToOpenAPISchemaInterfaceWithContext/1/1/4,OpenAPIV3ToSchemaInterfaceWithContext/1/1/5;151=ToDiscoveryInterfaceWithContext/1/1/1;187=ToDiscoveryInterfaceWithContext/1/1/1;450=AbsPath/1/1/1,SetHeader/1/1/2,Do/1/1/3,ContentType/1/1/4,Raw/1/1/5;489=AbsPath/1/1/1,SetHeader/1/1/2,Do/1/1/3,ContentType/1/1/4,Raw/1/1/5", "779:29")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/discovery/helper.go", "helper.cs", "AB8+hIKClIKUgoK4rIKCgpaCpqiCgoaUgoKCpoKqgqaogoKCgoKUgqaogoKCgoKCgqaCpgAIGIIABhKi")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.discovery_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using openapi_v2 = global::go.github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;

[GoPackage("discovery", ImportPath = "k8s.io/client-go/discovery")]
public static partial class discovery_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct aggregatedDiscoveryInterfaceWrapper {}
    internal partial struct cachedDiscoveryInterfaceWrapper {}
    internal partial struct discoveryInterfaceWrapper {}
    internal partial struct openAPIClientWrapper {}
    internal partial struct openAPISchemaInterfaceWrapper {}
    internal partial struct openAPIV3SchemaInterfaceWrapper {}
    internal partial struct serverGroupsInterfaceWrapper {}
    internal partial struct serverResourcesInterfaceWrapper {}
    internal partial struct serverVersionInterfaceWrapper {}
    public partial interface AggregatedDiscoveryInterface {}
    public partial interface AggregatedDiscoveryInterfaceWithContext {}
    public partial interface CachedDiscoveryInterface {}
    public partial interface CachedDiscoveryInterfaceWithContext {}
    public partial interface DiscoveryInterface {}
    public partial interface DiscoveryInterfaceWithContext {}
    public partial interface DiscoveryInterfaces {}
    public partial interface OpenAPISchemaInterface {}
    public partial interface OpenAPISchemaInterfaceWithContext {}
    public partial interface OpenAPIV3SchemaInterface {}
    public partial interface OpenAPIV3SchemaInterfaceWithContext {}
    public partial interface ResourcePredicate {}
    public partial interface ServerGroupsInterface {}
    public partial interface ServerGroupsInterfaceWithContext {}
    public partial interface ServerResourcesInterface {}
    public partial interface ServerResourcesInterfaceWithContext {}
    public partial interface ServerVersionInterface {}
    public partial interface ServerVersionInterfaceWithContext {}
    public partial struct DiscoveryClient {}
    public partial struct ErrGroupDiscoveryFailed {}
    public partial struct StaleGroupVersionError {}
    public partial struct SupportsAllVerbs {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgoogleꓸgnostic_modelsꓸopenapiv2() => builtin.initPackage(typeof(github.com.google.gnostic_models.openapiv2.openapi_v2_package));
    [GoInit] internal static void initᴛᴛimportꓸgoogle_golang_orgꓸprotobufꓸproto() => builtin.initPackage(typeof(google.golang.org.protobuf.proto_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸversion() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸapidiscoveryꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.api.apidiscovery.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸopenapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.openapi_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸmime() => builtin.initPackage(typeof(mime_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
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
[GoMethodHost(typeof(discovery_package.DiscoveryClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛDiscoveryClient;
[GoMethodHost(typeof(discovery_package.ErrGroupDiscoveryFailed)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛErrGroupDiscoveryFailed;
[GoMethodHost(typeof(discovery_package.ResourcePredicateFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛResourcePredicateFunc;
[GoMethodHost(typeof(discovery_package.StaleGroupVersionError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛStaleGroupVersionError;
[GoMethodHost(typeof(discovery_package.SupportsAllVerbs)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛSupportsAllVerbs;
[GoMethodHost(typeof(discovery_package.aggregatedDiscoveryInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛaggregatedDiscoveryInterfaceWrapper;
[GoMethodHost(typeof(discovery_package.cachedDiscoveryInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛcachedDiscoveryInterfaceWrapper;
[GoMethodHost(typeof(discovery_package.discoveryInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛdiscoveryInterfaceWrapper;
[GoMethodHost(typeof(discovery_package.openAPIClientWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛopenAPIClientWrapper;
[GoMethodHost(typeof(discovery_package.openAPISchemaInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛopenAPISchemaInterfaceWrapper;
[GoMethodHost(typeof(discovery_package.openAPIV3SchemaInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛopenAPIV3SchemaInterfaceWrapper;
[GoMethodHost(typeof(discovery_package.serverGroupsInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛserverGroupsInterfaceWrapper;
[GoMethodHost(typeof(discovery_package.serverResourcesInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛserverResourcesInterfaceWrapper;
[GoMethodHost(typeof(discovery_package.serverVersionInterfaceWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class discoveryᴛserverVersionInterfaceWrapper;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class discoveryᴛDiscoveryClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResources(this ref DiscoveryClient d) => discovery_package.GroupsAndMaybeResources⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResourcesWithContext(this ref DiscoveryClient d, context.Context ctx) => discovery_package.GroupsAndMaybeResourcesWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) downloadLegacy(this ref DiscoveryClient d, context.Context ctx) => discovery_package.downloadLegacy⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) downloadAPIs(this ref DiscoveryClient d, context.Context ctx) => discovery_package.downloadAPIs⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIGroupList>, error) ServerGroups(this ref DiscoveryClient d) => discovery_package.ServerGroups⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext(this ref DiscoveryClient d, context.Context ctx) => discovery_package.ServerGroupsWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<metav1.APIResourceList> resources, error err) ServerResourcesForGroupVersion(this ref DiscoveryClient d, @string groupVersion) => discovery_package.ServerResourcesForGroupVersion⁔(ref d, groupVersion);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<metav1.APIResourceList> resources, error err) ServerResourcesForGroupVersionWithContext(this ref DiscoveryClient d, context.Context ctx, @string groupVersion) => discovery_package.ServerResourcesForGroupVersionWithContext⁔(ref d, ctx, groupVersion);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources(this ж<DiscoveryClient> Ꮡd) => discovery_package.ServerGroupsAndResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext(this ж<DiscoveryClient> Ꮡd, context.Context ctx) => discovery_package.ServerGroupsAndResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources(this ж<DiscoveryClient> Ꮡd) => discovery_package.ServerPreferredResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext(this ж<DiscoveryClient> Ꮡd, context.Context ctx) => discovery_package.ServerPreferredResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources(this ж<DiscoveryClient> Ꮡd) => discovery_package.ServerPreferredNamespacedResources⁔(Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext(this ж<DiscoveryClient> Ꮡd, context.Context ctx) => discovery_package.ServerPreferredNamespacedResourcesWithContext⁔(Ꮡd, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<version.Info>, error) ServerVersion(this ref DiscoveryClient d) => discovery_package.ServerVersion⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<version.Info>, error) ServerVersionWithContext(this ref DiscoveryClient d, context.Context ctx) => discovery_package.ServerVersionWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<openapi_v2.Document>, error) OpenAPISchema(this ref DiscoveryClient d) => discovery_package.OpenAPISchema⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext(this ref DiscoveryClient d, context.Context ctx) => discovery_package.OpenAPISchemaWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static openapi.Client OpenAPIV3(this ref DiscoveryClient d) => discovery_package.OpenAPIV3⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static openapi.ClientWithContext OpenAPIV3WithContext(this ref DiscoveryClient d, context.Context ctx) => discovery_package.OpenAPIV3WithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DiscoveryInterface WithLegacy(this ref DiscoveryClient d) => discovery_package.WithLegacy⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DiscoveryInterfaceWithContext WithLegacyWithContext(this ref DiscoveryClient d, context.Context ctx) => discovery_package.WithLegacyWithContext⁔(ref d, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static restclient.Interface RESTClient(this ж<DiscoveryClient> Ꮡd) => discovery_package.RESTClient⁔(Ꮡd);
}
partial class discoveryᴛErrGroupDiscoveryFailed {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref ErrGroupDiscoveryFailed e) => discovery_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Is(this ref ErrGroupDiscoveryFailed e, error target) => discovery_package.Is⁔(ref e, target);
}
partial class discoveryᴛResourcePredicateFunc {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Match(this ResourcePredicateFunc fn, @string groupVersion, ж<metav1.APIResource> Ꮡr) => discovery_package.Match⁔(fn, groupVersion, Ꮡr);
}
partial class discoveryᴛStaleGroupVersionError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this StaleGroupVersionError s) => discovery_package.Error⁔(s);
}
partial class discoveryᴛSupportsAllVerbs {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Match(this SupportsAllVerbs p, @string groupVersion, ж<metav1.APIResource> Ꮡr) => discovery_package.Match⁔(p, groupVersion, Ꮡr);
}
partial class discoveryᴛaggregatedDiscoveryInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResourcesWithContext(this ref aggregatedDiscoveryInterfaceWrapper i, context.Context ctx) => discovery_package.GroupsAndMaybeResourcesWithContext⁔(ref i, ctx);
}
partial class discoveryᴛcachedDiscoveryInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool FreshWithContext(this ref cachedDiscoveryInterfaceWrapper i, context.Context ctx) => discovery_package.FreshWithContext⁔(ref i, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void InvalidateWithContext(this ref cachedDiscoveryInterfaceWrapper i, context.Context ctx) => discovery_package.InvalidateWithContext⁔(ref i, ctx);
}
partial class discoveryᴛdiscoveryInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static restclient.Interface RESTClient(this ref discoveryInterfaceWrapper i) => discovery_package.RESTClient⁔(ref i);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static DiscoveryInterfaceWithContext WithLegacyWithContext(this ref discoveryInterfaceWrapper i, context.Context ctx) => discovery_package.WithLegacyWithContext⁔(ref i, ctx);
}
partial class discoveryᴛopenAPIClientWrapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (map<@string, openapi.GroupVersionWithContext>, error) PathsWithContext(this ref openAPIClientWrapper i, context.Context ctx) => discovery_package.PathsWithContext⁔(ref i, ctx);
}
partial class discoveryᴛopenAPISchemaInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext(this ref openAPISchemaInterfaceWrapper i, context.Context ctx) => discovery_package.OpenAPISchemaWithContext⁔(ref i, ctx);
}
partial class discoveryᴛopenAPIV3SchemaInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static openapi.ClientWithContext OpenAPIV3WithContext(this ref openAPIV3SchemaInterfaceWrapper i, context.Context ctx) => discovery_package.OpenAPIV3WithContext⁔(ref i, ctx);
}
partial class discoveryᴛserverGroupsInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext(this ref serverGroupsInterfaceWrapper i, context.Context ctx) => discovery_package.ServerGroupsWithContext⁔(ref i, ctx);
}
partial class discoveryᴛserverResourcesInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext(this ref serverResourcesInterfaceWrapper i, context.Context ctx, @string groupVersion) => discovery_package.ServerResourcesForGroupVersionWithContext⁔(ref i, ctx, groupVersion);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext(this ref serverResourcesInterfaceWrapper i, context.Context ctx) => discovery_package.ServerGroupsAndResourcesWithContext⁔(ref i, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext(this ref serverResourcesInterfaceWrapper i, context.Context ctx) => discovery_package.ServerPreferredResourcesWithContext⁔(ref i, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext(this ref serverResourcesInterfaceWrapper i, context.Context ctx) => discovery_package.ServerPreferredNamespacedResourcesWithContext⁔(ref i, ctx);
}
partial class discoveryᴛserverVersionInterfaceWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<version.Info>, error) ServerVersionWithContext(this ref serverVersionInterfaceWrapper i, context.Context ctx) => discovery_package.ServerVersionWithContext⁔(ref i, ctx);
}
// </MethodForwarders>
