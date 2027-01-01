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
using flag = go.flag_package;
using logr = go.github.com.go_logr.logr_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using slog = go.log.slog_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.klog.v2.textlogger_package;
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
[assembly: GoImplement<tlogger, KlogBufferWriter>(Pointer = true)]
[assembly: GoImplement<tlogger, go.github.com.go_logr.logr_package.CallDepthLogSink>(Pointer = true)]
[assembly: GoImplement<tlogger, go.github.com.go_logr.logr_package.LogSink>(Pointer = true)]
[assembly: GoImplement<tlogger, go.github.com.go_logr.logr_package.SlogSink>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Config))]
[assembly: GoFieldAccess(typeof(configOptions))]
[assembly: GoFieldAccess(typeof(go.k8s.io.klog.v2.@internal.buffer_package.Buffer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/textlogger/options.go", "options.cs", "ACJUgqyCAA4igoS8goK+goK6goIAAxSiggADHIKCAAMagoK8ogAKFoKoggACEKKC", "68-71:1;77-79:1;86-88:1;93-95:1;105-107:1;121-123:1;136-138:1", "", "102=New/1/1/1")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/textlogger/textlogger.go", "textlogger.cs", "ACNQAAQYggANJoKmgoKCpoKmoqaipqKCgoKGgoKCgoKAgqSUpoKCgpTWqIKWgpSEgpSmlIKClIKClJKUgqyCgoiCgoKCloKCgoKUpqKCggAGGIKC")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/textlogger/textlogger_slog.go", "textlogger_slog.cs", "AB9AsqaCgpKmgoKClJSm")]
// </GoSourcePositionMaps>

namespace go.k8s.io.klog.v2;

using static go.k8s.io.klog.v2.textlogger_package;
using context = go.context_package;
using flag = go.flag_package;
using logr = go.github.com.go_logr.logr_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using slog = go.log.slog_package;
using time = go.time_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("textlogger", ImportPath = "k8s.io/klog/v2/textlogger")]
public static partial class textlogger_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct tlogger {}
    public partial interface KlogBufferWriter {}
    [GoBoxViews] public partial struct Config {}
    public partial struct configOptions {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸflag() => builtin.initPackage(typeof(flag_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_logrꓸlogr() => builtin.initPackage(typeof(github.com.go_logr.logr_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸbuffer() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.buffer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸserialize() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.serialize_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸseverity() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.severity_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸsloghandler() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.sloghandler_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸverbosity() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.verbosity_package));
    [GoInit] internal static void initᴛᴛimportꓸlogꓸslog() => builtin.initPackage(typeof(log.slog_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(textlogger_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textloggerᴛConfig;
[GoMethodHost(typeof(textlogger_package.tlogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class textloggerᴛtlogger;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class textloggerᴛConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flag.Value Verbosity(this ref Config c) => textlogger_package.Verbosity⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flag.Value VModule(this ref Config c) => textlogger_package.VModule⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddFlags(this ref Config c, ж<flag.FlagSet> Ꮡfs) => textlogger_package.AddFlags⁔(ref c, Ꮡfs);
}
partial class textloggerᴛtlogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Init(this ref tlogger l, logr.RuntimeInfo info) => textlogger_package.Init⁔(ref l, info);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.LogSink WithCallDepth(this ref tlogger l, nint depth) => textlogger_package.WithCallDepth⁔(ref l, depth);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool Enabled(this ref tlogger l, nint level) => textlogger_package.Enabled⁔(ref l, level);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Info(this ж<tlogger> Ꮡl, nint _, @string msg, params ꓸꓸꓸany kvListʗp) => textlogger_package.Info⁔(Ꮡl, _, msg, kvListʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Error(this ж<tlogger> Ꮡl, error err, @string msg, params ꓸꓸꓸany kvListʗp) => textlogger_package.Error⁔(Ꮡl, err, msg, kvListʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void print(this ж<tlogger> Ꮡl, error err, severity.Severity s, @string msg, slice<any> kvList) => textlogger_package.print⁔(Ꮡl, err, s, msg, kvList);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void printWithInfos(this ж<tlogger> Ꮡl, @string @file, nint line, time.Time now, error err, severity.Severity s, @string msg, slice<any> kvList) => textlogger_package.printWithInfos⁔(Ꮡl, @file, line, now, err, s, msg, kvList);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void WriteKlogBuffer(this ref tlogger l, slice<byte> data) => textlogger_package.WriteKlogBuffer⁔(ref l, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.LogSink WithName(this ref tlogger l, @string name) => textlogger_package.WithName⁔(ref l, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.LogSink WithValues(this ref tlogger l, params ꓸꓸꓸany kvListʗp) => textlogger_package.WithValues⁔(ref l, kvListʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Handle(this ж<tlogger> Ꮡl, context.Context ctx, slog.Record record) => textlogger_package.Handle⁔(Ꮡl, ctx, record);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.SlogSink WithAttrs(this ref tlogger l, slice<slog.Attr> attrs) => textlogger_package.WithAttrs⁔(ref l, attrs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.SlogSink WithGroup(this ref tlogger l, @string name) => textlogger_package.WithGroup⁔(ref l, name);
}
// </MethodForwarders>
