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
global using klogꓸLogger = go.github.com.go_logr.logr_package.Logger;
using logr = go.github.com.go_logr.logr_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.util.workqueue_package;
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
[assembly: GoTypeAlias("BucketRateLimiter", "go.k8s.io.client_go.util.workqueue_package.TypedBucketRateLimiter<object>")]
[assembly: GoTypeAlias("DelayingInterface", "go.k8s.io.client_go.util.workqueue_package.TypedDelayingInterface<object>")]
[assembly: GoTypeAlias("DelayingQueueConfig", "go.k8s.io.client_go.util.workqueue_package.TypedDelayingQueueConfig<object>")]
[assembly: GoTypeAlias("Interface", "go.k8s.io.client_go.util.workqueue_package.TypedInterface<object>")]
[assembly: GoTypeAlias("ItemExponentialFailureRateLimiter", "go.k8s.io.client_go.util.workqueue_package.TypedItemExponentialFailureRateLimiter<object>")]
[assembly: GoTypeAlias("ItemFastSlowRateLimiter", "go.k8s.io.client_go.util.workqueue_package.TypedItemFastSlowRateLimiter<object>")]
[assembly: GoTypeAlias("MaxOfRateLimiter", "go.k8s.io.client_go.util.workqueue_package.TypedMaxOfRateLimiter<object>")]
[assembly: GoTypeAlias("QueueConfig", "go.k8s.io.client_go.util.workqueue_package.TypedQueueConfig<object>")]
[assembly: GoTypeAlias("RateLimiter", "go.k8s.io.client_go.util.workqueue_package.TypedRateLimiter<object>")]
[assembly: GoTypeAlias("RateLimitingInterface", "go.k8s.io.client_go.util.workqueue_package.TypedRateLimitingInterface<object>")]
[assembly: GoTypeAlias("RateLimitingQueueConfig", "go.k8s.io.client_go.util.workqueue_package.TypedRateLimitingQueueConfig<object>")]
[assembly: GoTypeAlias("Type", "go.k8s.io.client_go.util.workqueue_package.Typed<object>")]
[assembly: GoTypeAlias("WithMaxWaitRateLimiter", "go.k8s.io.client_go.util.workqueue_package.TypedWithMaxWaitRateLimiter<object>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement(typeof(Typed<>), typeof(TypedInterface<>), Pointer = true)]
[assembly: GoImplement(typeof(TypedBucketRateLimiter<>), typeof(TypedRateLimiter<>), Pointer = true)]
[assembly: GoImplement(typeof(TypedItemExponentialFailureRateLimiter<>), typeof(TypedRateLimiter<>), Pointer = true)]
[assembly: GoImplement(typeof(TypedItemFastSlowRateLimiter<>), typeof(TypedRateLimiter<>), Pointer = true)]
[assembly: GoImplement(typeof(TypedMaxOfRateLimiter<>), typeof(TypedRateLimiter<>), Pointer = true)]
[assembly: GoImplement(typeof(TypedWithMaxWaitRateLimiter<>), typeof(TypedRateLimiter<>))]
[assembly: GoImplement(typeof(TypedWithMaxWaitRateLimiter<>), typeof(TypedRateLimiter<>), Pointer = true)]
[assembly: GoImplement(typeof(defaultQueueMetrics<>), typeof(queueMetrics<>), Pointer = true)]
[assembly: GoImplement(typeof(delayingType<>), typeof(TypedDelayingInterface<>), Pointer = true)]
[assembly: GoImplement(typeof(noMetrics<>), typeof(queueMetrics<>))]
[assembly: GoImplement(typeof(queue<>), typeof(Queue<>), Pointer = true)]
[assembly: GoImplement(typeof(rateLimitingType<>), typeof(TypedDelayingInterface<>))]
[assembly: GoImplement(typeof(rateLimitingType<>), typeof(TypedInterface<>))]
[assembly: GoImplement(typeof(rateLimitingType<>), typeof(TypedRateLimitingInterface<>), Pointer = true)]
[assembly: GoImplement(typeof(waitForPriorityQueue<>), typeof(go.container.heap_package.Interface), Pointer = true)]
[assembly: GoImplement<TypedBucketRateLimiter<any>, TypedRateLimiter<any>>(Pointer = true)]
[assembly: GoImplement<TypedItemExponentialFailureRateLimiter<any>, TypedRateLimiter<any>>(Pointer = true)]
[assembly: GoImplement<TypedItemFastSlowRateLimiter<any>, TypedRateLimiter<any>>(Pointer = true)]
[assembly: GoImplement<defaultRetryMetrics, retryMetrics>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.WithTicker>]
[assembly: GoImplement<noopMetric, CounterMetric>]
[assembly: GoImplement<noopMetric, GaugeMetric>]
[assembly: GoImplement<noopMetric, HistogramMetric>]
[assembly: GoImplement<noopMetric, SettableGaugeMetric>]
[assembly: GoImplement<noopMetric, SummaryMetric>]
[assembly: GoImplement<noopMetricsProvider, MetricsProvider>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Typed<>))]
[assembly: GoFieldAccess(typeof(delayingType<>))]
[assembly: GoFieldAccess(typeof(options))]
[assembly: GoFieldAccess(typeof(sync_package.Cond))]
[assembly: GoFieldAccess(typeof(waitFor<>))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/workqueue/default_rate_limiters.go", "default_rate_limiters.cs", "ACdYgqqCAAgelIKmgqYACSCWgqaCAAYQgqaCprKClIKWgoKmgoKmprKClKaygpSCAAkgloKmggAHELKClJSCpqaygpSmsoKUggAFIKKCgoKCuKiipqKmooKCgoK4pqKCAAgegqaCpoKCgqamgqaC", "", "", "45=NewTypedItemExponentialFailureRateLimiter/1/1/1,NewLimiter/1/1/3")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/workqueue/delaying_queue.go", "delaying_queue.cs", "ADGSAYKsgq6CrIKqgoKClIKmgu6sggAFEIKsgtyCAAgSkgAsVoKUgpSCgoKqgoKCgqqCgoKCgqqCqoKCgoK6pIKmloKCpgAOGqKWlpSClJSCgqaWgoKCpoKCqIKCgpSCkqbUAAgSkpSmgoKkkpTGAAgQpIKCgoKmpoI=", "241-245:1", "", "105=NewTicker/1/1/3,newRetryMetrics/1/1/6", "232:17")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/workqueue/metrics.go", "metrics.cs", "ADiGAYKCggANLLKCpoKCgsiygqaCkoKSuLKCpoKSuIaCgoKCgoKmgtqCgoKWggAKFqKCpgAPIIKmgqaCpoKmgqaCpoKmyIKClAAMGoKCgqaCps6Cgg==", "252-254:1", "", "217=NewDepthMetric/1/1/2,NewAddsMetric/1/1/3,NewLatencyMetric/1/1/4,NewWorkDurationMetric/1/1/5,NewUnfinishedWorkSecondsMetric/1/1/6,NewLongestRunningProcessorSecondsMetric/1/1/7;240=NewRetriesMetric/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/workqueue/parallelizer.go", "parallelizer.cs", "ACFMgoK8ooKUgoKUgoKmgoKClJSCgpSClIKCgqKCgoKCgoKUgqSkyJSmgg==", "39-41:1;76-94:1", "", "", "75:25")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/workqueue/queue.go", "queue.cs", "ADBugsyUgqaCpqKWgpQACTKCzIIABBKCqoKqgs6CgoKmgqaCpgAGEIIAChqAgrYAE1yygoKClIaClKaUgoKmgoKaooKCrKKCgoKUhKaUlIKUrLKClJSCgoKCgpSaooKCgpSClIKCggABEKKCgoKCgpSCgpSClJSigpSmooKCgpSUooKCgrS0", "309-311:1;329-331:1", "", "123=newQueueMetrics/1/1/3;131=NewCond/1/1/5", "248:21,264:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/workqueue/rate_limiting_queue.go", "rate_limiting_queue.cs", "ACqKAYKuggACEIKsgoKmgu4ABRCCAAQQggApGoK2gqaC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.util;

