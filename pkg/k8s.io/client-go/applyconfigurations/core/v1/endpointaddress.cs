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

partial class v1_package {

partial struct EndpointAddressApplyConfiguration {
    public ж<@string> IP; /*`json:"ip,omitempty"`*/
    public ж<@string> Hostname; /*`json:"hostname,omitempty"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty"`*/
    public ж<ObjectReferenceApplyConfiguration> TargetRef; /*`json:"targetRef,omitempty"`*/
}

public static ж<EndpointAddressApplyConfiguration> EndpointAddress() {
    return Ꮡ(new EndpointAddressApplyConfiguration());
}

internal static ж<EndpointAddressApplyConfiguration> WithIP⁔(/*this*/ ж<EndpointAddressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointAddressApplyConfiguration> WithHostname⁔(/*this*/ ж<EndpointAddressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Hostname = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointAddressApplyConfiguration> WithNodeName⁔(/*this*/ ж<EndpointAddressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointAddressApplyConfiguration> WithTargetRef⁔(/*this*/ ж<EndpointAddressApplyConfiguration> Ꮡb, ж<ObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.TargetRef = value;
    return Ꮡb;
}

} // end v1_package
