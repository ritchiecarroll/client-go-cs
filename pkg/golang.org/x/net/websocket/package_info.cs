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
using bufio = go.bufio_package;
using context = go.context_package;
using http = go.net.http_package;
using io = go.io_package;
using net = go.net_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.golang.org.x.net.websocket_package;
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
[assembly: GoImplement<Addr, net_package.Addr>(Pointer = true)]
[assembly: GoImplement<Conn, frameHandler>(Promoted = true)]
[assembly: GoImplement<Conn, frameReaderFactory>(Promoted = true)]
[assembly: GoImplement<Conn, frameWriterFactory>(Promoted = true)]
[assembly: GoImplement<DialError, error>(Pointer = true)]
[assembly: GoImplement<ProtocolError, error>(Pointer = true)]
[assembly: GoImplement<bufio_package.ReadWriter, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bufio_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bufio_package.Writer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<hybiFrameHandler, frameHandler>(Pointer = true)]
[assembly: GoImplement<hybiFrameReader, frameReader>(Pointer = true)]
[assembly: GoImplement<hybiFrameReaderFactory, frameReaderFactory>]
[assembly: GoImplement<hybiFrameWriter, frameWriter>(Pointer = true)]
[assembly: GoImplement<hybiFrameWriterFactory, frameWriterFactory>]
[assembly: GoImplement<hybiServerHandshaker, serverHandshaker>(Pointer = true)]
[assembly: GoImplement<net_package.Conn, io_package.ReadWriteCloser>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Config))]
[assembly: GoFieldAccess(typeof(Conn))]
[assembly: GoFieldAccess(typeof(Server))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(hybiFrameHeader))]
[assembly: GoFieldAccess(typeof(hybiFrameReader))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/websocket/client.go", "client.cs", "ABYugqiygoKCgpSCgpSCqLKCgoKClIKCqKKCgpSClKbKgoKCpqiCqKKClIKmgoKmkoKogpKCuIKCgqKCgoKUmLaCgqSClA==", "108-112:1;117-123:2", "", "", "126:21", "114:57,115:9")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/websocket/dial.go", "dial.cs", "AA4asqS2yrS0")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/websocket/hybi.go", "hybi.cs", "ACZWgoKCgoQAGkCygoKCgqamlIKClIKUppQABRSygoKChIKClIKCgoKUloKClIKCgoKUtLS0goKClIKUgpSEgoKClIKmgoKCAAcUooKCgpSCgoKmgoKClJSCgpS0grSCtIKCgoKUgoKUgoKCgpSCgpSCgoKm7qKCgoKCpgAHEKKEgoKogoKmgpSUtLSkgoKClIKCgqakpqKCgoKClIKCgoKWooKCgoKUgoKYooKCgpTcgqiygoKUqqKCgpSCgqqCgpSCgpSCgpSqsoKClIKUgpKoopqCgoKCgpSClIKmgoKWgoKmgoKmgoKUgoKUhJSCgpSClIKUgoKCgoKCpoKUpqiCAAcSsoKCqISmgoKUgpS0pIKClJSSgpSCgoKCtoKClKqygpS0gpSmooKEpoKCgoKCloKCgqaCpoKogg==", "", "", "458=Get/2/2/1,ToLower/2/2/1;507=Get/2/2/1,ToLower/2/2/1,Contains/1/1/1")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/websocket/server.go", "server.cs", "ABAcwoKCgoKCgpKClIKCgpKClIKCgoKCgoKmgoKCgoKClIIACCSCpqKCgpqCgoKUgpSCAAMWsoKClKiCgg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/websocket/websocket.go", "websocket.cs", "ACZiloKCgoKCgoKCgoKCgoKaAAUQAEniAaKCgoKCgoKUgoKUgqaCgoKUgpSaooKCgoKUgoKYgoKCgpSolpiCgpSqgoKUppaCgpSogoKUqIKClKiYAAYSooKClIKCgoKUgoIAARKigoKCgoKUlIKCgpSCgpSClIKClIyClIKCgpSmgpSklKaClIKkgpQAAjiksoKmggACLA==")]
// </GoSourcePositionMaps>

namespace go.golang.org.x.net;

