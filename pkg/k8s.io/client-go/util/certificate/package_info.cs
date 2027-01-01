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
global using cryptoꓸPrivateKey = object;
global using klogꓸLogger = go.github.com.go_logr.logr_package.Logger;
using clientset = go.k8s.io.client_go.kubernetes_package;
using context = go.context_package;
using logr = go.github.com.go_logr.logr_package;
using time = go.time_package;
using tls = go.crypto.tls_package;
using x509 = go.crypto.x509_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.util.certificate_package;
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
[assembly: GoImplement<NoCertKeyError, error>(Pointer = true)]
[assembly: GoImplement<fileStore, FileStore>(Pointer = true)]
[assembly: GoImplement<go.crypto.ecdsa_package.PrivateKey, crypto_package.Signer>(Pointer = true)]
[assembly: GoImplement<manager, Manager>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.crypto.ecdsa_package.PrivateKey))]
[assembly: GoFieldAccess(typeof(go.crypto.elliptic_package.CurveParams))]
[assembly: GoFieldAccess(typeof(go.crypto.rsa_package.PrivateKey))]
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Certificate))]
[assembly: GoFieldAccess(typeof(go.crypto.x509_package.Certificate))]
[assembly: GoFieldAccess(typeof(go.crypto.x509_package.CertificateRequest))]
[assembly: GoFieldAccess(typeof(manager))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/certificate/certificate_manager.go", "certificate_manager.cs", "ADloAAQcAAMUgpSkxgAEHAADFIKUpAAzsAIAGVSkgoKmgpSClIKClJQADR6CgpSCgpS02oKClJTKgpSWkoKGkoKmlK6igoKCgpSqooKCqIKogtqiiIKClJSClIKigoCClIKk6IKElNqCptyAgoKklIKSgoKUgqSUhoSUAAoMgpKCgpSUjIKEgqaCuIKmkoKUgqaCgpSClJSCpqaigoKCrKIAAhKigpSCgoKClKiCgoKClKaCgpSGgoKCgpSmgpaYgoKCgpSmgoKCgpSmgtYACRSCgqaCgoKmgoKCgoKmgoKUgoKUgoKCpoKCgoKCuKaigoLspIKCpoKUgqaCgqSCAAIWnLKCgoKCgq6igoKWuLi0ppSCttKCgpaCgpSClIKClIKClIKClKaigoKmooKCgoKUgoKCpqqCmJSAguiAgtg=", "311-311:1;324-324:2;378-381:3;437-473:1;476-479:2;482-498:3;500-503:4", "", "715=Params/1/1/1", "309:29,478:17")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/util/certificate/certificate_store.go", "certificate_store.cs", "ADySAYysAAAQAAcQgpSogrqEkoCCgoK6koCCgpSCgriAgqT2gpKCgoKCpoKClIKClIKCpoKCgoKUgoKUgoKm3qaGkoKUgoKUgqaigpSClJSCgpSmgoKUgqaCgpSWgqaCgqaClKyGkoKAgoKUgpS6koCCgpSClILMgoKCqoKCqIKogoKmgpSmgqaCkoKUgoKUgqiCgoKClA==", "", "", "160=Sprintf/1/1/1", "199:17")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.util;

using static global::go.k8s.io.client_go.util.certificate_package;
using clientset = global::go.k8s.io.client_go.kubernetes_package;
using context = global::go.context_package;
using logr = global::go.github.com.go_logr.logr_package;
using time = global::go.time_package;
using tls = global::go.crypto.tls_package;
using x509 = global::go.crypto.x509_package;

