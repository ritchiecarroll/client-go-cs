/*
Copyright The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.client_go.informers.core;

using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;

partial class v1_package {

partial interface Interface {
    TypedComponentStatusInformer ComponentStatuses();
    TypedConfigMapInformer ConfigMaps();
    TypedEndpointsInformer Endpoints();
    TypedEventInformer Events();
    TypedLimitRangeInformer LimitRanges();
    TypedNamespaceInformer Namespaces();
    TypedNodeInformer Nodes();
    TypedPersistentVolumeInformer PersistentVolumes();
    TypedPersistentVolumeClaimInformer PersistentVolumeClaims();
    TypedPodInformer Pods();
    TypedPodTemplateInformer PodTemplates();
    TypedReplicationControllerInformer ReplicationControllers();
    TypedResourceQuotaInformer ResourceQuotas();
    TypedSecretInformer Secrets();
    TypedServiceInformer Services();
    TypedServiceAccountInformer ServiceAccounts();
}

partial struct version {
    internal internalinterfaces.SharedInformerFactory factory;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static Interface New(internalinterfaces.SharedInformerFactory f, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return new versionжInterface(Ꮡ(new version(factory: f, @namespace: @namespace, tweakListOptions: tweakListOptions)));
}

internal static TypedComponentStatusInformer ComponentStatuses⁔(/*this*/ ref version v) {
    return new componentStatusInformerжTypedComponentStatusInformer(Ꮡ(new componentStatusInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedConfigMapInformer ConfigMaps⁔(/*this*/ ref version v) {
    return new configMapInformerжTypedConfigMapInformer(Ꮡ(new configMapInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedEndpointsInformer Endpoints⁔(/*this*/ ref version v) {
    return new endpointsInformerжTypedEndpointsInformer(Ꮡ(new endpointsInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedEventInformer Events⁔(/*this*/ ref version v) {
    return new eventInformerжTypedEventInformer(Ꮡ(new eventInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedLimitRangeInformer LimitRanges⁔(/*this*/ ref version v) {
    return new limitRangeInformerжTypedLimitRangeInformer(Ꮡ(new limitRangeInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedNamespaceInformer Namespaces⁔(/*this*/ ref version v) {
    return new namespaceInformerжTypedNamespaceInformer(Ꮡ(new namespaceInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedNodeInformer Nodes⁔(/*this*/ ref version v) {
    return new nodeInformerжTypedNodeInformer(Ꮡ(new nodeInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedPersistentVolumeInformer PersistentVolumes⁔(/*this*/ ref version v) {
    return new persistentVolumeInformerжTypedPersistentVolumeInformer(Ꮡ(new persistentVolumeInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedPersistentVolumeClaimInformer PersistentVolumeClaims⁔(/*this*/ ref version v) {
    return new persistentVolumeClaimInformerжTypedPersistentVolumeClaimInformer(Ꮡ(new persistentVolumeClaimInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedPodInformer Pods⁔(/*this*/ ref version v) {
    return new podInformerжTypedPodInformer(Ꮡ(new podInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedPodTemplateInformer PodTemplates⁔(/*this*/ ref version v) {
    return new podTemplateInformerжTypedPodTemplateInformer(Ꮡ(new podTemplateInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedReplicationControllerInformer ReplicationControllers⁔(/*this*/ ref version v) {
    return new replicationControllerInformerжTypedReplicationControllerInformer(Ꮡ(new replicationControllerInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedResourceQuotaInformer ResourceQuotas⁔(/*this*/ ref version v) {
    return new resourceQuotaInformerжTypedResourceQuotaInformer(Ꮡ(new resourceQuotaInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedSecretInformer Secrets⁔(/*this*/ ref version v) {
    return new secretInformerжTypedSecretInformer(Ꮡ(new secretInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedServiceInformer Services⁔(/*this*/ ref version v) {
    return new serviceInformerжTypedServiceInformer(Ꮡ(new serviceInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedServiceAccountInformer ServiceAccounts⁔(/*this*/ ref version v) {
    return new serviceAccountInformerжTypedServiceAccountInformer(Ꮡ(new serviceAccountInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

} // end v1_package
