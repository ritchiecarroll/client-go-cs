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
using http = go.net.http_package;
using logr = go.github.com.go_logr.logr_package;
using rl = go.k8s.io.client_go.tools.leaderelection.resourcelock_package;
using time = go.time_package;
using v1beta1 = go.k8s.io.api.coordination.v1beta1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.leaderelection_package;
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
[assembly: GoImplement<defaultLeaderMetrics, leaderMetricsAdapter>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.informers_package.SharedInformerFactory, CacheSyncWaiter>]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.Clock>]
[assembly: GoImplement<noMetrics, leaderMetricsAdapter>]
[assembly: GoImplement<noopMetric, LeaderMetric>]
[assembly: GoImplement<noopMetricsProvider, MetricsProvider>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(LeaderElector))]
[assembly: GoFieldAccess(typeof(LeaseCandidate))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.coordination.v1beta1_package.LeaseCandidate))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListOptions))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.MicroTime))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.leaderelection.resourcelock_package.LeaderElectionRecord))]
[assembly: GoFieldAccess(typeof(leaderMetricsFactory))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/leaderelection/healthzadaptor.go", "healthzadaptor.cs", "AB9OgqqigoKClKiygoKCmoKm")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/leaderelection/leaderelection.go", "leaderelection.cs", "ACyYAYKClIKUgpSClIKUgpSCpoKUgoKmyoIAH8QBgoKUgpSCgoKCmoKCgpSClKyCqKLaooKCgoKCgqKClJSCgoKUgoKClKiigoKCgqKGgpSClKaCgoKClIKCqIKUnqKCgoKmooKCgoKClIKmgpSC3IKCgpSCpoLcooKCAAYQgoKCgpSCqIKUpoKClIKCgqaCgqiCAAAQqoKCgoKUqIKCpoLcooKCAAYSgoKClIKCgpSogoKCgpSCgqaUqIKUlIKCqoKCgpSogoKmgqaCgpSCgrqihJqCgoKUgqampIKUqrKClIKCmKKClA==", "259-274:1;284-306:1;285-296:1.1", "", "76=newLeaderMetrics/1/1/3;271=Identity/1/1/1;340=Identity/1/1/1", "115:17,122:17,155:17,186:17,222:17")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/leaderelection/leasecandidate.go", "leasecandidate.cs", "AEuWAY6GuJaClAAMGpSkgoLKgpSkpqKCgpSCgoKmkoKmgoKUgpSCuKKCgpSUgoKCpoKUpoKqgoKCgoSCgpSCgoKUgoKCgoKUpoIACxiC", "88-90:1;111-117:2;133-136:1;144-146:2", "", "78=WithNamespace/1/1/2,WithTweakListOptions/1/1/3;87=CoordinationV1beta1/1/1/1,LeaseCandidates/1/1/1", "", "129:57,130:9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/leaderelection/metrics.go", "metrics.cs", "ACVSgoIABRCigpSmooKUpqKClNqCggAIEoKmAAkUgoK4goKClM6C", "100-102:1", "", "112=NewLeaderMetric/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using static global::go.k8s.io.client_go.tools.leaderelection_package;
using context = global::go.context_package;
using http = global::go.net.http_package;
using logr = global::go.github.com.go_logr.logr_package;
using rl = global::go.k8s.io.client_go.tools.leaderelection.resourcelock_package;
using time = global::go.time_package;
using v1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;

