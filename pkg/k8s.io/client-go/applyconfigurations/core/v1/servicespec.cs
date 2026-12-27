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

namespace go.k8s.io.client_go.applyconfigurations.core;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1ꓸIPFamily = variadic<global::go.k8s.io.api.core.v1_package.IPFamily>;
using ꓸꓸꓸжServicePortApplyConfiguration = variadic<ж<v1_package.ServicePortApplyConfiguration>>;

partial class v1_package {

partial struct ServiceSpecApplyConfiguration {
    public slice<ServicePortApplyConfiguration> Ports; /*`json:"ports,omitempty"`*/
    public map<@string, @string> Selector; /*`json:"selector,omitempty"`*/
    public ж<@string> ClusterIP; /*`json:"clusterIP,omitempty"`*/
    public slice<@string> ClusterIPs; /*`json:"clusterIPs,omitempty"`*/
    public ж<corev1.ServiceType> Type; /*`json:"type,omitempty"`*/
    public slice<@string> ExternalIPs; /*`json:"externalIPs,omitempty"`*/
    public ж<corev1.ServiceAffinity> SessionAffinity; /*`json:"sessionAffinity,omitempty"`*/
    public ж<@string> LoadBalancerIP; /*`json:"loadBalancerIP,omitempty"`*/
    public slice<@string> LoadBalancerSourceRanges; /*`json:"loadBalancerSourceRanges,omitempty"`*/
    public ж<@string> ExternalName; /*`json:"externalName,omitempty"`*/
    public ж<corev1.ServiceExternalTrafficPolicy> ExternalTrafficPolicy; /*`json:"externalTrafficPolicy,omitempty"`*/
    public ж<int32> HealthCheckNodePort; /*`json:"healthCheckNodePort,omitempty"`*/
    public ж<bool> PublishNotReadyAddresses; /*`json:"publishNotReadyAddresses,omitempty"`*/
    public ж<SessionAffinityConfigApplyConfiguration> SessionAffinityConfig; /*`json:"sessionAffinityConfig,omitempty"`*/
    public slice<corev1.IPFamily> IPFamilies; /*`json:"ipFamilies,omitempty"`*/
    public ж<corev1.IPFamilyPolicy> IPFamilyPolicy; /*`json:"ipFamilyPolicy,omitempty"`*/
    public ж<bool> AllocateLoadBalancerNodePorts; /*`json:"allocateLoadBalancerNodePorts,omitempty"`*/
    public ж<@string> LoadBalancerClass; /*`json:"loadBalancerClass,omitempty"`*/
    public ж<corev1.ServiceInternalTrafficPolicy> InternalTrafficPolicy; /*`json:"internalTrafficPolicy,omitempty"`*/
    public ж<@string> TrafficDistribution; /*`json:"trafficDistribution,omitempty"`*/
}

public static ж<ServiceSpecApplyConfiguration> ServiceSpec() {
    return Ꮡ(new ServiceSpecApplyConfiguration());
}

internal static ж<ServiceSpecApplyConfiguration> WithPorts⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжServicePortApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPorts");
        }
        b.Ports = append(b.Ports, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Selector == nil && len(entries) > 0) {
        b.Selector = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Selector[k] = v;
    }
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithClusterIP⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ClusterIP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithClusterIPs⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ClusterIPs = append(b.ClusterIPs, values[i]);
    }
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithType⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithExternalIPs⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ExternalIPs = append(b.ExternalIPs, values[i]);
    }
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithSessionAffinity⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceAffinity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SessionAffinity = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithLoadBalancerIP⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LoadBalancerIP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithLoadBalancerSourceRanges⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.LoadBalancerSourceRanges = append(b.LoadBalancerSourceRanges, values[i]);
    }
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithExternalName⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ExternalName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithExternalTrafficPolicy⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceExternalTrafficPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ExternalTrafficPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithHealthCheckNodePort⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HealthCheckNodePort = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithPublishNotReadyAddresses⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PublishNotReadyAddresses = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithSessionAffinityConfig⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, ж<SessionAffinityConfigApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SessionAffinityConfig = value;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithIPFamilies⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸIPFamily valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.IPFamilies = append(b.IPFamilies, values[i]);
    }
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithIPFamilyPolicy⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.IPFamilyPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IPFamilyPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithAllocateLoadBalancerNodePorts⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllocateLoadBalancerNodePorts = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithLoadBalancerClass⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LoadBalancerClass = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithInternalTrafficPolicy⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, corev1.ServiceInternalTrafficPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.InternalTrafficPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceSpecApplyConfiguration> WithTrafficDistribution⁔(/*this*/ ж<ServiceSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TrafficDistribution = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
