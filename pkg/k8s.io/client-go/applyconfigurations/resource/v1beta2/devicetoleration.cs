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

namespace go.k8s.io.client_go.applyconfigurations.resource;

using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using v1beta2 = global::go.k8s.io.api.resource.v1beta2_package;

partial class v1beta2_package {

partial struct DeviceTolerationApplyConfiguration {
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<resourcev1beta2.DeviceTolerationOperator> Operator; /*`json:"operator,omitempty"`*/
    public ж<@string> Value; /*`json:"value,omitempty"`*/
    public ж<resourcev1beta2.DeviceTaintEffect> Effect; /*`json:"effect,omitempty"`*/
    public ж<int64> TolerationSeconds; /*`json:"tolerationSeconds,omitempty"`*/
}

public static ж<DeviceTolerationApplyConfiguration> DeviceToleration() {
    return Ꮡ(new DeviceTolerationApplyConfiguration());
}

internal static ж<DeviceTolerationApplyConfiguration> WithKey⁔(/*this*/ ж<DeviceTolerationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTolerationApplyConfiguration> WithOperator⁔(/*this*/ ж<DeviceTolerationApplyConfiguration> Ꮡb, resourcev1beta2.DeviceTolerationOperator valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Operator = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTolerationApplyConfiguration> WithValue⁔(/*this*/ ж<DeviceTolerationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Value = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTolerationApplyConfiguration> WithEffect⁔(/*this*/ ж<DeviceTolerationApplyConfiguration> Ꮡb, resourcev1beta2.DeviceTaintEffect valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Effect = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTolerationApplyConfiguration> WithTolerationSeconds⁔(/*this*/ ж<DeviceTolerationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TolerationSeconds = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta2_package
