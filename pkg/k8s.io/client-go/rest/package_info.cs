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
using flowcontrol = go.k8s.io.client_go.util.flowcontrol_package;
using http = go.net.http_package;
using io = go.io_package;
using logr = go.github.com.go_logr.logr_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using time = go.time_package;
using transport = go.k8s.io.client_go.transport_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using url = go.net.url_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.rest_package;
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
[assembly: GoImplement<Config, fmt_package.GoStringer>(Pointer = true)]
[assembly: GoImplement<Config, fmt_package.Stringer>(Pointer = true)]
[assembly: GoImplement<NoBackoff, BackoffManager>(Pointer = true)]
[assembly: GoImplement<NoBackoff, BackoffManagerWithContext>(Pointer = true)]
[assembly: GoImplement<NoWarnings, WarningHandler>(Pointer = true)]
[assembly: GoImplement<NoWarnings, WarningHandler>]
[assembly: GoImplement<NoWarnings, WarningHandlerWithContext>(Pointer = true)]
[assembly: GoImplement<NoWarnings, WarningHandlerWithContext>]
[assembly: GoImplement<RESTClient, Interface>(Pointer = true)]
[assembly: GoImplement<Request, ResponseWrapper>(Pointer = true)]
[assembly: GoImplement<TLSClientConfig, fmt_package.GoStringer>]
[assembly: GoImplement<TLSClientConfig, fmt_package.Stringer>]
[assembly: GoImplement<URLBackoff, BackoffManager>(Pointer = true)]
[assembly: GoImplement<URLBackoff, BackoffManagerWithContext>(Pointer = true)]
[assembly: GoImplement<WarningLogger, WarningHandler>(Pointer = true)]
[assembly: GoImplement<WarningLogger, WarningHandler>]
[assembly: GoImplement<WarningLogger, WarningHandlerWithContext>(Pointer = true)]
[assembly: GoImplement<WarningLogger, WarningHandlerWithContext>]
[assembly: GoImplement<backoffManagerNopContext, BackoffManager>(Pointer = true)]
[assembly: GoImplement<backoffManagerNopContext, BackoffManager>(Promoted = true)]
[assembly: GoImplement<backoffManagerNopContext, BackoffManager>]
[assembly: GoImplement<backoffManagerNopContext, BackoffManagerWithContext>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<clientNegotiatorWithCBORSequenceStreamDecoder, go.k8s.io.apimachinery.pkg.runtime_package.ClientNegotiator>]
[assembly: GoImplement<go.k8s.io.apimachinery.pkg.api.errors_package.ErrorReporter, go.k8s.io.apimachinery.pkg.watch_package.Reporter>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.rest.watch_package.Decoder, go.k8s.io.apimachinery.pkg.watch_package.Decoder>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.PassiveClock>]
[assembly: GoImplement<noopPersister, AuthProviderConfigPersister>(Pointer = true)]
[assembly: GoImplement<sanitizedAuthConfigPersister, AuthProviderConfigPersister>(Promoted = true)]
[assembly: GoImplement<sanitizedAuthConfigPersister, AuthProviderConfigPersister>]
[assembly: GoImplement<sanitizedObject, go.k8s.io.apimachinery.pkg.runtime_package.Object>(Promoted = true)]
[assembly: GoImplement<sanitizedObject, go.k8s.io.apimachinery.pkg.runtime_package.Object>]
[assembly: GoImplement<warningLoggerNopContext, WarningHandlerWithContext>]
[assembly: GoImplement<withRetry, WithRetry>(Pointer = true)]
[assembly: GoImplement<wrapPreviousError, error>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Config))]
[assembly: GoFieldAccess(typeof(RESTClient))]
[assembly: GoFieldAccess(typeof(RetryAfter))]
[assembly: GoFieldAccess(typeof(TLSClientConfig))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Status))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.tools.clientcmd.api_package.ExecConfig))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.transport_package.Config))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.util.flowcontrol_package.Backoff))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Client))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]
[assembly: GoFieldAccess(typeof(newDNSMetricsTrace_dnsMetric))]
[assembly: GoFieldAccess(typeof(requestClientContentConfigProvider))]
[assembly: GoFieldAccess(typeof(sanitizedConfig))]
[assembly: GoFieldAccess(typeof(throttleSettings))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]
[assembly: GoFieldAccess(typeof(warningWriter))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/client.go", "client.cs", "AE3iAaKUgoKUgpQACRSCgoKmgqaCgoKCgqaEpoKEgoKClJSUlKiigpSsgoKUgoKClAAGKIKogqiCqIKogqiCqIKCAAcoopSCgqaCpoKmgqaCqoKqgoKugpQACRqCpoKmgoKmlKik", "", "", "90=scrubCBORContentConfigIfDisabled/1/1/3;156=NewBackOff/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/config.go", "config.cs", "ADxoABzoAYL8gpSC6oKUgqqCqoKClISClIKUgpSClAAVZIK8gqqCAAoYgpSClAAJPKKClIKqgoKmgoKmAAISopSClIKmgoKmgoKCgpSCgpSCuIKClP6CggACEKKClJS03KKCqoKCpoKCpqqigqaCgqaCgoKClIKClIK4goKU/oKCqqKClKiCgpSClKqCgpSCqoSClKiCuoIABxiCmJKCpoKCppSElKYAByCigoKUrKKCgoKmgoKmgqqCgpSCgoKUlKaigoKopAAXMqIAKFKCpAACEoKGpg==", "", "", "256=NewClientNegotiator/1/1/4;338=NewClientNegotiator/1/1/4;391=adjustCommand/1/1/1,Get/1/2/2,adjustVersion/1/1/2,Get/2/2/5,adjustCommit/1/1/5;421=JoinHostPort/1/1/2")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/exec.go", "exec.cs", "ABw+ooKCpoKCgoKUgoKUgrgAChyigoKCgpSm")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/plugin.go", "plugin.cs", "AClmhMqUgoKCgpyCpqKCgoKClIKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/request.go", "request.cs", "AFWkAYKmuIIAG1iigoKUgqaCgpSmgoKstAANHIKoggAHEIKClKaigoKClKailLTaooKssoKUkqqygpSSqKKClIKClIKClIKuooKCpoKqooKCpoKuooKClIKqooKoooKqsoKUgoKClIKCgqaCqKKClIKClIKClIKClIKoooKUgoKUgoKUgoKogoKUrLKClJKElKqigpSCgoKWgoSCgqiUqKKClAACEKKmooKUgoKClIKClJSmooKUgqaygpSCgpSqooKUgq6igpSCAAIUooKUlIKCgpSCtIK0graClIKCgpSCgoKUgoLEpKiCqoKCgpSCloKmgoKUlIKCgrqClIKugoKCgpSCgoKmgoKCgoKCgpiCgpSCpoKCgoKEgoScgoKWmrSElsaEhMaCAAgGooKmlISClJSCgpTEhsakpoIADiAAChqigoSSgpKUgpKCgqamqqKCvKKCqoKmgoKmhoKUlIKCgoCCtpKCpoKCgqbClIKmhJSCgpSUgoKUhpQACAqigoKClIKCppSClAAFGIKCrIKCpqKCgqqCgqauooKmgqaAgraCgqaCgoKCppKClIKChKaUgqaylIKUgoKUlIIABxyCgpSCpqSkgsamgoKUpLi2goKClIIACAqCjMSCkoKClIKSkgADEKSCksaCgqaAgraCgqyAgraCgoKmiIKWgpSogoKClJKClIaCpIKklMKWgoKUpoKmgpSCAAQWooKCpoKClIKUgqSoooKCpoKSgoKCpoKUgqSosoKCgoKUAAMSgoLagoIABxCWgoKClIKCgoKUgoTIpAAKFMyCggALFgAKFoKClKS0toKmAAIQgoCCgoaUAAc0soKCpoKohIKmgoKUgoKClAAJGIKCgpSCgpSqgoKCpgAMIIKsgoSUgqiCgpSWgraqooKsooKsgoSUgpSCuIKCmJaCtqqigq6GgqqCgoKUloK2qIKopqaCgoK4goKCuKqCgoKCuKiCgpQ=", "732-736:1;776-783:1;802-818:2;936-947:1;1014-1019:1;1020-1024:2;1035-1037:1;1066-1078:2;1101-1118:3;1105-1110:3.1;1138-1140:1;1158-1164:1;1297-1299:1", "", "726=Invoke/1/1/4;798=Invoke/1/1/16;852=FromContext/1/1/1,NewDecoder/1/1/2,NewClientErrorReporter/1/1/5;930=Invoke/1/1/11;1100=Invoke/1/1/17;1231=handleWarnings/1/1/4;1249=handleWarnings/1/1/6;1261=handleWarnings/1/1/5", "1066:21", "1035:54,1036:9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/transport.go", "transport.cs", "ACNCooKClIKCyqaqgoKClKyCgoKUroKCgpSoooIAHDqCpoKmgoKCgoKCpoKClICCtoKCgpSUroI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/url_utils.go", "url_utils.cs", "ABs8goKUgoKCgoKUgoKUggADGpSqgpaClqaqpoKCgoKCpoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/urlbackoff.go", "urlbackoff.cs", "ACREAA4kggAIGqiogqaCpoKmgoKUgpIACAiYgqqogoKUqILYhIKigoKouoK6gqaCpqKClIKCAAgI3oKUgqaCpoI=", "", "", "", "86:17")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/warnings.go", "warnings.cs", "AClaAAMWgoKClKiCgoKClIKCgoLugtyCpoLKgqaCgpSmggAOLoKCgpQABRKigqaClIKClJSUgpSUlKKCgqaCgqaCgpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/with_retry.go", "with_retry.cs", "ACJUgqYAFbwBhIKUpsKUhKaEpoKCgqiCgoaUggACEIKCpoKk5qaCgqaKhoKkqIKCgpSsgoKmsqa+gp6ChKaCgqTagoKqgqaOgoK4AAkUgoKqgtikgqaGlJSWgqakyKKCrIKUgpSUgqaCpoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/rest/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABQysoKCgoKUgoKClIKCgpSCgoKUqIKClIKC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.rest_package;
using context = global::go.context_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using http = global::go.net.http_package;
using io = global::go.io_package;
using logr = global::go.github.com.go_logr.logr_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using time = global::go.time_package;
using transport = global::go.k8s.io.client_go.transport_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using url = global::go.net.url_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("rest", ImportPath = "k8s.io/client-go/rest")]
public static partial class rest_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct backoffManagerNopContext {}
    internal partial struct clientNegotiatorWithCBORSequenceStreamDecoder {}
    [GoBoxViews] [GoLocalName("dnsMetric")] internal partial struct newDNSMetricsTrace_dnsMetric {}
    internal partial struct noopPersister {}
    internal partial struct requestClientContentConfigProvider {}
    internal partial struct sanitizedAuthConfigPersister {}
    internal partial struct sanitizedConfig {}
    internal partial struct sanitizedObject {}
    internal partial struct sanitizedTLSClientConfig {}
    [GoBoxViews] internal partial struct throttleSettings {}
    internal partial struct throttledLogger {}
    internal partial struct warningLoggerNopContext {}
    internal partial struct withRetry {}
    internal partial struct wrapPreviousError {}
    public partial interface AuthProvider {}
    public partial interface AuthProviderConfigPersister {}
    public partial interface BackoffManager {}
    public partial interface BackoffManagerWithContext {}
    public partial interface HTTPClient {}
    public partial interface Interface {}
    public partial interface ResponseWrapper {}
    public partial interface WarningHandler {}
    public partial interface WarningHandlerWithContext {}
    public partial interface WithRetry {}
    public partial struct ClientContentConfig {}
    public partial struct Config {}
    public partial struct ContentConfig {}
    public partial struct ImpersonationConfig {}
    public partial struct NoBackoff {}
    public partial struct NoWarnings {}
    [GoBoxViews] public partial struct RESTClient {}
    public partial struct Request {}
    public partial struct RequestConstructionError {}
    public partial struct Result {}
    public partial struct RetryAfter {}
    [GoBoxViews] public partial struct TLSClientConfig {}
    public partial struct URLBackoff {}
    public partial struct WarningLogger {}
    public partial struct WarningWriterOptions {}
    public partial struct warningWriter {}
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
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸhex() => builtin.initPackage(typeof(encoding.hex_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmunnerzꓸgoautoneg() => builtin.initPackage(typeof(github.com.munnerz.goautoneg_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸhttp2() => builtin.initPackage(typeof(golang.org.x.net.http2_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸcbor() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializerꓸstreaming() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer.streaming_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸfeatures() => builtin.initPackage(typeof(global::go.k8s.io.client_go.features_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸapisꓸclientauthentication() => builtin.initPackage(typeof(global::go.k8s.io.client_go.pkg.apis.clientauthentication_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpkgꓸversion() => builtin.initPackage(typeof(global::go.k8s.io.client_go.pkg.version_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸpluginꓸpkgꓸclientꓸauthꓸexec() => builtin.initPackage(typeof(global::go.k8s.io.client_go.plugin.pkg.client.auth.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrestꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸclientcmdꓸapi() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.clientcmd.api_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸmetrics() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.metrics_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransport() => builtin.initPackage(typeof(global::go.k8s.io.client_go.transport_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸcert() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.cert_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸflowcontrol() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.flowcontrol_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(global::go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸmime() => builtin.initPackage(typeof(mime_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(global::go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttptrace() => builtin.initPackage(typeof(global::go.net.http.httptrace_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(global::go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(global::go.path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(global::go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(rest_package.Config)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛConfig;
[GoMethodHost(typeof(rest_package.IsRetryableErrorFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛIsRetryableErrorFunc;
[GoMethodHost(typeof(rest_package.NoBackoff)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛNoBackoff;
[GoMethodHost(typeof(rest_package.NoWarnings)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛNoWarnings;
[GoMethodHost(typeof(rest_package.RESTClient)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛRESTClient;
[GoMethodHost(typeof(rest_package.Request)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛRequest;
[GoMethodHost(typeof(rest_package.RequestConstructionError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛRequestConstructionError;
[GoMethodHost(typeof(rest_package.Result)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛResult;
[GoMethodHost(typeof(rest_package.TLSClientConfig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛTLSClientConfig;
[GoMethodHost(typeof(rest_package.URLBackoff)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛURLBackoff;
[GoMethodHost(typeof(rest_package.WarningLogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛWarningLogger;
[GoMethodHost(typeof(rest_package.backoffManagerNopContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛbackoffManagerNopContext;
[GoMethodHost(typeof(rest_package.clientNegotiatorWithCBORSequenceStreamDecoder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛclientNegotiatorWithCBORSequenceStreamDecoder;
[GoMethodHost(typeof(rest_package.noopPersister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛnoopPersister;
[GoMethodHost(typeof(rest_package.requestClientContentConfigProvider)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛrequestClientContentConfigProvider;
[GoMethodHost(typeof(rest_package.sanitizedAuthConfigPersister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛsanitizedAuthConfigPersister;
[GoMethodHost(typeof(rest_package.sanitizedObject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛsanitizedObject;
[GoMethodHost(typeof(rest_package.throttledLogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛthrottledLogger;
[GoMethodHost(typeof(rest_package.warningLoggerNopContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛwarningLoggerNopContext;
[GoMethodHost(typeof(rest_package.warningWriter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛwarningWriter;
[GoMethodHost(typeof(rest_package.withRetry)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛwithRetry;
[GoMethodHost(typeof(rest_package.wrapPreviousError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class restᴛwrapPreviousError;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class restᴛConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this ж<Config> Ꮡc) => rest_package.GoString⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Config> Ꮡc) => rest_package.String⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<transport.Config>, error) TransportConfig(this ж<Config> Ꮡc) => rest_package.TransportConfig⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Wrap(this ref Config c, transport.WrapperFunc fn) => rest_package.Wrap⁔(ref c, fn);
}
partial class restᴛIsRetryableErrorFunc {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool IsErrorRetryable(this IsRetryableErrorFunc r, ж<http.Request> Ꮡrequest, error err) => rest_package.IsErrorRetryable⁔(r, Ꮡrequest, err);
}
partial class restᴛNoBackoff {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UpdateBackoff(this ref NoBackoff n, ж<url.URL> ᏑactualURL, error err, nint responseCode) => rest_package.UpdateBackoff⁔(ref n, ᏑactualURL, err, responseCode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UpdateBackoffWithContext(this ref NoBackoff n, context.Context ctx, ж<url.URL> ᏑactualURL, error err, nint responseCode) => rest_package.UpdateBackoffWithContext⁔(ref n, ctx, ᏑactualURL, err, responseCode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration CalculateBackoff(this ref NoBackoff n, ж<url.URL> ᏑactualURL) => rest_package.CalculateBackoff⁔(ref n, ᏑactualURL);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration CalculateBackoffWithContext(this ref NoBackoff n, context.Context ctx, ж<url.URL> ᏑactualURL) => rest_package.CalculateBackoffWithContext⁔(ref n, ctx, ᏑactualURL);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Sleep(this ref NoBackoff n, time.Duration d) => rest_package.Sleep⁔(ref n, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SleepWithContext(this ref NoBackoff n, context.Context ctx, time.Duration d) => rest_package.SleepWithContext⁔(ref n, ctx, d);
}
partial class restᴛNoWarnings {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void HandleWarningHeader(this NoWarnings _, nint code, @string agent, @string message) => rest_package.HandleWarningHeader⁔(_, code, agent, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void HandleWarningHeaderWithContext(this NoWarnings _, context.Context ctx, nint code, @string agent, @string message) => rest_package.HandleWarningHeaderWithContext⁔(_, ctx, code, agent, message);
}
partial class restᴛRESTClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static flowcontrol.RateLimiter GetRateLimiter(this ж<RESTClient> Ꮡc) => rest_package.GetRateLimiter⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Verb(this ж<RESTClient> Ꮡc, @string verb) => rest_package.Verb⁔(Ꮡc, verb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Post(this ж<RESTClient> Ꮡc) => rest_package.Post⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Put(this ж<RESTClient> Ꮡc) => rest_package.Put⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Patch(this ж<RESTClient> Ꮡc, types.PatchType pt) => rest_package.Patch⁔(Ꮡc, pt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Get(this ж<RESTClient> Ꮡc) => rest_package.Get⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Delete(this ж<RESTClient> Ꮡc) => rest_package.Delete⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static schema.GroupVersion APIVersion(this ж<RESTClient> Ꮡc) => rest_package.APIVersion⁔(Ꮡc);
}
partial class restᴛRequest {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> UseProtobufAsDefaultIfPreferred(this ж<Request> Ꮡr, bool prefersProtobuf) => rest_package.UseProtobufAsDefaultIfPreferred⁔(Ꮡr, prefersProtobuf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> UseProtobufAsDefault(this ж<Request> Ꮡr) => rest_package.UseProtobufAsDefault⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setAcceptHeader(this ж<Request> Ꮡr) => rest_package.setAcceptHeader⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Verb(this ж<Request> Ꮡr, @string verb) => rest_package.Verb⁔(Ꮡr, verb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Prefix(this ж<Request> Ꮡr, params ꓸꓸꓸstring segmentsʗp) => rest_package.Prefix⁔(Ꮡr, segmentsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Suffix(this ж<Request> Ꮡr, params ꓸꓸꓸstring segmentsʗp) => rest_package.Suffix⁔(Ꮡr, segmentsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Resource(this ж<Request> Ꮡr, @string resource) => rest_package.Resource⁔(Ꮡr, resource);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> BackOff(this ж<Request> Ꮡr, BackoffManager manager) => rest_package.BackOff⁔(Ꮡr, manager);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> BackOffWithContext(this ж<Request> Ꮡr, BackoffManagerWithContext manager) => rest_package.BackOffWithContext⁔(Ꮡr, manager);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> WarningHandler(this ж<Request> Ꮡr, WarningHandler handler) => rest_package.WarningHandler⁔(Ꮡr, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> WarningHandlerWithContext(this ж<Request> Ꮡr, WarningHandlerWithContext handler) => rest_package.WarningHandlerWithContext⁔(Ꮡr, handler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Throttle(this ж<Request> Ꮡr, flowcontrol.RateLimiter limiter) => rest_package.Throttle⁔(Ꮡr, limiter);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> SubResource(this ж<Request> Ꮡr, params ꓸꓸꓸstring subresourcesʗp) => rest_package.SubResource⁔(Ꮡr, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Name(this ж<Request> Ꮡr, @string resourceName) => rest_package.Name⁔(Ꮡr, resourceName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Namespace(this ж<Request> Ꮡr, @string @namespace) => rest_package.Namespace⁔(Ꮡr, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> NamespaceIfScoped(this ж<Request> Ꮡr, @string @namespace, bool @scoped) => rest_package.NamespaceIfScoped⁔(Ꮡr, @namespace, @scoped);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> AbsPath(this ж<Request> Ꮡr, params ꓸꓸꓸstring segmentsʗp) => rest_package.AbsPath⁔(Ꮡr, segmentsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> RequestURI(this ж<Request> Ꮡr, @string uri) => rest_package.RequestURI⁔(Ꮡr, uri);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Param(this ж<Request> Ꮡr, @string paramName, @string s) => rest_package.Param⁔(Ꮡr, paramName, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> VersionedParams(this ж<Request> Ꮡr, runtime.Object obj, runtime.ParameterCodec codec) => rest_package.VersionedParams⁔(Ꮡr, obj, codec);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> SpecificallyVersionedParams(this ж<Request> Ꮡr, runtime.Object obj, runtime.ParameterCodec codec, schema.GroupVersion version) => rest_package.SpecificallyVersionedParams⁔(Ꮡr, obj, codec, version);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<Request> setParam(this ж<Request> Ꮡr, @string paramName, @string value) => rest_package.setParam⁔(Ꮡr, paramName, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> SetHeader(this ж<Request> Ꮡr, @string key, params ꓸꓸꓸstring valuesʗp) => rest_package.SetHeader⁔(Ꮡr, key, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Timeout(this ж<Request> Ꮡr, time.Duration d) => rest_package.Timeout⁔(Ꮡr, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> MaxRetries(this ж<Request> Ꮡr, nint maxRetries) => rest_package.MaxRetries⁔(Ꮡr, maxRetries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Request> Body(this ж<Request> Ꮡr, any obj) => rest_package.Body⁔(Ꮡr, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Error(this ref Request r) => rest_package.Error⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<url.URL> URL(this ref Request r) => rest_package.URL⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static url.URL finalURLTemplate(this Request r) => rest_package.finalURLTemplate⁔(r);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error tryThrottleWithInfo(this ж<Request> Ꮡr, context.Context ctx, @string retryInfo) => rest_package.tryThrottleWithInfo⁔(Ꮡr, ctx, retryInfo);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error tryThrottle(this ж<Request> Ꮡr, context.Context ctx) => rest_package.tryThrottle⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (watch.Interface, error) Watch(this ж<Request> Ꮡr, context.Context ctx) => rest_package.Watch⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (watch.Interface, error) newStreamWatcher(this ref Request r, context.Context ctx, ж<http.Response> Ꮡresp) => rest_package.newStreamWatcher⁔(ref r, ctx, Ꮡresp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (io.ReadCloser, error) Stream(this ж<Request> Ꮡr, context.Context ctx) => rest_package.Stream⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error requestPreflightCheck(this ref Request r) => rest_package.requestPreflightCheck⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<http.Request>, error) newHTTPRequest(this ref Request r, context.Context ctx) => rest_package.newHTTPRequest⁔(ref r, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error request(this ж<Request> Ꮡr, context.Context ctx, Action<ж<http.Request>, ж<http.Response>> fn) => rest_package.request⁔(Ꮡr, ctx, fn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static Result Do(this ж<Request> Ꮡr, context.Context ctx) => rest_package.Do⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (slice<byte>, error) DoRaw(this ж<Request> Ꮡr, context.Context ctx) => rest_package.DoRaw⁔(Ꮡr, ctx);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static Result transformResponse(this ref Request r, context.Context ctx, ж<http.Response> Ꮡresp, ж<http.Request> Ꮡreq) => rest_package.transformResponse⁔(ref r, ctx, Ꮡresp, Ꮡreq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error transformUnstructuredResponseError(this ref Request r, ж<http.Response> Ꮡresp, ж<http.Request> Ꮡreq, slice<byte> body) => rest_package.transformUnstructuredResponseError⁔(ref r, Ꮡresp, Ꮡreq, body);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error newUnstructuredResponseError(this ref Request r, slice<byte> body, bool isTextResponse, nint statusCode, @string method, nint retryAfter) => rest_package.newUnstructuredResponseError⁔(ref r, body, isTextResponse, statusCode, method, retryAfter);
}
partial class restᴛRequestConstructionError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref RequestConstructionError r) => rest_package.Error⁔(ref r);
}
partial class restᴛResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Raw(this Result r) => rest_package.Raw⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (runtime.Object, error) Get(this Result r) => rest_package.Get⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Result StatusCode(this Result r, ж<nint> ᏑstatusCode) => rest_package.StatusCode⁔(r, ᏑstatusCode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Result ContentType(this Result r, ж<@string> ᏑcontentType) => rest_package.ContentType⁔(r, ᏑcontentType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Into(this Result r, runtime.Object obj) => rest_package.Into⁔(r, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Result WasCreated(this Result r, ж<bool> ᏑwasCreated) => rest_package.WasCreated⁔(r, ᏑwasCreated);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Error(this Result r) => rest_package.Error⁔(r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<global::go.k8s.io.apimachinery.pkg.util.net_package.WarningHeader> Warnings(this Result r) => rest_package.Warnings⁔(r);
}
partial class restᴛTLSClientConfig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GoString(this TLSClientConfig c) => rest_package.GoString⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this TLSClientConfig c) => rest_package.String⁔(c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void DeepCopyInto(this ж<TLSClientConfig> Ꮡin, ж<TLSClientConfig> Ꮡout) => rest_package.DeepCopyInto⁔(Ꮡin, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TLSClientConfig> DeepCopy(this ж<TLSClientConfig> Ꮡin) => rest_package.DeepCopy⁔(Ꮡin);
}
partial class restᴛURLBackoff {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Disable(this ref URLBackoff b) => rest_package.Disable⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string baseUrlKey(this ref URLBackoff b, ж<url.URL> Ꮡrawurl) => rest_package.baseUrlKey⁔(ref b, Ꮡrawurl);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void UpdateBackoff(this ref URLBackoff b, ж<url.URL> ᏑactualURL, error err, nint responseCode) => rest_package.UpdateBackoff⁔(ref b, ᏑactualURL, err, responseCode);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void UpdateBackoffWithContext(this ref URLBackoff b, context.Context ctx, ж<url.URL> ᏑactualURL, error err, nint responseCode) => rest_package.UpdateBackoffWithContext⁔(ref b, ctx, ᏑactualURL, err, responseCode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration CalculateBackoff(this ref URLBackoff b, ж<url.URL> ᏑactualURL) => rest_package.CalculateBackoff⁔(ref b, ᏑactualURL);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static time.Duration CalculateBackoffWithContext(this ref URLBackoff b, context.Context _, ж<url.URL> ᏑactualURL) => rest_package.CalculateBackoffWithContext⁔(ref b, _, ᏑactualURL);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Sleep(this ref URLBackoff b, time.Duration d) => rest_package.Sleep⁔(ref b, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SleepWithContext(this ж<URLBackoff> Ꮡb, context.Context ctx, time.Duration d) => rest_package.SleepWithContext⁔(Ꮡb, ctx, d);
}
partial class restᴛWarningLogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void HandleWarningHeader(this WarningLogger w, nint code, @string agent, @string message) => rest_package.HandleWarningHeader⁔(w, code, agent, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void HandleWarningHeaderWithContext(this WarningLogger _, context.Context ctx, nint code, @string agent, @string message) => rest_package.HandleWarningHeaderWithContext⁔(_, ctx, code, agent, message);
}
partial class restᴛbackoffManagerNopContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UpdateBackoffWithContext(this ref backoffManagerNopContext b, context.Context ctx, ж<url.URL> ᏑactualURL, error err, nint responseCode) => rest_package.UpdateBackoffWithContext⁔(ref b, ctx, ᏑactualURL, err, responseCode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration CalculateBackoffWithContext(this ref backoffManagerNopContext b, context.Context ctx, ж<url.URL> ᏑactualURL) => rest_package.CalculateBackoffWithContext⁔(ref b, ctx, ᏑactualURL);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void SleepWithContext(this ref backoffManagerNopContext b, context.Context ctx, time.Duration d) => rest_package.SleepWithContext⁔(ref b, ctx, d);
}
partial class restᴛclientNegotiatorWithCBORSequenceStreamDecoder {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Encoder, error) Encoder(this clientNegotiatorWithCBORSequenceStreamDecoder n, @string contentType, map<@string, @string> @params) => rest_package.Encoder⁔(n, contentType, @params);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (runtime.Decoder, error) Decoder(this clientNegotiatorWithCBORSequenceStreamDecoder n, @string contentType, map<@string, @string> @params) => rest_package.Decoder⁔(n, contentType, @params);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (runtime.Decoder, runtime.Serializer, runtime.Framer, error) StreamDecoder(this clientNegotiatorWithCBORSequenceStreamDecoder n, @string contentType, map<@string, @string> @params) => rest_package.StreamDecoder⁔(n, contentType, @params);
}
partial class restᴛnoopPersister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Persist(this ref noopPersister n, map<@string, @string> _) => rest_package.Persist⁔(ref n, _);
}
partial class restᴛrequestClientContentConfigProvider {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ClientContentConfig, bool) GetClientContentConfig(this ж<requestClientContentConfigProvider> Ꮡp) => rest_package.GetClientContentConfig⁔(Ꮡp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void UnsupportedMediaType(this ж<requestClientContentConfigProvider> Ꮡp, @string requestContentType) => rest_package.UnsupportedMediaType⁔(Ꮡp, requestContentType);
}
partial class restᴛsanitizedAuthConfigPersister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GoString(this sanitizedAuthConfigPersister _) => rest_package.GoString⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this sanitizedAuthConfigPersister _) => rest_package.String⁔(_);
}
partial class restᴛsanitizedObject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string GoString(this sanitizedObject _) => rest_package.GoString⁔(_);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this sanitizedObject _) => rest_package.String⁔(_);
}
partial class restᴛthrottledLogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, bool) attemptToLog(this ж<throttledLogger> Ꮡb, logr.Logger logger) => rest_package.attemptToLog⁔(Ꮡb, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void info(this ж<throttledLogger> Ꮡb, logr.Logger logger, @string message, params ꓸꓸꓸany kvʗp) => rest_package.info⁔(Ꮡb, logger, message, kvʗp);
}
partial class restᴛwarningLoggerNopContext {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void HandleWarningHeaderWithContext(this warningLoggerNopContext w, context.Context _, nint code, @string agent, @string message) => rest_package.HandleWarningHeaderWithContext⁔(w, _, code, agent, message);
}
partial class restᴛwarningWriter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void HandleWarningHeader(this ж<warningWriter> Ꮡw, nint code, @string agent, @string message) => rest_package.HandleWarningHeader⁔(Ꮡw, code, agent, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint WarningCount(this ж<warningWriter> Ꮡw) => rest_package.WarningCount⁔(Ꮡw);
}
partial class restᴛwithRetry {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void trackPreviousError(this ref withRetry r, error err) => rest_package.trackPreviousError⁔(ref r, err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsNextRetry(this ж<withRetry> Ꮡr, context.Context ctx, ж<Request> ᏑrestReq, ж<http.Request> ᏑhttpReq, ж<http.Response> Ꮡresp, error err, IsRetryableErrorFunc f) => rest_package.IsNextRetry⁔(Ꮡr, ctx, ᏑrestReq, ᏑhttpReq, Ꮡresp, err, f);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Before(this ref withRetry r, context.Context ctx, ж<Request> Ꮡrequest) => rest_package.Before⁔(ref r, ctx, Ꮡrequest);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void After(this ref withRetry r, context.Context ctx, ж<Request> Ꮡrequest, ж<http.Response> Ꮡresp, error err) => rest_package.After⁔(ref r, ctx, Ꮡrequest, Ꮡresp, err);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error WrapPreviousError(this ref withRetry r, error currentErr) => rest_package.WrapPreviousError⁔(ref r, currentErr);
}
partial class restᴛwrapPreviousError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Unwrap(this ref wrapPreviousError w) => rest_package.Unwrap⁔(ref w);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static @string Error(this ref wrapPreviousError w) => rest_package.Error⁔(ref w);
}
// </MethodForwarders>
