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
using lifecyclev1alpha1 = go.k8s.io.client_go.listers.lifecycle.v1alpha1_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.lifecycle.v1alpha1_package;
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
[assembly: GoTypeAlias("DeletedEviction", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>")]
[assembly: GoTypeAlias("DeletedEvictionRequest", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>")]
[assembly: GoTypeAlias("EvictionDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>")]
[assembly: GoTypeAlias("EvictionFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>")]
[assembly: GoTypeAlias("EvictionHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>")]
[assembly: GoTypeAlias("EvictionIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>")]
[assembly: GoTypeAlias("EvictionIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>")]
[assembly: GoTypeAlias("EvictionRequestDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>")]
[assembly: GoTypeAlias("EvictionRequestFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>")]
[assembly: GoTypeAlias("EvictionRequestHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>")]
[assembly: GoTypeAlias("EvictionRequestIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>")]
[assembly: GoTypeAlias("EvictionRequestIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<evictionInformer, TypedEvictionInformer>(Pointer = true)]
[assembly: GoImplement<evictionRequestInformer, TypedEvictionRequestInformer>(Pointer = true)]
[assembly: GoImplement<evictionRequestTypedInformerAdapter, EvictionRequestInformer>(Promoted = true)]
[assembly: GoImplement<evictionRequestTypedInformerAdapter, EvictionRequestInformer>]
[assembly: GoImplement<evictionRequestTypedInformerAdapter, TypedEvictionRequestInformer>(Pointer = true)]
[assembly: GoImplement<evictionTypedInformerAdapter, EvictionInformer>(Promoted = true)]
[assembly: GoImplement<evictionTypedInformerAdapter, EvictionInformer>]
[assembly: GoImplement<evictionTypedInformerAdapter, TypedEvictionInformer>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/lifecycle/v1alpha1/eviction.go", "eviction.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/lifecycle/v1alpha1/evictionrequest.go", "evictionrequest.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/lifecycle/v1alpha1/interface.go", "interface.cs", "ACFQgqiCqII=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.lifecycle;

using static global::go.k8s.io.client_go.informers.lifecycle.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using lifecyclev1alpha1 = global::go.k8s.io.client_go.listers.lifecycle.v1alpha1_package;
using time = global::go.time_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/informers/lifecycle/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct evictionInformer {}
    internal partial struct evictionRequestInformer {}
    internal partial struct evictionRequestTypedInformerAdapter {}
    internal partial struct evictionTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("EvictionIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>))] public partial interface EvictionIndexInformerᴅ {}
    public partial interface EvictionInformer {}
    [GoLocalName("EvictionRequestIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>))] public partial interface EvictionRequestIndexInformerᴅ {}
    public partial interface EvictionRequestInformer {}
    public partial interface Interface {}
    public partial interface TypedEvictionInformer {}
    public partial interface TypedEvictionRequestInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.lifecycle.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.lifecycle.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.evictionInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛevictionInformer;
[GoMethodHost(typeof(v1alpha1_package.evictionRequestInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛevictionRequestInformer;
[GoMethodHost(typeof(v1alpha1_package.evictionRequestTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛevictionRequestTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.evictionTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛevictionTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛevictionInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref evictionInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<evictionInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static EvictionIndexInformer TypedInformer(this ж<evictionInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static lifecyclev1alpha1.EvictionLister Lister(this ж<evictionInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛevictionRequestInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref evictionRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<evictionRequestInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static EvictionRequestIndexInformer TypedInformer(this ж<evictionRequestInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static lifecyclev1alpha1.EvictionRequestLister Lister(this ж<evictionRequestInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛevictionRequestTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EvictionRequestIndexInformer TypedInformer(this ref evictionRequestTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛevictionTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EvictionIndexInformer TypedInformer(this ref evictionTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedEvictionInformer Evictions(this ref version v) => v1alpha1_package.Evictions⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedEvictionRequestInformer EvictionRequests(this ref version v) => v1alpha1_package.EvictionRequests⁔(ref v);
}
// </MethodForwarders>
