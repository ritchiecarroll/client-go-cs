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
using httpstream = go.k8s.io.apimachinery.pkg.util.httpstream_package;
using streamhttp = go.k8s.io.streaming.pkg.httpstream_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.transport.spdy_package;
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
[assembly: GoImplement<compatConnectionAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.Connection>(Pointer = true)]
[assembly: GoImplement<compatStreamAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream>(Pointer = true)]
[assembly: GoImplement<compatUpgraderAdapter, Upgrader>(Pointer = true)]
[assembly: GoImplement<dialer, go.k8s.io.apimachinery.pkg.util.httpstream_package.Dialer>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package.SpdyRoundTripper, Upgrader>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package.SpdyRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<streamingConnectionAdapter, go.k8s.io.streaming.pkg.httpstream_package.Connection>(Pointer = true)]
[assembly: GoImplement<streamingDialerAdapter, go.k8s.io.streaming.pkg.httpstream_package.Dialer>(Pointer = true)]
[assembly: GoImplement<streamingStreamAdapter, go.k8s.io.streaming.pkg.httpstream_package.Stream>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(compatConnectionAdapter))]
[assembly: GoFieldAccess(typeof(compatStreamAdapter))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(streamingConnectionAdapter))]
[assembly: GoFieldAccess(typeof(streamingStreamAdapter))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/spdy/spdy.go", "spdy.cs", "ACxOooKClIKClNyClIKClAAJFpaCAAcUgqqCpqKSgpSssoKUgoKUgoKClKqigoKU7qKCgpTugoKClO6CpoKmgqaCpoKmgu6CgoKUpoKmgqaCpqKCgoKUgIKCpICCgqaUpoKClIKU7oKmgqaCpoKmgqaC7oKCgpSmgqaCpoKmooKCgpSAgoKkgIKCppSmgoKUgpQ=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.transport;

using static global::go.k8s.io.client_go.transport.spdy_package;
using http = global::go.net.http_package;
using httpstream = global::go.k8s.io.apimachinery.pkg.util.httpstream_package;
using streamhttp = global::go.k8s.io.streaming.pkg.httpstream_package;
using time = global::go.time_package;
using ꓸꓸꓸhttpstreamꓸStream = variadic<global::go.k8s.io.streaming.pkg.httpstream_package.Stream>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("spdy", ImportPath = "k8s.io/client-go/transport/spdy")]
public static partial class spdy_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct compatConnectionAdapter {}
    internal partial struct compatStreamAdapter {}
    internal partial struct compatUpgraderAdapter {}
    internal partial struct dialer {}
    internal partial struct streamingConnectionAdapter {}
    internal partial struct streamingDialerAdapter {}
    internal partial struct streamingStreamAdapter {}
    public partial interface Upgrader {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstream() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstreamꓸspdy() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstream() => builtin.initPackage(typeof(global::go.k8s.io.streaming.pkg.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(spdy_package.compatConnectionAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛcompatConnectionAdapter;
[GoMethodHost(typeof(spdy_package.compatStreamAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛcompatStreamAdapter;
[GoMethodHost(typeof(spdy_package.compatUpgraderAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛcompatUpgraderAdapter;
[GoMethodHost(typeof(spdy_package.dialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛdialer;
[GoMethodHost(typeof(spdy_package.streamingConnectionAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛstreamingConnectionAdapter;
[GoMethodHost(typeof(spdy_package.streamingDialerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛstreamingDialerAdapter;
[GoMethodHost(typeof(spdy_package.streamingStreamAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛstreamingStreamAdapter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class spdyᴛcompatConnectionAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (httpstream.Stream, error) CreateStream(this ref compatConnectionAdapter c, http.Header headers) => spdy_package.CreateStream⁔(ref c, headers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref compatConnectionAdapter c) => spdy_package.Close⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static /*<-*/channel<bool> CloseChan(this ref compatConnectionAdapter c) => spdy_package.CloseChan⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void SetIdleTimeout(this ref compatConnectionAdapter c, time.Duration timeout) => spdy_package.SetIdleTimeout⁔(ref c, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RemoveStreams(this ref compatConnectionAdapter c, params variadic<global::go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream> streamsʗp) => spdy_package.RemoveStreams⁔(ref c, streamsʗp);
}
partial class spdyᴛcompatStreamAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this ref compatStreamAdapter s, slice<byte> p) => spdy_package.Read⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref compatStreamAdapter s, slice<byte> p) => spdy_package.Write⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref compatStreamAdapter s) => spdy_package.Close⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Reset(this ref compatStreamAdapter s) => spdy_package.Reset⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static http.Header Headers(this ref compatStreamAdapter s) => spdy_package.Headers⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static uint32 Identifier(this ref compatStreamAdapter s) => spdy_package.Identifier⁔(ref s);
}
partial class spdyᴛcompatUpgraderAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (httpstream.Connection, error) NewConnection(this ref compatUpgraderAdapter u, ж<http.Response> Ꮡresp) => spdy_package.NewConnection⁔(ref u, Ꮡresp);
}
partial class spdyᴛdialer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (httpstream.Connection, @string, error) Dial(this ref dialer d, params ꓸꓸꓸstring protocolsʗp) => spdy_package.Dial⁔(ref d, protocolsʗp);
}
partial class spdyᴛstreamingConnectionAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (streamhttp.Stream, error) CreateStream(this ref streamingConnectionAdapter c, http.Header headers) => spdy_package.CreateStream⁔(ref c, headers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref streamingConnectionAdapter c) => spdy_package.Close⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static /*<-*/channel<bool> CloseChan(this ref streamingConnectionAdapter c) => spdy_package.CloseChan⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void SetIdleTimeout(this ref streamingConnectionAdapter c, time.Duration timeout) => spdy_package.SetIdleTimeout⁔(ref c, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RemoveStreams(this ref streamingConnectionAdapter c, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) => spdy_package.RemoveStreams⁔(ref c, streamsʗp);
}
partial class spdyᴛstreamingDialerAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (streamhttp.Connection, @string, error) Dial(this ref streamingDialerAdapter d, params ꓸꓸꓸstring protocolsʗp) => spdy_package.Dial⁔(ref d, protocolsʗp);
}
partial class spdyᴛstreamingStreamAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this ref streamingStreamAdapter s, slice<byte> p) => spdy_package.Read⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref streamingStreamAdapter s, slice<byte> p) => spdy_package.Write⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref streamingStreamAdapter s) => spdy_package.Close⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Reset(this ref streamingStreamAdapter s) => spdy_package.Reset⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static http.Header Headers(this ref streamingStreamAdapter s) => spdy_package.Headers⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static uint32 Identifier(this ref streamingStreamAdapter s) => spdy_package.Identifier⁔(ref s);
}
// </MethodForwarders>
