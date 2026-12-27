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
using intstr = go.k8s.io.apimachinery.pkg.util.intstr_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using networkingv1beta1 = go.k8s.io.api.networking.v1beta1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.networking.v1beta1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/httpingresspath.go", "httpingresspath.cs", "AB12gqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/httpingressrulevalue.go", "httpingressrulevalue.cs", "ABpIgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingress.go", "ingress.cs", "AChogoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressbackend.go", "ingressbackend.cs", "AB1Wgqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressclass.go", "ingressclass.cs", "ACdkgoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressclassparametersreference.go", "ingressclassparametersreference.cs", "ABxcgqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressclassspec.go", "ingressclassspec.cs", "ABlSgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressloadbalanceringress.go", "ingressloadbalanceringress.cs", "ABxIgqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressloadbalancerstatus.go", "ingressloadbalancerstatus.cs", "ABpAgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressportstatus.go", "ingressportstatus.cs", "ABxggqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressrule.go", "ingressrule.cs", "ABl6gqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressrulevalue.go", "ingressrulevalue.cs", "ABhGgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressspec.go", "ingressspec.cs", "AB5ugqyygqyigqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingressstatus.go", "ingressstatus.cs", "ABhAgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ingresstls.go", "ingresstls.cs", "ABtSgqyygpSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ipaddress.go", "ipaddress.cs", "ACdogoKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/ipaddressspec.go", "ipaddressspec.cs", "ABhCgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/parentreference.go", "parentreference.cs", "ABtMgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/servicecidr.go", "servicecidr.cs", "AChkgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/servicecidrspec.go", "servicecidrspec.cs", "ABpEgqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/networking/v1beta1/servicecidrstatus.go", "servicecidrstatus.cs", "ABtKgqyygoKUlA==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.networking;

