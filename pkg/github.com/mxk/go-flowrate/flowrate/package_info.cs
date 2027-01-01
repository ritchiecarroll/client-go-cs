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
using static go.github.com.mxk.go_flowrate.flowrate_package;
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
[assembly: GoImplement<Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<Writer, io_package.Writer>(Pointer = true)]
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
[assembly: GoPositionMap("github.com/mxk/go-flowrate@v0.0.0-20140419014527-cca7078d478f/flowrate/flowrate.go", "flowrate.cs", "ABlggoKUgpSCAAkYooKCgqqCrKKCgpSCgoKCABQ0ooKCAA0WgpSCgoKCgoKCgoKClMqCAAIcooKUloKCqIKCuoKUlIKUqqKClIKCrKKClIKUgoKCgqqCgpSUlKiCgoKCrKKCloKCgoKUgoKU", "", "", "34=Seconds/1/1/3;94=clockToTime/1/1/2,round/1/1/7,percentOf/1/1/9")]
[assembly: GoPositionMap("github.com/mxk/go-flowrate@v0.0.0-20140419014527-cca7078d478f/flowrate/io.go", "io.cs", "AAgcABAugqzCgoKkqqKCrKKCqKKCgpQACSCCrMKCgoKCpJSClKqigqyigqiigoKU", "", "", "", "60:17,115:17")]
[assembly: GoPositionMap("github.com/mxk/go-flowrate@v0.0.0-20140419014527-cca7078d478f/flowrate/util.go", "util.cs", "AAokloKogqiCqIKClM6CgoKClKaCpoKCgoKCgg==")]
// </GoSourcePositionMaps>

namespace go.github.com.mxk.go_flowrate;

using static go.github.com.mxk.go_flowrate.flowrate_package;
using time = go.time_package;

[GoPackage("flowrate", ImportPath = "github.com/mxk/go-flowrate/flowrate")]
public static partial class flowrate_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial interface Limiter {}
    public partial struct Monitor {}
    public partial struct Percent {}
    public partial struct Reader {}
    public partial struct Status {}
    public partial struct Writer {}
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
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(flowrate_package.Monitor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowrateᴛMonitor;
[GoMethodHost(typeof(flowrate_package.Percent)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowrateᴛPercent;
[GoMethodHost(typeof(flowrate_package.Reader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowrateᴛReader;
[GoMethodHost(typeof(flowrate_package.Writer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class flowrateᴛWriter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class flowrateᴛMonitor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Update(this ж<Monitor> Ꮡm, nint n) => flowrate_package.Update⁔(Ꮡm, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint, error) IO(this ж<Monitor> Ꮡm, nint n, error err) => flowrate_package.IO⁔(Ꮡm, n, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Done(this ж<Monitor> Ꮡm) => flowrate_package.Done⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Status Status(this ж<Monitor> Ꮡm) => flowrate_package.Status⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint /*n*/ Limit(this ж<Monitor> Ꮡm, nint want, int64 rate, bool block) => flowrate_package.Limit⁔(Ꮡm, want, rate, block);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetTransferSize(this ж<Monitor> Ꮡm, int64 bytes) => flowrate_package.SetTransferSize⁔(Ꮡm, bytes);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration /*now*/ update(this ref Monitor m, nint n) => flowrate_package.update⁔(ref m, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref Monitor m, time.Duration sampleTime) => flowrate_package.reset⁔(ref m, sampleTime);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration waitNextSample(this ж<Monitor> Ꮡm, time.Duration now) => flowrate_package.waitNextSample⁔(Ꮡm, now);
}
partial class flowrateᴛPercent {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static float64 Float(this Percent p) => flowrate_package.Float⁔(p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Percent p) => flowrate_package.String⁔(p);
}
partial class flowrateᴛReader {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (nint n, error err) Read(this ж<Reader> Ꮡr, slice<byte> p) => flowrate_package.Read⁔(Ꮡr, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 /*old*/ SetLimit(this ref Reader r, int64 @new) => flowrate_package.SetLimit⁔(ref r, @new);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool /*old*/ SetBlocking(this ref Reader r, bool @new) => flowrate_package.SetBlocking⁔(ref r, @new);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<Reader> Ꮡr) => flowrate_package.Close⁔(Ꮡr);
}
partial class flowrateᴛWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Write(this ж<Writer> Ꮡw, slice<byte> p) => flowrate_package.Write⁔(Ꮡw, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 /*old*/ SetLimit(this ref Writer w, int64 @new) => flowrate_package.SetLimit⁔(ref w, @new);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool /*old*/ SetBlocking(this ref Writer w, bool @new) => flowrate_package.SetBlocking⁔(ref w, @new);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<Writer> Ꮡw) => flowrate_package.Close⁔(Ꮡw);
}
// </MethodForwarders>
