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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.util.flowcontrol_package;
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
[assembly: GoImplement<fakeAlwaysRateLimiter, RateLimiter>(Pointer = true)]
[assembly: GoImplement<fakeNeverRateLimiter, RateLimiter>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, Clock>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, Clock>]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.Clock>]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.PassiveClock>]
[assembly: GoImplement<tokenBucketPassiveRateLimiter, PassiveRateLimiter>(Pointer = true)]
[assembly: GoImplement<tokenBucketRateLimiter, RateLimiter>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(backoffEntry))]
[assembly: GoFieldAccess(typeof(fakeNeverRateLimiter))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/flowcontrol/backoff.go", "backoff.cs", "ACtmgqaCpoKmgoKmgoKClAAJFqKCgoKCgpSoooKCgoKCpIKClIKWooKCgpaigoKCgpSClKiigoKCgpSClKyigoKCgoKmlKKCgoKWgoKCpoKCpqiCgpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/flowcontrol/throttle.go", "throttle.cs", "ADV+goKqgoIACBKYgoKsgoKmgtyC7qaCpoK4goLGgtqCpoKmlJSCpoLugoKCpoKmgqaCpoKmgqiCgpY=", "", "", "83=newTokenBucketRateLimiterWithPassiveClock/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.util;

using static go.k8s.io.client_go.util.flowcontrol_package;
using context = go.context_package;
using time = go.time_package;

[GoPackage("flowcontrol", ImportPath = "k8s.io/client-go/util/flowcontrol")]
public static partial class flowcontrol_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct backoffEntry {}
    internal partial struct fakeAlwaysRateLimiter {}
    [GoBoxViews] internal partial struct fakeNeverRateLimiter {}
    internal partial struct tokenBucketPassiveRateLimiter {}
    internal partial struct tokenBucketRateLimiter {}
    public partial interface Clock {}
    public partial interface PassiveRateLimiter {}
    public partial interface RateLimiter {}
    [GoBoxViews] public partial struct Backoff {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸtimeꓸrate() => builtin.initPackage(typeof(golang.org.x.time.rate_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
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
[GoMethodHost(typeof(flowcontrol_package.Backoff)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowcontrolᴛBackoff;
[GoMethodHost(typeof(flowcontrol_package.fakeAlwaysRateLimiter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowcontrolᴛfakeAlwaysRateLimiter;
[GoMethodHost(typeof(flowcontrol_package.fakeNeverRateLimiter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowcontrolᴛfakeNeverRateLimiter;
[GoMethodHost(typeof(flowcontrol_package.tokenBucketPassiveRateLimiter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowcontrolᴛtokenBucketPassiveRateLimiter;
[GoMethodHost(typeof(flowcontrol_package.tokenBucketRateLimiter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowcontrolᴛtokenBucketRateLimiter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class flowcontrolᴛBackoff {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration Get(this ж<Backoff> Ꮡp, @string id) => flowcontrol_package.Get⁔(Ꮡp, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Next(this ж<Backoff> Ꮡp, @string id, time.Time eventTime) => flowcontrol_package.Next⁔(Ꮡp, id, eventTime);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<Backoff> Ꮡp, @string id) => flowcontrol_package.Reset⁔(Ꮡp, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsInBackOffSince(this ж<Backoff> Ꮡp, @string id, time.Time eventTime) => flowcontrol_package.IsInBackOffSince⁔(Ꮡp, id, eventTime);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsInBackOffSinceUpdate(this ж<Backoff> Ꮡp, @string id, time.Time eventTime) => flowcontrol_package.IsInBackOffSinceUpdate⁔(Ꮡp, id, eventTime);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void GC(this ж<Backoff> Ꮡp) => flowcontrol_package.GC⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeleteEntry(this ж<Backoff> Ꮡp, @string id) => flowcontrol_package.DeleteEntry⁔(Ꮡp, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<backoffEntry> initEntryUnsafe(this ref Backoff p, @string id) => flowcontrol_package.initEntryUnsafe⁔(ref p, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration jitter(this ref Backoff p, time.Duration delay) => flowcontrol_package.jitter⁔(ref p, delay);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool hasExpired(this ref Backoff p, time.Time eventTime, time.Time lastUpdate, time.Duration maxDuration) => flowcontrol_package.hasExpired⁔(ref p, eventTime, lastUpdate, maxDuration);
}
partial class flowcontrolᴛfakeAlwaysRateLimiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool TryAccept(this ref fakeAlwaysRateLimiter t) => flowcontrol_package.TryAccept⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this ref fakeAlwaysRateLimiter t) => flowcontrol_package.Stop⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Accept(this ref fakeAlwaysRateLimiter t) => flowcontrol_package.Accept⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static float32 QPS(this ref fakeAlwaysRateLimiter t) => flowcontrol_package.QPS⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Wait(this ref fakeAlwaysRateLimiter t, context.Context ctx) => flowcontrol_package.Wait⁔(ref t, ctx);
}
partial class flowcontrolᴛfakeNeverRateLimiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool TryAccept(this ref fakeNeverRateLimiter t) => flowcontrol_package.TryAccept⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this ж<fakeNeverRateLimiter> Ꮡt) => flowcontrol_package.Stop⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Accept(this ж<fakeNeverRateLimiter> Ꮡt) => flowcontrol_package.Accept⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static float32 QPS(this ref fakeNeverRateLimiter t) => flowcontrol_package.QPS⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Wait(this ref fakeNeverRateLimiter t, context.Context ctx) => flowcontrol_package.Wait⁔(ref t, ctx);
}
partial class flowcontrolᴛtokenBucketPassiveRateLimiter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this ref tokenBucketPassiveRateLimiter tbprl) => flowcontrol_package.Stop⁔(ref tbprl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static float32 QPS(this ref tokenBucketPassiveRateLimiter tbprl) => flowcontrol_package.QPS⁔(ref tbprl);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool TryAccept(this ref tokenBucketPassiveRateLimiter tbprl) => flowcontrol_package.TryAccept⁔(ref tbprl);
}
partial class flowcontrolᴛtokenBucketRateLimiter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Accept(this ref tokenBucketRateLimiter tbrl) => flowcontrol_package.Accept⁔(ref tbrl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Wait(this ref tokenBucketRateLimiter tbrl, context.Context ctx) => flowcontrol_package.Wait⁔(ref tbrl, ctx);
}
// </MethodForwarders>
