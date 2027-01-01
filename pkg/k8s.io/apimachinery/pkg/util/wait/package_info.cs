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
using clock = go.k8s.io.utils.clock_package;
using context = go.context_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.wait_package;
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
[assembly: GoImplement<channelContext, context_package.Context>]
[assembly: GoImplement<errInterrupted, error>]
[assembly: GoImplement<exponentialBackoffManagerImpl, BackoffManager>(Pointer = true)]
[assembly: GoImplement<fixedTimer, Timer>(Pointer = true)]
[assembly: GoImplement<jitteredBackoffManagerImpl, BackoffManager>(Pointer = true)]
[assembly: GoImplement<noopTimer, Timer>]
[assembly: GoImplement<variableTimer, Timer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Backoff))]
[assembly: GoFieldAccess(typeof(Group))]
[assembly: GoFieldAccess(typeof(backoffManager))]
[assembly: GoFieldAccess(typeof(time_package.Ticker))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/wait/backoff.go", "backoff.cs", "ACV0ooKUgoKsgoKCgoKUgoSCvIKCtIKkqKSCgpSUloKCgoKmqIKmAAIWgoKUgoKClAAKJIIAAhCCAAIWggACEoIAAh6CAAIYggACEoKAvoKCgqTYgqaCgoKUggACELSClAARKKKClJS0grSsooKCgqSkqqIAD16CABAmgoKClIKqgoKkpAAJNIIABxCCgoKUqoKCgpSUAAIgooKClIKUlAACEKKCpNiCpoKmgrTq", "77-82:1;233-233:1;253-256:1", "89=k8s.io/utils/clock.RealClock.NewTimer;92=k8s.io/utils/clock.RealClock.NewTicker", "113=Now/1/1/6;170=Invoke/1/1/3;259=Now/1/1/13", "171:25")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/wait/delay.go", "delay.cs", "ABxAgqqCuoKCgoKC", "46-50:1", "39=k8s.io/utils/clock.RealClock.NewTimer")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/wait/error.go", "error.cs", "ABc4AAEwgpikAAgagpikzpSCgoKElA==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/wait/loop.go", "loop.cs", "ABlKgpSClIKsgoCCgpTIgqaGtAAFFICCtoKUgIKClKSC", "51-54:1;85-88:2", "", "38=Invoke/1/1/3;72=Invoke/1/1/3", "39:29,73:29")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/wait/poll.go", "poll.cs", "ABhAggACGIKCggACIoIAAiSCAAIYggACGIIAAhqCAAIaggACIoIAAiKCAAIWggACGIIAAhqCAAIcggACHIKCgoKUgriopAADIIKClJKUgqSCiIKCtoLIAAoKpMo=", "277-314:1;280-311:1.1", "", "", "31:17,110:25,121:29")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/wait/timer.go", "timer.cs", "ACJkgoKCpoKUggAHEIKCgpSUgoKUgpSCgpSCAAgSgoKUlJaCgpSCypo=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/wait/wait.go", "wait.cs", "AB9Q7oKqgpK8goK6goKCgoKsgqqegoKUggAGHIKCvoKmAAUQgoKkpKaCmoSCroKCAAQWggAERIKCgoKCtIKClIKUgso=", "54-56:1;62-64:1;70-73:1;112-114:1;171-173:1", "", "", "113:17,118:17,132:17")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static go.k8s.io.apimachinery.pkg.util.wait_package;
using clock = go.k8s.io.utils.clock_package;
using context = go.context_package;
using time = go.time_package;

