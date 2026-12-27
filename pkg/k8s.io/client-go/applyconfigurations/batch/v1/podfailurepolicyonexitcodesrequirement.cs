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

namespace go.k8s.io.client_go.applyconfigurations.batch;

using batchv1 = global::go.k8s.io.api.batch.v1_package;
using v1 = global::go.k8s.io.api.batch.v1_package;
using ꓸꓸꓸint32 = variadic<int32>;

partial class v1_package {

partial struct PodFailurePolicyOnExitCodesRequirementApplyConfiguration {
    public ж<@string> ContainerName; /*`json:"containerName,omitempty"`*/
    public ж<batchv1.PodFailurePolicyOnExitCodesOperator> Operator; /*`json:"operator,omitempty"`*/
    public slice<int32> Values; /*`json:"values,omitempty"`*/
}

public static ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> PodFailurePolicyOnExitCodesRequirement() {
    return Ꮡ(new PodFailurePolicyOnExitCodesRequirementApplyConfiguration());
}

internal static ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> WithContainerName⁔(/*this*/ ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ContainerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> WithOperator⁔(/*this*/ ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> Ꮡb, batchv1.PodFailurePolicyOnExitCodesOperator valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Operator = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> WithValues⁔(/*this*/ ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> Ꮡb, params ꓸꓸꓸint32 valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Values = append(b.Values, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
