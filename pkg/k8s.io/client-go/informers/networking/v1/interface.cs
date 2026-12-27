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

namespace go.k8s.io.client_go.informers.networking;

using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;

partial class v1_package {

partial interface Interface {
    TypedIPAddressInformer IPAddresses();
    TypedIngressInformer Ingresses();
    TypedIngressClassInformer IngressClasses();
    TypedNetworkPolicyInformer NetworkPolicies();
    TypedServiceCIDRInformer ServiceCIDRs();
}

partial struct version {
    internal internalinterfaces.SharedInformerFactory factory;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static Interface New(internalinterfaces.SharedInformerFactory f, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return new versionжInterface(Ꮡ(new version(factory: f, @namespace: @namespace, tweakListOptions: tweakListOptions)));
}

internal static TypedIPAddressInformer IPAddresses⁔(/*this*/ ref version v) {
    return new iPAddressInformerжTypedIPAddressInformer(Ꮡ(new iPAddressInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedIngressInformer Ingresses⁔(/*this*/ ref version v) {
    return new ingressInformerжTypedIngressInformer(Ꮡ(new ingressInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedIngressClassInformer IngressClasses⁔(/*this*/ ref version v) {
    return new ingressClassInformerжTypedIngressClassInformer(Ꮡ(new ingressClassInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedNetworkPolicyInformer NetworkPolicies⁔(/*this*/ ref version v) {
    return new networkPolicyInformerжTypedNetworkPolicyInformer(Ꮡ(new networkPolicyInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedServiceCIDRInformer ServiceCIDRs⁔(/*this*/ ref version v) {
    return new serviceCIDRInformerжTypedServiceCIDRInformer(Ꮡ(new serviceCIDRInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

} // end v1_package