using static global::go.k8s.io.client_go.applyconfigurations.networking.v1beta1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using networkingv1beta1 = global::go.k8s.io.api.networking.v1beta1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжHTTPIngressPathApplyConfiguration = variadic<ж<v1beta1_package.HTTPIngressPathApplyConfiguration>>;
using ꓸꓸꓸжIngressLoadBalancerIngressApplyConfiguration = variadic<ж<v1beta1_package.IngressLoadBalancerIngressApplyConfiguration>>;
using ꓸꓸꓸжIngressPortStatusApplyConfiguration = variadic<ж<v1beta1_package.IngressPortStatusApplyConfiguration>>;
using ꓸꓸꓸжIngressRuleApplyConfiguration = variadic<ж<v1beta1_package.IngressRuleApplyConfiguration>>;
using ꓸꓸꓸжIngressTLSApplyConfiguration = variadic<ж<v1beta1_package.IngressTLSApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/applyconfigurations/networking/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct HTTPIngressPathApplyConfiguration {}
    public partial struct HTTPIngressRuleValueApplyConfiguration {}
    public partial struct IPAddressApplyConfiguration {}
    public partial struct IPAddressSpecApplyConfiguration {}
    public partial struct IngressApplyConfiguration {}
    public partial struct IngressBackendApplyConfiguration {}
    public partial struct IngressClassApplyConfiguration {}
    public partial struct IngressClassParametersReferenceApplyConfiguration {}
    public partial struct IngressClassSpecApplyConfiguration {}
    public partial struct IngressLoadBalancerIngressApplyConfiguration {}
    public partial struct IngressLoadBalancerStatusApplyConfiguration {}
    public partial struct IngressPortStatusApplyConfiguration {}
    public partial struct IngressRuleApplyConfiguration {}
    public partial struct IngressRuleValueApplyConfiguration {}
    public partial struct IngressSpecApplyConfiguration {}
    public partial struct IngressStatusApplyConfiguration {}
    public partial struct IngressTLSApplyConfiguration {}
    public partial struct ParentReferenceApplyConfiguration {}
    public partial struct ServiceCIDRApplyConfiguration {}
    public partial struct ServiceCIDRSpecApplyConfiguration {}
    public partial struct ServiceCIDRStatusApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸintstr() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.intstr_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸnetworkingꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.networking.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.core.v1_package));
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
[GoMethodHost(typeof(v1beta1_package.HTTPIngressPathApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛHTTPIngressPathApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.HTTPIngressRuleValueApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛHTTPIngressRuleValueApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IPAddressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIPAddressApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IPAddressSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIPAddressSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressBackendApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressBackendApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressClassApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressClassApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressClassParametersReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressClassParametersReferenceApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressClassSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressClassSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressLoadBalancerIngressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressLoadBalancerIngressApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressLoadBalancerStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressLoadBalancerStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressPortStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressPortStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressRuleApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressRuleValueApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressRuleValueApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressTLSApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressTLSApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ParentReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛParentReferenceApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ServiceCIDRApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛServiceCIDRApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ServiceCIDRSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛServiceCIDRSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ServiceCIDRStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛServiceCIDRStatusApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛHTTPIngressPathApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressPathApplyConfiguration> WithPath(this ж<HTTPIngressPathApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressPathApplyConfiguration> WithPathType(this ж<HTTPIngressPathApplyConfiguration> Ꮡb, networkingv1beta1.PathType valueʗp) => v1beta1_package.WithPathType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressPathApplyConfiguration> WithBackend(this ж<HTTPIngressPathApplyConfiguration> Ꮡb, ж<IngressBackendApplyConfiguration> Ꮡvalue) => v1beta1_package.WithBackend⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛHTTPIngressRuleValueApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressRuleValueApplyConfiguration> WithPaths(this ж<HTTPIngressRuleValueApplyConfiguration> Ꮡb, params ꓸꓸꓸжHTTPIngressPathApplyConfiguration valuesʗp) => v1beta1_package.WithPaths⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛIPAddressApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this IPAddressApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithKind(this ж<IPAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithAPIVersion(this ж<IPAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithName(this ж<IPAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithGenerateName(this ж<IPAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithNamespace(this ж<IPAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithUID(this ж<IPAddressApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithResourceVersion(this ж<IPAddressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithGeneration(this ж<IPAddressApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithCreationTimestamp(this ж<IPAddressApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithDeletionTimestamp(this ж<IPAddressApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<IPAddressApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithLabels(this ж<IPAddressApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithAnnotations(this ж<IPAddressApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithOwnerReferences(this ж<IPAddressApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithFinalizers(this ж<IPAddressApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref IPAddressApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressApplyConfiguration> WithSpec(this ж<IPAddressApplyConfiguration> Ꮡb, ж<IPAddressSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref IPAddressApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref IPAddressApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref IPAddressApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref IPAddressApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛIPAddressSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPAddressSpecApplyConfiguration> WithParentRef(this ж<IPAddressSpecApplyConfiguration> Ꮡb, ж<ParentReferenceApplyConfiguration> Ꮡvalue) => v1beta1_package.WithParentRef⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛIngressApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this IngressApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithKind(this ж<IngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithAPIVersion(this ж<IngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithName(this ж<IngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithGenerateName(this ж<IngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithNamespace(this ж<IngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithUID(this ж<IngressApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithResourceVersion(this ж<IngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithGeneration(this ж<IngressApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithCreationTimestamp(this ж<IngressApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithDeletionTimestamp(this ж<IngressApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<IngressApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithLabels(this ж<IngressApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithAnnotations(this ж<IngressApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithOwnerReferences(this ж<IngressApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithFinalizers(this ж<IngressApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref IngressApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithSpec(this ж<IngressApplyConfiguration> Ꮡb, ж<IngressSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressApplyConfiguration> WithStatus(this ж<IngressApplyConfiguration> Ꮡb, ж<IngressStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref IngressApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref IngressApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref IngressApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref IngressApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛIngressBackendApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressBackendApplyConfiguration> WithServiceName(this ж<IngressBackendApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithServiceName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressBackendApplyConfiguration> WithServicePort(this ж<IngressBackendApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1beta1_package.WithServicePort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressBackendApplyConfiguration> WithResource(this ж<IngressBackendApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.TypedLocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1beta1_package.WithResource⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛIngressClassApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this IngressClassApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithKind(this ж<IngressClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithAPIVersion(this ж<IngressClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithName(this ж<IngressClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithGenerateName(this ж<IngressClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithNamespace(this ж<IngressClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithUID(this ж<IngressClassApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithResourceVersion(this ж<IngressClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithGeneration(this ж<IngressClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithCreationTimestamp(this ж<IngressClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithDeletionTimestamp(this ж<IngressClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<IngressClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithLabels(this ж<IngressClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithAnnotations(this ж<IngressClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithOwnerReferences(this ж<IngressClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithFinalizers(this ж<IngressClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref IngressClassApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassApplyConfiguration> WithSpec(this ж<IngressClassApplyConfiguration> Ꮡb, ж<IngressClassSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref IngressClassApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref IngressClassApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref IngressClassApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref IngressClassApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛIngressClassParametersReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassParametersReferenceApplyConfiguration> WithAPIGroup(this ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassParametersReferenceApplyConfiguration> WithKind(this ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassParametersReferenceApplyConfiguration> WithName(this ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassParametersReferenceApplyConfiguration> WithScope(this ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithScope⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassParametersReferenceApplyConfiguration> WithNamespace(this ж<IngressClassParametersReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛIngressClassSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassSpecApplyConfiguration> WithController(this ж<IngressClassSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithController⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressClassSpecApplyConfiguration> WithParameters(this ж<IngressClassSpecApplyConfiguration> Ꮡb, ж<IngressClassParametersReferenceApplyConfiguration> Ꮡvalue) => v1beta1_package.WithParameters⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛIngressLoadBalancerIngressApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressLoadBalancerIngressApplyConfiguration> WithIP(this ж<IngressLoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithIP⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressLoadBalancerIngressApplyConfiguration> WithHostname(this ж<IngressLoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithHostname⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressLoadBalancerIngressApplyConfiguration> WithPorts(this ж<IngressLoadBalancerIngressApplyConfiguration> Ꮡb, params ꓸꓸꓸжIngressPortStatusApplyConfiguration valuesʗp) => v1beta1_package.WithPorts⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛIngressLoadBalancerStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressLoadBalancerStatusApplyConfiguration> WithIngress(this ж<IngressLoadBalancerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжIngressLoadBalancerIngressApplyConfiguration valuesʗp) => v1beta1_package.WithIngress⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛIngressPortStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressPortStatusApplyConfiguration> WithPort(this ж<IngressPortStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressPortStatusApplyConfiguration> WithProtocol(this ж<IngressPortStatusApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.Protocol valueʗp) => v1beta1_package.WithProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressPortStatusApplyConfiguration> WithError(this ж<IngressPortStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithError⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛIngressRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressRuleApplyConfiguration> WithHost(this ж<IngressRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithHost⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressRuleApplyConfiguration> WithHTTP(this ж<IngressRuleApplyConfiguration> Ꮡb, ж<HTTPIngressRuleValueApplyConfiguration> Ꮡvalue) => v1beta1_package.WithHTTP⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛIngressRuleValueApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressRuleValueApplyConfiguration> WithHTTP(this ж<IngressRuleValueApplyConfiguration> Ꮡb, ж<HTTPIngressRuleValueApplyConfiguration> Ꮡvalue) => v1beta1_package.WithHTTP⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛIngressSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressSpecApplyConfiguration> WithIngressClassName(this ж<IngressSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithIngressClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressSpecApplyConfiguration> WithBackend(this ж<IngressSpecApplyConfiguration> Ꮡb, ж<IngressBackendApplyConfiguration> Ꮡvalue) => v1beta1_package.WithBackend⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressSpecApplyConfiguration> WithTLS(this ж<IngressSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжIngressTLSApplyConfiguration valuesʗp) => v1beta1_package.WithTLS⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressSpecApplyConfiguration> WithRules(this ж<IngressSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжIngressRuleApplyConfiguration valuesʗp) => v1beta1_package.WithRules⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛIngressStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressStatusApplyConfiguration> WithLoadBalancer(this ж<IngressStatusApplyConfiguration> Ꮡb, ж<IngressLoadBalancerStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithLoadBalancer⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛIngressTLSApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressTLSApplyConfiguration> WithHosts(this ж<IngressTLSApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithHosts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IngressTLSApplyConfiguration> WithSecretName(this ж<IngressTLSApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithSecretName⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛParentReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParentReferenceApplyConfiguration> WithGroup(this ж<ParentReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParentReferenceApplyConfiguration> WithResource(this ж<ParentReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResource⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParentReferenceApplyConfiguration> WithNamespace(this ж<ParentReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ParentReferenceApplyConfiguration> WithName(this ж<ParentReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛServiceCIDRApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ServiceCIDRApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithKind(this ж<ServiceCIDRApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithAPIVersion(this ж<ServiceCIDRApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithName(this ж<ServiceCIDRApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithGenerateName(this ж<ServiceCIDRApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithNamespace(this ж<ServiceCIDRApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithUID(this ж<ServiceCIDRApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithResourceVersion(this ж<ServiceCIDRApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithGeneration(this ж<ServiceCIDRApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithCreationTimestamp(this ж<ServiceCIDRApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithDeletionTimestamp(this ж<ServiceCIDRApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ServiceCIDRApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithLabels(this ж<ServiceCIDRApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithAnnotations(this ж<ServiceCIDRApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithOwnerReferences(this ж<ServiceCIDRApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithFinalizers(this ж<ServiceCIDRApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ServiceCIDRApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithSpec(this ж<ServiceCIDRApplyConfiguration> Ꮡb, ж<ServiceCIDRSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRApplyConfiguration> WithStatus(this ж<ServiceCIDRApplyConfiguration> Ꮡb, ж<ServiceCIDRStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ServiceCIDRApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ServiceCIDRApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ServiceCIDRApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ServiceCIDRApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛServiceCIDRSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRSpecApplyConfiguration> WithCIDRs(this ж<ServiceCIDRSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithCIDRs⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛServiceCIDRStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServiceCIDRStatusApplyConfiguration> WithConditions(this ж<ServiceCIDRStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1beta1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
// </MethodForwarders>
