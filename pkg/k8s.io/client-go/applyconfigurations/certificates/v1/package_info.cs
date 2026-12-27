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
using apismetav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using certificatesv1 = go.k8s.io.api.certificates.v1_package;
using corev1 = go.k8s.io.api.core.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.certificates.v1_package;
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
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/certificatesigningrequest.go", "certificatesigningrequest.cs", "ACdygoKCgoIAAhSigoKClJSCggACGoKqgqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/certificatesigningrequestcondition.go", "certificatesigningrequestcondition.cs", "ACGCAYKssoKssoKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/certificatesigningrequestspec.go", "certificatesigningrequestspec.cs", "ACXSAYKssoKUrLKCrLKCrLKClKyygqyygqyygpSuooKUgpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/certificatesigningrequeststatus.go", "certificatesigningrequeststatus.cs", "ABx4gqyygoKUlKyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/clustertrustbundle.go", "clustertrustbundle.cs", "ACZ0goKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/clustertrustbundlespec.go", "clustertrustbundlespec.cs", "ABl6gqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/podcertificaterequest.go", "podcertificaterequest.cs", "ACdigoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/podcertificaterequestspec.go", "podcertificaterequestspec.cs", "ACTGAYKssoKssoKssoKssoKssoKssoKssoKssoKssoKUrqKClIKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/certificates/v1/podcertificaterequeststatus.go", "podcertificaterequeststatus.cs", "ACCsAYKssoKClJSssoKssoKssoKssoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.certificates;

using static global::go.k8s.io.client_go.applyconfigurations.certificates.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using certificatesv1 = global::go.k8s.io.api.certificates.v1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸbyte = variadic<byte>;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1ꓸKeyUsage = variadic<global::go.k8s.io.api.certificates.v1_package.KeyUsage>;
using ꓸꓸꓸжCertificateSigningRequestConditionApplyConfiguration = variadic<ж<v1_package.CertificateSigningRequestConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/certificates/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CertificateSigningRequestApplyConfiguration {}
    public partial struct CertificateSigningRequestConditionApplyConfiguration {}
    public partial struct CertificateSigningRequestSpecApplyConfiguration {}
    public partial struct CertificateSigningRequestStatusApplyConfiguration {}
    public partial struct ClusterTrustBundleApplyConfiguration {}
    public partial struct ClusterTrustBundleSpecApplyConfiguration {}
    public partial struct PodCertificateRequestApplyConfiguration {}
    public partial struct PodCertificateRequestSpecApplyConfiguration {}
    public partial struct PodCertificateRequestStatusApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcertificatesꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.certificates.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.meta.v1_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.CertificateSigningRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCertificateSigningRequestApplyConfiguration;
