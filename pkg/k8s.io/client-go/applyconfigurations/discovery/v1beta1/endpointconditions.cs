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

partial class v1beta1_package {

partial struct EndpointConditionsApplyConfiguration {
    public ж<bool> Ready; /*`json:"ready,omitempty"`*/
    public ж<bool> Serving; /*`json:"serving,omitempty"`*/
    public ж<bool> Terminating; /*`json:"terminating,omitempty"`*/
}

public static ж<EndpointConditionsApplyConfiguration> EndpointConditions() {
    return Ꮡ(new EndpointConditionsApplyConfiguration());
}

internal static ж<EndpointConditionsApplyConfiguration> WithReady⁔(/*this*/ ж<EndpointConditionsApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Ready = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointConditionsApplyConfiguration> WithServing⁔(/*this*/ ж<EndpointConditionsApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Serving = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointConditionsApplyConfiguration> WithTerminating⁔(/*this*/ ж<EndpointConditionsApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Terminating = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
