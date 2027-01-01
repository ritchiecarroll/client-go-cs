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
using context = go.context_package;
using http = go.net.http_package;
using oauth2 = go.golang.org.x.oauth2_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.transport_package;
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
[assembly: GoDynamicTypeLift("6b38732e696f2f636c69656e742d676f2f7472616e73706f72742e63616e63656c6572", "tryCancelRequest_canceler")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<atomicTransportHolder, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<atomicTransportHolder, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<authProxyRoundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<authProxyRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<basicAuthRoundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<basicAuthRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<bearerAuthRoundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<bearerAuthRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<cachingTokenSource, go.golang.org.x.oauth2_package.TokenSource>(Pointer = true)]
[assembly: GoImplement<contextCanceller, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<debuggingRoundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<debuggingRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<fileTokenSource, go.golang.org.x.oauth2_package.TokenSource>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.Clock>]
[assembly: GoImplement<headersMap, fmt_package.Stringer>]
[assembly: GoImplement<headersMap, go.github.com.go_logr.logr_package.Marshaler>]
[assembly: GoImplement<impersonatingRoundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<impersonatingRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<strings_package.Builder, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<tokenSourceTransport, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<tokenSourceTransport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<trackedTransport, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<trackedTransport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<userAgentRoundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<userAgentRoundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(DialHolder))]
[assembly: GoFieldAccess(typeof(GetCertHolder))]
[assembly: GoFieldAccess(typeof(atomicTransportHolder))]
[assembly: GoFieldAccess(typeof(debuggingRoundTripper))]
[assembly: GoFieldAccess(typeof(dynamicClientCert))]
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Config))]
[assembly: GoFieldAccess(typeof(go.encoding.pem_package.Block))]
[assembly: GoFieldAccess(typeof(go.golang.org.x.oauth2_package.Token))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Transport))]
[assembly: GoFieldAccess(typeof(requestInfo))]
[assembly: GoFieldAccess(typeof(tlsTransportCache))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/ca_rotation.go", "ca_rotation.cs", "ACdCAAsgoqaigpSmooKmgpSCpqKClIKU1oSCqJSUloSCgoKmgoKCpoKCgqaWhIKCgpSCgoKElpSCroKC", "", "", "148=Now/1/1/6")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/cache.go", "cache.cs", "ADRelIIAFCyCgoKUuLKCgqaEgoKAtoKCgpSUpqiCgpaCpoKClAAGEIKGgoKSkoKCppKCpgAHEJSCpoKmgoKUppSEgqKCuIKChIKCsoKWgoKUgoKCpqaCgoKmgoKmlIKmpoKClAAGFIKUgqaCqISCpoSmAAkSgoKUgqaGlqY=", "91-91:1;177-180:2;189-201:3", "", "267=Join/1/1/3", "", "98:64,99:13")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/cache_go118.go", "cache_go118.cs", "ABUsAAEooqY=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/cert_rotation.go", "cert_rotation.cs", "ADhqggAIFKiigoKogoKCgpSUgoKWgqaClKiygqaCpoKmgqaCpqaCgqaCgqaoooKUgpSUgoKmgpSCuKKCgpSUgoKCpoKUpoI=", "146-149:1", "", "58=NewDialer/1/1/3,DefaultTypedControllerRateLimiter/1/1/5,NewTypedRateLimitingQueueWithConfig/1/1/4", "143:17,147:23,149:21,151:25")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/config.go", "config.cs", "ADbIAYKogqiCqIKogq6C")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/round_trippers.go", "round_trippers.cs", "ACtSooKmlpSkgoKCxrSClIiUAAIQhIKUAAoYAAEaggAIEqKClKiigoKCgoK4goKUgpSCgtqCpu6WgqaigpSCgqaCpgAHEJiCpqKClIKCpoKmAAs8loKmpIKUgoKClIKUgoLIpoKmAAcQmIIAAhKCgpSCgoKClJSmooKmgoKCgqaCpoKmABIwggAGEKKCgpSCqIKCgqKCvgAHFAARXKKmgpSmgqYABRCCgpSClIKClJSSlIKUlAANBqKCmoKChIKCgoKCgoKCgriUgoK6gpSClIKmlILCggAUBoKSgoKUgpKCgpaCkoKUgpKCgpSUlqaCkoKWpoKSgoKWgpKClIKSgpSmgpSUgoKUgpSClIKUgoLMlIKmgqYABBSCgoKCgpSUpoKUhIKClIKCgoKCgoKmpoKmgqaCpoamgoKCgoaClJSq", "537-542:1;543-548:2;550-554:3;555-564:4;566-568:5;569-573:6;575-577:7;578-583:8;585-589:9;590-594:10", "", "320=String/1/1/1;588=Nanoseconds/1/3/1,Nanoseconds/2/3/2,Nanoseconds/3/3/3")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/token_source.go", "token_source.cs", "ACRGggAOJIIACRyCAAkgggALGJSkgpqCgoKUpqKCgpSm7pSCgoKUgoKmAA4kooSCgpSCqIKCgqaCgoKagqaCgqaigoKCgpQ=", "36-44:1;55-64:1", "", "133=Now/1/1/2,Add/1/1/2")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/transport/transport.go", "transport.cs", "AC1MooSCpoKmqoKUgoK4poKCpoKmqqKClIKUgIK2AAYUAAA2goKUpoSGkoKUpoKCpgAAPKaCloKUgoKCloK+uKyEgoKUgqiCpoKCgqaCgqaCqoKClIKCgpSUqoiGgpSogoKUqoKCgoKCpoKmgqYABBiigpiClJKCgoKmvoIADB6CpKQACgiimrTEAAoWgqaCkqqCgpSCgoKUgpSCpqY=", "182-207:1;324-332:1;339-345:1;399-415:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static go.k8s.io.client_go.transport_package;
using context = go.context_package;
using http = go.net.http_package;
using oauth2 = go.golang.org.x.oauth2_package;
using time = go.time_package;
using tls = go.crypto.tls_package;

