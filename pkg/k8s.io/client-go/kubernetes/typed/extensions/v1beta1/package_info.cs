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
using applyconfigurationsextensionsv1beta1 = go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using context = go.context_package;
using extensionsv1beta1 = go.k8s.io.api.extensions.v1beta1_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = go.k8s.io.client_go.rest_package;
using v1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = go.k8s.io.api.extensions.v1beta1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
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
[assembly: GoTypeAlias("DaemonSetExpansion", "object")]
[assembly: GoTypeAlias("IngressExpansion", "object")]
[assembly: GoTypeAlias("NetworkPolicyExpansion", "object")]
[assembly: GoTypeAlias("ReplicaSetExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<ExtensionsV1beta1Client, DaemonSetsGetter>(Pointer = true)]
[assembly: GoImplement<ExtensionsV1beta1Client, DeploymentsGetter>(Pointer = true)]
[assembly: GoImplement<ExtensionsV1beta1Client, ExtensionsV1beta1Interface>(Pointer = true)]
[assembly: GoImplement<ExtensionsV1beta1Client, IngressesGetter>(Pointer = true)]
[assembly: GoImplement<ExtensionsV1beta1Client, NetworkPoliciesGetter>(Pointer = true)]
[assembly: GoImplement<ExtensionsV1beta1Client, ReplicaSetsGetter>(Pointer = true)]
[assembly: GoImplement<daemonSets, DaemonSetInterface>(Pointer = true)]
[assembly: GoImplement<deployments, DeploymentInterface>(Pointer = true)]
[assembly: GoImplement<ingresses, IngressInterface>(Pointer = true)]
[assembly: GoImplement<networkPolicies, NetworkPolicyInterface>(Pointer = true)]
[assembly: GoImplement<replicaSets, ReplicaSetInterface>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/daemonset.go", "daemonset.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/deployment.go", "deployment.cs", "AD+KAYIADRzCggAAEqjCggAAFKqygpSCgoKmggAAEg==", "76-76:1;77-77:2", "", "65=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1;85=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8;95=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9;113=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/deployment_expansion.go", "deployment_expansion.cs", "ACJCsg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/extensions_client.go", "extensions_client.cs", "ACtWgqaCpoKmgqaCrKKCgoKClKqigoKCgpSqgoKClKiCpoKCgoKUgryigpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/ingress.go", "ingress.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/networkpolicy.go", "networkpolicy.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/extensions/v1beta1/replicaset.go", "replicaset.cs", "AD2KAYIADRzCggAAEqjCggAAFKqygpSCgoKmggAAEg==", "76-76:1;77-77:2", "", "63=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1;83=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8;93=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9;111=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.extensions;

using static global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using applyconfigurationsextensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using context = global::go.context_package;
using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/kubernetes/typed/extensions/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct daemonSets {}
    internal partial struct deployments {}
    internal partial struct ingresses {}
    internal partial struct networkPolicies {}
    internal partial struct replicaSets {}
    [GoLocalName("DaemonSetExpansion", Stored = typeof(object))] public partial interface DaemonSetExpansionᴅ {}
    public partial interface DaemonSetInterface {}
    public partial interface DaemonSetsGetter {}
    public partial interface DeploymentExpansion {}
    public partial interface DeploymentInterface {}
    public partial interface DeploymentsGetter {}
    public partial interface ExtensionsV1beta1Interface {}
    [GoLocalName("IngressExpansion", Stored = typeof(object))] public partial interface IngressExpansionᴅ {}
    public partial interface IngressInterface {}
    public partial interface IngressesGetter {}
    public partial interface NetworkPoliciesGetter {}
    [GoLocalName("NetworkPolicyExpansion", Stored = typeof(object))] public partial interface NetworkPolicyExpansionᴅ {}
    public partial interface NetworkPolicyInterface {}
    [GoLocalName("ReplicaSetExpansion", Stored = typeof(object))] public partial interface ReplicaSetExpansionᴅ {}
    public partial interface ReplicaSetInterface {}
    public partial interface ReplicaSetsGetter {}
    public partial struct ExtensionsV1beta1Client {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸapply() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.apply_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1beta1_package.ExtensionsV1beta1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛExtensionsV1beta1Client;
[GoMethodHost(typeof(v1beta1_package.deployments)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛdeployments;
[GoMethodHost(typeof(v1beta1_package.replicaSets)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛreplicaSets;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛExtensionsV1beta1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DaemonSetInterface DaemonSets(this ж<ExtensionsV1beta1Client> Ꮡc, @string @namespace) => v1beta1_package.DaemonSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static DeploymentInterface Deployments(this ж<ExtensionsV1beta1Client> Ꮡc, @string @namespace) => v1beta1_package.Deployments⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static IngressInterface Ingresses(this ж<ExtensionsV1beta1Client> Ꮡc, @string @namespace) => v1beta1_package.Ingresses⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NetworkPolicyInterface NetworkPolicies(this ж<ExtensionsV1beta1Client> Ꮡc, @string @namespace) => v1beta1_package.NetworkPolicies⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ReplicaSetInterface ReplicaSets(this ж<ExtensionsV1beta1Client> Ꮡc, @string @namespace) => v1beta1_package.ReplicaSets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<ExtensionsV1beta1Client> Ꮡc) => v1beta1_package.RESTClient⁔(Ꮡc);
}
partial class v1beta1ᴛdeployments {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<extensionsv1beta1.Scale> result, error err) GetScale(this ref deployments c, context.Context ctx, @string deploymentName, v1.GetOptions optionsʗp) => v1beta1_package.GetScale⁔(ref c, ctx, deploymentName, optionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<extensionsv1beta1.Scale> result, error err) UpdateScale(this ref deployments c, context.Context ctx, @string deploymentName, ж<extensionsv1beta1.Scale> Ꮡscale, v1.UpdateOptions optsʗp) => v1beta1_package.UpdateScale⁔(ref c, ctx, deploymentName, Ꮡscale, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<extensionsv1beta1.Scale> result, error err) ApplyScale(this ref deployments c, context.Context ctx, @string deploymentName, ж<applyconfigurationsextensionsv1beta1.ScaleApplyConfiguration> Ꮡscale, v1.ApplyOptions opts) => v1beta1_package.ApplyScale⁔(ref c, ctx, deploymentName, Ꮡscale, opts);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Rollback(this ref deployments c, context.Context ctx, ж<v1beta1.DeploymentRollback> ᏑdeploymentRollback, metav1.CreateOptions optsʗp) => v1beta1_package.Rollback⁔(ref c, ctx, ᏑdeploymentRollback, optsʗp);
}
partial class v1beta1ᴛreplicaSets {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<extensionsv1beta1.Scale> result, error err) GetScale(this ref replicaSets c, context.Context ctx, @string replicaSetName, v1.GetOptions optionsʗp) => v1beta1_package.GetScale⁔(ref c, ctx, replicaSetName, optionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<extensionsv1beta1.Scale> result, error err) UpdateScale(this ref replicaSets c, context.Context ctx, @string replicaSetName, ж<extensionsv1beta1.Scale> Ꮡscale, v1.UpdateOptions optsʗp) => v1beta1_package.UpdateScale⁔(ref c, ctx, replicaSetName, Ꮡscale, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<extensionsv1beta1.Scale> result, error err) ApplyScale(this ref replicaSets c, context.Context ctx, @string replicaSetName, ж<applyconfigurationsextensionsv1beta1.ScaleApplyConfiguration> Ꮡscale, v1.ApplyOptions opts) => v1beta1_package.ApplyScale⁔(ref c, ctx, replicaSetName, Ꮡscale, opts);
}
// </MethodForwarders>
