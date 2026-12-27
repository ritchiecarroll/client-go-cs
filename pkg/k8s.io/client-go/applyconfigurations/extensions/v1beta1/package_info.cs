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
using corev1 = go.k8s.io.client_go.applyconfigurations.core.v1_package;
using extensionsv1beta1 = go.k8s.io.api.extensions.v1beta1_package;
using intstr = go.k8s.io.apimachinery.pkg.util.intstr_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/daemonset.go", "daemonset.cs", "AChsgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/daemonsetcondition.go", "daemonsetcondition.cs", "ACFegqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/daemonsetspec.go", "daemonsetspec.cs", "ACB6gqyigqyigqyigqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/daemonsetstatus.go", "daemonsetstatus.cs", "ACN+gqyygqyygqyygqyygqyygqyygqyygqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/daemonsetupdatestrategy.go", "daemonsetupdatestrategy.cs", "ABxagqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/deployment.go", "deployment.cs", "AChggoKCgoKCAAIUooKCgpSClIKCAAIagqqCqoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/deploymentcondition.go", "deploymentcondition.cs", "ACJggqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/deploymentspec.go", "deploymentspec.cs", "ACOGAYKssoKsooKsooKsooKssoKssoKssoKsooKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/deploymentstatus.go", "deploymentstatus.cs", "ACJugqyygqyygqyygqyygqyygqyygqyygqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/deploymentstrategy.go", "deploymentstrategy.cs", "ABxUgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/httpingresspath.go", "httpingresspath.cs", "AB12gqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/httpingressrulevalue.go", "httpingressrulevalue.cs", "ABpIgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingress.go", "ingress.cs", "AChqgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressbackend.go", "ingressbackend.cs", "AB1Wgqyygqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressloadbalanceringress.go", "ingressloadbalanceringress.cs", "ABxIgqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressloadbalancerstatus.go", "ingressloadbalancerstatus.cs", "ABpAgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressportstatus.go", "ingressportstatus.cs", "ABxggqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressrule.go", "ingressrule.cs", "ABl6gqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressrulevalue.go", "ingressrulevalue.cs", "ABhQgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressspec.go", "ingressspec.cs", "AB5ugqyygqyigqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingressstatus.go", "ingressstatus.cs", "ABhAgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ingresstls.go", "ingresstls.cs", "ABtSgqyygpSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/ipblock.go", "ipblock.cs", "ABtQgqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/networkpolicy.go", "networkpolicy.cs", "ACdcgoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/networkpolicyegressrule.go", "networkpolicyegressrule.cs", "ABxagqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/networkpolicyingressrule.go", "networkpolicyingressrule.cs", "ABxWgqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/networkpolicypeer.go", "networkpolicypeer.cs", "ABxmgqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/networkpolicyport.go", "networkpolicyport.cs", "AB1ggqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/networkpolicyspec.go", "networkpolicyspec.cs", "ACKIAYKsooKssoKClJSssoKClJSssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/replicaset.go", "replicaset.cs", "AChugoKCgoKCAAIUooKCgpSClIKCAAIagqqCqoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKsooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/replicasetcondition.go", "replicasetcondition.cs", "ACFcgqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/replicasetspec.go", "replicasetspec.cs", "AB5qgqyygqyygqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/replicasetstatus.go", "replicasetstatus.cs", "ACBggqyygqyygqyygqyygqyygqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/rollbackconfig.go", "rollbackconfig.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/rollingupdatedaemonset.go", "rollingupdatedaemonset.cs", "ABuKAYKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/rollingupdatedeployment.go", "rollingupdatedeployment.cs", "ABtygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/extensions/v1beta1/scale.go", "scale.cs", "ACNYgoKCgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6ygqyygqiCqIKogoKogoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.extensions;

