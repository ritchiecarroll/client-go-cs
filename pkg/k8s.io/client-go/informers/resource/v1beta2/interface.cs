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

namespace go.k8s.io.client_go.informers.resource;

using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;

partial class v1beta2_package {

partial interface Interface {
    TypedDeviceClassInformer DeviceClasses();
    TypedDeviceTaintRuleInformer DeviceTaintRules();
    TypedResourceClaimInformer ResourceClaims();
    TypedResourceClaimTemplateInformer ResourceClaimTemplates();
    TypedResourceSliceInformer ResourceSlices();
}

partial struct version {
    internal internalinterfaces.SharedInformerFactory factory;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static Interface New(internalinterfaces.SharedInformerFactory f, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return new versionжInterface(Ꮡ(new version(factory: f, @namespace: @namespace, tweakListOptions: tweakListOptions)));
}

internal static TypedDeviceClassInformer DeviceClasses⁔(/*this*/ ref version v) {
    return new deviceClassInformerжTypedDeviceClassInformer(Ꮡ(new deviceClassInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedDeviceTaintRuleInformer DeviceTaintRules⁔(/*this*/ ref version v) {
    return new deviceTaintRuleInformerжTypedDeviceTaintRuleInformer(Ꮡ(new deviceTaintRuleInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedResourceClaimInformer ResourceClaims⁔(/*this*/ ref version v) {
    return new resourceClaimInformerжTypedResourceClaimInformer(Ꮡ(new resourceClaimInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedResourceClaimTemplateInformer ResourceClaimTemplates⁔(/*this*/ ref version v) {
    return new resourceClaimTemplateInformerжTypedResourceClaimTemplateInformer(Ꮡ(new resourceClaimTemplateInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedResourceSliceInformer ResourceSlices⁔(/*this*/ ref version v) {
    return new resourceSliceInformerжTypedResourceSliceInformer(Ꮡ(new resourceSliceInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

} // end v1beta2_package
