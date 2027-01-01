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
using corev1 = go.k8s.io.api.core.v1_package;
using fields = go.k8s.io.apimachinery.pkg.fields_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using policyv1 = go.k8s.io.api.policy.v1_package;
using policyv1beta1 = go.k8s.io.api.policy.v1beta1_package;
using rest = go.k8s.io.client_go.rest_package;
using restclient = go.k8s.io.client_go.rest_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = go.k8s.io.api.core.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.core.v1_package;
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
[assembly: GoTypeAlias("ComponentStatusExpansion", "object")]
[assembly: GoTypeAlias("ConfigMapExpansion", "object")]
[assembly: GoTypeAlias("EndpointsExpansion", "object")]
[assembly: GoTypeAlias("LimitRangeExpansion", "object")]
[assembly: GoTypeAlias("PersistentVolumeClaimExpansion", "object")]
[assembly: GoTypeAlias("PersistentVolumeExpansion", "object")]
[assembly: GoTypeAlias("PodTemplateExpansion", "object")]
[assembly: GoTypeAlias("ReplicationControllerExpansion", "object")]
[assembly: GoTypeAlias("ResourceQuotaExpansion", "object")]
[assembly: GoTypeAlias("SecretExpansion", "object")]
[assembly: GoTypeAlias("ServiceAccountExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<CoreV1Client, ComponentStatusesGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, ConfigMapsGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, CoreV1Interface>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, EndpointsGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, EventsGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, LimitRangesGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, NamespacesGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, NodesGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, PersistentVolumeClaimsGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, PersistentVolumesGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, PodTemplatesGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, PodsGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, ReplicationControllersGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, ResourceQuotasGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, SecretsGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, ServiceAccountsGetter>(Pointer = true)]
[assembly: GoImplement<CoreV1Client, ServicesGetter>(Pointer = true)]
[assembly: GoImplement<componentStatuses, ComponentStatusInterface>(Pointer = true)]
[assembly: GoImplement<configMaps, ConfigMapInterface>(Pointer = true)]
[assembly: GoImplement<endpoints, EndpointsInterface>(Pointer = true)]
[assembly: GoImplement<events, EventInterface>(Pointer = true)]
[assembly: GoImplement<limitRanges, LimitRangeInterface>(Pointer = true)]
[assembly: GoImplement<namespaces, NamespaceInterface>(Pointer = true)]
[assembly: GoImplement<nodes, NodeInterface>(Pointer = true)]
[assembly: GoImplement<persistentVolumeClaims, PersistentVolumeClaimInterface>(Pointer = true)]
[assembly: GoImplement<persistentVolumes, PersistentVolumeInterface>(Pointer = true)]
[assembly: GoImplement<podTemplates, PodTemplateInterface>(Pointer = true)]
[assembly: GoImplement<pods, PodInterface>(Pointer = true)]
[assembly: GoImplement<replicationControllers, ReplicationControllerInterface>(Pointer = true)]
[assembly: GoImplement<resourceQuotas, ResourceQuotaInterface>(Pointer = true)]
[assembly: GoImplement<secrets, SecretInterface>(Pointer = true)]
[assembly: GoImplement<serviceAccounts, ServiceAccountInterface>(Pointer = true)]
[assembly: GoImplement<services, ServiceInterface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ObjectReference))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/componentstatus.go", "componentstatus.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/configmap.go", "configmap.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/core_client.go", "core_client.cs", "ADZsgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqaCpoKmgqyigoKCgpSqooKCgoKUqoKCgpSogqaCgoKClIK8ooKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/endpoints.go", "endpoints.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/event.go", "event.cs", "ADZ2gg==", "66-66:1;67-67:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/event_expansion.go", "event_expansion.cs", "ACyIAYKuooKkgowAAhSCAAIQooKkgo4AAhSCAAIQooKkgo4AAhCCrIKCgpSCpIKCgpSCgoKUgqrSgoKUgpSClIKUqoIABhCCpoKmgg==", "", "", "57=NamespaceIfScoped/1/1/1,Resource/1/1/2,Body/1/1/3,Do/1/1/4,Into/1/1/5;73=NamespaceIfScoped/1/1/1,Resource/1/1/2,Name/1/1/3,Body/1/1/4,Do/1/1/5,Into/1/1/6;89=NamespaceIfScoped/1/1/1,Resource/1/1/2,Name/1/1/3,Body/1/1/4,Do/1/1/5,Into/1/1/6")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/limitrange.go", "limitrange.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/namespace.go", "namespace.cs", "ADd8gg==", "69-69:1;70-70:2", "", "57=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/namespace_expansion.go", "namespace_expansion.cs", "ACBC0oKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/node.go", "node.cs", "ADh+gg==", "70-70:1;71-71:2", "", "58=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/node_expansion.go", "node_expansion.cs", "ACBGgoKO", "", "", "35=Resource/1/1/1,Name/1/1/2,SubResource/1/1/3,Body/1/1/4,Do/1/1/5,Into/1/1/6")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/persistentvolume.go", "persistentvolume.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/persistentvolumeclaim.go", "persistentvolumeclaim.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/pod.go", "pod.cs", "ADuEAYIADRzCggAAFKjCggAAFA==", "73-73:1;74-74:2", "", "61=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1;81=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9;91=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/pod_expansion.go", "pod_expansion.cs", "ACxisqyipqKmoqiCqIKMgpQ=", "", "", "75=GetNamespace/1/1/1,Namespace/1/1/1,Resource/1/1/2,SubResource/1/1/3,JoinSchemeNamePort/1/1/4,Name/1/1/4,Suffix/1/1/5")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/podtemplate.go", "podtemplate.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/replicationcontroller.go", "replicationcontroller.cs", "ADqGAYIADRzCggAAEqjCggAAFA==", "74-74:1;75-75:2", "", "60=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1;80=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Do/1/1/7,Into/1/1/8;90=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/resourcequota.go", "resourcequota.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/secret.go", "secret.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/service.go", "service.cs", "ADd8gg==", "69-69:1;70-70:2", "", "57=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/service_expansion.go", "service_expansion.cs", "AB48goyClA==", "", "", "32=GetNamespace/1/1/1,Namespace/1/1/1,Resource/1/1/2,SubResource/1/1/3,JoinSchemeNamePort/1/1/4,Name/1/1/4,Suffix/1/1/5")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/core/v1/serviceaccount.go", "serviceaccount.cs", "ADd8ggANHMKCAAAU", "69-69:1;70-70:2", "", "57=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1;77=UseProtobufAsDefault/1/1/1,GetNamespace/1/1/2,Namespace/1/1/2,Resource/1/1/3,Name/1/1/4,SubResource/1/1/5,VersionedParams/1/1/6,Body/1/1/7,Do/1/1/8,Into/1/1/9")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.core;

