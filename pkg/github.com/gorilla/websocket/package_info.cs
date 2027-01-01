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
using http = go.net.http_package;
using io = go.io_package;
using net = go.net_package;
using time = go.time_package;
using url = go.net.url_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.gorilla.websocket_package;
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
[assembly: GoImplement<CloseError, error>(Pointer = true)]
[assembly: GoImplement<HandshakeError, error>]
[assembly: GoImplement<brNetConn, net_package.Conn>(Pointer = true)]
[assembly: GoImplement<bufio_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<flateReadWrapper, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<flateWriteWrapper, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<joinReader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<messageReader, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<messageWriter, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<netDialerFunc, go.golang.org.x.net.proxy_package.Dialer>]
[assembly: GoImplement<netError, error>(Pointer = true)]
[assembly: GoImplement<net_package.Conn, io_package.Reader>]
[assembly: GoImplement<net_package.Conn, io_package.Writer>]
[assembly: GoImplement<prepareConn, net_package.Conn>(Pointer = true)]
[assembly: GoImplement<strings_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<truncWriter, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(CloseError))]
[assembly: GoFieldAccess(typeof(Conn))]
[assembly: GoFieldAccess(typeof(PreparedMessage))]
[assembly: GoFieldAccess(typeof(bufio_package.ReadWriter))]
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Config))]
[assembly: GoFieldAccess(typeof(go.net.http.httptrace_package.ClientTrace))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(preparedFrame))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]
[assembly: GoFieldAccess(typeof(truncWriter))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/client.go", "client.cs", "ABkwlAABGqLOABCoAYKmlLKCgoKUpLS0xqjMAAIaooKmgoKmgoKmpLS0poSmAAgSloKCAAMQgoKCgoKkgpSCAAQQpLTYgqaCgpK2goKCgqaCgqaCgoKmkoKUggAEEIKIuoSCgpSClIKUgoKmgriUgqaCgriCgoKCggAFEKaCgriOgoKCpoKClIKCgpSCgqaClIKqlAACEIKCgpSWgpaClKqygpS0uMiCgpSmqIKCgoKCloKClIKClISClIKClIKClLqCkoKClIKCgpS4goKUpoKAgqSCgqY=", "43-45:1;294-301:1;432-434:1;452-481:1;486-497:1", "", "279=tokenListContainsValue/1/2/1,tokenListContainsValue/2/2/2,Get/1/1/3,computeAcceptKey/1/1/3", "", "220:57,221:9")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/compression.go", "compression.cs", "ABUuuoKcgoKElKaCpoKCgoKClJQACBaCloKCgoKCuIKCpoKmgoKCAAgSgoKUpoKClIKCgoKUgoKU7oKClIKIlKaCgpSCgoI=")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/conn.go", "conn.cs", "ADqsAZgABxKCggAGFoKCgpS0tLS0tLS0tLS0tLSCgpSqooKCgriqooKCgqaUqJKCgoKsloKCgqaCpoKmABAmggAteqSCgoKElKaClJSCpoKCAAsYgoKCqoKCpoKogqqCqIKogqqigoKUgqaCgoKYgqaigoCkgoKCgqaClIKUlIKUgpSmooKCqqKClIKmgoKCpoKUgpSCgoKmhJSCgpTWgrS02oCkgoKCgqaClIKUgpSouIKCpoKmgoKCgqaCgpSCgoKUpgACFqKCgpSCgoKClAAKFoKClIKCgoKClKqCgpaEpoKClIKUlIKCqIKEppSCgrSCgoK0goK2goKCgoIAAxCClJSUgpSUgqaCgqiCgqaCgoKClJSClKaCgqaEgoKUpoKCgoKUgoKUpoKCpoKCgoKUgoKUprKClIKCgoKmgoKCgoKClKamgoKUqLLagpSClIKCgpSCqqSGgoKUgoKCpoKClIKUroKCqqaCggADEJSCgqaCgoKCgoKUgoKClLiCpoKmlIKUgsaClLSClLS2gqaCAAIelIKCpoLGgoKmgsyCgoKClKqEhoKmhIKmqoKCgoKClIK8lILGgsaCgoKCgpSCgqaClKamgoKCloIAAhqkgoKmgpSCgoKCpoKCgoKUvoKCpuqigoKmhIKClIKCgpSCgoKClKaCgqaClLTYgoKUpoKqwoKCgpSCroKsgqiCAAIiooKChIKmqIIAAhSigoSCpqiCAAIUgoKUrIKsgqyCroKClIKqgoiUgoKC", "381-381:1;462-462:1;1148-1153:1;1172-1176:1;1195-1195:1", "", "711=isData/1/1/2", "", "343:49,344:9,435:56,436:9")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/join.go", "join.cs", "AAseggAIEoKCgoKClIK2goKClA==")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/json.go", "json.cs", "AAwegq6CgoKUgoKClK6CAAIQgoKClIKElA==")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/mask.go", "mask.cs", "AAwcpIKCgpSogoKCgpSogoKUloKCqIKCgqY=")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/prepared.go", "prepared.cs", "ACBWgt6CgqqCpqKCgoKClJSCqIKCggAHEIKUgqQAHxCC", "72-92:1")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/proxy.go", "proxy.cs", "ABkugqaCpqKClIKClICCpAAIFIKCgoKmgoKCgoKm7oKCqoKCgoIAAhSClIKCgpQ=", "42-44:1")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/server.go", "server.cs", "ABUqAAtugoKClIKUqKKCgpSCgpSmgoKCgoKCuIKUAAIWspSCpoKCpoKmgqaCpoKClIKmgoKmloKCgoKUgriSgr6CiLiChIKKppSChKaClIKCqIKClJSCgoKCgoKUgpSCgpSCgoKCgoSUlKaUgqKogriClIKCvJQAAkKCgpaIqqKCgpSCgpSqogAjErKEgpSCgpSUqII=", "184-191:1;318-320:1;321-324:2", "", "131=Error/1/1/1;250=tokenListContainsValue/2/2/1", "", "135:55,136:9")]
[assembly: GoPositionMap("github.com/gorilla/websocket@v1.5.4-0.20250319132907-e064f32e3674/util.go", "util.cs", "ABUilIKCgoK2goKClKgAT6QBgoKCgqaqgoKCgqaqgoKUgoKUpIKCgoKClIKCtLSkgsa2qoKCgoKCgoKUgpSClIKmqoKCooKCgoKUgoKUgpSClMaoAAAagoKigoKCgpSCgoKClIKCgpSCgoKClIKUlIKUgoKUxqiOgpSC")]
// </GoSourcePositionMaps>

