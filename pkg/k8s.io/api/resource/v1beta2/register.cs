/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.api.resource;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1beta2_package {

public static readonly @string GroupName = "resource.k8s.io"u8;

public static readonly ж<schema.GroupVersion> ᏑSchemeGroupVersion = new StaticBox<schema.GroupVersion>(new schema.GroupVersion(Group: GroupName, Version: "v1beta2"));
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
        new DeviceClassжObject(Ꮡ(new DeviceClass())),
        new DeviceClassListжObject(Ꮡ(new DeviceClassList())),
        new DeviceTaintRuleжObject(Ꮡ(new DeviceTaintRule())),
        new DeviceTaintRuleListжObject(Ꮡ(new DeviceTaintRuleList())),
        new ResourceClaimжObject(Ꮡ(new ResourceClaim())),
        new ResourceClaimListжObject(Ꮡ(new ResourceClaimList())),
        new ResourceClaimTemplateжObject(Ꮡ(new ResourceClaimTemplate())),
        new ResourceClaimTemplateListжObject(Ꮡ(new ResourceClaimTemplateList())),
        new ResourceSliceжObject(Ꮡ(new ResourceSlice())),
        new ResourceSliceListжObject(Ꮡ(new ResourceSliceList())));

    metav1.AddToGroupVersion(Ꮡscheme, SchemeGroupVersion);
    return default;
}

} // end v1beta2_package
