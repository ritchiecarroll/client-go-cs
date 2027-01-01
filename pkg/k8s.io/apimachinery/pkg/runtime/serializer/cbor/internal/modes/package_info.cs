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
using cbor = go.github.com.fxamacker.cbor.v2.cbor_package;
using io = go.io_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package;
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
[assembly: GoImplement<TranscodeFunc, go.github.com.fxamacker.cbor.v2.cbor_package.Transcoder>]
[assembly: GoImplement<buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<sync_package.Pool, pool>(Pointer = true)]
[assembly: GoImplement<trailingLinefeedSuppressor, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("k8s.io/apimachinery/pkg/runtime/serializer/cbor")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(buffer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/internal/modes/buffers.go", "buffers.cs", "ABcwAA8egoKUpoIAAByUgg==")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/internal/modes/decode.go", "decode.cs", "ABkygoKIAA0MxoKClLyCADPSAYKUtoKIgoKClLiCgoKCgpQ=", "", "", "26=Invoke/1/1/20;56=Invoke/1/1/110;57=TypeOf/1/2/43,TypeOf/2/2/56,DecMode/1/1/104;116=Invoke/1/1/11;127=Invoke/1/1/8")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/internal/modes/diagnostic.go", "diagnostic.cs", "ABgugoLugpQ=", "", "", "25=Invoke/1/1/13;27=DiagMode/1/1/6")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/internal/modes/encode.go", "encode.cs", "ABo4lAAhlgGClOqUiIKCgpTqlIKCgoKUAAkUgqaCpoKCpoKCgIK2gIK2poKClIKmgpQ=", "", "", "27=Invoke/1/1/81;29=UserBufferEncMode/1/1/74;73=Invoke/1/1/12;88=Invoke/1/1/9")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/runtime/serializer/cbor/internal/modes/transcoding.go", "transcoding.cs", "AB86gqaCgoKAgqSAgramgoKCgIKkgIK+goIABxSChKaGgoKUgriCppSCgqaChIKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal;

using static go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package;
using cbor = go.github.com.fxamacker.cbor.v2.cbor_package;
using io = go.io_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("modes", ImportPath = "k8s.io/apimachinery/pkg/runtime/serializer/cbor/internal/modes")]
public static partial class modes_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface pool {}
    internal partial struct trailingLinefeedSuppressor {}
    public partial struct BufferProvider {}
    public partial struct EncMode {}
    [GoBoxViews] public partial struct buffer {}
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
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸfxamackerꓸcborꓸv2() => builtin.initPackage(typeof(github.com.fxamacker.cbor.v2.cbor_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸsigs_k8s_ioꓸjson() => builtin.initPackage(typeof(sigs.k8s.io.json_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(modes_package.BufferProvider)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class modesᴛBufferProvider;
[GoMethodHost(typeof(modes_package.EncMode)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class modesᴛEncMode;
[GoMethodHost(typeof(modes_package.TranscodeFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class modesᴛTranscodeFunc;
[GoMethodHost(typeof(modes_package.trailingLinefeedSuppressor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class modesᴛtrailingLinefeedSuppressor;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class modesᴛBufferProvider {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static ж<buffer> Get(this ref BufferProvider b) => modes_package.Get⁔(ref b);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Put(this ref BufferProvider b, ж<buffer> Ꮡbuf) => modes_package.Put⁔(ref b, Ꮡbuf);
}
partial class modesᴛEncMode {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cbor.EncOptions options(this EncMode em) => modes_package.options⁔(em);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsDeterministic(this EncMode em) => modes_package.IsDeterministic⁔(em);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error MarshalTo(this EncMode em, any v, io.Writer w) => modes_package.MarshalTo⁔(em, v, w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Marshal(this EncMode em, any v) => modes_package.Marshal⁔(em, v);
}
partial class modesᴛTranscodeFunc {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Transcode(this TranscodeFunc f, io.Writer dst, io.Reader src) => modes_package.Transcode⁔(f, dst, src);
}
partial class modesᴛtrailingLinefeedSuppressor {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref trailingLinefeedSuppressor w, slice<byte> p) => modes_package.Write⁔(ref w, p);
}
// </MethodForwarders>