[GoPackage("transport", ImportPath = "k8s.io/client-go/transport")]
public static partial class transport_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("canceler")] internal partial interface tryCancelRequest_canceler {}
    [GoBoxViews] internal partial struct atomicTransportHolder {}
    internal partial struct authProxyRoundTripper {}
    internal partial struct basicAuthRoundTripper {}
    internal partial struct bearerAuthRoundTripper {}
    internal partial struct certificateCacheEntry {}
    internal partial struct contextCanceller {}
    internal partial struct debuggingRoundTripper {}
    [GoBoxViews] internal partial struct dynamicClientCert {}
    internal partial struct fileTokenSource {}
    internal partial struct headersMap {}
    internal partial struct impersonatingRoundTripper {}
    [GoBoxViews] internal partial struct requestInfo {}
    internal partial struct tlsCacheKey {}
    [GoBoxViews] internal partial struct tlsTransportCache {}
    internal partial struct tokenSourceTransport {}
    internal partial struct trackedTransport {}
    internal partial struct userAgentRoundTripper {}
    public partial interface ResettableTokenSource {}
    public partial struct Config {}
    public partial struct DebugLevel {}
    public partial struct DialHolder {}
    public partial struct GetCertHolder {}
    public partial struct ImpersonationConfig {}
    public partial struct TLSConfig {}
    [GoBoxViews] public partial struct cachingTokenSource {}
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
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸx509() => builtin.initPackage(typeof(crypto.x509_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸpem() => builtin.initPackage(typeof(encoding.pem_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgo_logrꓸlogr() => builtin.initPackage(typeof(github.com.go_logr.logr_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸoauth2() => builtin.initPackage(typeof(golang.org.x.oauth2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸfeatures() => builtin.initPackage(typeof(go.k8s.io.client_go.features_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸmetrics() => builtin.initPackage(typeof(go.k8s.io.client_go.tools.metrics_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸconnrotation() => builtin.initPackage(typeof(go.k8s.io.client_go.util.connrotation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸworkqueue() => builtin.initPackage(typeof(go.k8s.io.client_go.util.workqueue_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttptrace() => builtin.initPackage(typeof(go.net.http.httptrace_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸweak() => builtin.initPackage(typeof(weak_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(transport_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛConfig;
[GoMethodHost(typeof(transport_package.atomicTransportHolder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛatomicTransportHolder;
[GoMethodHost(typeof(transport_package.authProxyRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛauthProxyRoundTripper;
[GoMethodHost(typeof(transport_package.basicAuthRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛbasicAuthRoundTripper;
[GoMethodHost(typeof(transport_package.bearerAuthRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛbearerAuthRoundTripper;
[GoMethodHost(typeof(transport_package.cachingTokenSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛcachingTokenSource;
[GoMethodHost(typeof(transport_package.certificateCacheEntry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛcertificateCacheEntry;
[GoMethodHost(typeof(transport_package.contextCanceller)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛcontextCanceller;
[GoMethodHost(typeof(transport_package.debuggingRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛdebuggingRoundTripper;
[GoMethodHost(typeof(transport_package.dynamicClientCert)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛdynamicClientCert;
[GoMethodHost(typeof(transport_package.fileTokenSource)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛfileTokenSource;
[GoMethodHost(typeof(transport_package.headersMap)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛheadersMap;
[GoMethodHost(typeof(transport_package.impersonatingRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛimpersonatingRoundTripper;
[GoMethodHost(typeof(transport_package.requestInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛrequestInfo;
[GoMethodHost(typeof(transport_package.tlsCacheKey)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛtlsCacheKey;
[GoMethodHost(typeof(transport_package.tlsTransportCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛtlsTransportCache;
[GoMethodHost(typeof(transport_package.tokenSourceTransport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛtokenSourceTransport;
[GoMethodHost(typeof(transport_package.trackedTransport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛtrackedTransport;
[GoMethodHost(typeof(transport_package.userAgentRoundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class transportᴛuserAgentRoundTripper;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class transportᴛConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasCA(this ref Config c) => transport_package.HasCA⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasBasicAuth(this ref Config c) => transport_package.HasBasicAuth⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasTokenAuth(this ref Config c) => transport_package.HasTokenAuth⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasCertAuth(this ref Config c) => transport_package.HasCertAuth⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasCertCallback(this ref Config c) => transport_package.HasCertCallback⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Wrap(this ref Config c, WrapperFunc fn) => transport_package.Wrap⁔(ref c, fn);
}
partial class transportᴛatomicTransportHolder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Response>, error) RoundTrip(this ж<atomicTransportHolder> Ꮡh, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(Ꮡh, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ж<atomicTransportHolder> Ꮡh) => transport_package.WrappedRoundTripper⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<http.Transport> getTransport(this ж<atomicTransportHolder> Ꮡh, context.Context ctx) => transport_package.getTransport⁔(Ꮡh, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<http.Transport> getTransportIfFresh(this ж<atomicTransportHolder> Ꮡh) => transport_package.getTransportIfFresh⁔(Ꮡh);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void tryRefreshTransportLocked(this ref atomicTransportHolder h, context.Context ctx) => transport_package.tryRefreshTransportLocked⁔(ref h, ctx);
}
partial class transportᴛauthProxyRoundTripper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref authProxyRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CancelRequest(this ref authProxyRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.CancelRequest⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref authProxyRoundTripper rt) => transport_package.WrappedRoundTripper⁔(ref rt);
}
partial class transportᴛbasicAuthRoundTripper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref basicAuthRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CancelRequest(this ref basicAuthRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.CancelRequest⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref basicAuthRoundTripper rt) => transport_package.WrappedRoundTripper⁔(ref rt);
}
partial class transportᴛbearerAuthRoundTripper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref bearerAuthRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CancelRequest(this ref bearerAuthRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.CancelRequest⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref bearerAuthRoundTripper rt) => transport_package.WrappedRoundTripper⁔(ref rt);
}
partial class transportᴛcachingTokenSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<oauth2.Token>, error) Token(this ж<cachingTokenSource> Ꮡts) => transport_package.Token⁔(Ꮡts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResetTokenOlderThan(this ж<cachingTokenSource> Ꮡts, time.Time t) => transport_package.ResetTokenOlderThan⁔(Ꮡts, t);
}
partial class transportᴛcertificateCacheEntry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool isStale(this ref certificateCacheEntry c) => transport_package.isStale⁔(ref c);
}
partial class transportᴛcontextCanceller {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Response>, error) RoundTrip(this ref contextCanceller b, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref b, Ꮡreq);
}
partial class transportᴛdebuggingRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CancelRequest(this ref debuggingRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.CancelRequest⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Response>, error) RoundTrip(this ref debuggingRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref debuggingRoundTripper rt) => transport_package.WrappedRoundTripper⁔(ref rt);
}
partial class transportᴛdynamicClientCert {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<tls.Certificate>, error) loadClientCert(this ж<dynamicClientCert> Ꮡc) => transport_package.loadClientCert⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void run(this ж<dynamicClientCert> Ꮡc, /*<-*/channel<EmptyStruct> stopCh) => transport_package.run⁔(Ꮡc, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void runWorker(this ж<dynamicClientCert> Ꮡc) => transport_package.runWorker⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool processNextWorkItem(this ж<dynamicClientCert> Ꮡc) => transport_package.processNextWorkItem⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<tls.Certificate>, error) GetClientCertificate(this ж<dynamicClientCert> Ꮡc, ж<tls.CertificateRequestInfo> _) => transport_package.GetClientCertificate⁔(Ꮡc, _);
}
partial class transportᴛfileTokenSource {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<oauth2.Token>, error) Token(this ref fileTokenSource ts) => transport_package.Token⁔(ref ts);
}
partial class transportᴛheadersMap {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this headersMap h) => transport_package.String⁔(h);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any MarshalLog(this headersMap h) => transport_package.MarshalLog⁔(h);
}
partial class transportᴛimpersonatingRoundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Response>, error) RoundTrip(this ref impersonatingRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CancelRequest(this ref impersonatingRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.CancelRequest⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref impersonatingRoundTripper rt) => transport_package.WrappedRoundTripper⁔(ref rt);
}
partial class transportᴛrequestInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void complete(this ref requestInfo r, ж<http.Response> Ꮡresponse, error err) => transport_package.complete⁔(ref r, Ꮡresponse, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string toCurl(this ref requestInfo r) => transport_package.toCurl⁔(ref r);
}
partial class transportᴛtlsCacheKey {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this tlsCacheKey t) => transport_package.String⁔(t);
}
partial class transportᴛtlsTransportCache {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (http.RoundTripper, error) get(this ж<tlsTransportCache> Ꮡc, ж<Config> Ꮡconfig) => transport_package.get⁔(Ꮡc, Ꮡconfig);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (http.RoundTripper, bool) getLocked(this ref tlsTransportCache c, tlsCacheKey key) => transport_package.getLocked⁔(ref c, key);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static nint lenLocked(this ref tlsTransportCache c) => transport_package.lenLocked⁔(ref c);
}
partial class transportᴛtokenSourceTransport {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref tokenSourceTransport tst, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref tst, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CancelRequest(this ref tokenSourceTransport tst, ж<http.Request> Ꮡreq) => transport_package.CancelRequest⁔(ref tst, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref tokenSourceTransport tst) => transport_package.WrappedRoundTripper⁔(ref tst);
}
partial class transportᴛtrackedTransport {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref trackedTransport v, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref v, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref trackedTransport v) => transport_package.WrappedRoundTripper⁔(ref v);
}
partial class transportᴛuserAgentRoundTripper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref userAgentRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.RoundTrip⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void CancelRequest(this ref userAgentRoundTripper rt, ж<http.Request> Ꮡreq) => transport_package.CancelRequest⁔(ref rt, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref userAgentRoundTripper rt) => transport_package.WrappedRoundTripper⁔(ref rt);
}
// </MethodForwarders>