using static go.k8s.io.client_go.util.workqueue_package;
using logr = go.github.com.go_logr.logr_package;
using time = go.time_package;

[GoPackage("workqueue", ImportPath = "k8s.io/client-go/util/workqueue")]
public static partial class workqueue_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface queueMetrics<T> {}
    internal partial interface retryMetrics {}
    internal partial struct defaultQueueMetrics<T> {}
    internal partial struct defaultRetryMetrics {}
    [GoBoxViews] internal partial struct delayingType<T> {}
    internal partial struct noMetrics<T> {}
    internal partial struct noopMetric {}
    internal partial struct noopMetricsProvider {}
    internal partial struct queue<T> {}
    internal partial struct rateLimitingType<T> {}
    [GoValueClone("data")] internal partial struct waitFor<T> {}
    internal partial struct waitForPriorityQueue<T> {}
    public partial interface CounterMetric {}
    [GoLocalName("DelayingInterface", Stored = typeof(go.k8s.io.client_go.util.workqueue_package.TypedDelayingInterface<object>))] public partial interface DelayingInterfaceᴅ {}
    public partial interface GaugeMetric {}
    public partial interface HistogramMetric {}
    [GoLocalName("Interface", Stored = typeof(go.k8s.io.client_go.util.workqueue_package.TypedInterface<object>))] public partial interface Interfaceᴅ {}
    public partial interface MetricsProvider {}
    public partial interface Queue<T> {}
    [GoLocalName("RateLimiter", Stored = typeof(go.k8s.io.client_go.util.workqueue_package.TypedRateLimiter<object>))] public partial interface RateLimiterᴅ {}
    [GoLocalName("RateLimitingInterface", Stored = typeof(go.k8s.io.client_go.util.workqueue_package.TypedRateLimitingInterface<object>))] public partial interface RateLimitingInterfaceᴅ {}
    public partial interface SettableGaugeMetric {}
    public partial interface SummaryMetric {}
    public partial interface TypedDelayingInterface<T> {}
    public partial interface TypedInterface<T> {}
    public partial interface TypedRateLimiter<T> {}
    public partial interface TypedRateLimitingInterface<T> {}
    [GoBoxViews] public partial struct Typed<t> {}
    public partial struct TypedBucketRateLimiter<T> {}
    public partial struct TypedDelayingQueueConfig<T> {}
    public partial struct TypedItemExponentialFailureRateLimiter<T> {}
    public partial struct TypedItemFastSlowRateLimiter<T> {}
    public partial struct TypedMaxOfRateLimiter<T> {}
    public partial struct TypedQueueConfig<T> {}
    public partial struct TypedRateLimitingQueueConfig<T> {}
    public partial struct TypedWithMaxWaitRateLimiter<T> {}
    public partial struct options {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontainerꓸheap() => builtin.initPackage(typeof(container.heap_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸtimeꓸrate() => builtin.initPackage(typeof(golang.org.x.time.rate_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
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
[GoMethodHost(typeof(workqueue_package.Typed<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛTyped;
[GoMethodHost(typeof(workqueue_package.TypedBucketRateLimiter<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛTypedBucketRateLimiter;
[GoMethodHost(typeof(workqueue_package.TypedItemExponentialFailureRateLimiter<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛTypedItemExponentialFailureRateLimiter;
[GoMethodHost(typeof(workqueue_package.TypedItemFastSlowRateLimiter<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛTypedItemFastSlowRateLimiter;
[GoMethodHost(typeof(workqueue_package.TypedMaxOfRateLimiter<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛTypedMaxOfRateLimiter;
[GoMethodHost(typeof(workqueue_package.TypedWithMaxWaitRateLimiter<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛTypedWithMaxWaitRateLimiter;
[GoMethodHost(typeof(workqueue_package.defaultQueueMetrics<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛdefaultQueueMetrics;
[GoMethodHost(typeof(workqueue_package.defaultRetryMetrics)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛdefaultRetryMetrics;
[GoMethodHost(typeof(workqueue_package.delayingType<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛdelayingType;
[GoMethodHost(typeof(workqueue_package.noMetrics<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛnoMetrics;
[GoMethodHost(typeof(workqueue_package.noopMetric)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛnoopMetric;
[GoMethodHost(typeof(workqueue_package.noopMetricsProvider)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛnoopMetricsProvider;
[GoMethodHost(typeof(workqueue_package.queue<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛqueue;
[GoMethodHost(typeof(workqueue_package.rateLimitingType<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛrateLimitingType;
[GoMethodHost(typeof(workqueue_package.waitForPriorityQueue<>)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class workqueueᴛwaitForPriorityQueue;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class workqueueᴛTyped {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add<T>(this ж<Typed<T>> Ꮡq, T item) => workqueue_package.Add⁔<T>(Ꮡq, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len<T>(this ж<Typed<T>> Ꮡq) => workqueue_package.Len⁔<T>(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (T item, bool shutdown) Get<T>(this ж<Typed<T>> Ꮡq) => workqueue_package.Get⁔<T>(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Done<T>(this ж<Typed<T>> Ꮡq, T item) => workqueue_package.Done⁔<T>(Ꮡq, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ShutDown<T>(this ж<Typed<T>> Ꮡq) => workqueue_package.ShutDown⁔<T>(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ShutDownWithDrain<T>(this ж<Typed<T>> Ꮡq) => workqueue_package.ShutDownWithDrain⁔<T>(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool ShuttingDown<T>(this ж<Typed<T>> Ꮡq) => workqueue_package.ShuttingDown⁔<T>(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateUnfinishedWork<T>(this ж<Typed<T>> Ꮡq) => workqueue_package.updateUnfinishedWork⁔<T>(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateUnfinishedWorkLoop<T>(this ж<Typed<T>> Ꮡq) => workqueue_package.updateUnfinishedWorkLoop⁔<T>(Ꮡq);
}
partial class workqueueᴛTypedBucketRateLimiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration When<T>(this ref TypedBucketRateLimiter<T> r, T item) => workqueue_package.When⁔<T>(ref r, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumRequeues<T>(this ref TypedBucketRateLimiter<T> r, T item) => workqueue_package.NumRequeues⁔<T>(ref r, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Forget<T>(this ref TypedBucketRateLimiter<T> r, T item) => workqueue_package.Forget⁔<T>(ref r, item);
}
partial class workqueueᴛTypedItemExponentialFailureRateLimiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration When<T>(this ж<TypedItemExponentialFailureRateLimiter<T>> Ꮡr, T item) => workqueue_package.When⁔<T>(Ꮡr, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumRequeues<T>(this ж<TypedItemExponentialFailureRateLimiter<T>> Ꮡr, T item) => workqueue_package.NumRequeues⁔<T>(Ꮡr, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Forget<T>(this ж<TypedItemExponentialFailureRateLimiter<T>> Ꮡr, T item) => workqueue_package.Forget⁔<T>(Ꮡr, item);
}
partial class workqueueᴛTypedItemFastSlowRateLimiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration When<T>(this ж<TypedItemFastSlowRateLimiter<T>> Ꮡr, T item) => workqueue_package.When⁔<T>(Ꮡr, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumRequeues<T>(this ж<TypedItemFastSlowRateLimiter<T>> Ꮡr, T item) => workqueue_package.NumRequeues⁔<T>(Ꮡr, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Forget<T>(this ж<TypedItemFastSlowRateLimiter<T>> Ꮡr, T item) => workqueue_package.Forget⁔<T>(Ꮡr, item);
}
partial class workqueueᴛTypedMaxOfRateLimiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration When<T>(this ref TypedMaxOfRateLimiter<T> r, T item) => workqueue_package.When⁔<T>(ref r, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumRequeues<T>(this ref TypedMaxOfRateLimiter<T> r, T item) => workqueue_package.NumRequeues⁔<T>(ref r, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Forget<T>(this ref TypedMaxOfRateLimiter<T> r, T item) => workqueue_package.Forget⁔<T>(ref r, item);
}
partial class workqueueᴛTypedWithMaxWaitRateLimiter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static time.Duration When<T>(this TypedWithMaxWaitRateLimiter<T> w, T item) => workqueue_package.When⁔<T>(w, item);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Forget<T>(this TypedWithMaxWaitRateLimiter<T> w, T item) => workqueue_package.Forget⁔<T>(w, item);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static nint NumRequeues<T>(this TypedWithMaxWaitRateLimiter<T> w, T item) => workqueue_package.NumRequeues⁔<T>(w, item);
}
partial class workqueueᴛdefaultQueueMetrics {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void add<T>(this ж<defaultQueueMetrics<T>> Ꮡm, T item) => workqueue_package.add⁔<T>(Ꮡm, item);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void get<T>(this ж<defaultQueueMetrics<T>> Ꮡm, T item) => workqueue_package.get⁔<T>(Ꮡm, item);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void done<T>(this ж<defaultQueueMetrics<T>> Ꮡm, T item) => workqueue_package.done⁔<T>(Ꮡm, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateUnfinishedWork<T>(this ref defaultQueueMetrics<T> m) => workqueue_package.updateUnfinishedWork⁔<T>(ref m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static float64 sinceInSeconds<T>(this ref defaultQueueMetrics<T> m, time.Time start) => workqueue_package.sinceInSeconds⁔<T>(ref m, start);
}
partial class workqueueᴛdefaultRetryMetrics {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void retry(this ж<defaultRetryMetrics> Ꮡm) => workqueue_package.retry⁔(Ꮡm);
}
partial class workqueueᴛdelayingType {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Add<T>(this delayingType<T> recvᴛ, T item) => workqueue_package.Add⁔<T>(recvᴛ, item);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Done<T>(this delayingType<T> recvᴛ, T item) => workqueue_package.Done⁔<T>(recvᴛ, item);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, bool) Get<T>(this delayingType<T> recvᴛ) => workqueue_package.Get⁔<T>(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len<T>(this delayingType<T> recvᴛ) => workqueue_package.Len⁔<T>(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ShutDownWithDrain<T>(this delayingType<T> recvᴛ) => workqueue_package.ShutDownWithDrain⁔<T>(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ShuttingDown<T>(this delayingType<T> recvᴛ) => workqueue_package.ShuttingDown⁔<T>(recvᴛ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ShutDown<T>(this ж<delayingType<T>> Ꮡq) => workqueue_package.ShutDown⁔<T>(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AddAfter<T>(this ref delayingType<T> q, T item, time.Duration duration) => workqueue_package.AddAfter⁔<T>(ref q, item, duration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void waitingLoop<T>(this ж<delayingType<T>> Ꮡq, logr.Logger logger) => workqueue_package.waitingLoop⁔<T>(Ꮡq, logger);
}
partial class workqueueᴛnoMetrics {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void add<T>(this noMetrics<T> _, T item) => workqueue_package.add⁔<T>(_, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void get<T>(this noMetrics<T> _, T item) => workqueue_package.get⁔<T>(_, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void done<T>(this noMetrics<T> _, T item) => workqueue_package.done⁔<T>(_, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateUnfinishedWork<T>(this noMetrics<T> _) => workqueue_package.updateUnfinishedWork⁔<T>(_);
}
partial class workqueueᴛnoopMetric {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Inc(this noopMetric _) => workqueue_package.Inc⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Dec(this noopMetric _) => workqueue_package.Dec⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this noopMetric _Δp0, float64 _Δp1) => workqueue_package.Set⁔(_Δp0, _Δp1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Observe(this noopMetric _Δp0, float64 _Δp1) => workqueue_package.Observe⁔(_Δp0, _Δp1);
}
partial class workqueueᴛnoopMetricsProvider {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static GaugeMetric NewDepthMetric(this noopMetricsProvider _, @string name) => workqueue_package.NewDepthMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CounterMetric NewAddsMetric(this noopMetricsProvider _, @string name) => workqueue_package.NewAddsMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static HistogramMetric NewLatencyMetric(this noopMetricsProvider _, @string name) => workqueue_package.NewLatencyMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static HistogramMetric NewWorkDurationMetric(this noopMetricsProvider _, @string name) => workqueue_package.NewWorkDurationMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SettableGaugeMetric NewUnfinishedWorkSecondsMetric(this noopMetricsProvider _, @string name) => workqueue_package.NewUnfinishedWorkSecondsMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SettableGaugeMetric NewLongestRunningProcessorSecondsMetric(this noopMetricsProvider _, @string name) => workqueue_package.NewLongestRunningProcessorSecondsMetric⁔(_, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CounterMetric NewRetriesMetric(this noopMetricsProvider _, @string name) => workqueue_package.NewRetriesMetric⁔(_, name);
}
partial class workqueueᴛqueue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Touch<T>(this ref queue<T> q, T item) => workqueue_package.Touch⁔<T>(ref q, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push<T>(this ref queue<T> q, T item) => workqueue_package.Push⁔<T>(ref q, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len<T>(this ref queue<T> q) => workqueue_package.Len⁔<T>(ref q);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static T /*item*/ Pop<T>(this ref queue<T> q) => workqueue_package.Pop⁔<T>(ref q);
}
partial class workqueueᴛrateLimitingType {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Add<T>(this rateLimitingType<T> recvᴛ, T item) => workqueue_package.Add⁔<T>(recvᴛ, item);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AddAfter<T>(this rateLimitingType<T> recvᴛ, T item, time.Duration duration) => workqueue_package.AddAfter⁔<T>(recvᴛ, item, duration);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Done<T>(this rateLimitingType<T> recvᴛ, T item) => workqueue_package.Done⁔<T>(recvᴛ, item);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (T, bool) Get<T>(this rateLimitingType<T> recvᴛ) => workqueue_package.Get⁔<T>(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len<T>(this rateLimitingType<T> recvᴛ) => workqueue_package.Len⁔<T>(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ShutDown<T>(this rateLimitingType<T> recvᴛ) => workqueue_package.ShutDown⁔<T>(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ShutDownWithDrain<T>(this rateLimitingType<T> recvᴛ) => workqueue_package.ShutDownWithDrain⁔<T>(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ShuttingDown<T>(this rateLimitingType<T> recvᴛ) => workqueue_package.ShuttingDown⁔<T>(recvᴛ);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void AddRateLimited<T>(this ref rateLimitingType<T> q, T item) => workqueue_package.AddRateLimited⁔<T>(ref q, item);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static nint NumRequeues<T>(this ref rateLimitingType<T> q, T item) => workqueue_package.NumRequeues⁔<T>(ref q, item);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Forget<T>(this ref rateLimitingType<T> q, T item) => workqueue_package.Forget⁔<T>(ref q, item);
}
partial class workqueueᴛwaitForPriorityQueue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len<T>(this waitForPriorityQueue<T> pq) => workqueue_package.Len⁔<T>(pq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less<T>(this waitForPriorityQueue<T> pq, nint i, nint j) => workqueue_package.Less⁔<T>(pq, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap<T>(this waitForPriorityQueue<T> pq, nint i, nint j) => workqueue_package.Swap⁔<T>(pq, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push<T>(this ref waitForPriorityQueue<T> pq, any x) => workqueue_package.Push⁔<T>(ref pq, x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Pop<T>(this ref waitForPriorityQueue<T> pq) => workqueue_package.Pop⁔<T>(ref pq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Peek<T>(this waitForPriorityQueue<T> pq) => workqueue_package.Peek⁔<T>(pq);
}
// </MethodForwarders>
