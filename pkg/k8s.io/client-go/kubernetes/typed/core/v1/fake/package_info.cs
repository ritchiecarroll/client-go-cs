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
using authenticationv1 = go.k8s.io.api.authentication.v1_package;
using autoscalingv1 = go.k8s.io.api.autoscaling.v1_package;
using context = go.context_package;
using fields = go.k8s.io.apimachinery.pkg.fields_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using policyv1 = go.k8s.io.api.policy.v1_package;
using policyv1beta1 = go.k8s.io.api.policy.v1beta1_package;
using rest = go.k8s.io.client_go.rest_package;
using restclient = go.k8s.io.client_go.rest_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.core.v1.fake_package;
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
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<fakeComponentStatuses, go.k8s.io.client_go.kubernetes.typed.core.v1_package.ComponentStatusInterface>(Pointer = true)]
[assembly: GoImplement<fakeConfigMaps, go.k8s.io.client_go.kubernetes.typed.core.v1_package.ConfigMapInterface>(Pointer = true)]
[assembly: GoImplement<fakeEndpoints, go.k8s.io.client_go.kubernetes.typed.core.v1_package.EndpointsInterface>(Pointer = true)]
[assembly: GoImplement<fakeEvents, go.k8s.io.client_go.kubernetes.typed.core.v1_package.EventInterface>(Pointer = true)]
[assembly: GoImplement<fakeLimitRanges, go.k8s.io.client_go.kubernetes.typed.core.v1_package.LimitRangeInterface>(Pointer = true)]
[assembly: GoImplement<fakeNamespaces, go.k8s.io.client_go.kubernetes.typed.core.v1_package.NamespaceInterface>(Pointer = true)]
[assembly: GoImplement<fakeNodes, go.k8s.io.client_go.kubernetes.typed.core.v1_package.NodeInterface>(Pointer = true)]
[assembly: GoImplement<fakePersistentVolumeClaims, go.k8s.io.client_go.kubernetes.typed.core.v1_package.PersistentVolumeClaimInterface>(Pointer = true)]
[assembly: GoImplement<fakePersistentVolumes, go.k8s.io.client_go.kubernetes.typed.core.v1_package.PersistentVolumeInterface>(Pointer = true)]
[assembly: GoImplement<fakePodTemplates, go.k8s.io.client_go.kubernetes.typed.core.v1_package.PodTemplateInterface>(Pointer = true)]
[assembly: GoImplement<fakePods, go.k8s.io.client_go.kubernetes.typed.core.v1_package.PodInterface>(Pointer = true)]
[assembly: GoImplement<fakeReplicationControllers, go.k8s.io.client_go.kubernetes.typed.core.v1_package.ReplicationControllerInterface>(Pointer = true)]
[assembly: GoImplement<fakeResourceQuotas, go.k8s.io.client_go.kubernetes.typed.core.v1_package.ResourceQuotaInterface>(Pointer = true)]
[assembly: GoImplement<fakeSecrets, go.k8s.io.client_go.kubernetes.typed.core.v1_package.SecretInterface>(Pointer = true)]
[assembly: GoImplement<fakeServiceAccounts, go.k8s.io.client_go.kubernetes.typed.core.v1_package.ServiceAccountInterface>(Pointer = true)]
[assembly: GoImplement<fakeServices, go.k8s.io.client_go.kubernetes.typed.core.v1_package.ServiceInterface>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.CreateActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.GenericActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.GetActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.ListActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.PatchActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.ProxyGetActionImpl, go.k8s.io.client_go.testing_package.Action>]
[assembly: GoImplement<go.k8s.io.client_go.testing_package.UpdateActionImpl, go.k8s.io.client_go.testing_package.Action>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ComponentStatusList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ConfigMapList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.EndpointsList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.EventList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.LimitRangeList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.NamespaceList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.NodeList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.PersistentVolumeClaimList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.PersistentVolumeList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.PodList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.PodTemplateList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ReplicationControllerList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ResourceQuotaList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.SecretList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ServiceAccountList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ServiceList))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.runtime_package.Unknown))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_componentstatus.go", "fake_componentstatus.cs", "ACFEogAKELY=", "41-41:1;42-42:2;43-43:3;44-44:4;45-47:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_configmap.go", "fake_configmap.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_core_client.go", "fake_core_client.cs", "ABw+gqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqqCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_endpoints.go", "fake_endpoints.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_event.go", "fake_event.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_event_expansion.go", "fake_event_expansion.cs", "ACE+gqaCgoKUlIKCpqyCqIKCgpSUgoKmroKqpIKCgpSUgoKmrIKogoKClJSCgqamgoKClII=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_limitrange.go", "fake_limitrange.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_namespace.go", "fake_namespace.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_namespace_expansion.go", "fake_namespace_expansion.cs", "AB02goKCgoKUgoKm")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_node.go", "fake_node.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_node_expansion.go", "fake_node_expansion.cs", "AB04hIK0gqY=", "", "", "32=Resource/1/1/1,NewRootPatchSubresourceAction/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_persistentvolume.go", "fake_persistentvolume.cs", "ACFEogAKELY=", "41-41:1;42-42:2;43-43:3;44-44:4;45-47:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_persistentvolumeclaim.go", "fake_persistentvolumeclaim.cs", "ACFEogAKELo=", "41-41:1;42-42:2;43-43:3;44-46:4;47-49:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_pod.go", "fake_pod.cs", "ACVMogAKELTeooLGgpSoooLGgpQ=", "45-45:1;46-46:2;47-47:3;48-48:4;49-49:5", "", "41=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;66=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;81=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_pod_expansion.go", "fake_pod_expansion.cs", "AC5KooKCgoKClIKmosaClKaCgoKCgoKUgoKCgoKClLi0gpS43KaCpoKCgoKCgpSCpoKCgoKCgpSCpoI=", "80-89:1", "", "64=Resource/1/1/1,Namespace/1/1/1,NewGetSubresourceAction/1/1/1,Invokes/1/1/1;95=CreateHTTPClient/1/1/1,WithoutConversion/1/1/11,Kind/1/1/12,GroupVersion/1/1/12,Namespace/1/1/13,Sprintf/1/1/13;102=NewReader/1/1/2,NopCloser/1/1/2")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_podtemplate.go", "fake_podtemplate.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_replicationcontroller.go", "fake_replicationcontroller.cs", "ACZOogAKELoABRCigsaClKiigsaClA==", "46-46:1;47-47:2;48-48:3;49-51:4;52-54:5", "", "42=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;67=Resource/1/1/1,Namespace/1/1/1,NewGetSubresourceActionWithOptions/1/1/1,Invokes/1/1/1;82=Resource/1/1/1,Namespace/1/1/1,NewUpdateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_resourcequota.go", "fake_resourcequota.cs", "ACFEogAKELY=", "41-41:1;42-42:2;43-43:3;44-44:4;45-47:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_secret.go", "fake_secret.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_service.go", "fake_service.cs", "ACFEogAKELQ=", "41-41:1;42-42:2;43-43:3;44-44:4;45-45:5", "", "37=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_service_expansion.go", "fake_service_expansion.cs", "ABswgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/fake/fake_serviceaccount.go", "fake_serviceaccount.cs", "ACZOogAKELYABRCigsaClA==", "46-46:1;47-47:2;48-48:3;49-49:4;50-52:5", "", "42=WithResource/1/1/4,WithKind/1/1/5,NewFakeClientWithListAndApply/1/1/1;67=Resource/1/1/1,Namespace/1/1/1,NewCreateSubresourceActionWithOptions/1/1/1,Invokes/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using static global::go.k8s.io.client_go.kubernetes.typed.core.v1.fake_package;
using authenticationv1 = global::go.k8s.io.api.authentication.v1_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using context = global::go.context_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using policyv1 = global::go.k8s.io.api.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("fake", ImportPath = "k8s.io/client-go/kubernetes/typed/core/v1/fake")]
public static partial class fake_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct fakeComponentStatuses {}
    internal partial struct fakeConfigMaps {}
    internal partial struct fakeEndpoints {}
    internal partial struct fakeEvents {}
    internal partial struct fakeLimitRanges {}
    internal partial struct fakeNamespaces {}
    internal partial struct fakeNodes {}
    internal partial struct fakePersistentVolumeClaims {}
    internal partial struct fakePersistentVolumes {}
    internal partial struct fakePodTemplates {}
    internal partial struct fakePods {}
    internal partial struct fakeReplicationControllers {}
    internal partial struct fakeResourceQuotas {}
    internal partial struct fakeSecrets {}
    internal partial struct fakeServiceAccounts {}
    internal partial struct fakeServices {}
    public partial struct FakeCoreV1 {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.authentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrestꓸfake() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest.fake_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtesting() => builtin.initPackage(typeof(global::go.k8s.io.client_go.testing_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(fake_package.FakeCoreV1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛFakeCoreV1;
[GoMethodHost(typeof(fake_package.fakeEvents)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeEvents;
[GoMethodHost(typeof(fake_package.fakeNamespaces)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeNamespaces;
[GoMethodHost(typeof(fake_package.fakeNodes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeNodes;
[GoMethodHost(typeof(fake_package.fakePods)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakePods;
[GoMethodHost(typeof(fake_package.fakeReplicationControllers)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeReplicationControllers;
[GoMethodHost(typeof(fake_package.fakeServiceAccounts)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeServiceAccounts;
[GoMethodHost(typeof(fake_package.fakeServices)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class fakeᴛfakeServices;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class fakeᴛFakeCoreV1 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.ComponentStatusInterface ComponentStatuses(this ж<FakeCoreV1> Ꮡc) => fake_package.ComponentStatuses⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.ConfigMapInterface ConfigMaps(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.ConfigMaps⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.EndpointsInterface Endpoints(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.Endpoints⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.EventInterface Events(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.Events⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.LimitRangeInterface LimitRanges(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.LimitRanges⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.NamespaceInterface Namespaces(this ж<FakeCoreV1> Ꮡc) => fake_package.Namespaces⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.NodeInterface Nodes(this ж<FakeCoreV1> Ꮡc) => fake_package.Nodes⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.PersistentVolumeInterface PersistentVolumes(this ж<FakeCoreV1> Ꮡc) => fake_package.PersistentVolumes⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.PersistentVolumeClaimInterface PersistentVolumeClaims(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.PersistentVolumeClaims⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.PodInterface Pods(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.Pods⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.PodTemplateInterface PodTemplates(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.PodTemplates⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.ReplicationControllerInterface ReplicationControllers(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.ReplicationControllers⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.ResourceQuotaInterface ResourceQuotas(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.ResourceQuotas⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.SecretInterface Secrets(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.Secrets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.ServiceInterface Services(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.Services⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package.ServiceAccountInterface ServiceAccounts(this ж<FakeCoreV1> Ꮡc, @string @namespace) => fake_package.ServiceAccounts⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ref FakeCoreV1 c) => fake_package.RESTClient⁔(ref c);
}
partial class fakeᴛfakeEvents {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Event>, error) CreateWithEventNamespace(this ref fakeEvents c, ж<global::go.k8s.io.api.core.v1_package.Event> Ꮡevent) => fake_package.CreateWithEventNamespace⁔(ref c, Ꮡevent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Event>, error) CreateWithEventNamespaceWithContext(this ref fakeEvents c, context.Context _, ж<global::go.k8s.io.api.core.v1_package.Event> Ꮡevent) => fake_package.CreateWithEventNamespaceWithContext⁔(ref c, _, Ꮡevent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Event>, error) UpdateWithEventNamespace(this ref fakeEvents c, ж<global::go.k8s.io.api.core.v1_package.Event> Ꮡevent) => fake_package.UpdateWithEventNamespace⁔(ref c, Ꮡevent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Event>, error) UpdateWithEventNamespaceWithContext(this ref fakeEvents c, context.Context _, ж<global::go.k8s.io.api.core.v1_package.Event> Ꮡevent) => fake_package.UpdateWithEventNamespaceWithContext⁔(ref c, _, Ꮡevent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Event>, error) PatchWithEventNamespace(this ref fakeEvents c, ж<global::go.k8s.io.api.core.v1_package.Event> Ꮡevent, slice<byte> data) => fake_package.PatchWithEventNamespace⁔(ref c, Ꮡevent, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Event>, error) PatchWithEventNamespaceWithContext(this ref fakeEvents c, context.Context _, ж<global::go.k8s.io.api.core.v1_package.Event> Ꮡevent, slice<byte> data) => fake_package.PatchWithEventNamespaceWithContext⁔(ref c, _, Ꮡevent, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.EventList>, error) Search(this ref fakeEvents c, ж<runtime.Scheme> Ꮡscheme, runtime.Object objOrRef) => fake_package.Search⁔(ref c, Ꮡscheme, objOrRef);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.EventList>, error) SearchWithContext(this ref fakeEvents c, context.Context _, ж<runtime.Scheme> Ꮡscheme, runtime.Object objOrRef) => fake_package.SearchWithContext⁔(ref c, _, Ꮡscheme, objOrRef);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fields.Selector GetFieldSelector(this ref fakeEvents c, ж<@string> ᏑinvolvedObjectName, ж<@string> ᏑinvolvedObjectNamespace, ж<@string> ᏑinvolvedObjectKind, ж<@string> ᏑinvolvedObjectUID) => fake_package.GetFieldSelector⁔(ref c, ᏑinvolvedObjectName, ᏑinvolvedObjectNamespace, ᏑinvolvedObjectKind, ᏑinvolvedObjectUID);
}
partial class fakeᴛfakeNamespaces {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Namespace>, error) ΔFinalize(this ref fakeNamespaces c, context.Context ctx, ж<global::go.k8s.io.api.core.v1_package.Namespace> Ꮡnamespace, metav1.UpdateOptions opts) => fake_package.ΔFinalize⁔(ref c, ctx, Ꮡnamespace, opts);
}
partial class fakeᴛfakeNodes {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Node>, error) PatchStatus(this ref fakeNodes c, context.Context _, @string nodeName, slice<byte> data) => fake_package.PatchStatus⁔(ref c, _, nodeName, data);
}
partial class fakeᴛfakePods {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Pod> result, error err) UpdateEphemeralContainers(this ref fakePods c, context.Context ctx, @string podName, ж<global::go.k8s.io.api.core.v1_package.Pod> Ꮡpod, metav1.UpdateOptions opts) => fake_package.UpdateEphemeralContainers⁔(ref c, ctx, podName, Ꮡpod, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Pod> result, error err) UpdateResize(this ref fakePods c, context.Context ctx, @string podName, ж<global::go.k8s.io.api.core.v1_package.Pod> Ꮡpod, metav1.UpdateOptions opts) => fake_package.UpdateResize⁔(ref c, ctx, podName, Ꮡpod, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Bind(this ref fakePods c, context.Context ctx, ж<global::go.k8s.io.api.core.v1_package.Binding> Ꮡbinding, metav1.CreateOptions opts) => fake_package.Bind⁔(ref c, ctx, Ꮡbinding, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<global::go.k8s.io.api.core.v1_package.Binding> result, error err) GetBinding(this ref fakePods c, @string name) => fake_package.GetBinding⁔(ref c, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<restclient.Request> GetLogs(this ref fakePods c, @string name, ж<global::go.k8s.io.api.core.v1_package.PodLogOptions> Ꮡopts) => fake_package.GetLogs⁔(ref c, name, Ꮡopts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Evict(this ref fakePods c, context.Context ctx, ж<policyv1beta1.Eviction> Ꮡeviction) => fake_package.Evict⁔(ref c, ctx, Ꮡeviction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error EvictV1(this ref fakePods c, context.Context ctx, ж<policyv1.Eviction> Ꮡeviction) => fake_package.EvictV1⁔(ref c, ctx, Ꮡeviction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error EvictV1beta1(this ref fakePods c, context.Context ctx, ж<policyv1beta1.Eviction> Ꮡeviction) => fake_package.EvictV1beta1⁔(ref c, ctx, Ꮡeviction);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static restclient.ResponseWrapper ProxyGet(this ref fakePods c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) => fake_package.ProxyGet⁔(ref c, scheme, name, port, path, @params);
}
partial class fakeᴛfakeReplicationControllers {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) GetScale(this ref fakeReplicationControllers c, context.Context ctx, @string replicationControllerName, metav1.GetOptions options) => fake_package.GetScale⁔(ref c, ctx, replicationControllerName, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale(this ref fakeReplicationControllers c, context.Context ctx, @string replicationControllerName, ж<autoscalingv1.Scale> Ꮡscale, metav1.UpdateOptions opts) => fake_package.UpdateScale⁔(ref c, ctx, replicationControllerName, Ꮡscale, opts);
}
partial class fakeᴛfakeServiceAccounts {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<authenticationv1.TokenRequest> result, error err) CreateToken(this ref fakeServiceAccounts c, context.Context ctx, @string serviceAccountName, ж<authenticationv1.TokenRequest> ᏑtokenRequest, metav1.CreateOptions opts) => fake_package.CreateToken⁔(ref c, ctx, serviceAccountName, ᏑtokenRequest, opts);
}
partial class fakeᴛfakeServices {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static restclient.ResponseWrapper ProxyGet(this ref fakeServices c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) => fake_package.ProxyGet⁔(ref c, scheme, name, port, path, @params);
}
// </MethodForwarders>