[GoPackage("certificate", ImportPath = "k8s.io/client-go/util/certificate")]
public static partial class certificate_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct fileStore {}
    [GoBoxViews] internal partial struct manager {}
    public partial interface Counter {}
    public partial interface FileStore {}
    public partial interface Gauge {}
    public partial interface Histogram {}
    public partial interface Manager {}
    public partial interface Store {}
    public partial struct Config {}
    public partial struct NoCertKeyError {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcrypto() => builtin.initPackage(typeof(crypto_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸecdsa() => builtin.initPackage(typeof(global::go.crypto.ecdsa_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸelliptic() => builtin.initPackage(typeof(global::go.crypto.elliptic_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸrand() => builtin.initPackage(typeof(global::go.crypto.rand_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸrsa() => builtin.initPackage(typeof(global::go.crypto.rsa_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(global::go.crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸx509() => builtin.initPackage(typeof(global::go.crypto.x509_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸpem() => builtin.initPackage(typeof(encoding.pem_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸcert() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.cert_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸcertificateꓸcsr() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.certificate.csr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸkeyutil() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.keyutil_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpathꓸfilepath() => builtin.initPackage(typeof(path.filepath_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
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
[GoMethodHost(typeof(certificate_package.NoCertKeyError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class certificateᴛNoCertKeyError;
[GoMethodHost(typeof(certificate_package.fileStore)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class certificateᴛfileStore;
[GoMethodHost(typeof(certificate_package.manager)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class certificateᴛmanager;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class certificateᴛNoCertKeyError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref NoCertKeyError e) => certificate_package.Error⁔(ref e);
}
partial class certificateᴛfileStore {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string CurrentPath(this ref fileStore s) => certificate_package.CurrentPath⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error recover(this ref fileStore s) => certificate_package.recover⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<tls.Certificate>, error) Current(this ref fileStore s) => certificate_package.Current⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<tls.Certificate>, error) Update(this ж<fileStore> Ꮡs, slice<byte> certData, slice<byte> keyData) => certificate_package.Update⁔(Ꮡs, certData, keyData);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error updateSymlink(this ref fileStore s, @string filename) => certificate_package.updateSymlink⁔(ref s, filename);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string filename(this ref fileStore s, @string qualifier) => certificate_package.filename⁔(ref s, qualifier);
}
partial class certificateᴛmanager {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tls.Certificate> Current(this ж<manager> Ꮡm) => certificate_package.Current⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ServerHealthy(this ж<manager> Ꮡm) => certificate_package.ServerHealthy⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Stop(this ref manager m) => certificate_package.Stop⁔(ref m);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Start(this ж<manager> Ꮡm) => certificate_package.Start⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void run(this ж<manager> Ꮡm) => certificate_package.run⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (clientset.Interface, error) getClientset(this ж<manager> Ꮡm) => certificate_package.getClientset⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool, error) RotateCerts(this ж<manager> Ꮡm) => certificate_package.RotateCerts⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool, error) rotateCerts(this ж<manager> Ꮡm, context.Context ctx) => certificate_package.rotateCerts⁔(Ꮡm, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool certSatisfiesTemplateLocked(this ref manager m, logr.Logger logger) => certificate_package.certSatisfiesTemplateLocked⁔(ref m, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool certSatisfiesTemplate(this ж<manager> Ꮡm, logr.Logger logger) => certificate_package.certSatisfiesTemplate⁔(Ꮡm, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Time nextRotationDeadline(this ж<manager> Ꮡm, logr.Logger logger) => certificate_package.nextRotationDeadline⁔(Ꮡm, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<tls.Certificate> updateCached(this ж<manager> Ꮡm, ж<tls.Certificate> Ꮡcert) => certificate_package.updateCached⁔(Ꮡm, Ꮡcert);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error updateServerError(this ж<manager> Ꮡm, error err) => certificate_package.updateServerError⁔(Ꮡm, err);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<x509.CertificateRequest> template, slice<byte> csrPEM, slice<byte> keyPEM, any key, error err) generateCSR(this ref manager m) => certificate_package.generateCSR⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (context.CancelFunc, ж<x509.CertificateRequest>) getLastRequest(this ж<manager> Ꮡm) => certificate_package.getLastRequest⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setLastRequest(this ж<manager> Ꮡm, context.CancelFunc cancel, ж<x509.CertificateRequest> Ꮡr) => certificate_package.setLastRequest⁔(Ꮡm, cancel, Ꮡr);
}
// </MethodForwarders>
