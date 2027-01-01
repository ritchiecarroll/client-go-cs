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
global using klogꓸLogger = go.github.com.go_logr.logr_package.Logger;
using http = go.net.http_package;
using io = go.io_package;
using time = go.time_package;
using websocket = go.golang.org.x.net.websocket_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.streaming.pkg.httpstream.wsstream_package;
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
[assembly: GoImplement<websocketChannel, io_package.ReadWriteCloser>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Conn))]
[assembly: GoFieldAccess(typeof(go.golang.org.x.net.websocket_package.Config))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/streaming@v0.37.0/pkg/httpstream/wsstream/conn.go", "conn.cs", "ADusAaKClKyigpSCgoK4rKKClIKCgriugqqCgoKCgoLOgoKCpoKCgoLKAAcYggAQMoIABRCCrILKtISCpqKClKaCmMS2gqS2goKUprKCgoKClJSCgoKUxMTE6KaCgoKUpoKC3IKClIKClKiCgqyCqoLYsoKChoKCpoKCgoCCgpSkgpSCgoKUgoKClIKUlIKClIKCgpSAgoK2loKClIKCgoCC1oKAgtYACiCCgqaCgpSqgoKmlKSCgoKUpKaCgpSmgg==", "230-241:1;233-239:1.1", "", "", "", "185:54,186:13")]
[assembly: GoPositionMap("k8s.io/streaming@v0.37.0/pkg/httpstream/wsstream/stream.go", "stream.cs", "AC1mggAROIIAAhKCAAkYgqaCgoKUqqKCkoKCqLSCkoK4goKCpJKGhIKUkpSigriCgoKCgoKmgriCgoKCgpSUgoKipoI=", "118-121:1;129-133:1;130-132:1.1;140-147:2", "", "", "97:27,117:17")]
// </GoSourcePositionMaps>

namespace go.k8s.io.streaming.pkg.httpstream;

using static go.k8s.io.streaming.pkg.httpstream.wsstream_package;
using http = go.net.http_package;
using io = go.io_package;
using time = go.time_package;
using websocket = go.golang.org.x.net.websocket_package;

[GoPackage("wsstream", ImportPath = "k8s.io/streaming/pkg/httpstream/wsstream")]
public static partial class wsstream_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct codecType {}
    internal partial struct websocketChannel {}
    public partial struct ChannelProtocolConfig {}
    public partial struct ChannelType {}
    public partial struct Conn {}
    public partial struct Reader {}
    public partial struct ReaderProtocolConfig {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸwebsocket() => builtin.initPackage(typeof(golang.org.x.net.websocket_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstream() => builtin.initPackage(typeof(go.k8s.io.streaming.pkg.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸruntime() => builtin.initPackage(typeof(go.k8s.io.streaming.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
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
[GoMethodHost(typeof(wsstream_package.Conn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class wsstreamᴛConn;
[GoMethodHost(typeof(wsstream_package.Reader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class wsstreamᴛReader;
[GoMethodHost(typeof(wsstream_package.websocketChannel)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class wsstreamᴛwebsocketChannel;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class wsstreamᴛConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIdleTimeout(this ref Conn conn, time.Duration duration) => wsstream_package.SetIdleTimeout⁔(ref conn, duration);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void SetWriteDeadline(this ref Conn conn, time.Duration duration) => wsstream_package.SetWriteDeadline⁔(ref conn, duration);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (@string, slice<io.ReadWriteCloser>, error) Open(this ж<Conn> Ꮡconn, http.ResponseWriter w, ж<http.Request> Ꮡreq) => wsstream_package.Open⁔(Ꮡconn, w, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void initialize(this ж<Conn> Ꮡconn, ж<websocket.Conn> Ꮡws) => wsstream_package.initialize⁔(Ꮡconn, Ꮡws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handshake(this ref Conn conn, ж<websocket.Config> Ꮡconfig, ж<http.Request> Ꮡreq) => wsstream_package.handshake⁔(ref conn, Ꮡconfig, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resetTimeout(this ref Conn conn) => wsstream_package.resetTimeout⁔(ref conn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error closeNonThreadSafe(this ref Conn conn) => wsstream_package.closeNonThreadSafe⁔(ref conn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ref Conn conn) => wsstream_package.Close⁔(ref conn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void handle(this ж<Conn> Ꮡconn, ж<websocket.Conn> Ꮡws) => wsstream_package.handle⁔(Ꮡconn, Ꮡws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) write(this ref Conn conn, byte num, slice<byte> data) => wsstream_package.write⁔(ref conn, num, data);
}
partial class wsstreamᴛReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIdleTimeout(this ref Reader r, time.Duration duration) => wsstream_package.SetIdleTimeout⁔(ref r, duration);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handshake(this ref Reader r, ж<websocket.Config> Ꮡconfig, ж<http.Request> Ꮡreq) => wsstream_package.handshake⁔(ref r, Ꮡconfig, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Copy(this ж<Reader> Ꮡr, http.ResponseWriter w, ж<http.Request> Ꮡreq) => wsstream_package.Copy⁔(Ꮡr, w, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void handle(this ж<Reader> Ꮡr, ж<websocket.Conn> Ꮡws) => wsstream_package.handle⁔(Ꮡr, Ꮡws);
}
partial class wsstreamᴛwebsocketChannel {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this ref websocketChannel p, slice<byte> data) => wsstream_package.Write⁔(ref p, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) DataFromSocket(this ref websocketChannel p, slice<byte> data) => wsstream_package.DataFromSocket⁔(ref p, data);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this ref websocketChannel p, slice<byte> data) => wsstream_package.Read⁔(ref p, data);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref websocketChannel p) => wsstream_package.Close⁔(ref p);
}
// </MethodForwarders>
