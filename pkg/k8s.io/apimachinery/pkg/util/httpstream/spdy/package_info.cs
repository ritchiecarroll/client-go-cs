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
using apihttpstream = go.k8s.io.apimachinery.pkg.util.httpstream_package;
using http = go.net.http_package;
using net = go.net_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package;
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
[assembly: GoImplement<connectionAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.Connection>(Pointer = true)]
[assembly: GoImplement<responseUpgraderAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.ResponseUpgrader>(Pointer = true)]
[assembly: GoImplement<streamAdapter, go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/httpstream/spdy/spdy.go", "spdy.cs", "AClOgoKClKaCgoKUAAkkgtyClKqCqIKogqiCgoKU7oKSpoKmgqaCgoKUpoKCgpSmgoKClKaCgoKU7oKmgqaCpoKmgqaC7oKCgpSmgqaCpoKmooKCgpSCpqaCgpSmgoKU", "233-235:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util.httpstream;

using static go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package;
using apihttpstream = go.k8s.io.apimachinery.pkg.util.httpstream_package;
using http = go.net.http_package;
using net = go.net_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
using ꓸꓸꓸhttpstreamꓸStream = variadic<go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream>;

[GoPackage("spdy", ImportPath = "k8s.io/apimachinery/pkg/util/httpstream/spdy")]
public static partial class spdy_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct connectionAdapter {}
    internal partial struct responseUpgraderAdapter {}
    internal partial struct streamAdapter {}
    public partial struct RoundTripperConfig {}
    public partial struct SpdyRoundTripper {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸhttpstream() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstream() => builtin.initPackage(typeof(go.k8s.io.streaming.pkg.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstreamꓸspdy() => builtin.initPackage(typeof(go.k8s.io.streaming.pkg.httpstream.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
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
[GoMethodHost(typeof(spdy_package.connectionAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛconnectionAdapter;
[GoMethodHost(typeof(spdy_package.responseUpgraderAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛresponseUpgraderAdapter;
[GoMethodHost(typeof(spdy_package.streamAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdyᴛstreamAdapter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class spdyᴛSpdyRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<tls.Config> TLSClientConfig(this ref SpdyRoundTripper s) => spdy_package.TLSClientConfig⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn, error) Dial(this ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) => spdy_package.Dial⁔(ref s, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<http.Response>, error) RoundTrip(this ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) => spdy_package.RoundTrip⁔(ref s, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (apihttpstream.Connection, error) NewConnection(this ref SpdyRoundTripper s, ж<http.Response> Ꮡresp) => spdy_package.NewConnection⁔(ref s, Ꮡresp);
}
partial class spdyᴛconnectionAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (apihttpstream.Stream, error) CreateStream(this ref connectionAdapter c, http.Header headers) => spdy_package.CreateStream⁔(ref c, headers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref connectionAdapter c) => spdy_package.Close⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static /*<-*/channel<bool> CloseChan(this ref connectionAdapter c) => spdy_package.CloseChan⁔(ref c);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void SetIdleTimeout(this ref connectionAdapter c, time.Duration timeout) => spdy_package.SetIdleTimeout⁔(ref c, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RemoveStreams(this ref connectionAdapter c, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) => spdy_package.RemoveStreams⁔(ref c, streamsʗp);
}
partial class spdyᴛresponseUpgraderAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static apihttpstream.Connection UpgradeResponse(this ref responseUpgraderAdapter r, http.ResponseWriter w, ж<http.Request> Ꮡreq, apihttpstream.NewStreamHandler newStreamHandler) => spdy_package.UpgradeResponse⁔(ref r, w, Ꮡreq, newStreamHandler);
}
partial class spdyᴛstreamAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this ref streamAdapter s, slice<byte> p) => spdy_package.Read⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Write(this ref streamAdapter s, slice<byte> p) => spdy_package.Write⁔(ref s, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref streamAdapter s) => spdy_package.Close⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Reset(this ref streamAdapter s) => spdy_package.Reset⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static http.Header Headers(this ref streamAdapter s) => spdy_package.Headers⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static uint32 Identifier(this ref streamAdapter s) => spdy_package.Identifier⁔(ref s);
}
// </MethodForwarders>