using static global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using authenticationv1 = global::go.k8s.io.api.authentication.v1_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using context = global::go.context_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using policyv1 = global::go.k8s.io.api.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.api.core.v1_package;

[GoPackage("v1", ImportPath = "k8s.io/client-go/kubernetes/typed/core/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct componentStatuses {}
    internal partial struct configMaps {}
    internal partial struct endpoints {}
    internal partial struct events {}
    internal partial struct limitRanges {}
    internal partial struct namespaces {}
    internal partial struct nodes {}
    internal partial struct persistentVolumeClaims {}
    internal partial struct persistentVolumes {}
    internal partial struct podTemplates {}
    internal partial struct pods {}
    internal partial struct replicationControllers {}
    internal partial struct resourceQuotas {}
    internal partial struct secrets {}
    internal partial struct serviceAccounts {}
    internal partial struct services {}
    [GoLocalName("ComponentStatusExpansion", Stored = typeof(object))] public partial interface ComponentStatusExpansionᴅ {}
    public partial interface ComponentStatusInterface {}
    public partial interface ComponentStatusesGetter {}
    [GoLocalName("ConfigMapExpansion", Stored = typeof(object))] public partial interface ConfigMapExpansionᴅ {}
    public partial interface ConfigMapInterface {}
    public partial interface ConfigMapsGetter {}
    public partial interface CoreV1Interface {}
    [GoLocalName("EndpointsExpansion", Stored = typeof(object))] public partial interface EndpointsExpansionᴅ {}
    public partial interface EndpointsGetter {}
    public partial interface EndpointsInterface {}
    public partial interface EventExpansion {}
    public partial interface EventInterface {}
    public partial interface EventsGetter {}
    [GoLocalName("LimitRangeExpansion", Stored = typeof(object))] public partial interface LimitRangeExpansionᴅ {}
    public partial interface LimitRangeInterface {}
    public partial interface LimitRangesGetter {}
    public partial interface NamespaceExpansion {}
    public partial interface NamespaceInterface {}
    public partial interface NamespacesGetter {}
    public partial interface NodeExpansion {}
    public partial interface NodeInterface {}
    public partial interface NodesGetter {}
    [GoLocalName("PersistentVolumeClaimExpansion", Stored = typeof(object))] public partial interface PersistentVolumeClaimExpansionᴅ {}
    public partial interface PersistentVolumeClaimInterface {}
    public partial interface PersistentVolumeClaimsGetter {}
    [GoLocalName("PersistentVolumeExpansion", Stored = typeof(object))] public partial interface PersistentVolumeExpansionᴅ {}
    public partial interface PersistentVolumeInterface {}
    public partial interface PersistentVolumesGetter {}
    public partial interface PodExpansion {}
    public partial interface PodInterface {}
    [GoLocalName("PodTemplateExpansion", Stored = typeof(object))] public partial interface PodTemplateExpansionᴅ {}
    public partial interface PodTemplateInterface {}
    public partial interface PodTemplatesGetter {}
    public partial interface PodsGetter {}
    [GoLocalName("ReplicationControllerExpansion", Stored = typeof(object))] public partial interface ReplicationControllerExpansionᴅ {}
    public partial interface ReplicationControllerInterface {}
    public partial interface ReplicationControllersGetter {}
    [GoLocalName("ResourceQuotaExpansion", Stored = typeof(object))] public partial interface ResourceQuotaExpansionᴅ {}
    public partial interface ResourceQuotaInterface {}
    public partial interface ResourceQuotasGetter {}
    [GoLocalName("SecretExpansion", Stored = typeof(object))] public partial interface SecretExpansionᴅ {}
    public partial interface SecretInterface {}
    public partial interface SecretsGetter {}
    [GoLocalName("ServiceAccountExpansion", Stored = typeof(object))] public partial interface ServiceAccountExpansionᴅ {}
    public partial interface ServiceAccountInterface {}
    public partial interface ServiceAccountsGetter {}
    public partial interface ServiceExpansion {}
    public partial interface ServiceInterface {}
    public partial interface ServicesGetter {}
    public partial struct CoreV1Client {}
    public partial struct EventSinkImpl {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸauthenticationꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.authentication.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.policy.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸpolicyꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.policy.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸreference() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.reference_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(global::go.net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.CoreV1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCoreV1Client;
[GoMethodHost(typeof(v1_package.EventSinkImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEventSinkImpl;
[GoMethodHost(typeof(v1_package.events)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛevents;
[GoMethodHost(typeof(v1_package.namespaces)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnamespaces;
[GoMethodHost(typeof(v1_package.nodes)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnodes;
[GoMethodHost(typeof(v1_package.pods)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpods;
[GoMethodHost(typeof(v1_package.replicationControllers)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛreplicationControllers;
[GoMethodHost(typeof(v1_package.serviceAccounts)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceAccounts;
[GoMethodHost(typeof(v1_package.services)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛservices;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛCoreV1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ComponentStatusInterface ComponentStatuses(this ж<CoreV1Client> Ꮡc) => v1_package.ComponentStatuses⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ConfigMapInterface ConfigMaps(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.ConfigMaps⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static EndpointsInterface Endpoints(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.Endpoints⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static EventInterface Events(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.Events⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static LimitRangeInterface LimitRanges(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.LimitRanges⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NamespaceInterface Namespaces(this ж<CoreV1Client> Ꮡc) => v1_package.Namespaces⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static NodeInterface Nodes(this ж<CoreV1Client> Ꮡc) => v1_package.Nodes⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PersistentVolumeInterface PersistentVolumes(this ж<CoreV1Client> Ꮡc) => v1_package.PersistentVolumes⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PersistentVolumeClaimInterface PersistentVolumeClaims(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.PersistentVolumeClaims⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PodInterface Pods(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.Pods⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static PodTemplateInterface PodTemplates(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.PodTemplates⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ReplicationControllerInterface ReplicationControllers(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.ReplicationControllers⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ResourceQuotaInterface ResourceQuotas(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.ResourceQuotas⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static SecretInterface Secrets(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.Secrets⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ServiceInterface Services(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.Services⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ServiceAccountInterface ServiceAccounts(this ж<CoreV1Client> Ꮡc, @string @namespace) => v1_package.ServiceAccounts⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<CoreV1Client> Ꮡc) => v1_package.RESTClient⁔(Ꮡc);
}
partial class v1ᴛEventSinkImpl {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<v1.Event>, error) Create(this ref EventSinkImpl e, ж<v1.Event> Ꮡevent) => v1_package.Create⁔(ref e, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<v1.Event>, error) Update(this ref EventSinkImpl e, ж<v1.Event> Ꮡevent) => v1_package.Update⁔(ref e, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<v1.Event>, error) Patch(this ref EventSinkImpl e, ж<v1.Event> Ꮡevent, slice<byte> data) => v1_package.Patch⁔(ref e, Ꮡevent, data);
}
partial class v1ᴛevents {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Event>, error) CreateWithEventNamespace(this ref events e, ж<v1.Event> Ꮡevent) => v1_package.CreateWithEventNamespace⁔(ref e, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Event>, error) CreateWithEventNamespaceWithContext(this ref events e, context.Context ctx, ж<v1.Event> Ꮡevent) => v1_package.CreateWithEventNamespaceWithContext⁔(ref e, ctx, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Event>, error) UpdateWithEventNamespace(this ref events e, ж<v1.Event> Ꮡevent) => v1_package.UpdateWithEventNamespace⁔(ref e, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Event>, error) UpdateWithEventNamespaceWithContext(this ref events e, context.Context ctx, ж<v1.Event> Ꮡevent) => v1_package.UpdateWithEventNamespaceWithContext⁔(ref e, ctx, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Event>, error) PatchWithEventNamespace(this ref events e, ж<v1.Event> ᏑincompleteEvent, slice<byte> data) => v1_package.PatchWithEventNamespace⁔(ref e, ᏑincompleteEvent, data);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Event>, error) PatchWithEventNamespaceWithContext(this ref events e, context.Context ctx, ж<v1.Event> ᏑincompleteEvent, slice<byte> data) => v1_package.PatchWithEventNamespaceWithContext⁔(ref e, ctx, ᏑincompleteEvent, data);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.EventList>, error) Search(this ref events e, ж<runtime.Scheme> Ꮡscheme, runtime.Object objOrRef) => v1_package.Search⁔(ref e, Ꮡscheme, objOrRef);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.EventList>, error) SearchWithContext(this ref events e, context.Context ctx, ж<runtime.Scheme> Ꮡscheme, runtime.Object objOrRef) => v1_package.SearchWithContext⁔(ref e, ctx, Ꮡscheme, objOrRef);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fields.Selector GetFieldSelector(this ref events e, ж<@string> ᏑinvolvedObjectName, ж<@string> ᏑinvolvedObjectNamespace, ж<@string> ᏑinvolvedObjectKind, ж<@string> ᏑinvolvedObjectUID) => v1_package.GetFieldSelector⁔(ref e, ᏑinvolvedObjectName, ᏑinvolvedObjectNamespace, ᏑinvolvedObjectKind, ᏑinvolvedObjectUID);
}
partial class v1ᴛnamespaces {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Namespace> result, error err) ΔFinalize(this ref namespaces c, context.Context ctx, ж<v1.Namespace> Ꮡnamespace, metav1.UpdateOptions optsʗp) => v1_package.ΔFinalize⁔(ref c, ctx, Ꮡnamespace, optsʗp);
}
partial class v1ᴛnodes {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<v1.Node>, error) PatchStatus(this ref nodes c, context.Context ctx, @string nodeName, slice<byte> data) => v1_package.PatchStatus⁔(ref c, ctx, nodeName, data);
}
partial class v1ᴛpods {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<corev1.Pod> result, error err) UpdateEphemeralContainers(this ref pods c, context.Context ctx, @string podName, ж<corev1.Pod> Ꮡpod, metav1.UpdateOptions optsʗp) => v1_package.UpdateEphemeralContainers⁔(ref c, ctx, podName, Ꮡpod, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<corev1.Pod> result, error err) UpdateResize(this ref pods c, context.Context ctx, @string podName, ж<corev1.Pod> Ꮡpod, metav1.UpdateOptions optsʗp) => v1_package.UpdateResize⁔(ref c, ctx, podName, Ꮡpod, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Bind(this ref pods c, context.Context ctx, ж<v1.Binding> Ꮡbinding, metav1.CreateOptions optsʗp) => v1_package.Bind⁔(ref c, ctx, Ꮡbinding, optsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Evict(this ref pods c, context.Context ctx, ж<policyv1beta1.Eviction> Ꮡeviction) => v1_package.Evict⁔(ref c, ctx, Ꮡeviction);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error EvictV1beta1(this ref pods c, context.Context ctx, ж<policyv1beta1.Eviction> Ꮡeviction) => v1_package.EvictV1beta1⁔(ref c, ctx, Ꮡeviction);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error EvictV1(this ref pods c, context.Context ctx, ж<policyv1.Eviction> Ꮡeviction) => v1_package.EvictV1⁔(ref c, ctx, Ꮡeviction);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<restclient.Request> GetLogs(this ref pods c, @string name, ж<v1.PodLogOptions> Ꮡopts) => v1_package.GetLogs⁔(ref c, name, Ꮡopts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static restclient.ResponseWrapper ProxyGet(this ref pods c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) => v1_package.ProxyGet⁔(ref c, scheme, name, port, path, @params);
}
partial class v1ᴛreplicationControllers {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<autoscalingv1.Scale> result, error err) GetScale(this ref replicationControllers c, context.Context ctx, @string replicationControllerName, metav1.GetOptions optionsʗp) => v1_package.GetScale⁔(ref c, ctx, replicationControllerName, optionsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale(this ref replicationControllers c, context.Context ctx, @string replicationControllerName, ж<autoscalingv1.Scale> Ꮡscale, metav1.UpdateOptions optsʗp) => v1_package.UpdateScale⁔(ref c, ctx, replicationControllerName, Ꮡscale, optsʗp);
}
partial class v1ᴛserviceAccounts {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (ж<authenticationv1.TokenRequest> result, error err) CreateToken(this ref serviceAccounts c, context.Context ctx, @string serviceAccountName, ж<authenticationv1.TokenRequest> ᏑtokenRequest, metav1.CreateOptions optsʗp) => v1_package.CreateToken⁔(ref c, ctx, serviceAccountName, ᏑtokenRequest, optsʗp);
}
partial class v1ᴛservices {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static restclient.ResponseWrapper ProxyGet(this ref services c, @string scheme, @string name, @string port, @string path, map<@string, @string> @params) => v1_package.ProxyGet⁔(ref c, scheme, name, port, path, @params);
}
// </MethodForwarders>
