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
using batchv1 = go.k8s.io.client_go.listers.batch.v1_package;
using cache = go.k8s.io.client_go.tools.cache_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.batch.v1_package;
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
[assembly: GoTypeAlias("CronJobDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.batch.v1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.CronJob>>>")]
[assembly: GoTypeAlias("CronJobFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.batch.v1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.CronJob>>>")]
[assembly: GoTypeAlias("CronJobHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.batch.v1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.CronJob>>>")]
[assembly: GoTypeAlias("CronJobIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.batch.v1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.CronJob>>>")]
[assembly: GoTypeAlias("CronJobIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.batch.v1_package.CronJob>>")]
[assembly: GoTypeAlias("DeletedCronJob", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.batch.v1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.CronJob>>>")]
[assembly: GoTypeAlias("DeletedJob", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>")]
[assembly: GoTypeAlias("JobDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>")]
[assembly: GoTypeAlias("JobFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>")]
[assembly: GoTypeAlias("JobHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>")]
[assembly: GoTypeAlias("JobIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>")]
[assembly: GoTypeAlias("JobIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.batch.v1_package.Job>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<cronJobInformer, TypedCronJobInformer>(Pointer = true)]
[assembly: GoImplement<cronJobTypedInformerAdapter, CronJobInformer>(Promoted = true)]
[assembly: GoImplement<cronJobTypedInformerAdapter, CronJobInformer>]
[assembly: GoImplement<cronJobTypedInformerAdapter, TypedCronJobInformer>(Pointer = true)]
[assembly: GoImplement<jobInformer, TypedJobInformer>(Pointer = true)]
[assembly: GoImplement<jobTypedInformerAdapter, JobInformer>(Promoted = true)]
[assembly: GoImplement<jobTypedInformerAdapter, JobInformer>]
[assembly: GoImplement<jobTypedInformerAdapter, TypedJobInformer>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/batch/v1/cronjob.go", "cronjob.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/batch/v1/interface.go", "interface.cs", "ACFQgqiCqII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/batch/v1/job.go", "job.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.batch;

using static global::go.k8s.io.client_go.informers.batch.v1_package;
using batchv1 = global::go.k8s.io.client_go.listers.batch.v1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using time = global::go.time_package;

[GoPackage("v1", ImportPath = "k8s.io/client-go/informers/batch/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct cronJobInformer {}
    internal partial struct cronJobTypedInformerAdapter {}
    internal partial struct jobInformer {}
    internal partial struct jobTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("CronJobIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.batch.v1_package.CronJob>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.batch.v1_package.CronJob>>>))] public partial interface CronJobIndexInformerᴅ {}
    public partial interface CronJobInformer {}
    public partial interface Interface {}
    [GoLocalName("JobIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.batch.v1_package.Job>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.batch.v1_package.Job>>>))] public partial interface JobIndexInformerᴅ {}
    public partial interface JobInformer {}
    public partial interface TypedCronJobInformer {}
    public partial interface TypedJobInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸbatchꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸbatchꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.batch.v1_package));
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
[GoMethodHost(typeof(v1_package.cronJobInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛcronJobInformer;
[GoMethodHost(typeof(v1_package.cronJobTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛcronJobTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.jobInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛjobInformer;
[GoMethodHost(typeof(v1_package.jobTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛjobTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛcronJobInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref cronJobInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<cronJobInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static CronJobIndexInformer TypedInformer(this ж<cronJobInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static batchv1.CronJobLister Lister(this ж<cronJobInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛcronJobTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CronJobIndexInformer TypedInformer(this ref cronJobTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛjobInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref jobInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<jobInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static JobIndexInformer TypedInformer(this ж<jobInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static batchv1.JobLister Lister(this ж<jobInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛjobTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static JobIndexInformer TypedInformer(this ref jobTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedCronJobInformer CronJobs(this ref version v) => v1_package.CronJobs⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedJobInformer Jobs(this ref version v) => v1_package.Jobs⁔(ref v);
}
// </MethodForwarders>
