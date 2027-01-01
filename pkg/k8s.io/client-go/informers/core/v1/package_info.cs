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
using corev1 = go.k8s.io.client_go.listers.core.v1_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.core.v1_package;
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
[assembly: GoTypeAlias("ComponentStatusDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>")]
[assembly: GoTypeAlias("ComponentStatusFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>")]
[assembly: GoTypeAlias("ComponentStatusHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>")]
[assembly: GoTypeAlias("ComponentStatusIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>")]
[assembly: GoTypeAlias("ComponentStatusIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>")]
[assembly: GoTypeAlias("ConfigMapDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>>>")]
[assembly: GoTypeAlias("ConfigMapFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>>>")]
[assembly: GoTypeAlias("ConfigMapHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>>>")]
[assembly: GoTypeAlias("ConfigMapIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>>>")]
[assembly: GoTypeAlias("ConfigMapIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>>")]
[assembly: GoTypeAlias("DeletedComponentStatus", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>")]
[assembly: GoTypeAlias("DeletedConfigMap", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ConfigMap>>>")]
[assembly: GoTypeAlias("DeletedEndpoints", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>")]
[assembly: GoTypeAlias("DeletedEvent", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Event>>>")]
[assembly: GoTypeAlias("DeletedLimitRange", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.LimitRange>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.LimitRange>>>")]
[assembly: GoTypeAlias("DeletedNamespace", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>")]
[assembly: GoTypeAlias("DeletedNode", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Node>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Node>>>")]
[assembly: GoTypeAlias("DeletedPersistentVolume", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>")]
[assembly: GoTypeAlias("DeletedPersistentVolumeClaim", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>")]
[assembly: GoTypeAlias("DeletedPod", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Pod>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Pod>>>")]
[assembly: GoTypeAlias("DeletedPodTemplate", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>")]
[assembly: GoTypeAlias("DeletedReplicationController", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>")]
[assembly: GoTypeAlias("DeletedResourceQuota", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>")]
[assembly: GoTypeAlias("DeletedSecret", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Secret>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Secret>>>")]
[assembly: GoTypeAlias("DeletedService", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Service>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Service>>>")]
[assembly: GoTypeAlias("DeletedServiceAccount", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>>>")]
[assembly: GoTypeAlias("EndpointsDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>")]
[assembly: GoTypeAlias("EndpointsFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>")]
[assembly: GoTypeAlias("EndpointsHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>")]
[assembly: GoTypeAlias("EndpointsIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>")]
[assembly: GoTypeAlias("EndpointsIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>")]
[assembly: GoTypeAlias("EventDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Event>>>")]
[assembly: GoTypeAlias("EventFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Event>>>")]
[assembly: GoTypeAlias("EventHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Event>>>")]
[assembly: GoTypeAlias("EventIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Event>>>")]
[assembly: GoTypeAlias("EventIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Event>>")]
[assembly: GoTypeAlias("LimitRangeDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.LimitRange>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.LimitRange>>>")]
[assembly: GoTypeAlias("LimitRangeFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.LimitRange>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.LimitRange>>>")]
[assembly: GoTypeAlias("LimitRangeHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.LimitRange>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.LimitRange>>>")]
[assembly: GoTypeAlias("LimitRangeIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.LimitRange>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.LimitRange>>>")]
[assembly: GoTypeAlias("LimitRangeIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.LimitRange>>")]
[assembly: GoTypeAlias("NamespaceDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>")]
[assembly: GoTypeAlias("NamespaceFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>")]
[assembly: GoTypeAlias("NamespaceHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>")]
[assembly: GoTypeAlias("NamespaceIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>")]
[assembly: GoTypeAlias("NamespaceIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Namespace>>")]
[assembly: GoTypeAlias("NodeDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Node>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Node>>>")]
[assembly: GoTypeAlias("NodeFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Node>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Node>>>")]
[assembly: GoTypeAlias("NodeHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Node>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Node>>>")]
[assembly: GoTypeAlias("NodeIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Node>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Node>>>")]
[assembly: GoTypeAlias("NodeIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Node>>")]
[assembly: GoTypeAlias("PersistentVolumeClaimDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>")]
[assembly: GoTypeAlias("PersistentVolumeClaimFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>")]
[assembly: GoTypeAlias("PersistentVolumeClaimHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>")]
[assembly: GoTypeAlias("PersistentVolumeClaimIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>")]
[assembly: GoTypeAlias("PersistentVolumeClaimIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>")]
[assembly: GoTypeAlias("PersistentVolumeDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>")]
[assembly: GoTypeAlias("PersistentVolumeFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>")]
[assembly: GoTypeAlias("PersistentVolumeHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>")]
[assembly: GoTypeAlias("PersistentVolumeIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>")]
[assembly: GoTypeAlias("PersistentVolumeIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>")]
[assembly: GoTypeAlias("PodDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Pod>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Pod>>>")]
[assembly: GoTypeAlias("PodFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Pod>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Pod>>>")]
[assembly: GoTypeAlias("PodHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Pod>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Pod>>>")]
[assembly: GoTypeAlias("PodIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Pod>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Pod>>>")]
[assembly: GoTypeAlias("PodIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Pod>>")]
[assembly: GoTypeAlias("PodTemplateDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>")]
[assembly: GoTypeAlias("PodTemplateFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>")]
[assembly: GoTypeAlias("PodTemplateHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>")]
[assembly: GoTypeAlias("PodTemplateIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>")]
[assembly: GoTypeAlias("PodTemplateIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>")]
[assembly: GoTypeAlias("ReplicationControllerDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>")]
[assembly: GoTypeAlias("ReplicationControllerFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>")]
[assembly: GoTypeAlias("ReplicationControllerHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>")]
[assembly: GoTypeAlias("ReplicationControllerIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>")]
[assembly: GoTypeAlias("ReplicationControllerIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>")]
[assembly: GoTypeAlias("ResourceQuotaDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>")]
[assembly: GoTypeAlias("ResourceQuotaFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>")]
[assembly: GoTypeAlias("ResourceQuotaHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>")]
[assembly: GoTypeAlias("ResourceQuotaIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>")]
[assembly: GoTypeAlias("ResourceQuotaIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>")]
[assembly: GoTypeAlias("SecretDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Secret>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Secret>>>")]
[assembly: GoTypeAlias("SecretFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Secret>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Secret>>>")]
[assembly: GoTypeAlias("SecretHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Secret>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Secret>>>")]
[assembly: GoTypeAlias("SecretIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Secret>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Secret>>>")]
[assembly: GoTypeAlias("SecretIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Secret>>")]
[assembly: GoTypeAlias("ServiceAccountDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>>>")]
[assembly: GoTypeAlias("ServiceAccountFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>>>")]
[assembly: GoTypeAlias("ServiceAccountHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>>>")]
[assembly: GoTypeAlias("ServiceAccountIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>>>")]
[assembly: GoTypeAlias("ServiceAccountIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ServiceAccount>>")]
[assembly: GoTypeAlias("ServiceDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Service>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Service>>>")]
[assembly: GoTypeAlias("ServiceFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Service>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Service>>>")]
[assembly: GoTypeAlias("ServiceHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Service>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Service>>>")]
[assembly: GoTypeAlias("ServiceIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Service>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Service>>>")]
[assembly: GoTypeAlias("ServiceIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Service>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<componentStatusInformer, TypedComponentStatusInformer>(Pointer = true)]
[assembly: GoImplement<componentStatusTypedInformerAdapter, ComponentStatusInformer>(Promoted = true)]
[assembly: GoImplement<componentStatusTypedInformerAdapter, ComponentStatusInformer>]
[assembly: GoImplement<componentStatusTypedInformerAdapter, TypedComponentStatusInformer>(Pointer = true)]
[assembly: GoImplement<configMapInformer, TypedConfigMapInformer>(Pointer = true)]
[assembly: GoImplement<configMapTypedInformerAdapter, ConfigMapInformer>(Promoted = true)]
[assembly: GoImplement<configMapTypedInformerAdapter, ConfigMapInformer>]
[assembly: GoImplement<configMapTypedInformerAdapter, TypedConfigMapInformer>(Pointer = true)]
[assembly: GoImplement<endpointsInformer, TypedEndpointsInformer>(Pointer = true)]
[assembly: GoImplement<endpointsTypedInformerAdapter, EndpointsInformer>(Promoted = true)]
[assembly: GoImplement<endpointsTypedInformerAdapter, EndpointsInformer>]
[assembly: GoImplement<endpointsTypedInformerAdapter, TypedEndpointsInformer>(Pointer = true)]
[assembly: GoImplement<eventInformer, TypedEventInformer>(Pointer = true)]
[assembly: GoImplement<eventTypedInformerAdapter, EventInformer>(Promoted = true)]
[assembly: GoImplement<eventTypedInformerAdapter, EventInformer>]
[assembly: GoImplement<eventTypedInformerAdapter, TypedEventInformer>(Pointer = true)]
[assembly: GoImplement<limitRangeInformer, TypedLimitRangeInformer>(Pointer = true)]
[assembly: GoImplement<limitRangeTypedInformerAdapter, LimitRangeInformer>(Promoted = true)]
[assembly: GoImplement<limitRangeTypedInformerAdapter, LimitRangeInformer>]
[assembly: GoImplement<limitRangeTypedInformerAdapter, TypedLimitRangeInformer>(Pointer = true)]
[assembly: GoImplement<namespaceInformer, TypedNamespaceInformer>(Pointer = true)]
[assembly: GoImplement<namespaceTypedInformerAdapter, NamespaceInformer>(Promoted = true)]
[assembly: GoImplement<namespaceTypedInformerAdapter, NamespaceInformer>]
[assembly: GoImplement<namespaceTypedInformerAdapter, TypedNamespaceInformer>(Pointer = true)]
[assembly: GoImplement<nodeInformer, TypedNodeInformer>(Pointer = true)]
[assembly: GoImplement<nodeTypedInformerAdapter, NodeInformer>(Promoted = true)]
[assembly: GoImplement<nodeTypedInformerAdapter, NodeInformer>]
[assembly: GoImplement<nodeTypedInformerAdapter, TypedNodeInformer>(Pointer = true)]
[assembly: GoImplement<persistentVolumeClaimInformer, TypedPersistentVolumeClaimInformer>(Pointer = true)]
[assembly: GoImplement<persistentVolumeClaimTypedInformerAdapter, PersistentVolumeClaimInformer>(Promoted = true)]
[assembly: GoImplement<persistentVolumeClaimTypedInformerAdapter, PersistentVolumeClaimInformer>]
[assembly: GoImplement<persistentVolumeClaimTypedInformerAdapter, TypedPersistentVolumeClaimInformer>(Pointer = true)]
[assembly: GoImplement<persistentVolumeInformer, TypedPersistentVolumeInformer>(Pointer = true)]
[assembly: GoImplement<persistentVolumeTypedInformerAdapter, PersistentVolumeInformer>(Promoted = true)]
[assembly: GoImplement<persistentVolumeTypedInformerAdapter, PersistentVolumeInformer>]
[assembly: GoImplement<persistentVolumeTypedInformerAdapter, TypedPersistentVolumeInformer>(Pointer = true)]
[assembly: GoImplement<podInformer, TypedPodInformer>(Pointer = true)]
[assembly: GoImplement<podTemplateInformer, TypedPodTemplateInformer>(Pointer = true)]
[assembly: GoImplement<podTemplateTypedInformerAdapter, PodTemplateInformer>(Promoted = true)]
[assembly: GoImplement<podTemplateTypedInformerAdapter, PodTemplateInformer>]
[assembly: GoImplement<podTemplateTypedInformerAdapter, TypedPodTemplateInformer>(Pointer = true)]
[assembly: GoImplement<podTypedInformerAdapter, PodInformer>(Promoted = true)]
[assembly: GoImplement<podTypedInformerAdapter, PodInformer>]
[assembly: GoImplement<podTypedInformerAdapter, TypedPodInformer>(Pointer = true)]
[assembly: GoImplement<replicationControllerInformer, TypedReplicationControllerInformer>(Pointer = true)]
[assembly: GoImplement<replicationControllerTypedInformerAdapter, ReplicationControllerInformer>(Promoted = true)]
[assembly: GoImplement<replicationControllerTypedInformerAdapter, ReplicationControllerInformer>]
[assembly: GoImplement<replicationControllerTypedInformerAdapter, TypedReplicationControllerInformer>(Pointer = true)]
[assembly: GoImplement<resourceQuotaInformer, TypedResourceQuotaInformer>(Pointer = true)]
[assembly: GoImplement<resourceQuotaTypedInformerAdapter, ResourceQuotaInformer>(Promoted = true)]
[assembly: GoImplement<resourceQuotaTypedInformerAdapter, ResourceQuotaInformer>]
[assembly: GoImplement<resourceQuotaTypedInformerAdapter, TypedResourceQuotaInformer>(Pointer = true)]
[assembly: GoImplement<secretInformer, TypedSecretInformer>(Pointer = true)]
[assembly: GoImplement<secretTypedInformerAdapter, SecretInformer>(Promoted = true)]
[assembly: GoImplement<secretTypedInformerAdapter, SecretInformer>]
[assembly: GoImplement<secretTypedInformerAdapter, TypedSecretInformer>(Pointer = true)]
[assembly: GoImplement<serviceAccountInformer, TypedServiceAccountInformer>(Pointer = true)]
[assembly: GoImplement<serviceAccountTypedInformerAdapter, ServiceAccountInformer>(Promoted = true)]
[assembly: GoImplement<serviceAccountTypedInformerAdapter, ServiceAccountInformer>]
[assembly: GoImplement<serviceAccountTypedInformerAdapter, TypedServiceAccountInformer>(Pointer = true)]
[assembly: GoImplement<serviceInformer, TypedServiceInformer>(Pointer = true)]
[assembly: GoImplement<serviceTypedInformerAdapter, ServiceInformer>(Promoted = true)]
[assembly: GoImplement<serviceTypedInformerAdapter, ServiceInformer>]
[assembly: GoImplement<serviceTypedInformerAdapter, TypedServiceInformer>(Pointer = true)]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/componentstatus.go", "componentstatus.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/configmap.go", "configmap.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/endpoints.go", "endpoints.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/event.go", "event.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/interface.go", "interface.cs", "AC+IAYKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/limitrange.go", "limitrange.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/namespace.go", "namespace.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/node.go", "node.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/persistentvolume.go", "persistentvolume.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/persistentvolumeclaim.go", "persistentvolumeclaim.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/pod.go", "pod.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/podtemplate.go", "podtemplate.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/replicationcontroller.go", "replicationcontroller.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/resourcequota.go", "resourcequota.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/secret.go", "secret.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/service.go", "service.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/core/v1/serviceaccount.go", "serviceaccount.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.core;

using static global::go.k8s.io.client_go.informers.core.v1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using corev1 = global::go.k8s.io.client_go.listers.core.v1_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using time = global::go.time_package;

[GoPackage("v1", ImportPath = "k8s.io/client-go/informers/core/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct componentStatusInformer {}
    internal partial struct componentStatusTypedInformerAdapter {}
    internal partial struct configMapInformer {}
    internal partial struct configMapTypedInformerAdapter {}
    internal partial struct endpointsInformer {}
    internal partial struct endpointsTypedInformerAdapter {}
    internal partial struct eventInformer {}
    internal partial struct eventTypedInformerAdapter {}
    internal partial struct limitRangeInformer {}
    internal partial struct limitRangeTypedInformerAdapter {}
    internal partial struct namespaceInformer {}
    internal partial struct namespaceTypedInformerAdapter {}
    internal partial struct nodeInformer {}
    internal partial struct nodeTypedInformerAdapter {}
    internal partial struct persistentVolumeClaimInformer {}
    internal partial struct persistentVolumeClaimTypedInformerAdapter {}
    internal partial struct persistentVolumeInformer {}
    internal partial struct persistentVolumeTypedInformerAdapter {}
    internal partial struct podInformer {}
    internal partial struct podTemplateInformer {}
    internal partial struct podTemplateTypedInformerAdapter {}
    internal partial struct podTypedInformerAdapter {}
    internal partial struct replicationControllerInformer {}
    internal partial struct replicationControllerTypedInformerAdapter {}
    internal partial struct resourceQuotaInformer {}
    internal partial struct resourceQuotaTypedInformerAdapter {}
    internal partial struct secretInformer {}
    internal partial struct secretTypedInformerAdapter {}
    internal partial struct serviceAccountInformer {}
    internal partial struct serviceAccountTypedInformerAdapter {}
    internal partial struct serviceInformer {}
    internal partial struct serviceTypedInformerAdapter {}
    internal partial struct version {}
    [GoLocalName("ComponentStatusIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.ComponentStatus>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.ComponentStatus>>>))] public partial interface ComponentStatusIndexInformerᴅ {}
    public partial interface ComponentStatusInformer {}
    [GoLocalName("ConfigMapIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.ConfigMap>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.ConfigMap>>>))] public partial interface ConfigMapIndexInformerᴅ {}
    public partial interface ConfigMapInformer {}
    [GoLocalName("EndpointsIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.Endpoints>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.Endpoints>>>))] public partial interface EndpointsIndexInformerᴅ {}
    public partial interface EndpointsInformer {}
    [GoLocalName("EventIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.Event>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.Event>>>))] public partial interface EventIndexInformerᴅ {}
    public partial interface EventInformer {}
    public partial interface Interface {}
    [GoLocalName("LimitRangeIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.LimitRange>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.LimitRange>>>))] public partial interface LimitRangeIndexInformerᴅ {}
    public partial interface LimitRangeInformer {}
    [GoLocalName("NamespaceIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.Namespace>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.Namespace>>>))] public partial interface NamespaceIndexInformerᴅ {}
    public partial interface NamespaceInformer {}
    [GoLocalName("NodeIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.Node>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.Node>>>))] public partial interface NodeIndexInformerᴅ {}
    public partial interface NodeInformer {}
    [GoLocalName("PersistentVolumeClaimIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>))] public partial interface PersistentVolumeClaimIndexInformerᴅ {}
    public partial interface PersistentVolumeClaimInformer {}
    [GoLocalName("PersistentVolumeIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.PersistentVolume>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.PersistentVolume>>>))] public partial interface PersistentVolumeIndexInformerᴅ {}
    public partial interface PersistentVolumeInformer {}
    [GoLocalName("PodIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.Pod>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.Pod>>>))] public partial interface PodIndexInformerᴅ {}
    public partial interface PodInformer {}
    [GoLocalName("PodTemplateIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.PodTemplate>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.PodTemplate>>>))] public partial interface PodTemplateIndexInformerᴅ {}
    public partial interface PodTemplateInformer {}
    [GoLocalName("ReplicationControllerIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.ReplicationController>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.ReplicationController>>>))] public partial interface ReplicationControllerIndexInformerᴅ {}
    public partial interface ReplicationControllerInformer {}
    [GoLocalName("ResourceQuotaIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.ResourceQuota>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.ResourceQuota>>>))] public partial interface ResourceQuotaIndexInformerᴅ {}
    public partial interface ResourceQuotaInformer {}
    [GoLocalName("SecretIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.Secret>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.Secret>>>))] public partial interface SecretIndexInformerᴅ {}
    public partial interface SecretInformer {}
    [GoLocalName("ServiceAccountIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.ServiceAccount>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.ServiceAccount>>>))] public partial interface ServiceAccountIndexInformerᴅ {}
    public partial interface ServiceAccountInformer {}
    [GoLocalName("ServiceIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.core.v1_package.Service>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.core.v1_package.Service>>>))] public partial interface ServiceIndexInformerᴅ {}
    public partial interface ServiceInformer {}
    public partial interface TypedComponentStatusInformer {}
    public partial interface TypedConfigMapInformer {}
    public partial interface TypedEndpointsInformer {}
    public partial interface TypedEventInformer {}
    public partial interface TypedLimitRangeInformer {}
    public partial interface TypedNamespaceInformer {}
    public partial interface TypedNodeInformer {}
    public partial interface TypedPersistentVolumeClaimInformer {}
    public partial interface TypedPersistentVolumeInformer {}
    public partial interface TypedPodInformer {}
    public partial interface TypedPodTemplateInformer {}
    public partial interface TypedReplicationControllerInformer {}
    public partial interface TypedResourceQuotaInformer {}
    public partial interface TypedSecretInformer {}
    public partial interface TypedServiceAccountInformer {}
    public partial interface TypedServiceInformer {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.core.v1_package));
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
[GoMethodHost(typeof(v1_package.componentStatusInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛcomponentStatusInformer;
[GoMethodHost(typeof(v1_package.componentStatusTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛcomponentStatusTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.configMapInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛconfigMapInformer;
[GoMethodHost(typeof(v1_package.configMapTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛconfigMapTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.endpointsInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛendpointsInformer;
[GoMethodHost(typeof(v1_package.endpointsTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛendpointsTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.eventInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛeventInformer;
[GoMethodHost(typeof(v1_package.eventTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛeventTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.limitRangeInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛlimitRangeInformer;
[GoMethodHost(typeof(v1_package.limitRangeTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛlimitRangeTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.namespaceInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnamespaceInformer;
[GoMethodHost(typeof(v1_package.namespaceTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnamespaceTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.nodeInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnodeInformer;
[GoMethodHost(typeof(v1_package.nodeTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛnodeTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.persistentVolumeClaimInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpersistentVolumeClaimInformer;
[GoMethodHost(typeof(v1_package.persistentVolumeClaimTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpersistentVolumeClaimTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.persistentVolumeInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpersistentVolumeInformer;
[GoMethodHost(typeof(v1_package.persistentVolumeTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpersistentVolumeTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.podInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpodInformer;
[GoMethodHost(typeof(v1_package.podTemplateInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpodTemplateInformer;
[GoMethodHost(typeof(v1_package.podTemplateTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpodTemplateTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.podTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛpodTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.replicationControllerInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛreplicationControllerInformer;
[GoMethodHost(typeof(v1_package.replicationControllerTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛreplicationControllerTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.resourceQuotaInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛresourceQuotaInformer;
[GoMethodHost(typeof(v1_package.resourceQuotaTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛresourceQuotaTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.secretInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛsecretInformer;
[GoMethodHost(typeof(v1_package.secretTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛsecretTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.serviceAccountInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceAccountInformer;
[GoMethodHost(typeof(v1_package.serviceAccountTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceAccountTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.serviceInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceInformer;
[GoMethodHost(typeof(v1_package.serviceTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛserviceTypedInformerAdapter;
[GoMethodHost(typeof(v1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛcomponentStatusInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref componentStatusInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<componentStatusInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ComponentStatusIndexInformer TypedInformer(this ж<componentStatusInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.ComponentStatusLister Lister(this ж<componentStatusInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛcomponentStatusTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ComponentStatusIndexInformer TypedInformer(this ref componentStatusTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛconfigMapInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref configMapInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<configMapInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ConfigMapIndexInformer TypedInformer(this ж<configMapInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.ConfigMapLister Lister(this ж<configMapInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛconfigMapTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ConfigMapIndexInformer TypedInformer(this ref configMapTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛendpointsInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref endpointsInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<endpointsInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static EndpointsIndexInformer TypedInformer(this ж<endpointsInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.EndpointsLister Lister(this ж<endpointsInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛendpointsTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EndpointsIndexInformer TypedInformer(this ref endpointsTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛeventInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref eventInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<eventInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static EventIndexInformer TypedInformer(this ж<eventInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.EventLister Lister(this ж<eventInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛeventTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EventIndexInformer TypedInformer(this ref eventTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛlimitRangeInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref limitRangeInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<limitRangeInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static LimitRangeIndexInformer TypedInformer(this ж<limitRangeInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.LimitRangeLister Lister(this ж<limitRangeInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛlimitRangeTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static LimitRangeIndexInformer TypedInformer(this ref limitRangeTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛnamespaceInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref namespaceInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<namespaceInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static NamespaceIndexInformer TypedInformer(this ж<namespaceInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.NamespaceLister Lister(this ж<namespaceInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛnamespaceTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static NamespaceIndexInformer TypedInformer(this ref namespaceTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛnodeInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref nodeInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<nodeInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static NodeIndexInformer TypedInformer(this ж<nodeInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.NodeLister Lister(this ж<nodeInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛnodeTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static NodeIndexInformer TypedInformer(this ref nodeTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛpersistentVolumeClaimInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref persistentVolumeClaimInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<persistentVolumeClaimInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static PersistentVolumeClaimIndexInformer TypedInformer(this ж<persistentVolumeClaimInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.PersistentVolumeClaimLister Lister(this ж<persistentVolumeClaimInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛpersistentVolumeClaimTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PersistentVolumeClaimIndexInformer TypedInformer(this ref persistentVolumeClaimTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛpersistentVolumeInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref persistentVolumeInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<persistentVolumeInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static PersistentVolumeIndexInformer TypedInformer(this ж<persistentVolumeInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.PersistentVolumeLister Lister(this ж<persistentVolumeInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛpersistentVolumeTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PersistentVolumeIndexInformer TypedInformer(this ref persistentVolumeTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛpodInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref podInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<podInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static PodIndexInformer TypedInformer(this ж<podInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.PodLister Lister(this ж<podInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛpodTemplateInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref podTemplateInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<podTemplateInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static PodTemplateIndexInformer TypedInformer(this ж<podTemplateInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.PodTemplateLister Lister(this ж<podTemplateInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛpodTemplateTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PodTemplateIndexInformer TypedInformer(this ref podTemplateTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛpodTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static PodIndexInformer TypedInformer(this ref podTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛreplicationControllerInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref replicationControllerInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<replicationControllerInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ReplicationControllerIndexInformer TypedInformer(this ж<replicationControllerInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.ReplicationControllerLister Lister(this ж<replicationControllerInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛreplicationControllerTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ReplicationControllerIndexInformer TypedInformer(this ref replicationControllerTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛresourceQuotaInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref resourceQuotaInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<resourceQuotaInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ResourceQuotaIndexInformer TypedInformer(this ж<resourceQuotaInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.ResourceQuotaLister Lister(this ж<resourceQuotaInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛresourceQuotaTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceQuotaIndexInformer TypedInformer(this ref resourceQuotaTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛsecretInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref secretInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<secretInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static SecretIndexInformer TypedInformer(this ж<secretInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.SecretLister Lister(this ж<secretInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛsecretTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static SecretIndexInformer TypedInformer(this ref secretTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛserviceAccountInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref serviceAccountInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<serviceAccountInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ServiceAccountIndexInformer TypedInformer(this ж<serviceAccountInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.ServiceAccountLister Lister(this ж<serviceAccountInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛserviceAccountTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ServiceAccountIndexInformer TypedInformer(this ref serviceAccountTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛserviceInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref serviceInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<serviceInformer> Ꮡf) => v1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ServiceIndexInformer TypedInformer(this ж<serviceInformer> Ꮡf) => v1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static corev1.ServiceLister Lister(this ж<serviceInformer> Ꮡf) => v1_package.Lister⁔(Ꮡf);
}
partial class v1ᴛserviceTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ServiceIndexInformer TypedInformer(this ref serviceTypedInformerAdapter a) => v1_package.TypedInformer⁔(ref a);
}
partial class v1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedComponentStatusInformer ComponentStatuses(this ref version v) => v1_package.ComponentStatuses⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedConfigMapInformer ConfigMaps(this ref version v) => v1_package.ConfigMaps⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedEndpointsInformer Endpoints(this ref version v) => v1_package.Endpoints⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedEventInformer Events(this ref version v) => v1_package.Events⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedLimitRangeInformer LimitRanges(this ref version v) => v1_package.LimitRanges⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedNamespaceInformer Namespaces(this ref version v) => v1_package.Namespaces⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedNodeInformer Nodes(this ref version v) => v1_package.Nodes⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedPersistentVolumeInformer PersistentVolumes(this ref version v) => v1_package.PersistentVolumes⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedPersistentVolumeClaimInformer PersistentVolumeClaims(this ref version v) => v1_package.PersistentVolumeClaims⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedPodInformer Pods(this ref version v) => v1_package.Pods⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedPodTemplateInformer PodTemplates(this ref version v) => v1_package.PodTemplates⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedReplicationControllerInformer ReplicationControllers(this ref version v) => v1_package.ReplicationControllers⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedResourceQuotaInformer ResourceQuotas(this ref version v) => v1_package.ResourceQuotas⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedSecretInformer Secrets(this ref version v) => v1_package.Secrets⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedServiceInformer Services(this ref version v) => v1_package.Services⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedServiceAccountInformer ServiceAccounts(this ref version v) => v1_package.ServiceAccounts⁔(ref v);
}
// </MethodForwarders>
