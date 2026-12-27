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
using time = go.time_package;
using url = go.net.url_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.metrics_package;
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
[assembly: GoImplement<noopCalls, CallsMetric>]
[assembly: GoImplement<noopDuration, DurationMetric>]
[assembly: GoImplement<noopExpiry, ExpiryMetric>]
[assembly: GoImplement<noopLatency, LatencyMetric>]
[assembly: GoImplement<noopPolicy, PolicyCallsMetric>]
[assembly: GoImplement<noopPolicy, TransportCacheGCCallsMetric>]
[assembly: GoImplement<noopPolicy, TransportCreateCallsMetric>]
[assembly: GoImplement<noopResolverLatency, ResolverLatencyMetric>]
[assembly: GoImplement<noopResult, ResultMetric>]
[assembly: GoImplement<noopRetry, RetryMetric>]
[assembly: GoImplement<noopSize, SizeMetric>]
[assembly: GoImplement<noopTransportCAReloads, TransportCAReloadsMetric>]
[assembly: GoImplement<noopTransportCache, TransportCacheMetric>]
[assembly: GoImplement<noopTransportCacheGCCalls, PolicyCallsMetric>]
[assembly: GoImplement<noopTransportCacheGCCalls, TransportCacheGCCallsMetric>]
[assembly: GoImplement<noopTransportCacheGCCalls, TransportCreateCallsMetric>]
[assembly: GoImplement<noopTransportCertRotationGCCalls, TransportCertRotationGCCallsMetric>]
[assembly: GoImplement<noopTransportCreateCalls, PolicyCallsMetric>]
[assembly: GoImplement<noopTransportCreateCalls, TransportCacheGCCallsMetric>]
[assembly: GoImplement<noopTransportCreateCalls, TransportCreateCallsMetric>]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/metrics/metrics.go", "metrics.cs", "ACBsgoIAO6QBhISEhISEhIaGhoaGhIaGABU+gpKClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIKUgpSClIL+yMjI2sjIyMjIyMjIyA==", "207-259:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using static go.k8s.io.client_go.tools.metrics_package;
using context = go.context_package;
using time = go.time_package;
using url = go.net.url_package;