[GoPackage("wait", ImportPath = "k8s.io/apimachinery/pkg/util/wait")]
public static partial class wait_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct backoffManager {}
    internal partial struct channelContext {}
    internal partial struct errInterrupted {}
    internal partial struct exponentialBackoffManagerImpl {}
    internal partial struct fixedTimer {}
    internal partial struct jitteredBackoffManagerImpl {}
    internal partial struct noopTimer {}
    internal partial struct variableTimer {}
    public partial interface BackoffManager {}
    public partial interface Timer {}
    public partial struct Backoff {}
    [GoBoxViews] public partial struct Group {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(go.math.rand_package));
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
[GoMethodHost(typeof(wait_package.Backoff)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛBackoff;
[GoMethodHost(typeof(wait_package.ConditionFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛConditionFunc;
[GoMethodHost(typeof(wait_package.DelayFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛDelayFunc;
[GoMethodHost(typeof(wait_package.Group)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛGroup;
[GoMethodHost(typeof(wait_package.backoffManager)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛbackoffManager;
[GoMethodHost(typeof(wait_package.channelContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛchannelContext;
[GoMethodHost(typeof(wait_package.errInterrupted)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛerrInterrupted;
[GoMethodHost(typeof(wait_package.exponentialBackoffManagerImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛexponentialBackoffManagerImpl;
[GoMethodHost(typeof(wait_package.fixedTimer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛfixedTimer;
[GoMethodHost(typeof(wait_package.jitteredBackoffManagerImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛjitteredBackoffManagerImpl;
[GoMethodHost(typeof(wait_package.noopTimer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛnoopTimer;
[GoMethodHost(typeof(wait_package.variableTimer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛvariableTimer;
[GoMethodHost(typeof(wait_package.waitFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class waitᴛwaitFunc;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class waitᴛBackoff {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration Step(this ж<Backoff> Ꮡb) => wait_package.Step⁔(Ꮡb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DelayFunc DelayFunc(this Backoff b) => wait_package.DelayFunc⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Timer Timer(this Backoff b) => wait_package.Timer⁔(b);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static DelayFunc DelayWithReset(this Backoff b, clock.Clock c, time.Duration resetInterval) => wait_package.DelayWithReset⁔(b, c, resetInterval);
}
partial class waitᴛConditionFunc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ConditionWithContextFunc WithContext(this ConditionFunc cf) => wait_package.WithContext⁔(cf);
}
partial class waitᴛDelayFunc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Timer Timer(this DelayFunc fn, clock.Clock c) => wait_package.Timer⁔(fn, c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Until(this DelayFunc fn, context.Context ctx, bool immediate, bool sliding, ConditionWithContextFunc condition) => wait_package.Until⁔(fn, ctx, immediate, sliding, condition);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DelayFunc Concurrent(this DelayFunc fn) => wait_package.Concurrent⁔(fn);
}
partial class waitᴛGroup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Wait(this ж<Group> Ꮡg) => wait_package.Wait⁔(Ꮡg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void StartWithChannel(this ж<Group> Ꮡg, /*<-*/channel<EmptyStruct> stopCh, Action</*<-*/channel<EmptyStruct>> f) => wait_package.StartWithChannel⁔(Ꮡg, stopCh, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void StartWithContext(this ж<Group> Ꮡg, context.Context ctx, Action<context.Context> f) => wait_package.StartWithContext⁔(Ꮡg, ctx, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Start(this ж<Group> Ꮡg, Action f) => wait_package.Start⁔(Ꮡg, f);
}
partial class waitᴛbackoffManager {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration Step(this ж<backoffManager> Ꮡb) => wait_package.Step⁔(Ꮡb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static clock.Timer Backoff(this ж<backoffManager> Ꮡb) => wait_package.Backoff⁔(Ꮡb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Timer Timer(this ж<backoffManager> Ꮡb) => wait_package.Timer⁔(Ꮡb);
}
partial class waitᴛchannelContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<EmptyStruct> Done(this channelContext c) => wait_package.Done⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Err(this channelContext c) => wait_package.Err⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (time.Time, bool) Deadline(this channelContext c) => wait_package.Deadline⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Value(this channelContext c, any key) => wait_package.Value⁔(c, key);
}
partial class waitᴛerrInterrupted {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Unwrap(this errInterrupted e) => wait_package.Unwrap⁔(e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Is(this errInterrupted e, error target) => wait_package.Is⁔(e, target);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string Error(this errInterrupted e) => wait_package.Error⁔(e);
}
partial class waitᴛexponentialBackoffManagerImpl {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static time.Duration getNextBackoff(this ref exponentialBackoffManagerImpl b) => wait_package.getNextBackoff⁔(ref b);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static clock.Timer Backoff(this ref exponentialBackoffManagerImpl b) => wait_package.Backoff⁔(ref b);
}
partial class waitᴛfixedTimer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static /*<-*/channel<time.Time> C(this ref fixedTimer t) => wait_package.C⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Next(this ref fixedTimer t) => wait_package.Next⁔(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Stop(this ref fixedTimer t) => wait_package.Stop⁔(ref t);
}
partial class waitᴛjitteredBackoffManagerImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration getNextBackoff(this ref jitteredBackoffManagerImpl j) => wait_package.getNextBackoff⁔(ref j);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static clock.Timer Backoff(this ref jitteredBackoffManagerImpl j) => wait_package.Backoff⁔(ref j);
}
partial class waitᴛnoopTimer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<time.Time> C(this noopTimer t) => wait_package.C⁔(t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Next(this noopTimer _) => wait_package.Next⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this noopTimer _) => wait_package.Stop⁔(_);
}
partial class waitᴛvariableTimer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static /*<-*/channel<time.Time> C(this ref variableTimer t) => wait_package.C⁔(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Next(this ref variableTimer t) => wait_package.Next⁔(ref t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Stop(this ref variableTimer t) => wait_package.Stop⁔(ref t);
}
partial class waitᴛwaitFunc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static waitWithContextFunc WithContext(this waitFunc w) => wait_package.WithContext⁔(w);
}
// </MethodForwarders>
