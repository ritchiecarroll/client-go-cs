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
using http = go.net.http_package;
using io = go.io_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.moby.spdystream.spdy_package;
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
[assembly: GoImplement<DataFrame, Frame>(Pointer = true)]
[assembly: GoImplement<Error, error>(Pointer = true)]
[assembly: GoImplement<GoAwayFrame, Frame>(Pointer = true)]
[assembly: GoImplement<GoAwayFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<HeadersFrame, Frame>(Pointer = true)]
[assembly: GoImplement<HeadersFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<PingFrame, Frame>(Pointer = true)]
[assembly: GoImplement<PingFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<RstStreamFrame, Frame>(Pointer = true)]
[assembly: GoImplement<RstStreamFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<SettingsFrame, Frame>(Pointer = true)]
[assembly: GoImplement<SettingsFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<SynReplyFrame, Frame>(Pointer = true)]
[assembly: GoImplement<SynReplyFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<SynStreamFrame, Frame>(Pointer = true)]
[assembly: GoImplement<SynStreamFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<WindowUpdateFrame, Frame>(Pointer = true)]
[assembly: GoImplement<WindowUpdateFrame, controlFrame>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<go.compress.zlib_package.Writer, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<SettingsId, SettingsFlag>(Inverted = true, ValueType = "uint32")]
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Framer))]
[assembly: GoFieldAccess(typeof(GoAwayFrame))]
[assembly: GoFieldAccess(typeof(HeadersFrame))]
[assembly: GoFieldAccess(typeof(PingFrame))]
[assembly: GoFieldAccess(typeof(RstStreamFrame))]
[assembly: GoFieldAccess(typeof(SettingsFlagIdValue))]
[assembly: GoFieldAccess(typeof(SynReplyFrame))]
[assembly: GoFieldAccess(typeof(SynStreamFrame))]
[assembly: GoFieldAccess(typeof(WindowUpdateFrame))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/spdy/dictionary.go", "dictionary.cs", "AAgQ")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/spdy/options.go", "options.cs", "7oKCuoKCuoKC", "8-10:1;15-17:1;22-24:1")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/spdy/read.go", "read.cs", "ABMggqaCprKCgIKkgIKkgpSClKaigoKAgqiClIKCgIKkgoKAgramsoKClIKUgpSmsoKAgqSClIKUgIKkpoKmsoKAgqSClIKUgIKkpoKCgpSmAAoWooKClIKCgpSCqKKCgpSCgoKUtqKCgpSCgqaCgoKClJSCgoKUgpSmgoKAgqSCgpSClIKClIKCgoKAgqSClIKAgqSCgoKUgpSAgqSClIKAgqSCgqaClKaygoKClIKUgpSCgpSCgoKClJSCgpSClIKCpoKUprKCgoKUgoKCgpSUgoKUgpSCgqaClKaygoKClIKCgoKUlIKClIKUgoKUlIKCpoKUpoKCgIKkgoKCgoKAgqSClA==")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/spdy/types.go", "types.cs", "ALQB4gOCpgAHEAATNoKqoqaigoKClNyCgqY=")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/spdy/write.go", "write.cs", "ABEeoqaiprKClIKCgpaClIKUgpSClKaygoKCgpSWgpSCgpSClIKCgpSCpqaygpSCgoKWgpSClKaygoKCloKUgpSClKaiprKCgoKWgpSClIKUpqKogqaCgIKkgIKkgoCCpKaygoKClIKUgqKCgpSClIKCgpSCgoKClIKUgoKUlKaygpaCgpSClIKogoKCgpSWgpSClIKUgpSClJKUgqaygpaCgpSClIKogoKCgpSWgpSClJKUgqaygpaCgpSClIKogoKCgpSWgpSClJKUgqaygpSCqIKUgoKUgoKUgpQ=")]
// </GoSourcePositionMaps>

namespace go.github.com.moby.spdystream;

using static go.github.com.moby.spdystream.spdy_package;
using http = go.net.http_package;
using io = go.io_package;

