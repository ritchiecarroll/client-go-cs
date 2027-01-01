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
using httpstream = go.k8s.io.streaming.pkg.httpstream_package;
using net = go.net_package;
using spdystream = go.github.com.moby.spdystream_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
using url = go.net.url_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.streaming.pkg.httpstream.spdy_package;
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
[assembly: GoImplement<SpdyRoundTripper, go.k8s.io.streaming.pkg.httpstream_package.UpgradeRoundTripper>(Pointer = true)]
[assembly: GoImplement<SpdyRoundTripper, tlsClientConfigHolder>(Pointer = true)]
[assembly: GoImplement<connWrapper, net_package.Conn>(Pointer = true)]
[assembly: GoImplement<connection, go.k8s.io.streaming.pkg.httpstream_package.Connection>(Pointer = true)]
[assembly: GoImplement<go.github.com.moby.spdystream_package.Stream, go.k8s.io.streaming.pkg.httpstream_package.Stream>(Pointer = true)]
[assembly: GoImplement<net_package.Conn, io_package.Reader>]
[assembly: GoImplement<net_package.Conn, io_package.Writer>]
[assembly: GoImplement<net_package.Dialer, go.golang.org.x.net.proxy_package.Dialer>(Pointer = true)]
[assembly: GoImplement<responseUpgrader, go.k8s.io.streaming.pkg.httpstream_package.ResponseUpgrader>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(bufio_package.ReadWriter))]
[assembly: GoFieldAccess(typeof(connWrapper))]
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Config))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Transport))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(time_package.Ticker))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/streaming@v0.37.0/pkg/httpstream/spdy/connection.go", "connection.cs", "AClSggACEIKCgoKmrIIAAhSCgoKCpqyC3IKCpAAEEqKChJSCmqiygoSCtqqigoKUgqaCqqKCkqqCrqKCgoKEgoKmgoKqgqaigpKCtMaE")]
[assembly: GoPositionMap("k8s.io/streaming@v0.37.0/pkg/httpstream/spdy/roundtripper.go", "roundtripper.cs", "AEKsAYKYggAFEIIABhKEgoKUgoKUlIKUAAcUgoKClJSCooKClIKCuIKmkpKCpoKCuAAKKoKoooKCgpSUgqaCgqaqooKCpoKmpKSmqKSW3JSCgqaCgqiChoKUgqaUgpSotIKUgoKS3IKCyoKCqIKCpoKCpoKUqISSgqaClLSCtpSCgqaoooKCgqaCprioooKUgoKCrKKCgoKUgoKmlIKCgqaUqrKCgoKCgoKUpqaCgpSUpKS0uKKCgoKktMb2goyCgpSCuIKClKailIKCpqSClIKkgoKmgoKCpoKCgoKClIKCpoKCpoKCgpSmgqTIgoKmlIKUgpiktLiCgpSCgqY=", "158-171:1;550-552:1", "", "258=Username/1/1/1")]
[assembly: GoPositionMap("k8s.io/streaming@v0.37.0/pkg/httpstream/spdy/upgrade.go", "upgrade.cs", "AEdoooKUpqKCgqyCAAIUgqyigoKCgoKmgoKCgqaCgpSCgoKmgoKCgqY=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.streaming.pkg.httpstream;

using static go.k8s.io.streaming.pkg.httpstream.spdy_package;
using context = go.context_package;
using http = go.net.http_package;
using httpstream = go.k8s.io.streaming.pkg.httpstream_package;
using net = go.net_package;
using spdystream = go.github.com.moby.spdystream_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
using url = go.net.url_package;
using ꓸꓸꓸhttpstreamꓸStream = variadic<go.k8s.io.streaming.pkg.httpstream_package.Stream>;

[GoPackage("spdy", ImportPath = "k8s.io/streaming/pkg/httpstream/spdy")]
public static partial class spdy_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface roundTripperWrapper {}
    internal partial interface tlsClientConfigHolder {}
    [GoBoxViews] internal partial struct connWrapper {}
    internal partial struct connection {}
    internal partial struct responseUpgrader {}
    [GoLocalName("statusLike")] internal partial struct upgradeErrorMessage_statusLike {}
    public partial struct RoundTripperConfig {}
    public partial struct SpdyRoundTripper {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸbase64() => builtin.initPackage(typeof(encoding.base64_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmobyꓸspdystream() => builtin.initPackage(typeof(github.com.moby.spdystream_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸproxy() => builtin.initPackage(typeof(golang.org.x.net.proxy_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstream() => builtin.initPackage(typeof(go.k8s.io.streaming.pkg.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸruntime() => builtin.initPackage(typeof(go.k8s.io.streaming.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸnet() => builtin.initPackage(typeof(go.k8s.io.utils.net_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttputil() => builtin.initPackage(typeof(go.net.http.httputil_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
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
[GoMethodHost(typeof(spdy_package.SpdyRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛSpdyRoundTripper;
[GoMethodHost(typeof(spdy_package.connWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛconnWrapper;
[GoMethodHost(typeof(spdy_package.connection)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛconnection;
[GoMethodHost(typeof(spdy_package.responseUpgrader)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛresponseUpgrader;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class spdyᴛSpdyRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<tls.Config> TLSClientConfig(this ref SpdyRoundTripper s) => spdy_package.TLSClientConfig⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn, error) Dial(this ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) => spdy_package.Dial⁔(ref s, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (net.Conn, error) dial(this ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) => spdy_package.dial⁔(ref s, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (net.Conn, error) dialWithHttpProxy(this ref SpdyRoundTripper s, ж<http.Request> Ꮡreq, ж<url.URL> ᏑproxyURL) => spdy_package.dialWithHttpProxy⁔(ref s, Ꮡreq, ᏑproxyURL);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (net.Conn, error) dialWithSocks5Proxy(this ref SpdyRoundTripper s, ж<http.Request> Ꮡreq, ж<url.URL> ᏑproxyURL) => spdy_package.dialWithSocks5Proxy⁔(ref s, Ꮡreq, ᏑproxyURL);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (net.Conn, error) tlsConn(this ref SpdyRoundTripper s, context.Context ctx, net.Conn rwc, @string targetHost) => spdy_package.tlsConn⁔(ref s, ctx, rwc, targetHost);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (net.Conn, error) dialWithoutProxy(this ref SpdyRoundTripper s, context.Context ctx, ж<url.URL> Ꮡurl) => spdy_package.dialWithoutProxy⁔(ref s, ctx, Ꮡurl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string proxyAuth(this ref SpdyRoundTripper s, ж<url.URL> ᏑproxyURL) => spdy_package.proxyAuth⁔(ref s, ᏑproxyURL);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<http.Response>, error) RoundTrip(this ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) => spdy_package.RoundTrip⁔(ref s, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (httpstream.Connection, error) NewConnection(this ж<SpdyRoundTripper> Ꮡs, ж<http.Response> Ꮡresp) => spdy_package.NewConnection⁔(Ꮡs, Ꮡresp);
}
partial class spdyᴛconnWrapper {
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static net.Addr LocalAddr(this connWrapper recvᴛ) => spdy_package.LocalAddr⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static net.Addr RemoteAddr(this connWrapper recvᴛ) => spdy_package.RemoteAddr⁔(recvᴛ);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetDeadline(this connWrapper recvᴛ, time.Time t) => spdy_package.SetDeadline⁔(recvᴛ, t);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetReadDeadline(this connWrapper recvᴛ, time.Time t) => spdy_package.SetReadDeadline⁔(recvᴛ, t);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error SetWriteDeadline(this connWrapper recvᴛ, time.Time t) => spdy_package.SetWriteDeadline⁔(recvᴛ, t);
    [global::go.GoPromoted(Depth = 1)] [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) Write(this connWrapper recvᴛ, slice<byte> b) => spdy_package.Write⁔(recvᴛ, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Read(this ж<connWrapper> Ꮡw, slice<byte> b) => spdy_package.Read⁔(Ꮡw, b);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ж<connWrapper> Ꮡw) => spdy_package.Close⁔(Ꮡw);
}
partial class spdyᴛconnection {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ж<connection> Ꮡc) => spdy_package.Close⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RemoveStreams(this ж<connection> Ꮡc, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) => spdy_package.RemoveStreams⁔(Ꮡc, streamsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (httpstream.Stream, error) CreateStream(this ж<connection> Ꮡc, http.Header headers) => spdy_package.CreateStream⁔(Ꮡc, headers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void registerStream(this ж<connection> Ꮡc, httpstream.Stream s) => spdy_package.registerStream⁔(Ꮡc, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<bool> CloseChan(this ref connection c) => spdy_package.CloseChan⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void newSpdyStream(this ж<connection> Ꮡc, ж<spdystream.Stream> Ꮡstream) => spdy_package.newSpdyStream⁔(Ꮡc, Ꮡstream);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SetIdleTimeout(this ref connection c, time.Duration timeout) => spdy_package.SetIdleTimeout⁔(ref c, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void sendPings(this ж<connection> Ꮡc, time.Duration period) => spdy_package.sendPings⁔(Ꮡc, period);
}
partial class spdyᴛresponseUpgrader {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static httpstream.Connection UpgradeResponse(this responseUpgrader u, http.ResponseWriter w, ж<http.Request> Ꮡreq, httpstream.NewStreamHandler newStreamHandler) => spdy_package.UpgradeResponse⁔(u, w, Ꮡreq, newStreamHandler);
}
// </MethodForwarders>
