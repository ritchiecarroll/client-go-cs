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
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.klog.v2.@internal.clock_package;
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
[assembly: GoImplement<RealClock, Clock>(Pointer = true)]
[assembly: GoImplement<RealClock, PassiveClock>(Pointer = true)]
[assembly: GoImplement<RealClock, WithDelayedExecution>(Pointer = true)]
[assembly: GoImplement<RealClock, WithDelayedExecution>]
[assembly: GoImplement<RealClock, WithTickerAndDelayedExecution>(Pointer = true)]
[assembly: GoImplement<RealClock, WithTickerAndDelayedExecution>]
[assembly: GoImplement<realTicker, Ticker>(Pointer = true)]
[assembly: GoImplement<realTimer, Timer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("k8s.io/klog/v2")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(time_package.Ticker))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/internal/clock/clock.go", "clock.cs", "ADWQAcyCqIKsgqiCzILMgs6CAAgWAAUQgqiCqILugqaC", "", "", "72=NewTimer/1/1/1;78=AfterFunc/1/1/1;84=NewTicker/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.klog.v2.@internal;

using static go.k8s.io.klog.v2.@internal.clock_package;
using time = go.time_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("clock", ImportPath = "k8s.io/klog/v2/internal/clock")]
public static partial class clock_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct realTicker {}
    internal partial struct realTimer {}
    public partial interface Clock {}
    public partial interface PassiveClock {}
    public partial interface Ticker {}
    public partial interface Timer {}
    public partial interface WithDelayedExecution {}
    public partial interface WithTickerAndDelayedExecution {}
    public partial struct RealClock {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(clock_package.RealClock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clockᴛRealClock;
[GoMethodHost(typeof(clock_package.realTicker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clockᴛrealTicker;
[GoMethodHost(typeof(clock_package.realTimer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class clockᴛrealTimer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class clockᴛRealClock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Time Now(this RealClock _) => clock_package.Now⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration Since(this RealClock _, time.Time ts) => clock_package.Since⁔(_, ts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<time.Time> After(this RealClock _, time.Duration d) => clock_package.After⁔(_, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Timer NewTimer(this RealClock _, time.Duration d) => clock_package.NewTimer⁔(_, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Timer AfterFunc(this RealClock _, time.Duration d, Action f) => clock_package.AfterFunc⁔(_, d, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Ticker NewTicker(this RealClock _, time.Duration d) => clock_package.NewTicker⁔(_, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Sleep(this RealClock _, time.Duration d) => clock_package.Sleep⁔(_, d);
}
partial class clockᴛrealTicker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<time.Time> C(this ref realTicker r) => clock_package.C⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this ref realTicker r) => clock_package.Stop⁔(ref r);
}
partial class clockᴛrealTimer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<time.Time> C(this ref realTimer r) => clock_package.C⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Stop(this ref realTimer r) => clock_package.Stop⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Reset(this ref realTimer r, time.Duration d) => clock_package.Reset⁔(ref r, d);
}
// </MethodForwarders>
