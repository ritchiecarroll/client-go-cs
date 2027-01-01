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
using cache = go.k8s.io.client_go.tools.cache_package;
using certificatesv1beta1 = go.k8s.io.client_go.listers.certificates.v1beta1_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.certificates.v1beta1_package;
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
[assembly: GoTypeAlias("CertificateSigningRequestDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>")]
[assembly: GoTypeAlias("CertificateSigningRequestFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>")]
[assembly: GoTypeAlias("CertificateSigningRequestHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>")]
[assembly: GoTypeAlias("CertificateSigningRequestIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>")]
[assembly: GoTypeAlias("CertificateSigningRequestIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>")]
[assembly: GoTypeAlias("ClusterTrustBundleDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>>>")]
[assembly: GoTypeAlias("ClusterTrustBundleFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>>>")]
[assembly: GoTypeAlias("ClusterTrustBundleHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>>>")]
[assembly: GoTypeAlias("ClusterTrustBundleIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>>>")]
[assembly: GoTypeAlias("ClusterTrustBundleIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>>")]
[assembly: GoTypeAlias("DeletedCertificateSigningRequest", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>")]
[assembly: GoTypeAlias("DeletedClusterTrustBundle", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>>>")]
[assembly: GoTypeAlias("DeletedPodCertificateRequest", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>")]
[assembly: GoTypeAlias("PodCertificateRequestDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>")]
[assembly: GoTypeAlias("PodCertificateRequestFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>")]
[assembly: GoTypeAlias("PodCertificateRequestHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>")]
[assembly: GoTypeAlias("PodCertificateRequestIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>")]
[assembly: GoTypeAlias("PodCertificateRequestIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<certificateSigningRequestInformer, TypedCertificateSigningRequestInformer>(Pointer = true)]
[assembly: GoImplement<certificateSigningRequestTypedInformerAdapter, CertificateSigningRequestInformer>(Promoted = true)]
[assembly: GoImplement<certificateSigningRequestTypedInformerAdapter, CertificateSigningRequestInformer>]
[assembly: GoImplement<certificateSigningRequestTypedInformerAdapter, TypedCertificateSigningRequestInformer>(Pointer = true)]
[assembly: GoImplement<clusterTrustBundleInformer, TypedClusterTrustBundleInformer>(Pointer = true)]
[assembly: GoImplement<clusterTrustBundleTypedInformerAdapter, ClusterTrustBundleInformer>(Promoted = true)]
[assembly: GoImplement<clusterTrustBundleTypedInformerAdapter, ClusterTrustBundleInformer>]
[assembly: GoImplement<clusterTrustBundleTypedInformerAdapter, TypedClusterTrustBundleInformer>(Pointer = true)]
[assembly: GoImplement<podCertificateRequestInformer, TypedPodCertificateRequestInformer>(Pointer = true)]
[assembly: GoImplement<podCertificateRequestTypedInformerAdapter, PodCertificateRequestInformer>(Promoted = true)]
[assembly: GoImplement<podCertificateRequestTypedInformerAdapter, PodCertificateRequestInformer>]
[assembly: GoImplement<podCertificateRequestTypedInformerAdapter, TypedPodCertificateRequestInformer>(Pointer = true)]
[assembly: GoImplement<version, Interface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/certificates/v1beta1/certificatesigningrequest.go", "certificatesigningrequest.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/certificates/v1beta1/clustertrustbundle.go", "clustertrustbundle.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/certificates/v1beta1/interface.go", "interface.cs", "ACJUgqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/certificates/v1beta1/podcertificaterequest.go", "podcertificaterequest.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.certificates;

using static global::go.k8s.io.client_go.informers.certificates.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using certificatesv1beta1 = global::go.k8s.io.client_go.listers.certificates.v1beta1_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using time = global::go.time_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/informers/certificates/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct certificateSigningRequestInformer {}
    internal partial struct certificateSigningRequestTypedInformerAdapter {}
    internal partial struct clusterTrustBundleInformer {}
    internal partial struct clusterTrustBundleTypedInformerAdapter {}
    internal partial struct podCertificateRequestInformer {}
    internal partial struct podCertificateRequestTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("CertificateSigningRequestIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>))] public partial interface CertificateSigningRequestIndexInformerᴅ {}
    public partial interface CertificateSigningRequestInformer {}
    [GoLocalName("ClusterTrustBundleIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.certificates.v1beta1_package.ClusterTrustBundle>>>))] public partial interface ClusterTrustBundleIndexInformerᴅ {}
    public partial interface ClusterTrustBundleInformer {}
    public partial interface Interface {}
    [GoLocalName("PodCertificateRequestIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>))] public partial interface PodCertificateRequestIndexInformerᴅ {}
    public partial interface PodCertificateRequestInformer {}
    public partial interface TypedCertificateSigningRequestInformer {}
    public partial interface TypedClusterTrustBundleInformer {}
    public partial interface TypedPodCertificateRequestInformer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcertificatesꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.certificates.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta1_package.certificateSigningRequestInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛcertificateSigningRequestInformer;
[GoMethodHost(typeof(v1beta1_package.certificateSigningRequestTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛcertificateSigningRequestTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.clusterTrustBundleInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛclusterTrustBundleInformer;
[GoMethodHost(typeof(v1beta1_package.clusterTrustBundleTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛclusterTrustBundleTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.podCertificateRequestInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛpodCertificateRequestInformer;
[GoMethodHost(typeof(v1beta1_package.podCertificateRequestTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛpodCertificateRequestTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛcertificateSigningRequestInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref certificateSigningRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<certificateSigningRequestInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static CertificateSigningRequestIndexInformer TypedInformer(this ж<certificateSigningRequestInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static certificatesv1beta1.CertificateSigningRequestLister Lister(this ж<certificateSigningRequestInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛcertificateSigningRequestTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CertificateSigningRequestIndexInformer TypedInformer(this ref certificateSigningRequestTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛclusterTrustBundleInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref clusterTrustBundleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<clusterTrustBundleInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ClusterTrustBundleIndexInformer TypedInformer(this ж<clusterTrustBundleInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static certificatesv1beta1.ClusterTrustBundleLister Lister(this ж<clusterTrustBundleInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛclusterTrustBundleTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ClusterTrustBundleIndexInformer TypedInformer(this ref clusterTrustBundleTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛpodCertificateRequestInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref podCertificateRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<podCertificateRequestInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static PodCertificateRequestIndexInformer TypedInformer(this ж<podCertificateRequestInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static certificatesv1beta1.PodCertificateRequestLister Lister(this ж<podCertificateRequestInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛpodCertificateRequestTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PodCertificateRequestIndexInformer TypedInformer(this ref podCertificateRequestTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedCertificateSigningRequestInformer CertificateSigningRequests(this ref version v) => v1beta1_package.CertificateSigningRequests⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedClusterTrustBundleInformer ClusterTrustBundles(this ref version v) => v1beta1_package.ClusterTrustBundles⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedPodCertificateRequestInformer PodCertificateRequests(this ref version v) => v1beta1_package.PodCertificateRequests⁔(ref v);
}
// </MethodForwarders>
