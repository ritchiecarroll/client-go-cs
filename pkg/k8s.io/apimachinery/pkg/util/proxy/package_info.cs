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
using url = go.net.url_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.proxy_package;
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
[assembly: GoImplement<Transport, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<Transport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<corsRemovingTransport, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<corsRemovingTransport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<go.compress.flate_package.Writer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<go.compress.gzip_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<go.compress.gzip_package.Writer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<go.github.com.mxk.go_flowrate.flowrate_package.Reader, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<go.github.com.mxk.go_flowrate.flowrate_package.Writer, io_package.WriteCloser>(Pointer = true)]
[assembly: GoImplement<net_package.Conn, io_package.ReadCloser>]
[assembly: GoImplement<net_package.Conn, io_package.Reader>]
[assembly: GoImplement<net_package.Conn, io_package.WriteCloser>]
[assembly: GoImplement<net_package.Conn, io_package.Writer>]
[assembly: GoImplement<noSuppressPanicError, io_package.Writer>]
[assembly: GoImplement<onewayRoundTripper, go.net.http_package.RoundTripper>]
[assembly: GoImplement<simpleResponder, ErrorResponder>]
[assembly: GoImplement<strings_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<upgradeRequestRoundTripper, UpgradeRequestRoundTripper>(Pointer = true)]
[assembly: GoImplement<upgradeRequestRoundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<upgradeRequestRoundTripper, go.net.http_package.RoundTripper>(Promoted = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Config))]
[assembly: GoFieldAccess(typeof(go.net.http.httputil_package.ReverseProxy))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/proxy/dial.go", "dial.cs", "AClKopSCgqakgpSCpoKCpoaCgpSEhKaGgoKWgoKsgoKmgoKClJamxsiCgpSCgqY=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/proxy/transport.go", "transport.cs", "AC5WACJStJKClIKClIKmgoKUlIKmgoKClJKmgoKEpqaUgqwAAxqCgoKqgoKmhIKUgoSmrISUgoKClLSCgoKCgoiUuLTGgpTasoKUgoKCgpSCkoKUgpK0goKCgpSSgpTqgqaGgoKCpoaClA==", "243-246:1;256-258:2", "", "47=NewString/1/25/1,NewString/2/25/2,NewString/3/25/3,NewString/4/25/4,NewString/5/25/5,NewString/6/25/6,NewString/7/25/7,NewString/8/25/8,NewString/9/25/9,NewString/10/25/10,NewString/11/25/11,NewString/12/25/12,NewString/13/25/13,NewString/14/25/14,NewString/15/25/15,NewString/16/25/16,NewString/17/25/17,NewString/18/25/18,NewString/19/25/19,NewString/20/25/20,NewString/21/25/21,NewString/22/25/22,NewString/23/25/23,NewString/24/25/24,NewString/25/25/25", "224:21", "236:68,237:13")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/proxy/upgradeaware.go", "upgradeaware.cs", "AFDQAYLuggAHFIKYgqqCgoKUAAUQggAHFJqC3qKCgpSqggAJFIKCnIKCgpSCgpSosoKUgpKmgpiCpoKCpoKogoKClIaogoKmgoKCgoKCkoKEgoT+goK4poiU2oiClAAICLKCgoKmvIKCgoKCgriGgoKClIKCgoKCgpSWgoKCgpSErIKCgoKqgoKCkpSCgoKSlJSEhIKChIKClqiCgoIAAxCClMKCgpSUgoKUpsKCgpSUgoKUqgAICJSqgoKClKSkpoKClIKClKqChIKClqiigoKmgoKmpqKCgoKClILcAAgYlIKCgpSCpoKqgoKCgg==", "264-285:1;419-431:1;433-445:2", "", "117=NopCloser/1/1/3;145=normalizeLocation/1/1/1;226=StatusText/1/1/2,Sprintf/1/1/2,NewReader/1/1/3,NopCloser/1/1/3")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static global::go.k8s.io.apimachinery.pkg.util.proxy_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;

