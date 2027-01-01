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
using v1 = go.k8s.io.api.core.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.listers.core.v1_package;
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
[assembly: GoTypeAlias("ComponentStatusListerExpansion", "object")]
[assembly: GoTypeAlias("ConfigMapListerExpansion", "object")]
[assembly: GoTypeAlias("ConfigMapNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("EndpointsListerExpansion", "object")]
[assembly: GoTypeAlias("EndpointsNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("EventListerExpansion", "object")]
[assembly: GoTypeAlias("EventNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("LimitRangeListerExpansion", "object")]
[assembly: GoTypeAlias("LimitRangeNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("NamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("NodeListerExpansion", "object")]
[assembly: GoTypeAlias("PersistentVolumeClaimListerExpansion", "object")]
[assembly: GoTypeAlias("PersistentVolumeClaimNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("PersistentVolumeListerExpansion", "object")]
[assembly: GoTypeAlias("PodListerExpansion", "object")]
[assembly: GoTypeAlias("PodNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("PodTemplateListerExpansion", "object")]
[assembly: GoTypeAlias("PodTemplateNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("ReplicationControllerNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("ResourceQuotaListerExpansion", "object")]
[assembly: GoTypeAlias("ResourceQuotaNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("SecretListerExpansion", "object")]
[assembly: GoTypeAlias("SecretNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("ServiceAccountListerExpansion", "object")]
[assembly: GoTypeAlias("ServiceAccountNamespaceListerExpansion", "object")]
[assembly: GoTypeAlias("ServiceListerExpansion", "object")]
[assembly: GoTypeAlias("ServiceNamespaceListerExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<componentStatusLister, ComponentStatusLister>(Pointer = true)]
[assembly: GoImplement<componentStatusLister, ComponentStatusLister>]
[assembly: GoImplement<configMapLister, ConfigMapLister>(Pointer = true)]
[assembly: GoImplement<configMapLister, ConfigMapNamespaceLister>]
[assembly: GoImplement<configMapNamespaceLister, ConfigMapNamespaceLister>]
[assembly: GoImplement<endpointsLister, EndpointsLister>(Pointer = true)]
[assembly: GoImplement<endpointsLister, EndpointsNamespaceLister>]
[assembly: GoImplement<endpointsNamespaceLister, EndpointsNamespaceLister>]
[assembly: GoImplement<eventLister, EventLister>(Pointer = true)]
[assembly: GoImplement<eventLister, EventNamespaceLister>]
[assembly: GoImplement<eventNamespaceLister, EventNamespaceLister>]
[assembly: GoImplement<limitRangeLister, LimitRangeLister>(Pointer = true)]
[assembly: GoImplement<limitRangeLister, LimitRangeNamespaceLister>]
[assembly: GoImplement<limitRangeNamespaceLister, LimitRangeNamespaceLister>]
[assembly: GoImplement<namespaceLister, NamespaceLister>(Pointer = true)]
[assembly: GoImplement<namespaceLister, NamespaceLister>]
[assembly: GoImplement<nodeLister, NodeLister>(Pointer = true)]
[assembly: GoImplement<nodeLister, NodeLister>]
[assembly: GoImplement<persistentVolumeClaimLister, PersistentVolumeClaimLister>(Pointer = true)]
[assembly: GoImplement<persistentVolumeClaimLister, PersistentVolumeClaimNamespaceLister>]
[assembly: GoImplement<persistentVolumeClaimNamespaceLister, PersistentVolumeClaimNamespaceLister>]
[assembly: GoImplement<persistentVolumeLister, PersistentVolumeLister>(Pointer = true)]
[assembly: GoImplement<persistentVolumeLister, PersistentVolumeLister>]
[assembly: GoImplement<podLister, PodLister>(Pointer = true)]
[assembly: GoImplement<podLister, PodNamespaceLister>]
[assembly: GoImplement<podNamespaceLister, PodNamespaceLister>]
[assembly: GoImplement<podTemplateLister, PodTemplateLister>(Pointer = true)]
[assembly: GoImplement<podTemplateLister, PodTemplateNamespaceLister>]
[assembly: GoImplement<podTemplateNamespaceLister, PodTemplateNamespaceLister>]
[assembly: GoImplement<replicationControllerLister, ReplicationControllerLister>(Pointer = true)]
[assembly: GoImplement<replicationControllerLister, ReplicationControllerNamespaceLister>]
[assembly: GoImplement<replicationControllerNamespaceLister, ReplicationControllerNamespaceLister>]
[assembly: GoImplement<resourceQuotaLister, ResourceQuotaLister>(Pointer = true)]
[assembly: GoImplement<resourceQuotaLister, ResourceQuotaNamespaceLister>]
[assembly: GoImplement<resourceQuotaNamespaceLister, ResourceQuotaNamespaceLister>]
[assembly: GoImplement<secretLister, SecretLister>(Pointer = true)]
[assembly: GoImplement<secretLister, SecretNamespaceLister>]
[assembly: GoImplement<secretNamespaceLister, SecretNamespaceLister>]
[assembly: GoImplement<serviceAccountLister, ServiceAccountLister>(Pointer = true)]
[assembly: GoImplement<serviceAccountLister, ServiceAccountNamespaceLister>]
[assembly: GoImplement<serviceAccountNamespaceLister, ServiceAccountNamespaceLister>]
[assembly: GoImplement<serviceLister, ServiceLister>(Pointer = true)]
[assembly: GoImplement<serviceLister, ServiceNamespaceLister>]
[assembly: GoImplement<serviceNamespaceLister, ServiceNamespaceLister>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.ReplicationController))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/componentstatus.go", "componentstatus.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/configmap.go", "configmap.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/endpoints.go", "endpoints.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/event.go", "event.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/limitrange.go", "limitrange.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/namespace.go", "namespace.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/node.go", "node.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/persistentvolume.go", "persistentvolume.cs", "ACRcgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/persistentvolumeclaim.go", "persistentvolumeclaim.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/pod.go", "pod.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/podtemplate.go", "podtemplate.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/replicationcontroller.go", "replicationcontroller.cs", "ACZagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/replicationcontroller_expansion.go", "replicationcontroller_expansion.cs", "ACBOooKmgoKmgoKCloKUpoKm")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/resourcequota.go", "resourcequota.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/secret.go", "secret.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/service.go", "service.cs", "ACRagqiC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/listers/core/v1/serviceaccount.go", "serviceaccount.cs", "ACRagqiC")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.listers.core;

using static global::go.k8s.io.client_go.listers.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

[GoPackage("v1", ImportPath = "k8s.io/client-go/listers/core/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct componentStatusLister {}
    internal partial struct configMapLister {}
    internal partial struct configMapNamespaceLister {}
    internal partial struct endpointsLister {}
    internal partial struct endpointsNamespaceLister {}
    internal partial struct eventLister {}
    internal partial struct eventNamespaceLister {}
    internal partial struct limitRangeLister {}
    internal partial struct limitRangeNamespaceLister {}
    internal partial struct namespaceLister {}
    internal partial struct nodeLister {}
    internal partial struct persistentVolumeClaimLister {}
    internal partial struct persistentVolumeClaimNamespaceLister {}
    internal partial struct persistentVolumeLister {}
    internal partial struct podLister {}
    internal partial struct podNamespaceLister {}
    internal partial struct podTemplateLister {}
    internal partial struct podTemplateNamespaceLister {}
    internal partial struct replicationControllerLister {}
    internal partial struct replicationControllerNamespaceLister {}
    internal partial struct resourceQuotaLister {}
    internal partial struct resourceQuotaNamespaceLister {}
    internal partial struct secretLister {}
    internal partial struct secretNamespaceLister {}
    internal partial struct serviceAccountLister {}
    internal partial struct serviceAccountNamespaceLister {}
    internal partial struct serviceLister {}
    internal partial struct serviceNamespaceLister {}
    public partial interface ComponentStatusLister {}
    [GoLocalName("ComponentStatusListerExpansion", Stored = typeof(object))] public partial interface ComponentStatusListerExpansionᴅ {}
    public partial interface ConfigMapLister {}
    [GoLocalName("ConfigMapListerExpansion", Stored = typeof(object))] public partial interface ConfigMapListerExpansionᴅ {}
    public partial interface ConfigMapNamespaceLister {}
    [GoLocalName("ConfigMapNamespaceListerExpansion", Stored = typeof(object))] public partial interface ConfigMapNamespaceListerExpansionᴅ {}
    public partial interface EndpointsLister {}
    [GoLocalName("EndpointsListerExpansion", Stored = typeof(object))] public partial interface EndpointsListerExpansionᴅ {}
    public partial interface EndpointsNamespaceLister {}
    [GoLocalName("EndpointsNamespaceListerExpansion", Stored = typeof(object))] public partial interface EndpointsNamespaceListerExpansionᴅ {}
    public partial interface EventLister {}
    [GoLocalName("EventListerExpansion", Stored = typeof(object))] public partial interface EventListerExpansionᴅ {}
    public partial interface EventNamespaceLister {}
    [GoLocalName("EventNamespaceListerExpansion", Stored = typeof(object))] public partial interface EventNamespaceListerExpansionᴅ {}
    public partial interface LimitRangeLister {}
    [GoLocalName("LimitRangeListerExpansion", Stored = typeof(object))] public partial interface LimitRangeListerExpansionᴅ {}
    public partial interface LimitRangeNamespaceLister {}
    [GoLocalName("LimitRangeNamespaceListerExpansion", Stored = typeof(object))] public partial interface LimitRangeNamespaceListerExpansionᴅ {}
    public partial interface NamespaceLister {}
    [GoLocalName("NamespaceListerExpansion", Stored = typeof(object))] public partial interface NamespaceListerExpansionᴅ {}
    public partial interface NodeLister {}
    [GoLocalName("NodeListerExpansion", Stored = typeof(object))] public partial interface NodeListerExpansionᴅ {}
    public partial interface PersistentVolumeClaimLister {}
    [GoLocalName("PersistentVolumeClaimListerExpansion", Stored = typeof(object))] public partial interface PersistentVolumeClaimListerExpansionᴅ {}
    public partial interface PersistentVolumeClaimNamespaceLister {}
    [GoLocalName("PersistentVolumeClaimNamespaceListerExpansion", Stored = typeof(object))] public partial interface PersistentVolumeClaimNamespaceListerExpansionᴅ {}
    public partial interface PersistentVolumeLister {}
    [GoLocalName("PersistentVolumeListerExpansion", Stored = typeof(object))] public partial interface PersistentVolumeListerExpansionᴅ {}
    public partial interface PodLister {}
    [GoLocalName("PodListerExpansion", Stored = typeof(object))] public partial interface PodListerExpansionᴅ {}
    public partial interface PodNamespaceLister {}
    [GoLocalName("PodNamespaceListerExpansion", Stored = typeof(object))] public partial interface PodNamespaceListerExpansionᴅ {}
    public partial interface PodTemplateLister {}
    [GoLocalName("PodTemplateListerExpansion", Stored = typeof(object))] public partial interface PodTemplateListerExpansionᴅ {}
    public partial interface PodTemplateNamespaceLister {}
    [GoLocalName("PodTemplateNamespaceListerExpansion", Stored = typeof(object))] public partial interface PodTemplateNamespaceListerExpansionᴅ {}
    public partial interface ReplicationControllerLister {}
    public partial interface ReplicationControllerListerExpansion {}
    public partial interface ReplicationControllerNamespaceLister {}
    [GoLocalName("ReplicationControllerNamespaceListerExpansion", Stored = typeof(object))] public partial interface ReplicationControllerNamespaceListerExpansionᴅ {}
    public partial interface ResourceQuotaLister {}
    [GoLocalName("ResourceQuotaListerExpansion", Stored = typeof(object))] public partial interface ResourceQuotaListerExpansionᴅ {}
    public partial interface ResourceQuotaNamespaceLister {}
    [GoLocalName("ResourceQuotaNamespaceListerExpansion", Stored = typeof(object))] public partial interface ResourceQuotaNamespaceListerExpansionᴅ {}
    public partial interface SecretLister {}
    [GoLocalName("SecretListerExpansion", Stored = typeof(object))] public partial interface SecretListerExpansionᴅ {}
    public partial interface SecretNamespaceLister {}
    [GoLocalName("SecretNamespaceListerExpansion", Stored = typeof(object))] public partial interface SecretNamespaceListerExpansionᴅ {}
    public partial interface ServiceAccountLister {}
    [GoLocalName("ServiceAccountListerExpansion", Stored = typeof(object))] public partial interface ServiceAccountListerExpansionᴅ {}
    public partial interface ServiceAccountNamespaceLister {}
    [GoLocalName("ServiceAccountNamespaceListerExpansion", Stored = typeof(object))] public partial interface ServiceAccountNamespaceListerExpansionᴅ {}
    public partial interface ServiceLister {}
    [GoLocalName("ServiceListerExpansion", Stored = typeof(object))] public partial interface ServiceListerExpansionᴅ {}
    public partial interface ServiceNamespaceLister {}
    [GoLocalName("ServiceNamespaceListerExpansion", Stored = typeof(object))] public partial interface ServiceNamespaceListerExpansionᴅ {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸlabels() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.labels_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlisters() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.configMapLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛconfigMapLister;
[GoMethodHost(typeof(v1_package.endpointsLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛendpointsLister;
[GoMethodHost(typeof(v1_package.eventLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛeventLister;
[GoMethodHost(typeof(v1_package.limitRangeLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛlimitRangeLister;
[GoMethodHost(typeof(v1_package.persistentVolumeClaimLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpersistentVolumeClaimLister;
[GoMethodHost(typeof(v1_package.podLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpodLister;
[GoMethodHost(typeof(v1_package.podTemplateLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpodTemplateLister;
[GoMethodHost(typeof(v1_package.replicationControllerLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛreplicationControllerLister;
[GoMethodHost(typeof(v1_package.resourceQuotaLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛresourceQuotaLister;
[GoMethodHost(typeof(v1_package.secretLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛsecretLister;
[GoMethodHost(typeof(v1_package.serviceAccountLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceAccountLister;
[GoMethodHost(typeof(v1_package.serviceLister)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceLister;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛconfigMapLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ConfigMapNamespaceLister ConfigMaps(this ref configMapLister s, @string @namespace) => v1_package.ConfigMaps⁔(ref s, @namespace);
}
partial class v1ᴛendpointsLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EndpointsNamespaceLister Endpoints(this ref endpointsLister s, @string @namespace) => v1_package.Endpoints⁔(ref s, @namespace);
}
partial class v1ᴛeventLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EventNamespaceLister Events(this ref eventLister s, @string @namespace) => v1_package.Events⁔(ref s, @namespace);
}
partial class v1ᴛlimitRangeLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static LimitRangeNamespaceLister LimitRanges(this ref limitRangeLister s, @string @namespace) => v1_package.LimitRanges⁔(ref s, @namespace);
}
partial class v1ᴛpersistentVolumeClaimLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PersistentVolumeClaimNamespaceLister PersistentVolumeClaims(this ref persistentVolumeClaimLister s, @string @namespace) => v1_package.PersistentVolumeClaims⁔(ref s, @namespace);
}
partial class v1ᴛpodLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PodNamespaceLister Pods(this ref podLister s, @string @namespace) => v1_package.Pods⁔(ref s, @namespace);
}
partial class v1ᴛpodTemplateLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PodTemplateNamespaceLister PodTemplates(this ref podTemplateLister s, @string @namespace) => v1_package.PodTemplates⁔(ref s, @namespace);
}
partial class v1ᴛreplicationControllerLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ReplicationControllerNamespaceLister ReplicationControllers(this ref replicationControllerLister s, @string @namespace) => v1_package.ReplicationControllers⁔(ref s, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ж<v1.ReplicationController>>, error) GetPodControllers(this ref replicationControllerLister s, ж<v1.Pod> Ꮡpod) => v1_package.GetPodControllers⁔(ref s, Ꮡpod);
}
partial class v1ᴛresourceQuotaLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceQuotaNamespaceLister ResourceQuotas(this ref resourceQuotaLister s, @string @namespace) => v1_package.ResourceQuotas⁔(ref s, @namespace);
}
partial class v1ᴛsecretLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SecretNamespaceLister Secrets(this ref secretLister s, @string @namespace) => v1_package.Secrets⁔(ref s, @namespace);
}
partial class v1ᴛserviceAccountLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ServiceAccountNamespaceLister ServiceAccounts(this ref serviceAccountLister s, @string @namespace) => v1_package.ServiceAccounts⁔(ref s, @namespace);
}
partial class v1ᴛserviceLister {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ServiceNamespaceLister Services(this ref serviceLister s, @string @namespace) => v1_package.Services⁔(ref s, @namespace);
}
// </MethodForwarders>
