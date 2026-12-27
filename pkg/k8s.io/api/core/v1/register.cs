/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.api.core;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

public static readonly @string GroupName = ""u8;

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: GroupName, Version: "v1"));
public static ref schema.GroupVersion SchemeGroupVersion => ref ((StaticBox<schema.GroupVersion>)ᏑSchemeGroupVersion).ValueSlot;

public static schema.GroupResource Resource(@string resource) {
    return SchemeGroupVersion.WithResource(resource).GroupResource();
}

public static readonly ж<runtime.SchemeBuilder> ᏑSchemeBuilder = new StaticBox<runtime.SchemeBuilder>(default(runtime.SchemeBuilder));
public static ref runtime.SchemeBuilder SchemeBuilder => ref ((StaticBox<runtime.SchemeBuilder>)ᏑSchemeBuilder).ValueSlot;
internal static void initᴛSchemeBuilder() { SchemeBuilder = runtime.NewSchemeBuilder(addKnownTypes); }
public static readonly ж<Func<ж<runtime.Scheme>, error>> ᏑAddToScheme = new StaticBox<Func<ж<runtime.Scheme>, error>>(default(Func<ж<runtime.Scheme>, error>));
public static ref Func<ж<runtime.Scheme>, error> AddToScheme => ref ((StaticBox<Func<ж<runtime.Scheme>, error>>)ᏑAddToScheme).ValueSlot;
internal static void initᴛAddToScheme() { AddToScheme = ᏑSchemeBuilder.AddToScheme; }

internal static error addKnownTypes(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    scheme.AddKnownTypes(SchemeGroupVersion,
        new PodжObject(Ꮡ(new Pod())),
        new PodListжObject(Ꮡ(new PodList())),
        new PodTemplateжObject(Ꮡ(new PodTemplate())),
        new PodTemplateListжObject(Ꮡ(new PodTemplateList())),
        new ReplicationControllerжObject(Ꮡ(new ReplicationController())),
        new ReplicationControllerListжObject(Ꮡ(new ReplicationControllerList())),
        new ServiceжObject(Ꮡ(new Service())),
        new ServiceProxyOptionsжObject(Ꮡ(new ServiceProxyOptions())),
        new ServiceListжObject(Ꮡ(new ServiceList())),
        new EndpointsжObject(Ꮡ(new Endpoints())),
        new EndpointsListжObject(Ꮡ(new EndpointsList())),
        new NodeжObject(Ꮡ(new Node())),
        new NodeListжObject(Ꮡ(new NodeList())),
        new NodeProxyOptionsжObject(Ꮡ(new NodeProxyOptions())),
        new BindingжObject(Ꮡ(new Binding())),
        new EventжObject(Ꮡ(new Event())),
        new EventListжObject(Ꮡ(new EventList())),
        new ListжObject(Ꮡ(new List(new metav1.List()))),
        new LimitRangeжObject(Ꮡ(new LimitRange())),
        new LimitRangeListжObject(Ꮡ(new LimitRangeList())),
        new ResourceQuotaжObject(Ꮡ(new ResourceQuota())),
        new ResourceQuotaListжObject(Ꮡ(new ResourceQuotaList())),
        new NamespaceжObject(Ꮡ(new Namespace())),
        new NamespaceListжObject(Ꮡ(new NamespaceList())),
        new SecretжObject(Ꮡ(new Secret())),
        new SecretListжObject(Ꮡ(new SecretList())),
        new ServiceAccountжObject(Ꮡ(new ServiceAccount())),
        new ServiceAccountListжObject(Ꮡ(new ServiceAccountList())),
        new PersistentVolumeжObject(Ꮡ(new PersistentVolume())),
        new PersistentVolumeListжObject(Ꮡ(new PersistentVolumeList())),
        new PersistentVolumeClaimжObject(Ꮡ(new PersistentVolumeClaim())),
        new PersistentVolumeClaimListжObject(Ꮡ(new PersistentVolumeClaimList())),
        new PodAttachOptionsжObject(Ꮡ(new PodAttachOptions())),
        new PodLogOptionsжObject(Ꮡ(new PodLogOptions())),
        new PodExecOptionsжObject(Ꮡ(new PodExecOptions())),
        new PodPortForwardOptionsжObject(Ꮡ(new PodPortForwardOptions())),
        new PodProxyOptionsжObject(Ꮡ(new PodProxyOptions())),
        new ComponentStatusжObject(Ꮡ(new ComponentStatus())),
        new ComponentStatusListжObject(Ꮡ(new ComponentStatusList())),
        new SerializedReferenceжObject(Ꮡ(new SerializedReference())),
        new RangeAllocationжObject(Ꮡ(new RangeAllocation())),
        new ConfigMapжObject(Ꮡ(new ConfigMap())),
        new ConfigMapListжObject(Ꮡ(new ConfigMapList())));

    scheme.AddKnownTypes(SchemeGroupVersion, new metav1.StatusжObject(Ꮡ(new metav1.Status())));

    metav1.AddToGroupVersion(Ꮡscheme, SchemeGroupVersion);
    return default;
}

} // end v1_package
