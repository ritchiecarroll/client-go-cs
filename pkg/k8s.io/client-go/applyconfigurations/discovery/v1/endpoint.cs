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

namespace go.k8s.io.client_go.applyconfigurations.discovery;

using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct EndpointApplyConfiguration {
    public slice<@string> Addresses; /*`json:"addresses,omitempty"`*/
    public ж<EndpointConditionsApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<@string> Hostname; /*`json:"hostname,omitempty"`*/
    public ж<corev1.ObjectReferenceApplyConfiguration> TargetRef; /*`json:"targetRef,omitempty"`*/
    public map<@string, @string> DeprecatedTopology; /*`json:"deprecatedTopology,omitempty"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty"`*/
    public ж<@string> Zone; /*`json:"zone,omitempty"`*/
    public ж<EndpointHintsApplyConfiguration> Hints; /*`json:"hints,omitempty"`*/
}

public static ж<EndpointApplyConfiguration> Endpoint() {
    return Ꮡ(new EndpointApplyConfiguration());
}

internal static ж<EndpointApplyConfiguration> WithAddresses⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Addresses = append(b.Addresses, values[i]);
    }
    return Ꮡb;
}

internal static ж<EndpointApplyConfiguration> WithConditions⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, ж<EndpointConditionsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Conditions = value;
    return Ꮡb;
}

internal static ж<EndpointApplyConfiguration> WithHostname⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Hostname = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointApplyConfiguration> WithTargetRef⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, ж<corev1.ObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.TargetRef = value;
    return Ꮡb;
}

internal static ж<EndpointApplyConfiguration> WithDeprecatedTopology⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.DeprecatedTopology == nil && len(entries) > 0) {
        b.DeprecatedTopology = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.DeprecatedTopology[k] = v;
    }
    return Ꮡb;
}

internal static ж<EndpointApplyConfiguration> WithNodeName⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointApplyConfiguration> WithZone⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Zone = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointApplyConfiguration> WithHints⁔(/*this*/ ж<EndpointApplyConfiguration> Ꮡb, ж<EndpointHintsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Hints = value;
    return Ꮡb;
}

} // end v1_package
