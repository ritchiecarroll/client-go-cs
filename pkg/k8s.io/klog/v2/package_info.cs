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
using buffer = go.k8s.io.klog.v2.@internal.buffer_package;
using bytes = go.bytes_package;
using context = go.context_package;
using logr = go.github.com.go_logr.logr_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using slog = go.log.slog_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.klog.v2.klog_package;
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
[assembly: GoDynamicTypeLift("7374727563747b496e666f206b38732e696f2f6b6c6f672f76322e4f757470757453746174733b205761726e696e67206b38732e696f2f6b6c6f672f76322e4f757470757453746174733b204572726f72206b38732e696f2f6b6c6f672f76322e4f757470757453746174737d", "Statsᴛ1")]
[assembly: GoTypeAlias("LogSink", "go.github.com.go_logr.logr_package.LogSink")]
[assembly: GoTypeAlias("Logger", "go.github.com.go_logr.logr_package.Logger")]
[assembly: GoTypeAlias("RuntimeInfo", "go.github.com.go_logr.logr_package.RuntimeInfo")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<Level, flag_package.Value>(Pointer = true)]
[assembly: GoImplement<ObjectRef, go.github.com.go_logr.logr_package.Marshaler>]
[assembly: GoImplement<ObjectRef, go.log.slog_package.LogValuer>]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<formatAny, fmt_package.Stringer>]
[assembly: GoImplement<formatAny, go.github.com.go_logr.logr_package.Marshaler>]
[assembly: GoImplement<go.k8s.io.klog.v2.@internal.buffer_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.klog.v2.@internal.clock_package.RealClock, go.k8s.io.klog.v2.@internal.clock_package.Clock>]
[assembly: GoImplement<klogger, go.github.com.go_logr.logr_package.CallDepthLogSink>(Pointer = true)]
[assembly: GoImplement<klogger, go.github.com.go_logr.logr_package.LogSink>(Pointer = true)]
[assembly: GoImplement<klogger, go.github.com.go_logr.logr_package.SlogSink>(Pointer = true)]
[assembly: GoImplement<kobjSlice, fmt_package.Stringer>]
[assembly: GoImplement<kobjSlice, go.github.com.go_logr.logr_package.Marshaler>]
[assembly: GoImplement<kobjSlice, go.log.slog_package.LogValuer>]
[assembly: GoImplement<logBridge, io_package.Writer>]
[assembly: GoImplement<moduleSpec, flag_package.Value>(Pointer = true)]
[assembly: GoImplement<severityValue, flag_package.Value>(Pointer = true)]
[assembly: GoImplement<state, State>(Pointer = true)]
[assembly: GoImplement<strings_package.Builder, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<syncBuffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<traceLocation, flag_package.Value>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(OutputStats))]
[assembly: GoFieldAccess(typeof(flag_package.Flag))]
[assembly: GoFieldAccess(typeof(flushDaemon))]
[assembly: GoFieldAccess(typeof(formatAny))]
[assembly: GoFieldAccess(typeof(go.k8s.io.klog.v2.@internal.buffer_package.Buffer))]
[assembly: GoFieldAccess(typeof(go.os.user_package.User))]
[assembly: GoFieldAccess(typeof(logWriter))]
[assembly: GoFieldAccess(typeof(loggerOptions))]
[assembly: GoFieldAccess(typeof(loggingT))]
[assembly: GoFieldAccess(typeof(severityValue))]
[assembly: GoFieldAccess(typeof(syncBuffer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/contextual.go", "contextual.cs", "ABpOAAEoggACGKKCgpQABRKCgrqCggADHIKCABAygoIAAhaCrIKCgrisgq6ChqaqooKUqoKClKqCgpQ=", "87-89:1;94-96:1;110-112:1")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/contextual_slog.go", "contextual_slog.cs", "ABk6og==")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/exit.go", "exit.cs", "ABxWrIKCroKCkoKU5g==", "60-63:1")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/format.go", "format.cs", "ABxKgu6igoKCgpSmqoKmgg==")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/imports.go", "imports.cs", "ABtK")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/k8s_references.go", "k8s_references.cs", "ACFEgoKCgoKCgpSmooKCpqKCgpTKgqgABhaCgpSCpt6CAAUSgoKClIKCgpSmAAIagu6ClIKCgpSmgoKClKaCgpbYpIKCgoKCgpSmppSigpaC2IKkgoKCgpSCgoKClIKm", "", "", "85=GetName/1/1/1,GetNamespace/1/1/2")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/k8s_references_slog.go", "k8s_references_slog.cs", "ABc0goKUppSCpg==")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/klog.go", "klog.cs", "ADecAoKogqiCqIKogoSClIKClJSCAAcUgqiCAAoSAAcqgqiCqIKogqiCgoKUgoKCAAwkgoKUgqakgoKmgoKCgpSUqoKmmIKCgpSCgoKmgoKChJSCgpSCgoKUgpSClpSqggAHFoKsgoKUgpSmpIKCqoKmmqKEgoKCgpSCgpSSgpSCgpSClIKCgoL+hKamlIKCloKCgoKCgoKCgoKClIIAAhCigqaCuoIAG5oBpIKClIKCpgAKMKSEloKCqoKmmIKCggAQLKSGgoKUgoKmgpSCgoIAASyCgoKClIKCgoKCyqiCgoKUgqaipsKCpoiCgpSClIKmoqaygqaCpsiCgpSClIKClKaipsKCpoiCgpSClIKClKzCiIKClIKUgoKUqLKClIKClKiygpSCgpTaqIKWgpSCgpSChKiCgoKClJaCgoKCgpSCloKClIKWsoKCgoS4goK2goKClIKYgpSmhoSWggADEIamhoKCgqaUgoKCuIKUlIKkgqSCpNqEgoKCgpyCuIKSgoKmgoKClJSCgpQAAxaChIKClIKCAAsigoKElpamsoKCpoKCgpSsgoKClIKCgpSCgoKWlJSUgqiCgoKCgpKCAAQUooKClIKGkILKgpSkAAwggoKUAAUQooKUgqaClIKSgoCSgrS0griYooKUgqaClIKClqKCgqyCqoKCqKKCgoSugpaCgoKCgqaClAAHEqSCAAMWgoKCmIIAAhCCgoKUAAQSoqyClIKCgoKCqoIAAhKCgoSCgpSigoKmggAHFIKClIIAAiyCrIqCqoiCgoKcgoKClJSsgqqigryigryigryigryigryigryigryiqqKCuqKCvKKCvKKqoqqiqqKqoqqiAAIWoqqiqqKqoqqiqqKqoqqiqqKqoqqiqqKqogACGKKqogACIqKqoqyiqqKsoqqiAAUSooKqooKoooKqooKqooKqooIACB6C", "468-470:1;888-893:1;994-994:2;1182-1194:1;1184-1184:1.1", "", "412=deepCopy/1/1/1,isRunning/1/1/2;707=get/1/2/1,get/2/2/2;882=CalculateMaxSize/1/1/3", "", "672:54,673:9,933:60,934:13")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/klog_file.go", "klog_file.cs", "ACNKgoKUyJLcgoK8goKUqqIAEhgABRaCgoKClJSCgpSCgoKCgoKCgoKUlKqCgoKUgg==", "", "", "69=getUserName/1/1/3,Year/1/1/5,Month/1/1/6,Day/1/1/7,Hour/1/1/8,Minute/1/1/9,Second/1/1/10")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/klog_file_others.go", "klog_file_others.cs", "AAcUgoKCgrg=", "11-16:1")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/klogr.go", "klogr.cs", "ABxCggAJIoKmooSmgqaigqyiiIKCgoKWgoKCgpSmsoKmooKmgg==")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/klogr_slog.go", "klogr_slog.cs", "ACJIooKEuKyEiIKClJSogpSClIKClJaClKaCgpKmgoKClJSm")]
[assembly: GoPositionMap("k8s.io/klog/v2@v2.140.0/safeptr.go", "safeptr.cs", "ABQ6goKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.klog.v2;

using static go.k8s.io.klog.v2.klog_package;
using buffer = go.k8s.io.klog.v2.@internal.buffer_package;
using bytes = go.bytes_package;
using context = go.context_package;
using logr = go.github.com.go_logr.logr_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using slog = go.log.slog_package;
using time = go.time_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("klog", ImportPath = "k8s.io/klog/v2")]
public static partial class klog_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("or")] internal partial struct MarshalLog_or {}
    [GoValueClone("files")] internal partial struct fileArray {}
    [GoBoxViews] internal partial struct flushDaemon {}
    [GoBoxViews] internal partial struct formatAny {}
    internal partial struct klogger {}
    internal partial struct kobjSlice {}
    internal partial struct logBridge {}
    internal partial struct logWriter {}
    [GoBoxViews] [GoValueClone("settings", "pcs")] internal partial struct loggingT {}
    internal partial struct modulePat {}
    internal partial struct moduleSpec {}
    [GoValueClone("@file")] internal partial struct settings {}
    [GoBoxViews] internal partial struct severityValue {}
    [GoValueClone("settings")] internal partial struct state {}
    internal partial struct syncBuffer {}
    internal partial struct traceLocation {}
    public partial interface KMetadata {}
    public partial interface LogFilter {}
    public partial interface State {}
    public partial struct Level {}
    public partial struct ObjectRef {}
    [GoBoxViews] public partial struct OutputStats {}
    [GoBoxViews] public partial struct Statsᴛ1 {}
    public partial struct Verbose {}
    public partial struct loggerOptions {}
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
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸflag() => builtin.initPackage(typeof(flag_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_logrꓸlogr() => builtin.initPackage(typeof(github.com.go_logr.logr_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸbuffer() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.buffer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸclock() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸdbg() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.dbg_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸserialize() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.serialize_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸseverity() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.severity_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2ꓸinternalꓸsloghandler() => builtin.initPackage(typeof(go.k8s.io.klog.v2.@internal.sloghandler_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸlogꓸslog() => builtin.initPackage(typeof(go.log.slog_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸosꓸuser() => builtin.initPackage(typeof(go.os.user_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(klog_package.Level)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛLevel;
[GoMethodHost(typeof(klog_package.ObjectRef)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛObjectRef;
[GoMethodHost(typeof(klog_package.OutputStats)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛOutputStats;
[GoMethodHost(typeof(klog_package.Verbose)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛVerbose;
[GoMethodHost(typeof(klog_package.flushDaemon)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛflushDaemon;
[GoMethodHost(typeof(klog_package.formatAny)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛformatAny;
[GoMethodHost(typeof(klog_package.klogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛklogger;
[GoMethodHost(typeof(klog_package.kobjSlice)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛkobjSlice;
[GoMethodHost(typeof(klog_package.logBridge)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛlogBridge;
[GoMethodHost(typeof(klog_package.loggingT)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛloggingT;
[GoMethodHost(typeof(klog_package.modulePat)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛmodulePat;
[GoMethodHost(typeof(klog_package.moduleSpec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛmoduleSpec;
[GoMethodHost(typeof(klog_package.settings)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛsettings;
[GoMethodHost(typeof(klog_package.severityValue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛseverityValue;
[GoMethodHost(typeof(klog_package.state)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛstate;
[GoMethodHost(typeof(klog_package.syncBuffer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛsyncBuffer;
[GoMethodHost(typeof(klog_package.traceLocation)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class klogᴛtraceLocation;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class klogᴛLevel {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Level get(this ж<Level> Ꮡl) => klog_package.get⁔(Ꮡl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void set(this ж<Level> Ꮡl, Level val) => klog_package.set⁔(Ꮡl, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Level l) => klog_package.String⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any Get(this ref Level l) => klog_package.Get⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Set(this ref Level l, @string value) => klog_package.Set⁔(ref l, value);
}
partial class klogᴛObjectRef {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ObjectRef @ref) => klog_package.String⁔(@ref);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void WriteText(this ObjectRef @ref, ж<bytes.Buffer> Ꮡout) => klog_package.WriteText⁔(@ref, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeUnquoted(this ObjectRef @ref, ж<bytes.Buffer> Ꮡout) => klog_package.writeUnquoted⁔(@ref, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static any MarshalLog(this ObjectRef @ref) => klog_package.MarshalLog⁔(@ref);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slog.Value LogValue(this ObjectRef @ref) => klog_package.LogValue⁔(@ref);
}
partial class klogᴛOutputStats {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Lines(this ж<OutputStats> Ꮡs) => klog_package.Lines⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Bytes(this ж<OutputStats> Ꮡs) => klog_package.Bytes⁔(Ꮡs);
}
partial class klogᴛVerbose {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Enabled(this Verbose v) => klog_package.Enabled⁔(v);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Info(this Verbose v, params ꓸꓸꓸany argsʗp) => klog_package.Info⁔(v, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void InfoDepth(this Verbose v, nint depth, params ꓸꓸꓸany argsʗp) => klog_package.InfoDepth⁔(v, depth, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Infoln(this Verbose v, params ꓸꓸꓸany argsʗp) => klog_package.Infoln⁔(v, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void InfolnDepth(this Verbose v, nint depth, params ꓸꓸꓸany argsʗp) => klog_package.InfolnDepth⁔(v, depth, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Infof(this Verbose v, @string format, params ꓸꓸꓸany argsʗp) => klog_package.Infof⁔(v, format, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void InfofDepth(this Verbose v, nint depth, @string format, params ꓸꓸꓸany argsʗp) => klog_package.InfofDepth⁔(v, depth, format, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void InfoS(this Verbose v, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => klog_package.InfoS⁔(v, msg, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void InfoSDepth(this Verbose v, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => klog_package.InfoSDepth⁔(v, depth, msg, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Error(this Verbose v, error err, @string msg, params ꓸꓸꓸany argsʗp) => klog_package.Error⁔(v, err, msg, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void ErrorS(this Verbose v, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => klog_package.ErrorS⁔(v, err, msg, keysAndValuesʗp);
}
partial class klogᴛflushDaemon {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void run(this ж<flushDaemon> Ꮡf, time.Duration interval) => klog_package.run⁔(Ꮡf, interval);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void stop(this ж<flushDaemon> Ꮡf) => klog_package.stop⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isRunning(this ж<flushDaemon> Ꮡf) => klog_package.isRunning⁔(Ꮡf);
}
partial class klogᴛformatAny {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this formatAny fʗp) => klog_package.String⁔(fʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any MarshalLog(this formatAny fʗp) => klog_package.MarshalLog⁔(fʗp);
}
partial class klogᴛklogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Init(this ref klogger l, logr.RuntimeInfo info) => klog_package.Init⁔(ref l, info);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Info(this ref klogger l, nint level, @string msg, params ꓸꓸꓸany kvListʗp) => klog_package.Info⁔(ref l, level, msg, kvListʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Enabled(this ref klogger l, nint level) => klog_package.Enabled⁔(ref l, level);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Error(this ref klogger l, error err, @string msg, params ꓸꓸꓸany kvListʗp) => klog_package.Error⁔(ref l, err, msg, kvListʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.LogSink WithName(this klogger lʗp, @string name) => klog_package.WithName⁔(lʗp, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.LogSink WithValues(this klogger lʗp, params ꓸꓸꓸany kvListʗp) => klog_package.WithValues⁔(lʗp, kvListʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.LogSink WithCallDepth(this klogger lʗp, nint depth) => klog_package.WithCallDepth⁔(lʗp, depth);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Handle(this ref klogger l, context.Context ctx, slog.Record record) => klog_package.Handle⁔(ref l, ctx, record);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.SlogSink WithAttrs(this ref klogger l, slice<slog.Attr> attrs) => klog_package.WithAttrs⁔(ref l, attrs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static logr.SlogSink WithGroup(this ref klogger l, @string name) => klog_package.WithGroup⁔(ref l, name);
}
partial class klogᴛkobjSlice {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this kobjSlice ks) => klog_package.String⁔(ks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any MarshalLog(this kobjSlice ks) => klog_package.MarshalLog⁔(ks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<any> objs, @string err) process(this kobjSlice ks) => klog_package.process⁔(ks);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void WriteText(this kobjSlice ks, ж<bytes.Buffer> Ꮡout) => klog_package.WriteText⁔(ks, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slog.Value LogValue(this kobjSlice ks) => klog_package.LogValue⁔(ks);
}
partial class klogᴛlogBridge {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint n, error err) Write(this logBridge lb, slice<byte> b) => klog_package.Write⁔(lb, b);
}
partial class klogᴛloggingT {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setVState(this ж<loggingT> Ꮡl, Level verbosity, slice<modulePat> filter, bool setFilter) => klog_package.setVState⁔(Ꮡl, verbosity, filter, setFilter);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<buffer.Buffer>, @string, nint) header(this ref loggingT l, severity.Severity s, nint depth) => klog_package.header⁔(ref l, s, depth);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<buffer.Buffer> formatHeader(this ref loggingT l, severity.Severity s, @string @file, nint line, time.Time now) => klog_package.formatHeader⁔(ref l, s, @file, line, now);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void println(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, params ꓸꓸꓸany argsʗp) => klog_package.println⁔(Ꮡl, s, Ꮡlogger, filter, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printlnDepth(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, params ꓸꓸꓸany argsʗp) => klog_package.printlnDepth⁔(Ꮡl, s, Ꮡlogger, filter, depth, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void print(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, params ꓸꓸꓸany argsʗp) => klog_package.print⁔(Ꮡl, s, Ꮡlogger, filter, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printDepth(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, params ꓸꓸꓸany argsʗp) => klog_package.printDepth⁔(Ꮡl, s, Ꮡlogger, filter, depth, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printWithInfos(this ж<loggingT> Ꮡl, ж<buffer.Buffer> Ꮡbuf, @string @file, nint line, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, params ꓸꓸꓸany argsʗp) => klog_package.printWithInfos⁔(Ꮡl, Ꮡbuf, @file, line, s, Ꮡlogger, filter, depth, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printf(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, @string format, params ꓸꓸꓸany argsʗp) => klog_package.printf⁔(Ꮡl, s, Ꮡlogger, filter, format, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printfDepth(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, @string format, params ꓸꓸꓸany argsʗp) => klog_package.printfDepth⁔(Ꮡl, s, Ꮡlogger, filter, depth, format, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printWithFileLine(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, @string @file, nint line, bool alsoToStderr, params ꓸꓸꓸany argsʗp) => klog_package.printWithFileLine⁔(Ꮡl, s, Ꮡlogger, filter, @file, line, alsoToStderr, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void errorS(this ж<loggingT> Ꮡl, error err, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => klog_package.errorS⁔(Ꮡl, err, Ꮡlogger, filter, depth, msg, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void infoS(this ж<loggingT> Ꮡl, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => klog_package.infoS⁔(Ꮡl, Ꮡlogger, filter, depth, msg, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void printS(this ж<loggingT> Ꮡl, error err, severity.Severity s, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) => klog_package.printS⁔(Ꮡl, err, s, depth, msg, keysAndValuesʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void output(this ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, ж<buffer.Buffer> Ꮡbuf, nint depth, @string @file, nint line, bool alsoToStderr) => klog_package.output⁔(Ꮡl, s, Ꮡlogger, Ꮡbuf, depth, @file, line, alsoToStderr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void exit(this ref loggingT l, error err) => klog_package.exit⁔(ref l, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error createFiles(this ж<loggingT> Ꮡl, severity.Severity sev) => klog_package.createFiles⁔(Ꮡl, sev);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void lockAndFlushAll(this ж<loggingT> Ꮡl) => klog_package.lockAndFlushAll⁔(Ꮡl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fileArray flushAll(this ref loggingT l) => klog_package.flushAll⁔(ref l);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void syncAll(this ref loggingT l, fileArray needToSync) => klog_package.syncAll⁔(ref l, needToSync);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Level setV(this ref loggingT l, uintptr pc) => klog_package.setV⁔(ref l, pc);
}
partial class klogᴛmodulePat {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool match(this ref modulePat m, @string @file) => klog_package.match⁔(ref m, @file);
}
partial class klogᴛmoduleSpec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ж<moduleSpec> Ꮡm) => klog_package.String⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string serialize(this ref moduleSpec m) => klog_package.serialize⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Get(this ref moduleSpec m) => klog_package.Get⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Set(this ref moduleSpec m, @string value) => klog_package.Set⁔(ref m, value);
}
partial class klogᴛsettings {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static settings deepCopy(this settings s) => klog_package.deepCopy⁔(s);
}
partial class klogᴛseverityValue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static severity.Severity get(this ж<severityValue> Ꮡs) => klog_package.get⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void set(this ж<severityValue> Ꮡs, severity.Severity val) => klog_package.set⁔(Ꮡs, val);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ref severityValue s) => klog_package.String⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Get(this ref severityValue s) => klog_package.Get⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Set(this ж<severityValue> Ꮡs, @string value) => klog_package.Set⁔(Ꮡs, value);
}
partial class klogᴛstate {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Restore(this ж<state> Ꮡs) => klog_package.Restore⁔(Ꮡs);
}
partial class klogᴛsyncBuffer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ref syncBuffer sb, slice<byte> p) => klog_package.Write⁔(ref sb, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error rotateFile(this ref syncBuffer sb, time.Time now, bool startup) => klog_package.rotateFile⁔(ref sb, now, startup);
}
partial class klogᴛtraceLocation {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isSet(this ref traceLocation t) => klog_package.isSet⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool match(this ref traceLocation t, @string @file, nint line) => klog_package.match⁔(ref t, @file, line);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this ж<traceLocation> Ꮡt) => klog_package.String⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Get(this ref traceLocation t) => klog_package.Get⁔(ref t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Set(this ж<traceLocation> Ꮡt, @string value) => klog_package.Set⁔(Ꮡt, value);
}
// </MethodForwarders>