[GoPackage("proxy", ImportPath = "k8s.io/apimachinery/pkg/util/proxy")]
public static partial class proxy_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct corsRemovingTransport {}
    internal partial struct noSuppressPanicError {}
    internal partial struct onewayRoundTripper {}
    internal partial struct simpleResponder {}
    internal partial struct upgradeRequestRoundTripper {}
    public partial interface ErrorResponder {}
    public partial interface SimpleErrorResponder {}
    public partial interface UpgradeRequestRoundTripper {}
    public partial struct Transport {}
    public partial struct UpgradeAwareHandler {}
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
    [GoInit] internal static void initᴛᴛimportꓸcompressꓸgzip() => builtin.initPackage(typeof(compress.gzip_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmxkꓸgo_flowrateꓸflowrate() => builtin.initPackage(typeof(github.com.mxk.go_flowrate.flowrate_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸhtml() => builtin.initPackage(typeof(golang.org.x.net.html_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸhtmlꓸatom() => builtin.initPackage(typeof(golang.org.x.net.html.atom_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸthird_partyꓸforkedꓸgolangꓸnetutil() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.third_party.forked.golang.netutil_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstream() => builtin.initPackage(typeof(global::go.k8s.io.streaming.pkg.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(global::go.net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(global::go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttputil() => builtin.initPackage(typeof(global::go.net.http.httputil_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(global::go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(proxy_package.Transport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛTransport;
[GoMethodHost(typeof(proxy_package.UpgradeAwareHandler)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛUpgradeAwareHandler;
[GoMethodHost(typeof(proxy_package.corsRemovingTransport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛcorsRemovingTransport;
[GoMethodHost(typeof(proxy_package.noSuppressPanicError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛnoSuppressPanicError;
[GoMethodHost(typeof(proxy_package.onewayRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛonewayRoundTripper;
[GoMethodHost(typeof(proxy_package.simpleResponder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛsimpleResponder;
[GoMethodHost(typeof(proxy_package.upgradeRequestRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛupgradeRequestRoundTripper;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class proxyᴛTransport {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<http.Response>, error) RoundTrip(this ж<Transport> Ꮡt, ж<http.Request> Ꮡreq) => proxy_package.RoundTrip⁔(Ꮡt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static http.RoundTripper WrappedRoundTripper(this ref Transport rt) => proxy_package.WrappedRoundTripper⁔(ref rt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string rewriteURL(this ref Transport t, ж<url.URL> Ꮡurl, ж<url.URL> ᏑsourceURL, @string sourceRequestHost) => proxy_package.rewriteURL⁔(ref t, Ꮡurl, ᏑsourceURL, sourceRequestHost);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Response>, error) rewriteResponse(this ж<Transport> Ꮡt, ж<http.Request> Ꮡreq, ж<http.Response> Ꮡresp) => proxy_package.rewriteResponse⁔(Ꮡt, Ꮡreq, Ꮡresp);
}
partial class proxyᴛUpgradeAwareHandler {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ServeHTTP(this ж<UpgradeAwareHandler> Ꮡh, http.ResponseWriter w, ж<http.Request> Ꮡreq) => proxy_package.ServeHTTP⁔(Ꮡh, w, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool tryUpgrade(this ж<UpgradeAwareHandler> Ꮡh, http.ResponseWriter w, ж<http.Request> Ꮡreq) => proxy_package.tryUpgrade⁔(Ꮡh, w, Ꮡreq);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (global::go.net_package.Conn, error) DialForUpgrade(this ref UpgradeAwareHandler h, ж<http.Request> Ꮡreq) => proxy_package.DialForUpgrade⁔(ref h, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper defaultProxyTransport(this ref UpgradeAwareHandler h, ж<url.URL> Ꮡurl, http.RoundTripper internalTransport) => proxy_package.defaultProxyTransport⁔(ref h, Ꮡurl, internalTransport);
}
partial class proxyᴛcorsRemovingTransport {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref corsRemovingTransport rt, ж<http.Request> Ꮡreq) => proxy_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref corsRemovingTransport rt) => proxy_package.WrappedRoundTripper⁔(ref rt);
}
partial class proxyᴛnoSuppressPanicError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this noSuppressPanicError _, slice<byte> p) => proxy_package.Write⁔(_, p);
}
partial class proxyᴛonewayRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Response>, error) RoundTrip(this onewayRoundTripper _, ж<http.Request> Ꮡreq) => proxy_package.RoundTrip⁔(_, Ꮡreq);
}
partial class proxyᴛsimpleResponder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Error(this simpleResponder r, http.ResponseWriter w, ж<http.Request> Ꮡreq, error err) => proxy_package.Error⁔(r, w, Ꮡreq, err);
}
partial class proxyᴛupgradeRequestRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref upgradeRequestRoundTripper rt) => proxy_package.WrappedRoundTripper⁔(ref rt);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Request>, error) WrapRequest(this ref upgradeRequestRoundTripper rt, ж<http.Request> Ꮡreq) => proxy_package.WrapRequest⁔(ref rt, Ꮡreq);
}
// </MethodForwarders>