[GoPackage("leaderelection", ImportPath = "k8s.io/client-go/tools/leaderelection")]
public static partial class leaderelection_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface leaderMetricsAdapter {}
    internal partial struct defaultLeaderMetrics {}
    [GoBoxViews] internal partial struct leaderMetricsFactory {}
    internal partial struct noMetrics {}
    internal partial struct noopMetric {}
    internal partial struct noopMetricsProvider {}
    public partial interface CacheSyncWaiter {}
    public partial interface LeaderMetric {}
    public partial interface MetricsProvider {}
    public partial struct HealthzAdaptor {}
    public partial struct LeaderCallbacks {}
    public partial struct LeaderElectionConfig {}
    [GoBoxViews] public partial struct LeaderElector {}
    public partial struct LeaseCandidate {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.coordination.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformers() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcoordinationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.coordination.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸleaderelectionꓸresourcelock() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.leaderelection.resourcelock_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸworkqueue() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.workqueue_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(global::go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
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
[GoMethodHost(typeof(leaderelection_package.HealthzAdaptor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛHealthzAdaptor;
[GoMethodHost(typeof(leaderelection_package.LeaderElector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛLeaderElector;
[GoMethodHost(typeof(leaderelection_package.LeaseCandidate)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛLeaseCandidate;
[GoMethodHost(typeof(leaderelection_package.defaultLeaderMetrics)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛdefaultLeaderMetrics;
[GoMethodHost(typeof(leaderelection_package.leaderMetricsFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛleaderMetricsFactory;
[GoMethodHost(typeof(leaderelection_package.noMetrics)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛnoMetrics;
[GoMethodHost(typeof(leaderelection_package.noopMetric)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛnoopMetric;
[GoMethodHost(typeof(leaderelection_package.noopMetricsProvider)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class leaderelectionᴛnoopMetricsProvider;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class leaderelectionᴛHealthzAdaptor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Name(this ref HealthzAdaptor l) => leaderelection_package.Name⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Check(this ж<HealthzAdaptor> Ꮡl, ж<http.Request> Ꮡreq) => leaderelection_package.Check⁔(Ꮡl, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetLeaderElection(this ж<HealthzAdaptor> Ꮡl, ж<LeaderElector> Ꮡle) => leaderelection_package.SetLeaderElection⁔(Ꮡl, Ꮡle);
}
partial class leaderelectionᴛLeaderElector {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Run(this ж<LeaderElector> Ꮡle, context.Context ctx) => leaderelection_package.Run⁔(Ꮡle, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetLeader(this ж<LeaderElector> Ꮡle) => leaderelection_package.GetLeader⁔(Ꮡle);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsLeader(this ж<LeaderElector> Ꮡle) => leaderelection_package.IsLeader⁔(Ꮡle);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool acquire(this ж<LeaderElector> Ꮡle, context.Context ctx) => leaderelection_package.acquire⁔(Ꮡle, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void renew(this ж<LeaderElector> Ꮡle, context.Context ctx) => leaderelection_package.renew⁔(Ꮡle, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool release(this ж<LeaderElector> Ꮡle, logr.Logger logger) => leaderelection_package.release⁔(Ꮡle, logger);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool tryRelease(this ж<LeaderElector> Ꮡle, context.Context ctx) => leaderelection_package.tryRelease⁔(Ꮡle, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool tryCoordinatedRenew(this ж<LeaderElector> Ꮡle, context.Context ctx) => leaderelection_package.tryCoordinatedRenew⁔(Ꮡle, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool tryAcquireOrRenew(this ж<LeaderElector> Ꮡle, context.Context ctx) => leaderelection_package.tryAcquireOrRenew⁔(Ꮡle, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void maybeReportTransition(this ref LeaderElector le) => leaderelection_package.maybeReportTransition⁔(ref le);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Check(this ж<LeaderElector> Ꮡle, time.Duration maxTolerableExpiredLease) => leaderelection_package.Check⁔(Ꮡle, maxTolerableExpiredLease);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isLeaseValid(this ж<LeaderElector> Ꮡle, time.Time now) => leaderelection_package.isLeaseValid⁔(Ꮡle, now);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setObservedRecord(this ж<LeaderElector> Ꮡle, ж<rl.LeaderElectionRecord> ᏑobservedRecord) => leaderelection_package.setObservedRecord⁔(Ꮡle, ᏑobservedRecord);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static rl.LeaderElectionRecord getObservedRecord(this ж<LeaderElector> Ꮡle) => leaderelection_package.getObservedRecord⁔(Ꮡle);
}
partial class leaderelectionᴛLeaseCandidate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Run(this ж<LeaseCandidate> Ꮡc, context.Context ctx) => leaderelection_package.Run⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void runWorker(this ж<LeaseCandidate> Ꮡc, context.Context ctx) => leaderelection_package.runWorker⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool processNextWorkItem(this ж<LeaseCandidate> Ꮡc, context.Context ctx) => leaderelection_package.processNextWorkItem⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void enqueueLease(this ref LeaseCandidate c) => leaderelection_package.enqueueLease⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error ensureLease(this ref LeaseCandidate c, context.Context ctx) => leaderelection_package.ensureLease⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<v1beta1.LeaseCandidate> newLeaseCandidate(this ref LeaseCandidate c) => leaderelection_package.newLeaseCandidate⁔(ref c);
}
partial class leaderelectionᴛdefaultLeaderMetrics {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void leaderOn(this ж<defaultLeaderMetrics> Ꮡm, @string name) => leaderelection_package.leaderOn⁔(Ꮡm, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void leaderOff(this ж<defaultLeaderMetrics> Ꮡm, @string name) => leaderelection_package.leaderOff⁔(Ꮡm, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void slowpathExercised(this ж<defaultLeaderMetrics> Ꮡm, @string name) => leaderelection_package.slowpathExercised⁔(Ꮡm, name);
}
partial class leaderelectionᴛleaderMetricsFactory {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setProvider(this ж<leaderMetricsFactory> Ꮡf, MetricsProvider mp) => leaderelection_package.setProvider⁔(Ꮡf, mp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static leaderMetricsAdapter newLeaderMetrics(this ref leaderMetricsFactory f) => leaderelection_package.newLeaderMetrics⁔(ref f);
}
partial class leaderelectionᴛnoMetrics {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void leaderOn(this noMetrics _, @string name) => leaderelection_package.leaderOn⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void leaderOff(this noMetrics _, @string name) => leaderelection_package.leaderOff⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void slowpathExercised(this noMetrics _, @string name) => leaderelection_package.slowpathExercised⁔(_, name);
}
partial class leaderelectionᴛnoopMetric {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void On(this noopMetric _, @string name) => leaderelection_package.On⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Off(this noopMetric _, @string name) => leaderelection_package.Off⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SlowpathExercised(this noopMetric _, @string name) => leaderelection_package.SlowpathExercised⁔(_, name);
}
partial class leaderelectionᴛnoopMetricsProvider {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static LeaderMetric NewLeaderMetric(this noopMetricsProvider _) => leaderelection_package.NewLeaderMetric⁔(_);
}
// </MethodForwarders>
