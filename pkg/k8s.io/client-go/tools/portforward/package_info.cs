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
using httpstream = go.k8s.io.apimachinery.pkg.util.httpstream_package;
using net = go.net_package;
using streamhttp = go.k8s.io.streaming.pkg.httpstream_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.portforward_package;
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
[assembly: GoImplement<FallbackDialer, go.k8s.io.apimachinery.pkg.util.httpstream_package.Dialer>(Pointer = true)]
[assembly: GoImplement<StreamingFallbackDialer, go.k8s.io.streaming.pkg.httpstream_package.Dialer>(Pointer = true)]
[assembly: GoImplement<TunnelingConnection, net_package.Conn>(Pointer = true)]
[assembly: GoImplement<compatConnectionAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.Connection>(Pointer = true)]
[assembly: GoImplement<compatDialerAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.Dialer>(Pointer = true)]
[assembly: GoImplement<compatStreamAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream>(Pointer = true)]
[assembly: GoImplement<net_package.Conn, io_package.Reader>]
[assembly: GoImplement<net_package.Conn, io_package.Writer>]
[assembly: GoImplement<net_package.Listener, io_package.Closer>]
[assembly: GoImplement<streamingTunnelingDialer, go.k8s.io.streaming.pkg.httpstream_package.Dialer>(Pointer = true)]
[assembly: GoImplement<tunnelingDialer, go.k8s.io.apimachinery.pkg.util.httpstream_package.Dialer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(ForwardedPort))]
[assembly: GoFieldAccess(typeof(TunnelingConnection))]
[assembly: GoFieldAccess(typeof(compatStreamAdapter))]
[assembly: GoFieldAccess(typeof(go.github.com.gorilla.websocket_package.CloseError))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/portforward/fallback_dialer.go", "fallback_dialer.cs", "ABwyggAHGoIADCKCAAYYooKEgpSqooKEgpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/portforward/portforward.go", "portforward.cs", "ADFeABZYgoKCgoKCgoKCgoSUlKaCgqaCgpSCpqYACBKCgoKCgoKClIKClIKCgpSmgoKCgpakqIKqgqyCqIKClIKClIKUgoKUAAsggqqCAAcQooKClAAHEIKCgpSmgqaCpoLWooKCgpSAgoKkgIKCpJTugqaCpoKmgqaCpoKqopSCgoKClIKCpqyilIKCgoKUtILqgqaCqOamqqKCgoKCgoKClKaClIKUqqKCgpSCgqqigoKUgoKUgoKUgoLGqqKCpKSChIKUlNqigoKCgvqilIKmloKCgoKCgoKWgoSKooK4qIKCgoKUlIKUtIKoprSWgoSUlgAJEJaClIK0krSWhIKCAAQUgoKUpKQ=", "163-163:1;488-495:1;509-517:2;519-529:3", "", "176=FromContext/1/1/1,Done/1/1/5", "475:23,494:23")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/portforward/tunneling_connection.go", "tunneling_connection.cs", "ACJAAAgggoKsggAIEqKCkoKUpoKCgoKCgoKUgpSClJSCgoKUAAgQsoKCgoKUlIKEuIKagoKChIKigoKCgqaqgqqCqoKCgqqCqoI=", "68-74:1;112-119:1;129-140:1", "", "", "107:23", "64:63,65:9,113:64,114:9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/portforward/tunneling_dialer.go", "tunneling_dialer.cs", "AD56gqyCgoKUAAcYgqqCgoKUAAoQtJaCgpiCgoKUgoKClIKUgoKUrKKCgpaUqqKCgpaU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using static global::go.k8s.io.client_go.tools.portforward_package;
using http = global::go.net.http_package;
using httpstream = global::go.k8s.io.apimachinery.pkg.util.httpstream_package;
using net = global::go.net_package;
using streamhttp = global::go.k8s.io.streaming.pkg.httpstream_package;
using time = global::go.time_package;
using ꓸꓸꓸhttpstreamꓸStream = variadic<global::go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("portforward", ImportPath = "k8s.io/client-go/tools/portforward")]
public static partial class portforward_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct compatConnectionAdapter {}
    internal partial struct compatDialerAdapter {}
    internal partial struct compatStreamAdapter {}
    [GoLocalName("readAllResult")] internal partial struct handleConnection_readAllResult {}
    internal partial struct listenAddress {}
    internal partial struct streamingTunnelingDialer {}
    internal partial struct tunnelingDialer {}
    public partial struct FallbackDialer {}
    public partial struct ForwardedPort {}
    public partial struct PortForwarder {}
    public partial struct StreamingFallbackDialer {}
    [GoBoxViews] public partial struct TunnelingConnection {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgorillaꓸwebsocket() => builtin.initPackage(typeof(github.com.gorilla.websocket_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstream() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstreamꓸspdy() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransportꓸwebsocket() => builtin.initPackage(typeof(global::go.k8s.io.client_go.transport.websocket_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstream() => builtin.initPackage(typeof(global::go.k8s.io.streaming.pkg.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstreamꓸspdy() => builtin.initPackage(typeof(global::go.k8s.io.streaming.pkg.httpstream.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸnet() => builtin.initPackage(typeof(global::go.k8s.io.utils.net_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(global::go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(global::go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(portforward_package.FallbackDialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛFallbackDialer;
[GoMethodHost(typeof(portforward_package.PortForwarder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛPortForwarder;
[GoMethodHost(typeof(portforward_package.StreamingFallbackDialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛStreamingFallbackDialer;
[GoMethodHost(typeof(portforward_package.TunnelingConnection)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛTunnelingConnection;
[GoMethodHost(typeof(portforward_package.compatConnectionAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛcompatConnectionAdapter;
[GoMethodHost(typeof(portforward_package.compatDialerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛcompatDialerAdapter;
[GoMethodHost(typeof(portforward_package.compatStreamAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛcompatStreamAdapter;
[GoMethodHost(typeof(portforward_package.streamingTunnelingDialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛstreamingTunnelingDialer;
[GoMethodHost(typeof(portforward_package.tunnelingDialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class portforwardᴛtunnelingDialer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class portforwardᴛFallbackDialer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (httpstream.Connection, @string, error) Dial(this ref FallbackDialer f, params ꓸꓸꓸstring protocolsʗp) => portforward_package.Dial⁔(ref f, protocolsʗp);
}
partial class portforwardᴛPortForwarder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error ForwardPorts(this ж<PortForwarder> Ꮡpf) => portforward_package.ForwardPorts⁔(Ꮡpf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error forward(this ж<PortForwarder> Ꮡpf) => portforward_package.forward⁔(Ꮡpf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error listenOnPort(this ж<PortForwarder> Ꮡpf, ж<ForwardedPort> Ꮡport) => portforward_package.listenOnPort⁔(Ꮡpf, Ꮡport);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error listenOnPortAndAddress(this ж<PortForwarder> Ꮡpf, ж<ForwardedPort> Ꮡport, @string protocol, @string address) => portforward_package.listenOnPortAndAddress⁔(Ꮡpf, Ꮡport, protocol, address);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (net.Listener, error) getListener(this ref PortForwarder pf, @string protocol, @string hostname, ж<ForwardedPort> Ꮡport) => portforward_package.getListener⁔(ref pf, protocol, hostname, Ꮡport);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void waitForConnection(this ж<PortForwarder> Ꮡpf, net.Listener listener, ForwardedPort port) => portforward_package.waitForConnection⁔(Ꮡpf, listener, port);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint nextRequestID(this ж<PortForwarder> Ꮡpf) => portforward_package.nextRequestID⁔(Ꮡpf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void handleConnection(this ж<PortForwarder> Ꮡpf, net.Conn conn, ForwardedPort port) => portforward_package.handleConnection⁔(Ꮡpf, conn, port);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Close(this ref PortForwarder pf) => portforward_package.Close⁔(ref pf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<ForwardedPort>, error) GetPorts(this ref PortForwarder pf) => portforward_package.GetPorts⁔(ref pf);
}
partial class portforwardᴛStreamingFallbackDialer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (streamhttp.Connection, @string, error) Dial(this ref StreamingFallbackDialer f, params ꓸꓸꓸstring protocolsʗp) => portforward_package.Dial⁔(ref f, protocolsʗp);
}
partial class portforwardᴛTunnelingConnection {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint len, error err) Read(this ж<TunnelingConnection> Ꮡc, slice<byte> p) => portforward_package.Read⁔(Ꮡc, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Write(this ж<TunnelingConnection> Ꮡc, slice<byte> p) => portforward_package.Write⁔(Ꮡc, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<TunnelingConnection> Ꮡc) => portforward_package.Close⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static net.Addr LocalAddr(this ref TunnelingConnection c) => portforward_package.LocalAddr⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static net.Addr RemoteAddr(this ref TunnelingConnection c) => portforward_package.RemoteAddr⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetDeadline(this ref TunnelingConnection c, time.Time t) => portforward_package.SetDeadline⁔(ref c, t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetReadDeadline(this ref TunnelingConnection c, time.Time t) => portforward_package.SetReadDeadline⁔(ref c, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetWriteDeadline(this ref TunnelingConnection c, time.Time t) => portforward_package.SetWriteDeadline⁔(ref c, t);
}
partial class portforwardᴛcompatConnectionAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (httpstream.Stream, error) CreateStream(this ref compatConnectionAdapter c, http.Header headers) => portforward_package.CreateStream⁔(ref c, headers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref compatConnectionAdapter c) => portforward_package.Close⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static /*<-*/channel<bool> CloseChan(this ref compatConnectionAdapter c) => portforward_package.CloseChan⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void SetIdleTimeout(this ref compatConnectionAdapter c, time.Duration timeout) => portforward_package.SetIdleTimeout⁔(ref c, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RemoveStreams(this ref compatConnectionAdapter c, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) => portforward_package.RemoveStreams⁔(ref c, streamsʗp);
}
partial class portforwardᴛcompatDialerAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (httpstream.Connection, @string, error) Dial(this ref compatDialerAdapter d, params ꓸꓸꓸstring protocolsʗp) => portforward_package.Dial⁔(ref d, protocolsʗp);
}
partial class portforwardᴛcompatStreamAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this ref compatStreamAdapter s, slice<byte> p) => portforward_package.Read⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref compatStreamAdapter s, slice<byte> p) => portforward_package.Write⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref compatStreamAdapter s) => portforward_package.Close⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Reset(this ref compatStreamAdapter s) => portforward_package.Reset⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static http.Header Headers(this ref compatStreamAdapter s) => portforward_package.Headers⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static uint32 Identifier(this ref compatStreamAdapter s) => portforward_package.Identifier⁔(ref s);
}
partial class portforwardᴛstreamingTunnelingDialer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (streamhttp.Connection, @string, error) Dial(this ref streamingTunnelingDialer d, params ꓸꓸꓸstring protocolsʗp) => portforward_package.Dial⁔(ref d, protocolsʗp);
}
partial class portforwardᴛtunnelingDialer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (httpstream.Connection, @string, error) Dial(this ref tunnelingDialer d, params ꓸꓸꓸstring protocolsʗp) => portforward_package.Dial⁔(ref d, protocolsʗp);
}
// </MethodForwarders>
