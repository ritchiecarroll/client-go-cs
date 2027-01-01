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
using slog = go.log.slog_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.go_logr.logr_package;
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
[assembly: GoImplement<notFoundError, error>]
[assembly: GoImplement<slogHandler, go.log.slog_package.Handler>(Pointer = true)]
[assembly: GoImplement<slogSink, CallDepthLogSink>(Pointer = true)]
[assembly: GoImplement<slogSink, LogSink>(Pointer = true)]
[assembly: GoImplement<slogSink, Underlier>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(slogHandler))]
[assembly: GoFieldAccess(typeof(slogSink))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/go-logr/logr@v1.4.3/context.go", "context.cs", "ABo2gqaC")]
[assembly: GoPositionMap("github.com/go-logr/logr@v1.4.3/context_slog.go", "context_slog.cs", "ABk6goKCppSktsqCgoKmlKS2zIKClKqCqoI=")]
[assembly: GoPositionMap("github.com/go-logr/logr@v1.4.3/discard.go", "discard.cs", "ABQsgg==")]
[assembly: GoPositionMap("github.com/go-logr/logr@v1.4.3/logr.go", "logr.cs", "ABaqA4KCgoKUrIKogqiCggAHJo4AAhKigpSCgpQAAxyigpSClK6CgpSClIKqhKqigpSCAAIQgoKUggACJIKClIKUAAIigoKkgoKUgIKUtKiCAAYc", "390-390:1;399-399:2")]
[assembly: GoPositionMap("github.com/go-logr/logr@v1.4.3/sloghandler.go", "sloghandler.cs", "AB9avIKmgqayhIKUrIKCgpSClIKUAAIcgoKUpqKCpoKCgpSCgpSUpqKClISUgoKClJSqgoKCgoKCgpSClIKCpqaCgpSClAACIIKCgoKU", "72-75:1")]
[assembly: GoPositionMap("github.com/go-logr/logr@v1.4.3/slogr.go", "slogr.cs", "ABg+goKClJQAAiqCgIK2goCCpA==")]
[assembly: GoPositionMap("github.com/go-logr/logr@v1.4.3/slogsink.go", "slogsink.cs", "ABs8goIADi6CpoKmgoKCpoK2oqaipqKElIKClIKUgraigpSCprKSpqSCgoKCgpQ=", "115-118:1")]
// </GoSourcePositionMaps>

namespace go.github.com.go_logr;

using static go.github.com.go_logr.logr_package;
using context = go.context_package;
using slog = go.log.slog_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("logr", ImportPath = "github.com/go-logr/logr")]
public static partial class logr_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct contextKey {}
    internal partial struct notFoundError {}
    internal partial struct slogHandler {}
    internal partial struct slogSink {}
    public partial interface CallDepthLogSink {}
    public partial interface CallStackHelperLogSink {}
    public partial interface LogSink {}
    public partial interface Marshaler {}
    public partial interface SlogSink {}
    public partial interface Underlier {}
    public partial struct Logger {}
    public partial struct RuntimeInfo {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸlogꓸslog() => builtin.initPackage(typeof(log.slog_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(logr_package.Logger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class logrᴛLogger;
[GoMethodHost(typeof(logr_package.notFoundError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class logrᴛnotFoundError;
[GoMethodHost(typeof(logr_package.slogHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class logrᴛslogHandler;
[GoMethodHost(typeof(logr_package.slogSink)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class logrᴛslogSink;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class logrᴛLogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setSink(this ref Logger l, LogSink sink) => logr_package.setSink⁔(ref l, sink);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static LogSink GetSink(this Logger l) => logr_package.GetSink⁔(l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Logger WithSink(this Logger l, LogSink sink) => logr_package.WithSink⁔(l, sink);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Enabled(this Logger l) => logr_package.Enabled⁔(l);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Info(this Logger l, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => logr_package.Info⁔(l, msg, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Error(this Logger l, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => logr_package.Error⁔(l, err, msg, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Logger V(this Logger l, nint level) => logr_package.V⁔(l, level);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint GetV(this Logger l) => logr_package.GetV⁔(l);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Logger WithValues(this Logger l, params ꓸꓸꓸany keysAndValuesʗp) => logr_package.WithValues⁔(l, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Logger WithName(this Logger l, @string name) => logr_package.WithName⁔(l, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Logger WithCallDepth(this Logger l, nint depth) => logr_package.WithCallDepth⁔(l, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Action, Logger) WithCallStackHelper(this Logger l) => logr_package.WithCallStackHelper⁔(l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsZero(this Logger l) => logr_package.IsZero⁔(l);
}
partial class logrᴛnotFoundError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this notFoundError _) => logr_package.Error⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsNotFound(this notFoundError _) => logr_package.IsNotFound⁔(_);
}
partial class logrᴛslogHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slog.Level GetLevel(this ref slogHandler l) => logr_package.GetLevel⁔(ref l);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Enabled(this ref slogHandler l, context.Context _, slog.Level level) => logr_package.Enabled⁔(ref l, _, level);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Handle(this ж<slogHandler> Ꮡl, context.Context ctx, slog.Record record) => logr_package.Handle⁔(Ꮡl, ctx, record);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static LogSink sinkWithCallDepth(this ref slogHandler l) => logr_package.sinkWithCallDepth⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slog.Handler WithAttrs(this ж<slogHandler> Ꮡl, slice<slog.Attr> attrs) => logr_package.WithAttrs⁔(Ꮡl, attrs);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static slog.Handler WithGroup(this ж<slogHandler> Ꮡl, @string name) => logr_package.WithGroup⁔(Ꮡl, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint levelFromSlog(this ref slogHandler l, slog.Level level) => logr_package.levelFromSlog⁔(ref l, level);
}
partial class logrᴛslogSink {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Init(this ref slogSink l, RuntimeInfo info) => logr_package.Init⁔(ref l, info);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slog.Handler GetUnderlying(this ref slogSink l) => logr_package.GetUnderlying⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static LogSink WithCallDepth(this ref slogSink l, nint depth) => logr_package.WithCallDepth⁔(ref l, depth);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Enabled(this ref slogSink l, nint level) => logr_package.Enabled⁔(ref l, level);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Info(this ref slogSink l, nint level, @string msg, params ꓸꓸꓸany kvListʗp) => logr_package.Info⁔(ref l, level, msg, kvListʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Error(this ref slogSink l, error err, @string msg, params ꓸꓸꓸany kvListʗp) => logr_package.Error⁔(ref l, err, msg, kvListʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void log(this ref slogSink l, error err, @string msg, slog.Level level, params ꓸꓸꓸany kvListʗp) => logr_package.log⁔(ref l, err, msg, level, kvListʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static LogSink WithName(this slogSink lʗp, @string name) => logr_package.WithName⁔(lʗp, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static LogSink WithValues(this slogSink lʗp, params ꓸꓸꓸany kvListʗp) => logr_package.WithValues⁔(lʗp, kvListʗp);
}
// </MethodForwarders>
