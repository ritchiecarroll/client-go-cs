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

namespace go.k8s.io.client_go.applyconfigurations.flowcontrol;

using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using v1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;

partial class v1beta2_package {

partial struct LimitResponseApplyConfiguration {
    public ж<flowcontrolv1beta2.LimitResponseType> Type; /*`json:"type,omitempty"`*/
    public ж<QueuingConfigurationApplyConfiguration> Queuing; /*`json:"queuing,omitempty"`*/
}

public static ж<LimitResponseApplyConfiguration> LimitResponse() {
    return Ꮡ(new LimitResponseApplyConfiguration());
}

internal static ж<LimitResponseApplyConfiguration> WithType⁔(/*this*/ ж<LimitResponseApplyConfiguration> Ꮡb, flowcontrolv1beta2.LimitResponseType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitResponseApplyConfiguration> WithQueuing⁔(/*this*/ ж<LimitResponseApplyConfiguration> Ꮡb, ж<QueuingConfigurationApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Queuing = value;
    return Ꮡb;
}

} // end v1beta2_package