namespace go.github.com.gorilla;

using static go.github.com.gorilla.websocket_package;
using context = go.context_package;
using http = go.net.http_package;
using io = go.io_package;
using net = go.net_package;
using time = go.time_package;
using url = go.net.url_package;

[GoPackage("websocket", ImportPath = "github.com/gorilla/websocket")]
public static partial class websocket_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct brNetConn {}
    internal partial struct flateReadWrapper {}
    internal partial struct flateWriteWrapper {}
    internal partial struct httpProxyDialer {}
    internal partial struct joinReader {}
    internal partial struct messageReader {}
    internal partial struct messageWriter {}
    internal partial struct netError {}
    internal partial struct prepareConn {}
    internal partial struct prepareKey {}
    [GoBoxViews] internal partial struct preparedFrame {}
    [GoValueClone("p")] internal partial struct truncWriter {}
    internal partial struct writePoolData {}
    public partial interface BufferPool {}
    public partial struct CloseError {}
    [GoValueClone("readMaskKey")] public partial struct Conn {}
    public partial struct Dialer {}
    public partial struct HandshakeError {}
    public partial struct PreparedMessage {}
    public partial struct Upgrader {}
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
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸflate() => builtin.initPackage(typeof(compress.flate_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸrand() => builtin.initPackage(typeof(crypto.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha1() => builtin.initPackage(typeof(crypto.sha1_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbinary() => builtin.initPackage(typeof(encoding.binary_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸproxy() => builtin.initPackage(typeof(golang.org.x.net.proxy_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttptrace() => builtin.initPackage(typeof(go.net.http.httptrace_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(websocket_package.CloseError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛCloseError;
[GoMethodHost(typeof(websocket_package.Conn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛConn;
[GoMethodHost(typeof(websocket_package.Dialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛDialer;
[GoMethodHost(typeof(websocket_package.HandshakeError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛHandshakeError;
[GoMethodHost(typeof(websocket_package.PreparedMessage)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛPreparedMessage;
[GoMethodHost(typeof(websocket_package.Upgrader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛUpgrader;
[GoMethodHost(typeof(websocket_package.brNetConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛbrNetConn;
[GoMethodHost(typeof(websocket_package.flateReadWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛflateReadWrapper;
[GoMethodHost(typeof(websocket_package.flateWriteWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛflateWriteWrapper;
[GoMethodHost(typeof(websocket_package.httpProxyDialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛhttpProxyDialer;
[GoMethodHost(typeof(websocket_package.joinReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛjoinReader;
[GoMethodHost(typeof(websocket_package.messageReader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛmessageReader;
[GoMethodHost(typeof(websocket_package.messageWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛmessageWriter;
[GoMethodHost(typeof(websocket_package.netDialerFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛnetDialerFunc;
[GoMethodHost(typeof(websocket_package.netError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛnetError;
[GoMethodHost(typeof(websocket_package.prepareConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛprepareConn;
[GoMethodHost(typeof(websocket_package.truncWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class websocketᴛtruncWriter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class websocketᴛCloseError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref CloseError e) => websocket_package.Error⁔(ref e);
}
partial class websocketᴛConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error setReadRemaining(this ref Conn c, int64 n) => websocket_package.setReadRemaining⁔(ref c, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Subprotocol(this ref Conn c) => websocket_package.Subprotocol⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Close(this ref Conn c) => websocket_package.Close⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static net.Addr LocalAddr(this ref Conn c) => websocket_package.LocalAddr⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static net.Addr RemoteAddr(this ref Conn c) => websocket_package.RemoteAddr⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error writeFatal(this ж<Conn> Ꮡc, error err) => websocket_package.writeFatal⁔(Ꮡc, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) read(this ref Conn c, nint n) => websocket_package.read⁔(ref c, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error write(this ж<Conn> Ꮡc, nint frameType, time.Time deadline, slice<byte> buf0, slice<byte> buf1) => websocket_package.write⁔(Ꮡc, frameType, deadline, buf0, buf1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error writeBufs(this ref Conn c, params variadic<slice<byte>> bufsʗp) => websocket_package.writeBufs⁔(ref c, bufsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteControl(this ж<Conn> Ꮡc, nint messageType, slice<byte> data, time.Time deadline) => websocket_package.WriteControl⁔(Ꮡc, messageType, data, deadline);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error beginMessage(this ж<Conn> Ꮡc, ж<messageWriter> Ꮡmw, nint messageType) => websocket_package.beginMessage⁔(Ꮡc, Ꮡmw, messageType);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (io.WriteCloser, error) NextWriter(this ж<Conn> Ꮡc, nint messageType) => websocket_package.NextWriter⁔(Ꮡc, messageType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WritePreparedMessage(this ж<Conn> Ꮡc, ж<PreparedMessage> Ꮡpm) => websocket_package.WritePreparedMessage⁔(Ꮡc, Ꮡpm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteMessage(this ж<Conn> Ꮡc, nint messageType, slice<byte> data) => websocket_package.WriteMessage⁔(Ꮡc, messageType, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetWriteDeadline(this ref Conn c, time.Time t) => websocket_package.SetWriteDeadline⁔(ref c, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) advanceFrame(this ж<Conn> Ꮡc) => websocket_package.advanceFrame⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handleProtocolError(this ж<Conn> Ꮡc, @string message) => websocket_package.handleProtocolError⁔(Ꮡc, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint messageType, io.Reader r, error err) NextReader(this ж<Conn> Ꮡc) => websocket_package.NextReader⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint messageType, slice<byte> p, error err) ReadMessage(this ж<Conn> Ꮡc) => websocket_package.ReadMessage⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetReadDeadline(this ref Conn c, time.Time t) => websocket_package.SetReadDeadline⁔(ref c, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetReadLimit(this ref Conn c, int64 limit) => websocket_package.SetReadLimit⁔(ref c, limit);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Func<nint, @string, error> CloseHandler(this ref Conn c) => websocket_package.CloseHandler⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCloseHandler(this ж<Conn> Ꮡc, Func<nint, @string, error> h) => websocket_package.SetCloseHandler⁔(Ꮡc, h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Func<@string, error> PingHandler(this ref Conn c) => websocket_package.PingHandler⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPingHandler(this ж<Conn> Ꮡc, Func<@string, error> h) => websocket_package.SetPingHandler⁔(Ꮡc, h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Func<@string, error> PongHandler(this ref Conn c) => websocket_package.PongHandler⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPongHandler(this ref Conn c, Func<@string, error> h) => websocket_package.SetPongHandler⁔(ref c, h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static net.Conn NetConn(this ref Conn c) => websocket_package.NetConn⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static net.Conn UnderlyingConn(this ref Conn c) => websocket_package.UnderlyingConn⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void EnableWriteCompression(this ref Conn c, bool enable) => websocket_package.EnableWriteCompression⁔(ref c, enable);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetCompressionLevel(this ref Conn c, nint level) => websocket_package.SetCompressionLevel⁔(ref c, level);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error WriteJSON(this ж<Conn> Ꮡc, any v) => websocket_package.WriteJSON⁔(Ꮡc, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ReadJSON(this ж<Conn> Ꮡc, any v) => websocket_package.ReadJSON⁔(Ꮡc, v);
}
partial class websocketᴛDialer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Conn>, ж<http.Response>, error) Dial(this ж<Dialer> Ꮡd, @string urlStr, http.Header requestHeader) => websocket_package.Dial⁔(Ꮡd, urlStr, requestHeader);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Conn>, ж<http.Response>, error) DialContext(this ж<Dialer> Ꮡd, context.Context ctx, @string urlStr, http.Header requestHeader) => websocket_package.DialContext⁔(Ꮡd, ctx, urlStr, requestHeader);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (netDialerFunc, error) netDialFn(this ж<Dialer> Ꮡd, context.Context ctx, ж<url.URL> ᏑproxyURL, ж<url.URL> ᏑbackendURL) => websocket_package.netDialFn⁔(Ꮡd, ctx, ᏑproxyURL, ᏑbackendURL);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static netDialerFunc netDialFromURL(this ж<Dialer> Ꮡd, ж<url.URL> Ꮡu) => websocket_package.netDialFromURL⁔(Ꮡd, Ꮡu);
}
partial class websocketᴛHandshakeError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this HandshakeError e) => websocket_package.Error⁔(e);
}
partial class websocketᴛPreparedMessage {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, slice<byte>, error) frame(this ж<PreparedMessage> Ꮡpm, prepareKey key) => websocket_package.frame⁔(Ꮡpm, key);
}
partial class websocketᴛUpgrader {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<Conn>, error) returnError(this ref Upgrader u, http.ResponseWriter w, ж<http.Request> Ꮡr, nint status, @string reason) => websocket_package.returnError⁔(ref u, w, Ꮡr, status, reason);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string selectSubprotocol(this ref Upgrader u, ж<http.Request> Ꮡr, http.Header responseHeader) => websocket_package.selectSubprotocol⁔(ref u, Ꮡr, responseHeader);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Conn>, error) Upgrade(this ж<Upgrader> Ꮡu, http.ResponseWriter w, ж<http.Request> Ꮡr, http.Header responseHeader) => websocket_package.Upgrade⁔(Ꮡu, w, Ꮡr, responseHeader);
}
partial class websocketᴛbrNetConn {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this brNetConn recvᴛ) => websocket_package.Close⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static net.Addr LocalAddr(this brNetConn recvᴛ) => websocket_package.LocalAddr⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static net.Addr RemoteAddr(this brNetConn recvᴛ) => websocket_package.RemoteAddr⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetDeadline(this brNetConn recvᴛ, time.Time t) => websocket_package.SetDeadline⁔(recvᴛ, t);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetReadDeadline(this brNetConn recvᴛ, time.Time t) => websocket_package.SetReadDeadline⁔(recvᴛ, t);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetWriteDeadline(this brNetConn recvᴛ, time.Time t) => websocket_package.SetWriteDeadline⁔(recvᴛ, t);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this brNetConn recvᴛ, slice<byte> b) => websocket_package.Write⁔(recvᴛ, b);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint n, error err) Read(this ref brNetConn b, slice<byte> p) => websocket_package.Read⁔(ref b, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static net.Conn NetConn(this ref brNetConn b) => websocket_package.NetConn⁔(ref b);
}
partial class websocketᴛflateReadWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this ref flateReadWrapper r, slice<byte> p) => websocket_package.Read⁔(ref r, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref flateReadWrapper r) => websocket_package.Close⁔(ref r);
}
partial class websocketᴛflateWriteWrapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this ref flateWriteWrapper w, slice<byte> p) => websocket_package.Write⁔(ref w, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref flateWriteWrapper w) => websocket_package.Close⁔(ref w);
}
partial class websocketᴛhttpProxyDialer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (net.Conn, error) DialContext(this ref httpProxyDialer hpd, context.Context ctx, @string network, @string addr) => websocket_package.DialContext⁔(ref hpd, ctx, network, addr);
}
partial class websocketᴛjoinReader {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this ref joinReader r, slice<byte> p) => websocket_package.Read⁔(ref r, p);
}
partial class websocketᴛmessageReader {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this ж<messageReader> Ꮡr, slice<byte> b) => websocket_package.Read⁔(Ꮡr, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ref messageReader r) => websocket_package.Close⁔(ref r);
}
partial class websocketᴛmessageWriter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error endMessage(this ref messageWriter w, error err) => websocket_package.endMessage⁔(ref w, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error flushFrame(this ref messageWriter w, bool final, slice<byte> extra) => websocket_package.flushFrame⁔(ref w, final, extra);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) ncopy(this ref messageWriter w, nint max) => websocket_package.ncopy⁔(ref w, max);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this ref messageWriter w, slice<byte> p) => websocket_package.Write⁔(ref w, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) WriteString(this ref messageWriter w, @string p) => websocket_package.WriteString⁔(ref w, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64 nn, error err) ReadFrom(this ref messageWriter w, io.Reader r) => websocket_package.ReadFrom⁔(ref w, r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ref messageWriter w) => websocket_package.Close⁔(ref w);
}
partial class websocketᴛnetDialerFunc {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (net.Conn, error) Dial(this netDialerFunc fn, @string network, @string addr) => websocket_package.Dial⁔(fn, network, addr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (net.Conn, error) DialContext(this netDialerFunc fn, context.Context ctx, @string network, @string addr) => websocket_package.DialContext⁔(fn, ctx, network, addr);
}
partial class websocketᴛnetError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this ref netError e) => websocket_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Temporary(this ref netError e) => websocket_package.Temporary⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Timeout(this ref netError e) => websocket_package.Timeout⁔(ref e);
}
partial class websocketᴛprepareConn {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this prepareConn recvᴛ) => websocket_package.Close⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static net.Addr LocalAddr(this prepareConn recvᴛ) => websocket_package.LocalAddr⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Read(this prepareConn recvᴛ, slice<byte> b) => websocket_package.Read⁔(recvᴛ, b);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static net.Addr RemoteAddr(this prepareConn recvᴛ) => websocket_package.RemoteAddr⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetDeadline(this prepareConn recvᴛ, time.Time t) => websocket_package.SetDeadline⁔(recvᴛ, t);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetReadDeadline(this prepareConn recvᴛ, time.Time t) => websocket_package.SetReadDeadline⁔(recvᴛ, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this ref prepareConn pc, slice<byte> p) => websocket_package.Write⁔(ref pc, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetWriteDeadline(this ref prepareConn pc, time.Time t) => websocket_package.SetWriteDeadline⁔(ref pc, t);
}
partial class websocketᴛtruncWriter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref truncWriter w, slice<byte> p) => websocket_package.Write⁔(ref w, p);
}
// </MethodForwarders>
