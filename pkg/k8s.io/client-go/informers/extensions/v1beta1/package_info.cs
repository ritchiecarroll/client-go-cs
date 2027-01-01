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
using extensionsv1beta1 = go.k8s.io.client_go.listers.extensions.v1beta1_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.extensions.v1beta1_package;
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
[assembly: GoTypeAlias("DaemonSetDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>")]
[assembly: GoTypeAlias("DaemonSetFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>")]
[assembly: GoTypeAlias("DaemonSetHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>")]
[assembly: GoTypeAlias("DaemonSetIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>")]
[assembly: GoTypeAlias("DaemonSetIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>")]
[assembly: GoTypeAlias("DeletedDaemonSet", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>")]
[assembly: GoTypeAlias("DeletedDeployment", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>")]
[assembly: GoTypeAlias("DeletedIngress", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>>>")]
[assembly: GoTypeAlias("DeletedNetworkPolicy", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("DeletedReplicaSet", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>>>")]
[assembly: GoTypeAlias("DeploymentDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>")]
[assembly: GoTypeAlias("DeploymentFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>")]
[assembly: GoTypeAlias("DeploymentHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>")]
[assembly: GoTypeAlias("DeploymentIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>")]
[assembly: GoTypeAlias("DeploymentIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>")]
[assembly: GoTypeAlias("IngressDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>>>")]
[assembly: GoTypeAlias("IngressIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.Ingress>>")]
[assembly: GoTypeAlias("NetworkPolicyDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>")]
[assembly: GoTypeAlias("NetworkPolicyIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>")]
[assembly: GoTypeAlias("ReplicaSetDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>>>")]
[assembly: GoTypeAlias("ReplicaSetFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>>>")]
[assembly: GoTypeAlias("ReplicaSetHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>>>")]
[assembly: GoTypeAlias("ReplicaSetIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>>>")]
[assembly: GoTypeAlias("ReplicaSetIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<daemonSetInformer, TypedDaemonSetInformer>(Pointer = true)]
[assembly: GoImplement<daemonSetTypedInformerAdapter, DaemonSetInformer>(Promoted = true)]
[assembly: GoImplement<daemonSetTypedInformerAdapter, DaemonSetInformer>]
[assembly: GoImplement<daemonSetTypedInformerAdapter, TypedDaemonSetInformer>(Pointer = true)]
[assembly: GoImplement<deploymentInformer, TypedDeploymentInformer>(Pointer = true)]
[assembly: GoImplement<deploymentTypedInformerAdapter, DeploymentInformer>(Promoted = true)]
[assembly: GoImplement<deploymentTypedInformerAdapter, DeploymentInformer>]
[assembly: GoImplement<deploymentTypedInformerAdapter, TypedDeploymentInformer>(Pointer = true)]
[assembly: GoImplement<ingressInformer, TypedIngressInformer>(Pointer = true)]
[assembly: GoImplement<ingressTypedInformerAdapter, IngressInformer>(Promoted = true)]
[assembly: GoImplement<ingressTypedInformerAdapter, IngressInformer>]
[assembly: GoImplement<ingressTypedInformerAdapter, TypedIngressInformer>(Pointer = true)]
[assembly: GoImplement<networkPolicyInformer, TypedNetworkPolicyInformer>(Pointer = true)]
[assembly: GoImplement<networkPolicyTypedInformerAdapter, NetworkPolicyInformer>(Promoted = true)]
[assembly: GoImplement<networkPolicyTypedInformerAdapter, NetworkPolicyInformer>]
[assembly: GoImplement<networkPolicyTypedInformerAdapter, TypedNetworkPolicyInformer>(Pointer = true)]
[assembly: GoImplement<replicaSetInformer, TypedReplicaSetInformer>(Pointer = true)]
[assembly: GoImplement<replicaSetTypedInformerAdapter, ReplicaSetInformer>(Promoted = true)]
[assembly: GoImplement<replicaSetTypedInformerAdapter, ReplicaSetInformer>]
[assembly: GoImplement<replicaSetTypedInformerAdapter, TypedReplicaSetInformer>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/extensions/v1beta1/daemonset.go", "daemonset.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/extensions/v1beta1/deployment.go", "deployment.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/extensions/v1beta1/ingress.go", "ingress.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/extensions/v1beta1/interface.go", "interface.cs", "ACRcgqiCqIKogqiCqII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/extensions/v1beta1/networkpolicy.go", "networkpolicy.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/extensions/v1beta1/replicaset.go", "replicaset.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.extensions;

using static global::go.k8s.io.client_go.informers.extensions.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.listers.extensions.v1beta1_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using time = global::go.time_package;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/informers/extensions/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct daemonSetInformer {}
    internal partial struct daemonSetTypedInformerAdapter {}
    internal partial struct deploymentInformer {}
    internal partial struct deploymentTypedInformerAdapter {}
    internal partial struct ingressInformer {}
    internal partial struct ingressTypedInformerAdapter {}
    internal partial struct networkPolicyInformer {}
    internal partial struct networkPolicyTypedInformerAdapter {}
    internal partial struct replicaSetInformer {}
    internal partial struct replicaSetTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("DaemonSetIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>))] public partial interface DaemonSetIndexInformerᴅ {}
    public partial interface DaemonSetInformer {}
    [GoLocalName("DeploymentIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.Deployment>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.Deployment>>>))] public partial interface DeploymentIndexInformerᴅ {}
    public partial interface DeploymentInformer {}
    [GoLocalName("IngressIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.Ingress>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.Ingress>>>))] public partial interface IngressIndexInformerᴅ {}
    public partial interface IngressInformer {}
    public partial interface Interface {}
    [GoLocalName("NetworkPolicyIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>))] public partial interface NetworkPolicyIndexInformerᴅ {}
    public partial interface NetworkPolicyInformer {}
    [GoLocalName("ReplicaSetIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.extensions.v1beta1_package.ReplicaSet>>>))] public partial interface ReplicaSetIndexInformerᴅ {}
    public partial interface ReplicaSetInformer {}
    public partial interface TypedDaemonSetInformer {}
    public partial interface TypedDeploymentInformer {}
    public partial interface TypedIngressInformer {}
    public partial interface TypedNetworkPolicyInformer {}
    public partial interface TypedReplicaSetInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.extensions.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸextensionsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.extensions.v1beta1_package));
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
[GoMethodHost(typeof(v1beta1_package.daemonSetInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛdaemonSetInformer;
[GoMethodHost(typeof(v1beta1_package.daemonSetTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛdaemonSetTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.deploymentInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛdeploymentInformer;
[GoMethodHost(typeof(v1beta1_package.deploymentTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛdeploymentTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.ingressInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛingressInformer;
[GoMethodHost(typeof(v1beta1_package.ingressTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛingressTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.networkPolicyInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛnetworkPolicyInformer;
[GoMethodHost(typeof(v1beta1_package.networkPolicyTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛnetworkPolicyTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.replicaSetInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛreplicaSetInformer;
[GoMethodHost(typeof(v1beta1_package.replicaSetTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛreplicaSetTypedInformerAdapter;
[GoMethodHost(typeof(v1beta1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛdaemonSetInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref daemonSetInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<daemonSetInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static DaemonSetIndexInformer TypedInformer(this ж<daemonSetInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static extensionsv1beta1.DaemonSetLister Lister(this ж<daemonSetInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛdaemonSetTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DaemonSetIndexInformer TypedInformer(this ref daemonSetTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛdeploymentInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref deploymentInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<deploymentInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static DeploymentIndexInformer TypedInformer(this ж<deploymentInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static extensionsv1beta1.DeploymentLister Lister(this ж<deploymentInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛdeploymentTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static DeploymentIndexInformer TypedInformer(this ref deploymentTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛingressInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref ingressInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<ingressInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static IngressIndexInformer TypedInformer(this ж<ingressInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static extensionsv1beta1.IngressLister Lister(this ж<ingressInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛingressTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static IngressIndexInformer TypedInformer(this ref ingressTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛnetworkPolicyInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref networkPolicyInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<networkPolicyInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static NetworkPolicyIndexInformer TypedInformer(this ж<networkPolicyInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static extensionsv1beta1.NetworkPolicyLister Lister(this ж<networkPolicyInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛnetworkPolicyTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static NetworkPolicyIndexInformer TypedInformer(this ref networkPolicyTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛreplicaSetInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref replicaSetInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1beta1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<replicaSetInformer> Ꮡf) => v1beta1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ReplicaSetIndexInformer TypedInformer(this ж<replicaSetInformer> Ꮡf) => v1beta1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static extensionsv1beta1.ReplicaSetLister Lister(this ж<replicaSetInformer> Ꮡf) => v1beta1_package.Lister⁔(Ꮡf);
}
partial class v1beta1ᴛreplicaSetTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ReplicaSetIndexInformer TypedInformer(this ref replicaSetTypedInformerAdapter a) => v1beta1_package.TypedInformer⁔(ref a);
}
partial class v1beta1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedDaemonSetInformer DaemonSets(this ref version v) => v1beta1_package.DaemonSets⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedDeploymentInformer Deployments(this ref version v) => v1beta1_package.Deployments⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedIngressInformer Ingresses(this ref version v) => v1beta1_package.Ingresses⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedNetworkPolicyInformer NetworkPolicies(this ref version v) => v1beta1_package.NetworkPolicies⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedReplicaSetInformer ReplicaSets(this ref version v) => v1beta1_package.ReplicaSets⁔(ref v);
}
// </MethodForwarders>