[GoPackage("spdy", ImportPath = "github.com/moby/spdystream/spdy")]
public static partial class spdy_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface controlFrame {}
    public partial interface Frame {}
    public partial struct ControlFlags {}
    public partial struct ControlFrameHeader {}
    public partial struct ControlFrameType {}
    public partial struct DataFlags {}
    public partial struct DataFrame {}
    public partial struct Error {}
    public partial struct ErrorCode {}
    [GoBoxViews] public partial struct Framer {}
    [GoBoxViews] public partial struct GoAwayFrame {}
    public partial struct GoAwayStatus {}
    [GoBoxViews] public partial struct HeadersFrame {}
    [GoBoxViews] public partial struct PingFrame {}
    [GoBoxViews] public partial struct RstStreamFrame {}
    public partial struct RstStreamStatus {}
    public partial struct SettingsFlag {}
    [GoBoxViews] public partial struct SettingsFlagIdValue {}
    public partial struct SettingsFrame {}
    public partial struct SettingsId {}
    public partial struct StreamId {}
    [GoBoxViews] public partial struct SynReplyFrame {}
    [GoBoxViews] public partial struct SynStreamFrame {}
    [GoBoxViews] public partial struct WindowUpdateFrame {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸzlib() => builtin.initPackage(typeof(compress.zlib_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸioutil() => builtin.initPackage(typeof(go.io.ioutil_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(spdy_package.DataFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛDataFrame;
[GoMethodHost(typeof(spdy_package.Error)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛError;
[GoMethodHost(typeof(spdy_package.Framer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛFramer;
[GoMethodHost(typeof(spdy_package.GoAwayFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛGoAwayFrame;
[GoMethodHost(typeof(spdy_package.HeadersFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛHeadersFrame;
[GoMethodHost(typeof(spdy_package.PingFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛPingFrame;
[GoMethodHost(typeof(spdy_package.RstStreamFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛRstStreamFrame;
[GoMethodHost(typeof(spdy_package.SettingsFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛSettingsFrame;
[GoMethodHost(typeof(spdy_package.SynReplyFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛSynReplyFrame;
[GoMethodHost(typeof(spdy_package.SynStreamFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛSynStreamFrame;
[GoMethodHost(typeof(spdy_package.WindowUpdateFrame)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛWindowUpdateFrame;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class spdyᴛDataFrame {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error write(this ж<DataFrame> Ꮡframe, ж<Framer> Ꮡf) => spdy_package.write⁔(Ꮡframe, Ꮡf);
}
partial class spdyᴛError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref Error e) => spdy_package.Error⁔(ref e);
}
partial class spdyᴛFramer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error uncorkHeaderDecompressor(this ж<Framer> Ꮡf, int64 payloadSize) => spdy_package.uncorkHeaderDecompressor⁔(Ꮡf, payloadSize);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Frame, error) ReadFrame(this ж<Framer> Ꮡf) => spdy_package.ReadFrame⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Frame, error) parseControlFrame(this ж<Framer> Ꮡf, uint16 version, ControlFrameType frameType) => spdy_package.parseControlFrame⁔(Ꮡf, version, frameType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (http.Header, error) parseHeaderValueBlock(this ref Framer f, io.Reader r, StreamId streamId) => spdy_package.parseHeaderValueBlock⁔(ref f, r, streamId);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error readSynStreamFrame(this ж<Framer> Ꮡf, ControlFrameHeader h, ж<SynStreamFrame> Ꮡframe) => spdy_package.readSynStreamFrame⁔(Ꮡf, h, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error readSynReplyFrame(this ж<Framer> Ꮡf, ControlFrameHeader h, ж<SynReplyFrame> Ꮡframe) => spdy_package.readSynReplyFrame⁔(Ꮡf, h, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error readHeadersFrame(this ж<Framer> Ꮡf, ControlFrameHeader h, ж<HeadersFrame> Ꮡframe) => spdy_package.readHeadersFrame⁔(Ꮡf, h, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<DataFrame>, error) parseDataFrame(this ref Framer f, StreamId streamId) => spdy_package.parseDataFrame⁔(ref f, streamId);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteFrame(this ж<Framer> Ꮡf, Frame frame) => spdy_package.WriteFrame⁔(Ꮡf, frame);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error /*err*/ writeSynStreamFrame(this ref Framer f, ж<SynStreamFrame> Ꮡframe) => spdy_package.writeSynStreamFrame⁔(ref f, Ꮡframe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error /*err*/ writeSynReplyFrame(this ref Framer f, ж<SynReplyFrame> Ꮡframe) => spdy_package.writeSynReplyFrame⁔(ref f, Ꮡframe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error /*err*/ writeHeadersFrame(this ref Framer f, ж<HeadersFrame> Ꮡframe) => spdy_package.writeHeadersFrame⁔(ref f, Ꮡframe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error /*err*/ writeDataFrame(this ref Framer f, ж<DataFrame> Ꮡframe) => spdy_package.writeDataFrame⁔(ref f, Ꮡframe);
}
partial class spdyᴛGoAwayFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ж<GoAwayFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(Ꮡframe, h, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ write(this ref GoAwayFrame frame, ж<Framer> Ꮡf) => spdy_package.write⁔(ref frame, Ꮡf);
}
partial class spdyᴛHeadersFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ж<HeadersFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(Ꮡframe, h, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error write(this ж<HeadersFrame> Ꮡframe, ж<Framer> Ꮡf) => spdy_package.write⁔(Ꮡframe, Ꮡf);
}
partial class spdyᴛPingFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ж<PingFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(Ꮡframe, h, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ write(this ref PingFrame frame, ж<Framer> Ꮡf) => spdy_package.write⁔(ref frame, Ꮡf);
}
partial class spdyᴛRstStreamFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ж<RstStreamFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(Ꮡframe, h, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ write(this ref RstStreamFrame frame, ж<Framer> Ꮡf) => spdy_package.write⁔(ref frame, Ꮡf);
}
partial class spdyᴛSettingsFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ref SettingsFrame frame, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(ref frame, h, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ write(this ref SettingsFrame frame, ж<Framer> Ꮡf) => spdy_package.write⁔(ref frame, Ꮡf);
}
partial class spdyᴛSynReplyFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ж<SynReplyFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(Ꮡframe, h, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error write(this ж<SynReplyFrame> Ꮡframe, ж<Framer> Ꮡf) => spdy_package.write⁔(Ꮡframe, Ꮡf);
}
partial class spdyᴛSynStreamFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ж<SynStreamFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(Ꮡframe, h, Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error write(this ж<SynStreamFrame> Ꮡframe, ж<Framer> Ꮡf) => spdy_package.write⁔(Ꮡframe, Ꮡf);
}
partial class spdyᴛWindowUpdateFrame {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error read(this ж<WindowUpdateFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) => spdy_package.read⁔(Ꮡframe, h, Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ write(this ref WindowUpdateFrame frame, ж<Framer> Ꮡf) => spdy_package.write⁔(ref frame, Ꮡf);
}
// </MethodForwarders>