using static global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1beta1ꓸPolicyType = variadic<global::go.k8s.io.api.extensions.v1beta1_package.PolicyType>;
using ꓸꓸꓸжDaemonSetConditionApplyConfiguration = variadic<ж<v1beta1_package.DaemonSetConditionApplyConfiguration>>;
using ꓸꓸꓸжDeploymentConditionApplyConfiguration = variadic<ж<v1beta1_package.DeploymentConditionApplyConfiguration>>;
using ꓸꓸꓸжHTTPIngressPathApplyConfiguration = variadic<ж<v1beta1_package.HTTPIngressPathApplyConfiguration>>;
using ꓸꓸꓸжIngressLoadBalancerIngressApplyConfiguration = variadic<ж<v1beta1_package.IngressLoadBalancerIngressApplyConfiguration>>;
using ꓸꓸꓸжIngressPortStatusApplyConfiguration = variadic<ж<v1beta1_package.IngressPortStatusApplyConfiguration>>;
using ꓸꓸꓸжIngressRuleApplyConfiguration = variadic<ж<v1beta1_package.IngressRuleApplyConfiguration>>;
using ꓸꓸꓸжIngressTLSApplyConfiguration = variadic<ж<v1beta1_package.IngressTLSApplyConfiguration>>;
using ꓸꓸꓸжNetworkPolicyEgressRuleApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyEgressRuleApplyConfiguration>>;
using ꓸꓸꓸжNetworkPolicyIngressRuleApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyIngressRuleApplyConfiguration>>;
using ꓸꓸꓸжNetworkPolicyPeerApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyPeerApplyConfiguration>>;
using ꓸꓸꓸжNetworkPolicyPortApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyPortApplyConfiguration>>;
using ꓸꓸꓸжReplicaSetConditionApplyConfiguration = variadic<ж<v1beta1_package.ReplicaSetConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/applyconfigurations/extensions/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct DaemonSetApplyConfiguration {}
    public partial struct DaemonSetConditionApplyConfiguration {}
    public partial struct DaemonSetSpecApplyConfiguration {}
    public partial struct DaemonSetStatusApplyConfiguration {}
    public partial struct DaemonSetUpdateStrategyApplyConfiguration {}
    public partial struct DeploymentApplyConfiguration {}
    public partial struct DeploymentConditionApplyConfiguration {}
    public partial struct DeploymentSpecApplyConfiguration {}
    public partial struct DeploymentStatusApplyConfiguration {}
    public partial struct DeploymentStrategyApplyConfiguration {}
    public partial struct HTTPIngressPathApplyConfiguration {}
    public partial struct HTTPIngressRuleValueApplyConfiguration {}
    public partial struct IPBlockApplyConfiguration {}
    public partial struct IngressApplyConfiguration {}
    public partial struct IngressBackendApplyConfiguration {}
    public partial struct IngressLoadBalancerIngressApplyConfiguration {}
    public partial struct IngressLoadBalancerStatusApplyConfiguration {}
    public partial struct IngressPortStatusApplyConfiguration {}
    public partial struct IngressRuleApplyConfiguration {}
    public partial struct IngressRuleValueApplyConfiguration {}
    public partial struct IngressSpecApplyConfiguration {}
    public partial struct IngressStatusApplyConfiguration {}
    public partial struct IngressTLSApplyConfiguration {}
    public partial struct NetworkPolicyApplyConfiguration {}
    public partial struct NetworkPolicyEgressRuleApplyConfiguration {}
    public partial struct NetworkPolicyIngressRuleApplyConfiguration {}
    public partial struct NetworkPolicyPeerApplyConfiguration {}
    public partial struct NetworkPolicyPortApplyConfiguration {}
    public partial struct NetworkPolicySpecApplyConfiguration {}
    public partial struct ReplicaSetApplyConfiguration {}
    public partial struct ReplicaSetConditionApplyConfiguration {}
    public partial struct ReplicaSetSpecApplyConfiguration {}
    public partial struct ReplicaSetStatusApplyConfiguration {}
    public partial struct RollbackConfigApplyConfiguration {}
    public partial struct RollingUpdateDaemonSetApplyConfiguration {}
    public partial struct RollingUpdateDeploymentApplyConfiguration {}
    public partial struct ScaleApplyConfiguration {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.extensions.v1beta1_package));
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
[GoMethodHost(typeof(v1beta1_package.DaemonSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDaemonSetApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DaemonSetConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDaemonSetConditionApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DaemonSetSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDaemonSetSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DaemonSetStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDaemonSetStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DaemonSetUpdateStrategyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDaemonSetUpdateStrategyApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DeploymentApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DeploymentConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentConditionApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DeploymentSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DeploymentStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.DeploymentStrategyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛDeploymentStrategyApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.HTTPIngressPathApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛHTTPIngressPathApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.HTTPIngressRuleValueApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛHTTPIngressRuleValueApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IPBlockApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIPBlockApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressBackendApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressBackendApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressLoadBalancerIngressApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressLoadBalancerIngressApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressLoadBalancerStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressLoadBalancerStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressPortStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressPortStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressRuleApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressRuleValueApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressRuleValueApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.IngressTLSApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛIngressTLSApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.NetworkPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛNetworkPolicyApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.NetworkPolicyEgressRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛNetworkPolicyEgressRuleApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.NetworkPolicyIngressRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛNetworkPolicyIngressRuleApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.NetworkPolicyPeerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛNetworkPolicyPeerApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.NetworkPolicyPortApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛNetworkPolicyPortApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.NetworkPolicySpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛNetworkPolicySpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ReplicaSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛReplicaSetApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ReplicaSetConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛReplicaSetConditionApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ReplicaSetSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛReplicaSetSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ReplicaSetStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛReplicaSetStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.RollbackConfigApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛRollbackConfigApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.RollingUpdateDaemonSetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛRollingUpdateDaemonSetApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.RollingUpdateDeploymentApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛRollingUpdateDeploymentApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.ScaleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛScaleApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛDaemonSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DaemonSetApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithKind(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithAPIVersion(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithName(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithGenerateName(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithNamespace(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithUID(this ж<DaemonSetApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithResourceVersion(this ж<DaemonSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithGeneration(this ж<DaemonSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithCreationTimestamp(this ж<DaemonSetApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithDeletionTimestamp(this ж<DaemonSetApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<DaemonSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithLabels(this ж<DaemonSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithAnnotations(this ж<DaemonSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithOwnerReferences(this ж<DaemonSetApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithFinalizers(this ж<DaemonSetApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref DaemonSetApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithSpec(this ж<DaemonSetApplyConfiguration> Ꮡb, ж<DaemonSetSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetApplyConfiguration> WithStatus(this ж<DaemonSetApplyConfiguration> Ꮡb, ж<DaemonSetStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DaemonSetApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DaemonSetApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref DaemonSetApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref DaemonSetApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛDaemonSetConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithType(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, extensionsv1beta1.DaemonSetConditionType valueʗp) => v1beta1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithStatus(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1beta1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithLastTransitionTime(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithReason(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetConditionApplyConfiguration> WithMessage(this ж<DaemonSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛDaemonSetSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithSelector(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithTemplate(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<corev1.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithUpdateStrategy(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡvalue) => v1beta1_package.WithUpdateStrategy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithMinReadySeconds(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithTemplateGeneration(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithTemplateGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetSpecApplyConfiguration> WithRevisionHistoryLimit(this ж<DaemonSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithRevisionHistoryLimit⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛDaemonSetStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithCurrentNumberScheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithCurrentNumberScheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberMisscheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithNumberMisscheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithDesiredNumberScheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithDesiredNumberScheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberReady(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithNumberReady⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithObservedGeneration(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithUpdatedNumberScheduled(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithUpdatedNumberScheduled⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberAvailable(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithNumberAvailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithNumberUnavailable(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithNumberUnavailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithCollisionCount(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithCollisionCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetStatusApplyConfiguration> WithConditions(this ж<DaemonSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжDaemonSetConditionApplyConfiguration valuesʗp) => v1beta1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛDaemonSetUpdateStrategyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetUpdateStrategyApplyConfiguration> WithType(this ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡb, extensionsv1beta1.DaemonSetUpdateStrategyType valueʗp) => v1beta1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DaemonSetUpdateStrategyApplyConfiguration> WithRollingUpdate(this ж<DaemonSetUpdateStrategyApplyConfiguration> Ꮡb, ж<RollingUpdateDaemonSetApplyConfiguration> Ꮡvalue) => v1beta1_package.WithRollingUpdate⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛDeploymentApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DeploymentApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithKind(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithAPIVersion(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithName(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithGenerateName(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithNamespace(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithUID(this ж<DeploymentApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithResourceVersion(this ж<DeploymentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithGeneration(this ж<DeploymentApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithCreationTimestamp(this ж<DeploymentApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithDeletionTimestamp(this ж<DeploymentApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<DeploymentApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithLabels(this ж<DeploymentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithAnnotations(this ж<DeploymentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithOwnerReferences(this ж<DeploymentApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithFinalizers(this ж<DeploymentApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref DeploymentApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithSpec(this ж<DeploymentApplyConfiguration> Ꮡb, ж<DeploymentSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentApplyConfiguration> WithStatus(this ж<DeploymentApplyConfiguration> Ꮡb, ж<DeploymentStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DeploymentApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DeploymentApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref DeploymentApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref DeploymentApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛDeploymentConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithType(this ж<DeploymentConditionApplyConfiguration> Ꮡb, extensionsv1beta1.DeploymentConditionType valueʗp) => v1beta1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithStatus(this ж<DeploymentConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1beta1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithLastUpdateTime(this ж<DeploymentConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithLastUpdateTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithLastTransitionTime(this ж<DeploymentConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithReason(this ж<DeploymentConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentConditionApplyConfiguration> WithMessage(this ж<DeploymentConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛDeploymentSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithReplicas(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithSelector(this ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithTemplate(this ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<corev1.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithStrategy(this ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<DeploymentStrategyApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStrategy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithMinReadySeconds(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithRevisionHistoryLimit(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithRevisionHistoryLimit⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithPaused(this ж<DeploymentSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithPaused⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithRollbackTo(this ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<RollbackConfigApplyConfiguration> Ꮡvalue) => v1beta1_package.WithRollbackTo⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentSpecApplyConfiguration> WithProgressDeadlineSeconds(this ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithProgressDeadlineSeconds⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛDeploymentStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithObservedGeneration(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithUpdatedReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithUpdatedReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithReadyReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithReadyReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithAvailableReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithAvailableReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithUnavailableReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithUnavailableReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithTerminatingReplicas(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithTerminatingReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithConditions(this ж<DeploymentStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeploymentConditionApplyConfiguration valuesʗp) => v1beta1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStatusApplyConfiguration> WithCollisionCount(this ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithCollisionCount⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛDeploymentStrategyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStrategyApplyConfiguration> WithType(this ж<DeploymentStrategyApplyConfiguration> Ꮡb, extensionsv1beta1.DeploymentStrategyType valueʗp) => v1beta1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeploymentStrategyApplyConfiguration> WithRollingUpdate(this ж<DeploymentStrategyApplyConfiguration> Ꮡb, ж<RollingUpdateDeploymentApplyConfiguration> Ꮡvalue) => v1beta1_package.WithRollingUpdate⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛHTTPIngressPathApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressPathApplyConfiguration> WithPath(this ж<HTTPIngressPathApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithPath⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressPathApplyConfiguration> WithPathType(this ж<HTTPIngressPathApplyConfiguration> Ꮡb, extensionsv1beta1.PathType valueʗp) => v1beta1_package.WithPathType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressPathApplyConfiguration> WithBackend(this ж<HTTPIngressPathApplyConfiguration> Ꮡb, ж<IngressBackendApplyConfiguration> Ꮡvalue) => v1beta1_package.WithBackend⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛHTTPIngressRuleValueApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HTTPIngressRuleValueApplyConfiguration> WithPaths(this ж<HTTPIngressRuleValueApplyConfiguration> Ꮡb, params ꓸꓸꓸжHTTPIngressPathApplyConfiguration valuesʗp) => v1beta1_package.WithPaths⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛIPBlockApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPBlockApplyConfiguration> WithCIDR(this ж<IPBlockApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithCIDR⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<IPBlockApplyConfiguration> WithExcept(this ж<IPBlockApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithExcept⁔(Ꮡb, valuesʗp);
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
partial class v1beta1ᴛNetworkPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this NetworkPolicyApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithKind(this ж<NetworkPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithAPIVersion(this ж<NetworkPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithName(this ж<NetworkPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithGenerateName(this ж<NetworkPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithNamespace(this ж<NetworkPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithUID(this ж<NetworkPolicyApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithResourceVersion(this ж<NetworkPolicyApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithGeneration(this ж<NetworkPolicyApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithCreationTimestamp(this ж<NetworkPolicyApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithDeletionTimestamp(this ж<NetworkPolicyApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<NetworkPolicyApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithLabels(this ж<NetworkPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithAnnotations(this ж<NetworkPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithOwnerReferences(this ж<NetworkPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithFinalizers(this ж<NetworkPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref NetworkPolicyApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyApplyConfiguration> WithSpec(this ж<NetworkPolicyApplyConfiguration> Ꮡb, ж<NetworkPolicySpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref NetworkPolicyApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref NetworkPolicyApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref NetworkPolicyApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref NetworkPolicyApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛNetworkPolicyEgressRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyEgressRuleApplyConfiguration> WithPorts(this ж<NetworkPolicyEgressRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyPortApplyConfiguration valuesʗp) => v1beta1_package.WithPorts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyEgressRuleApplyConfiguration> WithTo(this ж<NetworkPolicyEgressRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyPeerApplyConfiguration valuesʗp) => v1beta1_package.WithTo⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛNetworkPolicyIngressRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyIngressRuleApplyConfiguration> WithPorts(this ж<NetworkPolicyIngressRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyPortApplyConfiguration valuesʗp) => v1beta1_package.WithPorts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyIngressRuleApplyConfiguration> WithFrom(this ж<NetworkPolicyIngressRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyPeerApplyConfiguration valuesʗp) => v1beta1_package.WithFrom⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛNetworkPolicyPeerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPeerApplyConfiguration> WithPodSelector(this ж<NetworkPolicyPeerApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithPodSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPeerApplyConfiguration> WithNamespaceSelector(this ж<NetworkPolicyPeerApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithNamespaceSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPeerApplyConfiguration> WithIPBlock(this ж<NetworkPolicyPeerApplyConfiguration> Ꮡb, ж<IPBlockApplyConfiguration> Ꮡvalue) => v1beta1_package.WithIPBlock⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛNetworkPolicyPortApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPortApplyConfiguration> WithProtocol(this ж<NetworkPolicyPortApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.Protocol valueʗp) => v1beta1_package.WithProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPortApplyConfiguration> WithPort(this ж<NetworkPolicyPortApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1beta1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicyPortApplyConfiguration> WithEndPort(this ж<NetworkPolicyPortApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithEndPort⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛNetworkPolicySpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicySpecApplyConfiguration> WithPodSelector(this ж<NetworkPolicySpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithPodSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicySpecApplyConfiguration> WithIngress(this ж<NetworkPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyIngressRuleApplyConfiguration valuesʗp) => v1beta1_package.WithIngress⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicySpecApplyConfiguration> WithEgress(this ж<NetworkPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyEgressRuleApplyConfiguration valuesʗp) => v1beta1_package.WithEgress⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<NetworkPolicySpecApplyConfiguration> WithPolicyTypes(this ж<NetworkPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta1ꓸPolicyType valuesʗp) => v1beta1_package.WithPolicyTypes⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛReplicaSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ReplicaSetApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithKind(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithAPIVersion(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithName(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithGenerateName(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithNamespace(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithUID(this ж<ReplicaSetApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithResourceVersion(this ж<ReplicaSetApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithGeneration(this ж<ReplicaSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithCreationTimestamp(this ж<ReplicaSetApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithDeletionTimestamp(this ж<ReplicaSetApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ReplicaSetApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithLabels(this ж<ReplicaSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithAnnotations(this ж<ReplicaSetApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithOwnerReferences(this ж<ReplicaSetApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithFinalizers(this ж<ReplicaSetApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ReplicaSetApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithSpec(this ж<ReplicaSetApplyConfiguration> Ꮡb, ж<ReplicaSetSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetApplyConfiguration> WithStatus(this ж<ReplicaSetApplyConfiguration> Ꮡb, ж<ReplicaSetStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ReplicaSetApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ReplicaSetApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ReplicaSetApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ReplicaSetApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛReplicaSetConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithType(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, extensionsv1beta1.ReplicaSetConditionType valueʗp) => v1beta1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithStatus(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1beta1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithLastTransitionTime(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithReason(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetConditionApplyConfiguration> WithMessage(this ж<ReplicaSetConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛReplicaSetSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithReplicas(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithMinReadySeconds(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithMinReadySeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithSelector(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetSpecApplyConfiguration> WithTemplate(this ж<ReplicaSetSpecApplyConfiguration> Ꮡb, ж<corev1.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛReplicaSetStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithFullyLabeledReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithFullyLabeledReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithReadyReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithReadyReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithAvailableReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithAvailableReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithTerminatingReplicas(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithTerminatingReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithObservedGeneration(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ReplicaSetStatusApplyConfiguration> WithConditions(this ж<ReplicaSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжReplicaSetConditionApplyConfiguration valuesʗp) => v1beta1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛRollbackConfigApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollbackConfigApplyConfiguration> WithRevision(this ж<RollbackConfigApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithRevision⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛRollingUpdateDaemonSetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDaemonSetApplyConfiguration> WithMaxUnavailable(this ж<RollingUpdateDaemonSetApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1beta1_package.WithMaxUnavailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDaemonSetApplyConfiguration> WithMaxSurge(this ж<RollingUpdateDaemonSetApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1beta1_package.WithMaxSurge⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛRollingUpdateDeploymentApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDeploymentApplyConfiguration> WithMaxUnavailable(this ж<RollingUpdateDeploymentApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1beta1_package.WithMaxUnavailable⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RollingUpdateDeploymentApplyConfiguration> WithMaxSurge(this ж<RollingUpdateDeploymentApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) => v1beta1_package.WithMaxSurge⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛScaleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ScaleApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithKind(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithAPIVersion(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithName(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithGenerateName(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithNamespace(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithUID(this ж<ScaleApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithResourceVersion(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithGeneration(this ж<ScaleApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithCreationTimestamp(this ж<ScaleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithDeletionTimestamp(this ж<ScaleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ScaleApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithLabels(this ж<ScaleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithAnnotations(this ж<ScaleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithOwnerReferences(this ж<ScaleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithFinalizers(this ж<ScaleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ScaleApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithSpec(this ж<ScaleApplyConfiguration> Ꮡb, extensionsv1beta1.ScaleSpec valueʗp) => v1beta1_package.WithSpec⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithStatus(this ж<ScaleApplyConfiguration> Ꮡb, extensionsv1beta1.ScaleStatus valueʗp) => v1beta1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ScaleApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ScaleApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ScaleApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ScaleApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
// </MethodForwarders>
