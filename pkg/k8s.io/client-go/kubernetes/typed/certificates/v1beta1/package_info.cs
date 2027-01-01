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
using certificates = go.k8s.io.api.certificates.v1beta1_package;
using context = go.context_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = go.k8s.io.client_go.rest_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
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
[assembly: GoTypeAlias("ClusterTrustBundleExpansion", "object")]
[assembly: GoTypeAlias("PodCertificateRequestExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<CertificatesV1beta1Client, CertificateSigningRequestsGetter>(Pointer = true)]
[assembly: GoImplement<CertificatesV1beta1Client, CertificatesV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<CertificatesV1beta1Client, ClusterTrustBundlesGetter>(Pointer = true)]
[assembly: GoImplement<CertificatesV1beta1Client, PodCertificateRequestsGetter>(Pointer = true)]
[assembly: GoImplement<certificateSigningRequests, CertificateSigningRequestInterface>(Pointer = true)]
[assembly: GoImplement<clusterTrustBundles, ClusterTrustBundleInterface>(Pointer = true)]
[assembly: GoImplement<podCertificateRequests, PodCertificateRequestInterface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/certificates/v1beta1/certificates_client.go", "certificates_client.cs", "AClSgqaCpoKsooKCgoKUqqKCgoKClKqCgoKUqIKmgoKCgpSCvKKClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/certificates/v1beta1/certificatesigningrequest.go", "certificatesigningrequest.cs", "ADh+gg==", "70-72:1;73-75:2", "", "58=RESTClient/1/1/3,PrefersProtobuf/1/1/12,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/certificates/v1beta1/certificatesigningrequest_expansion.go", "certificatesigningrequest_expansion.cs", "ACI+0oIAABA=", "", "", "42=Resource/1/1/1,Name/1/1/2,VersionedParams/1/1/3,Body/1/1/4,SubResource/1/1/5,Do/1/1/6,Into/1/1/7")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/certificates/v1beta1/clustertrustbundle.go", "clustertrustbundle.cs", "ADR2gg==", "66-66:1;67-69:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/10,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/certificates/v1beta1/podcertificaterequest.go", "podcertificaterequest.cs", "ADZ+gg==", "70-70:1;71-73:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/10,NewClientWithListAndApply/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.certificates;

using static global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
using certificates = global::go.k8s.io.api.certificates.v1beta1_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = global::go.k8s.io.client_go.rest_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/kubernetes/typed/certificates/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct certificateSigningRequests {}
    internal partial struct clusterTrustBundles {}
    internal partial struct podCertificateRequests {}
    public partial interface CertificateSigningRequestExpansion {}
    public partial interface CertificateSigningRequestInterface {}
    public partial interface CertificateSigningRequestsGetter {}
    public partial interface CertificatesV1beta1Interface {}
    [GoLocalName("ClusterTrustBundleExpansion", Stored = typeof(object))] public partial interface ClusterTrustBundleExpansionᴅ {}
    public partial interface ClusterTrustBundleInterface {}
    public partial interface ClusterTrustBundlesGetter {}
    [GoLocalName("PodCertificateRequestExpansion", Stored = typeof(object))] public partial interface PodCertificateRequestExpansionᴅ {}
    public partial interface PodCertificateRequestInterface {}
    public partial interface PodCertificateRequestsGetter {}
    public partial struct CertificatesV1beta1Client {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta1_package.CertificatesV1beta1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCertificatesV1beta1Client;
[GoMethodHost(typeof(v1beta1_package.certificateSigningRequests)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛcertificateSigningRequests;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛCertificatesV1beta1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static CertificateSigningRequestInterface CertificateSigningRequests(this ж<CertificatesV1beta1Client> Ꮡc) => v1beta1_package.CertificateSigningRequests⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ClusterTrustBundleInterface ClusterTrustBundles(this ж<CertificatesV1beta1Client> Ꮡc) => v1beta1_package.ClusterTrustBundles⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PodCertificateRequestInterface PodCertificateRequests(this ж<CertificatesV1beta1Client> Ꮡc, @string @namespace) => v1beta1_package.PodCertificateRequests⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<CertificatesV1beta1Client> Ꮡc) => v1beta1_package.RESTClient⁔(Ꮡc);
}
partial class v1beta1ᴛcertificateSigningRequests {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<certificates.CertificateSigningRequest> result, error err) UpdateApproval(this ref certificateSigningRequests c, context.Context ctx, ж<certificates.CertificateSigningRequest> ᏑcertificateSigningRequest, metav1.UpdateOptions optsʗp) => v1beta1_package.UpdateApproval⁔(ref c, ctx, ᏑcertificateSigningRequest, optsʗp);
}
// </MethodForwarders>