[GoMethodHost(typeof(v1_package.CertificateSigningRequestConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCertificateSigningRequestConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.CertificateSigningRequestSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCertificateSigningRequestSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.CertificateSigningRequestStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCertificateSigningRequestStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.ClusterTrustBundleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛClusterTrustBundleApplyConfiguration;
[GoMethodHost(typeof(v1_package.ClusterTrustBundleSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛClusterTrustBundleSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodCertificateRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodCertificateRequestApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodCertificateRequestSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodCertificateRequestSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodCertificateRequestStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodCertificateRequestStatusApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛCertificateSigningRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this CertificateSigningRequestApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithKind(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithAPIVersion(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithName(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithGenerateName(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithNamespace(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithUID(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithResourceVersion(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithGeneration(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithCreationTimestamp(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithDeletionTimestamp(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithLabels(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithAnnotations(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithOwnerReferences(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithFinalizers(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref CertificateSigningRequestApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithSpec(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestApplyConfiguration> WithStatus(this ж<CertificateSigningRequestApplyConfiguration> Ꮡb, ж<CertificateSigningRequestStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref CertificateSigningRequestApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref CertificateSigningRequestApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref CertificateSigningRequestApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref CertificateSigningRequestApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛCertificateSigningRequestConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestConditionApplyConfiguration> WithType(this ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, certificatesv1.RequestConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestConditionApplyConfiguration> WithStatus(this ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestConditionApplyConfiguration> WithReason(this ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestConditionApplyConfiguration> WithMessage(this ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestConditionApplyConfiguration> WithLastUpdateTime(this ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastUpdateTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestConditionApplyConfiguration> WithLastTransitionTime(this ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
}
partial class v1ᴛCertificateSigningRequestSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithRequest(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) => v1_package.WithRequest⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithSignerName(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSignerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithExpirationSeconds(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithExpirationSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithUsages(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸKeyUsage valuesʗp) => v1_package.WithUsages⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithUsername(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithUsername⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithUID(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithGroups(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithGroups⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestSpecApplyConfiguration> WithExtra(this ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, map<@string, certificatesv1.ExtraValue> entries) => v1_package.WithExtra⁔(Ꮡb, entries);
}
partial class v1ᴛCertificateSigningRequestStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestStatusApplyConfiguration> WithConditions(this ж<CertificateSigningRequestStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжCertificateSigningRequestConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CertificateSigningRequestStatusApplyConfiguration> WithCertificate(this ж<CertificateSigningRequestStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) => v1_package.WithCertificate⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛClusterTrustBundleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ClusterTrustBundleApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithKind(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithAPIVersion(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithName(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithGenerateName(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithNamespace(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithUID(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithResourceVersion(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithGeneration(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithCreationTimestamp(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithDeletionTimestamp(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithLabels(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithAnnotations(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithOwnerReferences(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithFinalizers(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ClusterTrustBundleApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleApplyConfiguration> WithSpec(this ж<ClusterTrustBundleApplyConfiguration> Ꮡb, ж<ClusterTrustBundleSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ClusterTrustBundleApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ClusterTrustBundleApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ClusterTrustBundleApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ClusterTrustBundleApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛClusterTrustBundleSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleSpecApplyConfiguration> WithSignerName(this ж<ClusterTrustBundleSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSignerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ClusterTrustBundleSpecApplyConfiguration> WithTrustBundle(this ж<ClusterTrustBundleSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTrustBundle⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodCertificateRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this PodCertificateRequestApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithKind(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithAPIVersion(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithName(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithGenerateName(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithNamespace(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithUID(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithResourceVersion(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithGeneration(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithCreationTimestamp(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithDeletionTimestamp(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithLabels(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithAnnotations(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithOwnerReferences(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithFinalizers(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PodCertificateRequestApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithSpec(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, ж<PodCertificateRequestSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestApplyConfiguration> WithStatus(this ж<PodCertificateRequestApplyConfiguration> Ꮡb, ж<PodCertificateRequestStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref PodCertificateRequestApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref PodCertificateRequestApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PodCertificateRequestApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PodCertificateRequestApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPodCertificateRequestSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithSignerName(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSignerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithPodName(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithPodName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithPodUID(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithPodUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithServiceAccountName(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithServiceAccountName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithServiceAccountUID(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithServiceAccountUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithNodeName(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.NodeName valueʗp) => v1_package.WithNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithNodeUID(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithNodeUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithMaxExpirationSeconds(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMaxExpirationSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithStubPKCS10Request(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) => v1_package.WithStubPKCS10Request⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestSpecApplyConfiguration> WithUnverifiedUserAnnotations(this ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithUnverifiedUserAnnotations⁔(Ꮡb, entries);
}
partial class v1ᴛPodCertificateRequestStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestStatusApplyConfiguration> WithConditions(this ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestStatusApplyConfiguration> WithCertificateChain(this ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithCertificateChain⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestStatusApplyConfiguration> WithNotBefore(this ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithNotBefore⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestStatusApplyConfiguration> WithBeginRefreshAt(this ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithBeginRefreshAt⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodCertificateRequestStatusApplyConfiguration> WithNotAfter(this ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithNotAfter⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