using static go.golang.org.x.net.websocket_package;
using bufio = go.bufio_package;
using context = go.context_package;
using http = go.net.http_package;
using io = go.io_package;
using net = go.net_package;
using time = go.time_package;

[GoPackage("websocket", ImportPath = "golang.org/x/net/websocket")]
public static partial class websocket_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface frameHandler {}
    internal partial interface frameReaderFactory {}
    internal partial interface frameWriterFactory {}
    internal partial interface serverHandshaker {}
    internal partial struct hybiFrameHandler {}
    [GoValueClone("Rsv")] internal partial struct hybiFrameHeader {}
    [GoValueClone("header")] internal partial struct hybiFrameReader {}
    internal partial struct hybiFrameReaderFactory {}
    internal partial struct hybiFrameWriter {}
    internal partial struct hybiFrameWriterFactory {}
    internal partial struct hybiServerHandshaker {}
    public partial interface frameReader {}
    public partial interface frameWriter {}
    public partial struct Addr {}
    public partial struct Codec {}
    public partial struct Config {}
    [GoBoxViews] public partial struct Conn {}
    public partial struct DialError {}
    public partial struct ProtocolError {}
    [GoBoxViews] public partial struct Server {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸrand() => builtin.initPackage(typeof(crypto.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha1() => builtin.initPackage(typeof(crypto.sha1_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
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
[GoMethodHost(typeof(websocket_package.Addr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛAddr;
[GoMethodHost(typeof(websocket_package.Codec)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛCodec;
[GoMethodHost(typeof(websocket_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛConfig;
[GoMethodHost(typeof(websocket_package.Conn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛConn;
[GoMethodHost(typeof(websocket_package.DialError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛDialError;
[GoMethodHost(typeof(websocket_package.Handler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛHandler;
[GoMethodHost(typeof(websocket_package.ProtocolError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛProtocolError;
[GoMethodHost(typeof(websocket_package.Server)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛServer;
[GoMethodHost(typeof(websocket_package.hybiFrameHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛhybiFrameHandler;
[GoMethodHost(typeof(websocket_package.hybiFrameReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛhybiFrameReader;
[GoMethodHost(typeof(websocket_package.hybiFrameReaderFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛhybiFrameReaderFactory;
[GoMethodHost(typeof(websocket_package.hybiFrameWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛhybiFrameWriter;
[GoMethodHost(typeof(websocket_package.hybiFrameWriterFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛhybiFrameWriterFactory;
[GoMethodHost(typeof(websocket_package.hybiServerHandshaker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛhybiServerHandshaker;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class websocketᴛAddr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Network(this ref Addr addr) => websocket_package.Network⁔(ref addr);
}
partial class websocketᴛCodec {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Send(this Codec cd, ж<Conn> Ꮡws, any v) => websocket_package.Send⁔(cd, Ꮡws, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Receive(this Codec cd, ж<Conn> Ꮡws, any v) => websocket_package.Receive⁔(cd, Ꮡws, v);
}
partial class websocketᴛConfig {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<Conn>, error) DialContext(this ж<Config> Ꮡconfig, context.Context ctx) => websocket_package.DialContext⁔(Ꮡconfig, ctx);
}
partial class websocketᴛConn {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Reader HeaderReader(this Conn recvᴛ) => websocket_package.HeaderReader⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this Conn recvᴛ) => websocket_package.Len⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static io.Reader TrailerReader(this Conn recvᴛ) => websocket_package.TrailerReader⁔(recvᴛ);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Read(this ж<Conn> Ꮡws, slice<byte> msg) => websocket_package.Read⁔(Ꮡws, msg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Write(this ж<Conn> Ꮡws, slice<byte> msg) => websocket_package.Write⁔(Ꮡws, msg);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Close(this ref Conn ws) => websocket_package.Close⁔(ref ws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsClientConn(this ref Conn ws) => websocket_package.IsClientConn⁔(ref ws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsServerConn(this ref Conn ws) => websocket_package.IsServerConn⁔(ref ws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static net.Addr LocalAddr(this ref Conn ws) => websocket_package.LocalAddr⁔(ref ws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static net.Addr RemoteAddr(this ref Conn ws) => websocket_package.RemoteAddr⁔(ref ws);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetDeadline(this ref Conn ws, time.Time t) => websocket_package.SetDeadline⁔(ref ws, t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetReadDeadline(this ref Conn ws, time.Time t) => websocket_package.SetReadDeadline⁔(ref ws, t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetWriteDeadline(this ref Conn ws, time.Time t) => websocket_package.SetWriteDeadline⁔(ref ws, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Config> Config(this ref Conn ws) => websocket_package.Config⁔(ref ws);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<http.Request> Request(this ref Conn ws) => websocket_package.Request⁔(ref ws);
}
partial class websocketᴛDialError {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static @string Error(this ref DialError e) => websocket_package.Error⁔(ref e);
}
partial class websocketᴛHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ServeHTTP(this Handler h, http.ResponseWriter w, ж<http.Request> Ꮡreq) => websocket_package.ServeHTTP⁔(h, w, Ꮡreq);
}
partial class websocketᴛProtocolError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref ProtocolError err) => websocket_package.Error⁔(ref err);
}
partial class websocketᴛServer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ServeHTTP(this Server s, http.ResponseWriter w, ж<http.Request> Ꮡreq) => websocket_package.ServeHTTP⁔(s, w, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void serveWebSocket(this Server sʗp, http.ResponseWriter w, ж<http.Request> Ꮡreq) => websocket_package.serveWebSocket⁔(sʗp, w, Ꮡreq);
}
partial class websocketᴛhybiFrameHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (frameReader, error) HandleFrame(this ж<hybiFrameHandler> Ꮡhandler, frameReader frame) => websocket_package.HandleFrame⁔(Ꮡhandler, frame);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ WriteClose(this ж<hybiFrameHandler> Ꮡhandler, nint status) => websocket_package.WriteClose⁔(Ꮡhandler, status);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) WritePong(this ж<hybiFrameHandler> Ꮡhandler, slice<byte> msg) => websocket_package.WritePong⁔(Ꮡhandler, msg);
}
partial class websocketᴛhybiFrameReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Read(this ref hybiFrameReader frame, slice<byte> msg) => websocket_package.Read⁔(ref frame, msg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static byte PayloadType(this ref hybiFrameReader frame) => websocket_package.PayloadType⁔(ref frame);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static io.Reader HeaderReader(this ref hybiFrameReader frame) => websocket_package.HeaderReader⁔(ref frame);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static io.Reader TrailerReader(this ref hybiFrameReader frame) => websocket_package.TrailerReader⁔(ref frame);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*n*/ Len(this ref hybiFrameReader frame) => websocket_package.Len⁔(ref frame);
}
partial class websocketᴛhybiFrameReaderFactory {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (frameReader frame, error err) NewFrameReader(this hybiFrameReaderFactory buf) => websocket_package.NewFrameReader⁔(buf);
}
partial class websocketᴛhybiFrameWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ref hybiFrameWriter frame, slice<byte> msg) => websocket_package.Write⁔(ref frame, msg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ref hybiFrameWriter frame) => websocket_package.Close⁔(ref frame);
}
partial class websocketᴛhybiFrameWriterFactory {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (frameWriter frame, error err) NewFrameWriter(this hybiFrameWriterFactory buf, byte payloadType) => websocket_package.NewFrameWriter⁔(buf, payloadType);
}
partial class websocketᴛhybiServerHandshaker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint code, error err) ReadHandshake(this ref hybiServerHandshaker c, ж<bufio.Reader> Ꮡbuf, ж<http.Request> Ꮡreq) => websocket_package.ReadHandshake⁔(ref c, Ꮡbuf, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ AcceptHandshake(this ref hybiServerHandshaker c, ж<bufio.Writer> Ꮡbuf) => websocket_package.AcceptHandshake⁔(ref c, Ꮡbuf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Conn> NewServerConn(this ref hybiServerHandshaker c, ж<bufio.ReadWriter> Ꮡbuf, io.ReadWriteCloser rwc, ж<http.Request> Ꮡrequest) => websocket_package.NewServerConn⁔(ref c, Ꮡbuf, rwc, Ꮡrequest);
}
// </MethodForwarders>
