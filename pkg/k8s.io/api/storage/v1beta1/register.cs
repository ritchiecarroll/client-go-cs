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

namespace go.k8s.io.api.storage;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1beta1_package {

public static readonly @string GroupName = "storage.k8s.io"u8;

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: GroupName, Version: "v1beta1"));
public static ref schema.GroupVersion SchemeGroupVersion => ref ((StaticBox<schema.GroupVersion>)ᏑSchemeGroupVersion).ValueSlot;

public static schema.GroupResource Resource(@string resource) {
    return SchemeGroupVersion.WithResource(resource).GroupResource();
}

public static readonly ж<runtime.SchemeBuilder> ᏑSchemeBuilder = new StaticBox<runtime.SchemeBuilder>(default(runtime.SchemeBuilder));
public static ref runtime.SchemeBuilder SchemeBuilder => ref ((StaticBox<runtime.SchemeBuilder>)ᏑSchemeBuilder).ValueSlot;
internal static void initᴛSchemeBuilder() { SchemeBuilder = runtime.NewSchemeBuilder(addKnownTypes); }
internal static ж<runtime.SchemeBuilder> localSchemeBuilder;
internal static void initᴛlocalSchemeBuilder() { localSchemeBuilder = ᏑSchemeBuilder; }
public static readonly ж<Func<ж<runtime.Scheme>, error>> ᏑAddToScheme = new StaticBox<Func<ж<runtime.Scheme>, error>>(default(Func<ж<runtime.Scheme>, error>));
public static ref Func<ж<runtime.Scheme>, error> AddToScheme => ref ((StaticBox<Func<ж<runtime.Scheme>, error>>)ᏑAddToScheme).ValueSlot;
internal static void initᴛAddToScheme() { AddToScheme = localSchemeBuilder.AddToScheme; }

internal static error addKnownTypes(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    scheme.AddKnownTypes(SchemeGroupVersion,
        new StorageClassжObject(Ꮡ(new StorageClass())),
        new StorageClassListжObject(Ꮡ(new StorageClassList())),

        new VolumeAttachmentжObject(Ꮡ(new VolumeAttachment())),
        new VolumeAttachmentListжObject(Ꮡ(new VolumeAttachmentList())),

        new CSIDriverжObject(Ꮡ(new CSIDriver())),
        new CSIDriverListжObject(Ꮡ(new CSIDriverList())),

        new CSINodeжObject(Ꮡ(new CSINode())),
        new CSINodeListжObject(Ꮡ(new CSINodeList())),

        new CSIStorageCapacityжObject(Ꮡ(new CSIStorageCapacity())),
        new CSIStorageCapacityListжObject(Ꮡ(new CSIStorageCapacityList())),

        new VolumeAttributesClassжObject(Ꮡ(new VolumeAttributesClass())),
        new VolumeAttributesClassListжObject(Ꮡ(new VolumeAttributesClassList())));

    metav1.AddToGroupVersion(Ꮡscheme, SchemeGroupVersion);
    return default;
}

} // end v1beta1_package
