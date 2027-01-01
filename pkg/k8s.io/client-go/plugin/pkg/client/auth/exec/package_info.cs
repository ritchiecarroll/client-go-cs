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
using exec = go.os.exec_package;
using http = go.net.http_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
using transport = go.k8s.io.client_go.transport_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.plugin.pkg.client.auth.exec_package;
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
[assembly: GoImplement<bytes_package.Buffer, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.Clock>]
[assembly: GoImplement<os_package.File, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<roundTripper, go.k8s.io.apimachinery.pkg.util.net_package.RoundTripperWrapper>(Pointer = true)]
[assembly: GoImplement<roundTripper, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<strings_package.Builder, io_package.Writer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Authenticator))]
[assembly: GoFieldAccess(typeof(certificateExpirationTracker))]
[assembly: GoFieldAccess(typeof(credentials))]
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Certificate))]
[assembly: GoFieldAccess(typeof(go.crypto.x509_package.Certificate))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersionKind))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.pkg.apis.clientauthentication_package.ExecCredential))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.pkg.apis.clientauthentication_package.ExecCredentialStatus))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.transport_package.DialHolder))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.os.exec_package.Cmd))]
[assembly: GoFieldAccess(typeof(go.os.exec_package.ExitError))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/plugin/pkg/client/auth/exec/exec.go", "exec.cs", "AE+AAYKUgqyEzIL2gr4ABxCigoKCqqKCgoKClIIACyKigpSCgqqCgqqCgpSWgoKmooKCppKCpoK6gqaCgoK4ABk4gqqClKaCgqS0tIKUgoKElJS0pgAfbr6CppiClJSCgqqClKam7oKmpoKmgoKUgqaCgpSCgqamgoKUpoKCgpSmooKUgqaCpqqigpiEpqqigoKmyoKmgoKClJSCgoKCgoKmgoKCpoKCgqaCgpSCuIKUgpSCpoKUpqaCkoIAAhKCgpSmgoaEgqSmgoKUgq6ilIKUgoKCuKaC7gAEEKKkpKSkzKiCpoKChIKWhIK4gqiCqJaCptyCgoKChJSCgoKUgsqCpoKUpKTsiIKmgqaCgqaCgoK4", "215-215:1;324-326:1;555-560:1", "", "88=String/1/2/1,String/2/2/2;203=Clean/1/1/3;537=ExitCode/1/1/3")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/plugin/pkg/client/auth/exec/metrics.go", "metrics.cs", "ADCGAaa8ooKClIKCgpSCpoKUlNqCgoKClLbGtoLYgoKCpg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.plugin.pkg.client.auth;

using static global::go.k8s.io.client_go.plugin.pkg.client.auth.exec_package;
using exec = global::go.os.exec_package;
using http = global::go.net.http_package;
using time = global::go.time_package;
using tls = global::go.crypto.tls_package;
using transport = global::go.k8s.io.client_go.transport_package;

[GoPackage("exec", ImportPath = "k8s.io/client-go/plugin/pkg/client/auth/exec")]
public static partial class exec_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct cache {}
    internal partial struct cacheKey_key {}
    [GoBoxViews] internal partial struct certificateExpirationTracker {}
    internal partial struct credentials {}
    internal partial struct roundTripper {}
    internal partial struct sometimes {}
    public partial struct Authenticator {}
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
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸx509() => builtin.initPackage(typeof(crypto.x509_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸterm() => builtin.initPackage(typeof(golang.org.x.term_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸioꓸfs() => builtin.initPackage(typeof(global::go.io.fs_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthentication() => builtin.initPackage(typeof(global::go.k8s.io.client_go.pkg.apis.clientauthentication_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthenticationꓸinstall() => builtin.initPackage(typeof(global::go.k8s.io.client_go.pkg.apis.clientauthentication.install_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthenticationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.pkg.apis.clientauthentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthenticationꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.pkg.apis.clientauthentication.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.clientcmd.api_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸmetrics() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.metrics_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransport() => builtin.initPackage(typeof(global::go.k8s.io.client_go.transport_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸconnrotation() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.connrotation_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(global::go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸdump() => builtin.initPackage(typeof(global::go.k8s.io.utils.dump_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(global::go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸosꓸexec() => builtin.initPackage(typeof(global::go.os.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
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
[GoMethodHost(typeof(exec_package.Authenticator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class execᴛAuthenticator;
[GoMethodHost(typeof(exec_package.cache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class execᴛcache;
[GoMethodHost(typeof(exec_package.certificateExpirationTracker)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class execᴛcertificateExpirationTracker;
[GoMethodHost(typeof(exec_package.roundTripper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class execᴛroundTripper;
[GoMethodHost(typeof(exec_package.sometimes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class execᴛsometimes;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class execᴛAuthenticator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error UpdateTransportConfig(this ж<Authenticator> Ꮡa, ж<transport.Config> Ꮡc) => exec_package.UpdateTransportConfig⁔(Ꮡa, Ꮡc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool credsExpired(this ref Authenticator a) => exec_package.credsExpired⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<tls.Certificate>, error) cert(this ж<Authenticator> Ꮡa) => exec_package.cert⁔(Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<credentials>, error) getCreds(this ж<Authenticator> Ꮡa) => exec_package.getCreds⁔(Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error maybeRefreshCreds(this ж<Authenticator> Ꮡa, ж<credentials> Ꮡcreds) => exec_package.maybeRefreshCreds⁔(Ꮡa, Ꮡcreds);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error refreshCredsLocked(this ж<Authenticator> Ꮡa) => exec_package.refreshCredsLocked⁔(Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error wrapCmdRunErrorLocked(this ж<Authenticator> Ꮡa, error err) => exec_package.wrapCmdRunErrorLocked⁔(Ꮡa, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error updateCommandAndCheckAllowlistLocked(this ref Authenticator a, ж<exec.Cmd> Ꮡcmd) => exec_package.updateCommandAndCheckAllowlistLocked⁔(ref a, Ꮡcmd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error checkAllowlistLocked(this ref Authenticator a, ж<exec.Cmd> Ꮡcmd) => exec_package.checkAllowlistLocked⁔(ref a, Ꮡcmd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void resolveAllowListEntriesLocked(this ref Authenticator a, @string commandHint) => exec_package.resolveAllowListEntriesLocked⁔(ref a, commandHint);
}
partial class execᴛcache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Authenticator>, bool) get(this ж<cache> Ꮡc, @string s) => exec_package.get⁔(Ꮡc, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Authenticator> put(this ж<cache> Ꮡc, @string s, ж<Authenticator> Ꮡa) => exec_package.put⁔(Ꮡc, s, Ꮡa);
}
partial class execᴛcertificateExpirationTracker {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void set(this ж<certificateExpirationTracker> Ꮡc, ж<Authenticator> Ꮡa, time.Time t) => exec_package.set⁔(Ꮡc, Ꮡa, t);
}
partial class execᴛroundTripper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.RoundTripper WrappedRoundTripper(this ref roundTripper r) => exec_package.WrappedRoundTripper⁔(ref r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<http.Response>, error) RoundTrip(this ref roundTripper r, ж<http.Request> Ꮡreq) => exec_package.RoundTrip⁔(ref r, Ꮡreq);
}
partial class execᴛsometimes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Do(this ж<sometimes> Ꮡs, Action f) => exec_package.Do⁔(Ꮡs, f);
}
// </MethodForwarders>
