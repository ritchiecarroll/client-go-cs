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
using schedulingv1alpha3 = go.k8s.io.client_go.listers.scheduling.v1alpha3_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.scheduling.v1alpha3_package;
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
[assembly: GoTypeAlias("CompositePodGroupDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>")]
[assembly: GoTypeAlias("CompositePodGroupFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>")]
[assembly: GoTypeAlias("CompositePodGroupHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>")]
[assembly: GoTypeAlias("CompositePodGroupIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>")]
[assembly: GoTypeAlias("CompositePodGroupIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>")]
[assembly: GoTypeAlias("DeletedCompositePodGroup", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>")]
[assembly: GoTypeAlias("DeletedPodGroup", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>")]
[assembly: GoTypeAlias("DeletedWorkload", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>>>")]
[assembly: GoTypeAlias("PodGroupDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>")]
[assembly: GoTypeAlias("PodGroupFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>")]
[assembly: GoTypeAlias("PodGroupHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>")]
[assembly: GoTypeAlias("PodGroupIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>")]
[assembly: GoTypeAlias("PodGroupIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>")]
[assembly: GoTypeAlias("WorkloadDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>>>")]
[assembly: GoTypeAlias("WorkloadFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>>>")]
[assembly: GoTypeAlias("WorkloadHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>>>")]
[assembly: GoTypeAlias("WorkloadIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>>>")]
[assembly: GoTypeAlias("WorkloadIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.Workload>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<compositePodGroupInformer, TypedCompositePodGroupInformer>(Pointer = true)]
[assembly: GoImplement<compositePodGroupTypedInformerAdapter, CompositePodGroupInformer>(Promoted = true)]
[assembly: GoImplement<compositePodGroupTypedInformerAdapter, CompositePodGroupInformer>]
[assembly: GoImplement<compositePodGroupTypedInformerAdapter, TypedCompositePodGroupInformer>(Pointer = true)]
[assembly: GoImplement<podGroupInformer, TypedPodGroupInformer>(Pointer = true)]
[assembly: GoImplement<podGroupTypedInformerAdapter, PodGroupInformer>(Promoted = true)]
[assembly: GoImplement<podGroupTypedInformerAdapter, PodGroupInformer>]
[assembly: GoImplement<podGroupTypedInformerAdapter, TypedPodGroupInformer>(Pointer = true)]
[assembly: GoImplement<version, Interface>(Pointer = true)]
[assembly: GoImplement<workloadInformer, TypedWorkloadInformer>(Pointer = true)]
[assembly: GoImplement<workloadTypedInformerAdapter, TypedWorkloadInformer>(Pointer = true)]
[assembly: GoImplement<workloadTypedInformerAdapter, WorkloadInformer>(Promoted = true)]
[assembly: GoImplement<workloadTypedInformerAdapter, WorkloadInformer>]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/scheduling/v1alpha3/compositepodgroup.go", "compositepodgroup.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/scheduling/v1alpha3/interface.go", "interface.cs", "ACJUgqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/scheduling/v1alpha3/podgroup.go", "podgroup.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/scheduling/v1alpha3/workload.go", "workload.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.scheduling;

using static global::go.k8s.io.client_go.informers.scheduling.v1alpha3_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using schedulingv1alpha3 = global::go.k8s.io.client_go.listers.scheduling.v1alpha3_package;
using time = global::go.time_package;

[GoPackage("v1alpha3", ImportPath = "k8s.io/client-go/informers/scheduling/v1alpha3")]
public static partial class v1alpha3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct compositePodGroupInformer {}
    internal partial struct compositePodGroupTypedInformerAdapter {}
    internal partial struct podGroupInformer {}
    internal partial struct podGroupTypedInformerAdapter {}
    internal partial struct version {}
    internal partial struct workloadInformer {}
    internal partial struct workloadTypedInformerAdapter {}
    [GoLocalName("CompositePodGroupIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>))] public partial interface CompositePodGroupIndexInformerᴅ {}
    public partial interface CompositePodGroupInformer {}
    public partial interface Interface {}
    [GoLocalName("PodGroupIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>))] public partial interface PodGroupIndexInformerᴅ {}
    public partial interface PodGroupInformer {}
    public partial interface TypedCompositePodGroupInformer {}
    public partial interface TypedPodGroupInformer {}
    public partial interface TypedWorkloadInformer {}
    [GoLocalName("WorkloadIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.scheduling.v1alpha3_package.Workload>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.scheduling.v1alpha3_package.Workload>>>))] public partial interface WorkloadIndexInformerᴅ {}
    public partial interface WorkloadInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.api.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.scheduling.v1alpha3_package));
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
[GoMethodHost(typeof(v1alpha3_package.compositePodGroupInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛcompositePodGroupInformer;
[GoMethodHost(typeof(v1alpha3_package.compositePodGroupTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛcompositePodGroupTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha3_package.podGroupInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛpodGroupInformer;
[GoMethodHost(typeof(v1alpha3_package.podGroupTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛpodGroupTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha3_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛversion;
[GoMethodHost(typeof(v1alpha3_package.workloadInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛworkloadInformer;
[GoMethodHost(typeof(v1alpha3_package.workloadTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛworkloadTypedInformerAdapter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha3ᴛcompositePodGroupInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref compositePodGroupInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha3_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<compositePodGroupInformer> Ꮡf) => v1alpha3_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static CompositePodGroupIndexInformer TypedInformer(this ж<compositePodGroupInformer> Ꮡf) => v1alpha3_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static schedulingv1alpha3.CompositePodGroupLister Lister(this ж<compositePodGroupInformer> Ꮡf) => v1alpha3_package.Lister⁔(Ꮡf);
}
partial class v1alpha3ᴛcompositePodGroupTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CompositePodGroupIndexInformer TypedInformer(this ref compositePodGroupTypedInformerAdapter a) => v1alpha3_package.TypedInformer⁔(ref a);
}
partial class v1alpha3ᴛpodGroupInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref podGroupInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha3_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<podGroupInformer> Ꮡf) => v1alpha3_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static PodGroupIndexInformer TypedInformer(this ж<podGroupInformer> Ꮡf) => v1alpha3_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static schedulingv1alpha3.PodGroupLister Lister(this ж<podGroupInformer> Ꮡf) => v1alpha3_package.Lister⁔(Ꮡf);
}
partial class v1alpha3ᴛpodGroupTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PodGroupIndexInformer TypedInformer(this ref podGroupTypedInformerAdapter a) => v1alpha3_package.TypedInformer⁔(ref a);
}
partial class v1alpha3ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedCompositePodGroupInformer CompositePodGroups(this ref version v) => v1alpha3_package.CompositePodGroups⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedPodGroupInformer PodGroups(this ref version v) => v1alpha3_package.PodGroups⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedWorkloadInformer Workloads(this ref version v) => v1alpha3_package.Workloads⁔(ref v);
}
partial class v1alpha3ᴛworkloadInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref workloadInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha3_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<workloadInformer> Ꮡf) => v1alpha3_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static WorkloadIndexInformer TypedInformer(this ж<workloadInformer> Ꮡf) => v1alpha3_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static schedulingv1alpha3.WorkloadLister Lister(this ж<workloadInformer> Ꮡf) => v1alpha3_package.Lister⁔(Ꮡf);
}
partial class v1alpha3ᴛworkloadTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static WorkloadIndexInformer TypedInformer(this ref workloadTypedInformerAdapter a) => v1alpha3_package.TypedInformer⁔(ref a);
}
// </MethodForwarders>