[GoPackage("metrics", ImportPath = "k8s.io/client-go/tools/metrics")]
public static partial class metrics_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct noopCalls {}
    internal partial struct noopDuration {}
    internal partial struct noopExpiry {}
    internal partial struct noopLatency {}
    internal partial struct noopPolicy {}
    internal partial struct noopResolverLatency {}
    internal partial struct noopResult {}
    internal partial struct noopRetry {}
    internal partial struct noopSize {}
    internal partial struct noopTransportCAReloads {}
    internal partial struct noopTransportCache {}
    internal partial struct noopTransportCacheGCCalls {}
    internal partial struct noopTransportCertRotationGCCalls {}
    internal partial struct noopTransportCreateCalls {}
    public partial interface CallsMetric {}
    public partial interface DurationMetric {}
    public partial interface ExpiryMetric {}
    public partial interface LatencyMetric {}
    public partial interface PolicyCallsMetric {}
    public partial interface ResolverLatencyMetric {}
    public partial interface ResultMetric {}
    public partial interface RetryMetric {}
    public partial interface SizeMetric {}
    public partial interface TransportCAReloadsMetric {}
    public partial interface TransportCacheGCCallsMetric {}
    public partial interface TransportCacheMetric {}
    public partial interface TransportCertRotationGCCallsMetric {}
    public partial interface TransportCreateCallsMetric {}
    public partial struct RegisterOpts {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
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
[GoMethodHost(typeof(metrics_package.noopCalls)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopCalls;
[GoMethodHost(typeof(metrics_package.noopDuration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopDuration;
[GoMethodHost(typeof(metrics_package.noopExpiry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopExpiry;
[GoMethodHost(typeof(metrics_package.noopLatency)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopLatency;
[GoMethodHost(typeof(metrics_package.noopPolicy)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopPolicy;
[GoMethodHost(typeof(metrics_package.noopResolverLatency)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopResolverLatency;
[GoMethodHost(typeof(metrics_package.noopResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopResult;
[GoMethodHost(typeof(metrics_package.noopRetry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopRetry;
[GoMethodHost(typeof(metrics_package.noopSize)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopSize;
[GoMethodHost(typeof(metrics_package.noopTransportCAReloads)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopTransportCAReloads;
[GoMethodHost(typeof(metrics_package.noopTransportCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopTransportCache;
[GoMethodHost(typeof(metrics_package.noopTransportCacheGCCalls)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopTransportCacheGCCalls;
[GoMethodHost(typeof(metrics_package.noopTransportCertRotationGCCalls)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopTransportCertRotationGCCalls;
[GoMethodHost(typeof(metrics_package.noopTransportCreateCalls)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metricsᴛnoopTransportCreateCalls;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class metricsᴛnoopCalls {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Increment(this noopCalls _Δp0, nint _Δp1, @string _Δp2) => metrics_package.Increment⁔(_Δp0, _Δp1, _Δp2);
}
partial class metricsᴛnoopDuration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Observe(this noopDuration _Δp0, time.Duration _Δp1) => metrics_package.Observe⁔(_Δp0, _Δp1);
}
partial class metricsᴛnoopExpiry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Set(this noopExpiry _Δp0, ж<time.Time> _Δp1) => metrics_package.Set⁔(_Δp0, _Δp1);
}
partial class metricsᴛnoopLatency {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Observe(this noopLatency _Δp0, context.Context _Δp1, @string _Δp2, url.URL _Δp3, time.Duration _Δp4) => metrics_package.Observe⁔(_Δp0, _Δp1, _Δp2, _Δp3, _Δp4);
}
partial class metricsᴛnoopPolicy {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Increment(this noopPolicy _Δp0, @string _Δp1) => metrics_package.Increment⁔(_Δp0, _Δp1);
}
partial class metricsᴛnoopResolverLatency {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Observe(this noopResolverLatency n, context.Context ctx, @string host, time.Duration latency) => metrics_package.Observe⁔(n, ctx, host, latency);
}
partial class metricsᴛnoopResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Increment(this noopResult _Δp0, context.Context _Δp1, @string _Δp2, @string _Δp3, @string _Δp4) => metrics_package.Increment⁔(_Δp0, _Δp1, _Δp2, _Δp3, _Δp4);
}
partial class metricsᴛnoopRetry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void IncrementRetry(this noopRetry _Δp0, context.Context _Δp1, @string _Δp2, @string _Δp3, @string _Δp4) => metrics_package.IncrementRetry⁔(_Δp0, _Δp1, _Δp2, _Δp3, _Δp4);
}
partial class metricsᴛnoopSize {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Observe(this noopSize _Δp0, context.Context _Δp1, @string _Δp2, @string _Δp3, float64 _Δp4) => metrics_package.Observe⁔(_Δp0, _Δp1, _Δp2, _Δp3, _Δp4);
}
partial class metricsᴛnoopTransportCAReloads {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Increment(this noopTransportCAReloads _, @string result, @string reason) => metrics_package.Increment⁔(_, result, reason);
}
partial class metricsᴛnoopTransportCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Observe(this noopTransportCache _Δp0, nint _Δp1) => metrics_package.Observe⁔(_Δp0, _Δp1);
}
partial class metricsᴛnoopTransportCacheGCCalls {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Increment(this noopTransportCacheGCCalls _Δp0, @string _Δp1) => metrics_package.Increment⁔(_Δp0, _Δp1);
}
partial class metricsᴛnoopTransportCertRotationGCCalls {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Increment(this noopTransportCertRotationGCCalls _) => metrics_package.Increment⁔(_);
}
partial class metricsᴛnoopTransportCreateCalls {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Increment(this noopTransportCreateCalls _Δp0, @string _Δp1) => metrics_package.Increment⁔(_Δp0, _Δp1);
}
// </MethodForwarders>
