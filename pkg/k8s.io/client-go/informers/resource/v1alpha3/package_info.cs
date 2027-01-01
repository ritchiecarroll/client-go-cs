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
using cache = go.k8s.io.client_go.tools.cache_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using resourcev1alpha3 = go.k8s.io.client_go.listers.resource.v1alpha3_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.resource.v1alpha3_package;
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
[assembly: GoTypeAlias("DeletedDeviceTaintRule", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeletedResourcePoolStatusRequest", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>")]
[assembly: GoTypeAlias("DeviceTaintRuleIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>")]
[assembly: GoTypeAlias("ResourcePoolStatusRequestDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>")]
[assembly: GoTypeAlias("ResourcePoolStatusRequestFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>")]
[assembly: GoTypeAlias("ResourcePoolStatusRequestHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>")]
[assembly: GoTypeAlias("ResourcePoolStatusRequestIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>")]
[assembly: GoTypeAlias("ResourcePoolStatusRequestIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<deviceTaintRuleInformer, TypedDeviceTaintRuleInformer>(Pointer = true)]
[assembly: GoImplement<deviceTaintRuleTypedInformerAdapter, DeviceTaintRuleInformer>(Promoted = true)]
[assembly: GoImplement<deviceTaintRuleTypedInformerAdapter, DeviceTaintRuleInformer>]
[assembly: GoImplement<deviceTaintRuleTypedInformerAdapter, TypedDeviceTaintRuleInformer>(Pointer = true)]
[assembly: GoImplement<resourcePoolStatusRequestInformer, TypedResourcePoolStatusRequestInformer>(Pointer = true)]
[assembly: GoImplement<resourcePoolStatusRequestTypedInformerAdapter, ResourcePoolStatusRequestInformer>(Promoted = true)]
[assembly: GoImplement<resourcePoolStatusRequestTypedInformerAdapter, ResourcePoolStatusRequestInformer>]
[assembly: GoImplement<resourcePoolStatusRequestTypedInformerAdapter, TypedResourcePoolStatusRequestInformer>(Pointer = true)]
[assembly: GoImplement<version, Interface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1alpha3/devicetaintrule.go", "devicetaintrule.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1alpha3/interface.go", "interface.cs", "ACFQgqiCqII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/resource/v1alpha3/resourcepoolstatusrequest.go", "resourcepoolstatusrequest.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.resource;

using static global::go.k8s.io.client_go.informers.resource.v1alpha3_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.listers.resource.v1alpha3_package;
using time = global::go.time_package;

[GoPackage("v1alpha3", ImportPath = "k8s.io/client-go/informers/resource/v1alpha3")]
public static partial class v1alpha3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct deviceTaintRuleInformer {}
    internal partial struct deviceTaintRuleTypedInformerAdapter {}
    internal partial struct resourcePoolStatusRequestInformer {}
    internal partial struct resourcePoolStatusRequestTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("DeviceTaintRuleIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>))] public partial interface DeviceTaintRuleIndexInformerᴅ {}
    public partial interface DeviceTaintRuleInformer {}
    public partial interface Interface {}
    [GoLocalName("ResourcePoolStatusRequestIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>))] public partial interface ResourcePoolStatusRequestIndexInformerᴅ {}
    public partial interface ResourcePoolStatusRequestInformer {}
    public partial interface TypedDeviceTaintRuleInformer {}
    public partial interface TypedResourcePoolStatusRequestInformer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.resource.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1alpha3_package.deviceTaintRuleInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛdeviceTaintRuleInformer;
[GoMethodHost(typeof(v1alpha3_package.deviceTaintRuleTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛdeviceTaintRuleTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha3_package.resourcePoolStatusRequestInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛresourcePoolStatusRequestInformer;
[GoMethodHost(typeof(v1alpha3_package.resourcePoolStatusRequestTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛresourcePoolStatusRequestTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha3_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha3ᴛdeviceTaintRuleInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref deviceTaintRuleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha3_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<deviceTaintRuleInformer> Ꮡf) => v1alpha3_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static DeviceTaintRuleIndexInformer TypedInformer(this ж<deviceTaintRuleInformer> Ꮡf) => v1alpha3_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static resourcev1alpha3.DeviceTaintRuleLister Lister(this ж<deviceTaintRuleInformer> Ꮡf) => v1alpha3_package.Lister⁔(Ꮡf);
}
partial class v1alpha3ᴛdeviceTaintRuleTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DeviceTaintRuleIndexInformer TypedInformer(this ref deviceTaintRuleTypedInformerAdapter a) => v1alpha3_package.TypedInformer⁔(ref a);
}
partial class v1alpha3ᴛresourcePoolStatusRequestInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref resourcePoolStatusRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha3_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<resourcePoolStatusRequestInformer> Ꮡf) => v1alpha3_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ResourcePoolStatusRequestIndexInformer TypedInformer(this ж<resourcePoolStatusRequestInformer> Ꮡf) => v1alpha3_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static resourcev1alpha3.ResourcePoolStatusRequestLister Lister(this ж<resourcePoolStatusRequestInformer> Ꮡf) => v1alpha3_package.Lister⁔(Ꮡf);
}
partial class v1alpha3ᴛresourcePoolStatusRequestTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourcePoolStatusRequestIndexInformer TypedInformer(this ref resourcePoolStatusRequestTypedInformerAdapter a) => v1alpha3_package.TypedInformer⁔(ref a);
}
partial class v1alpha3ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedDeviceTaintRuleInformer DeviceTaintRules(this ref version v) => v1alpha3_package.DeviceTaintRules⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedResourcePoolStatusRequestInformer ResourcePoolStatusRequests(this ref version v) => v1alpha3_package.ResourcePoolStatusRequests⁔(ref v);
}
// </MethodForwarders>
