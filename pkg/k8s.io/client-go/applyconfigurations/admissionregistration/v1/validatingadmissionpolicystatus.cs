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

namespace go.k8s.io.client_go.applyconfigurations.admissionregistration;

using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;

partial class v1_package {

partial struct ValidatingAdmissionPolicyStatusApplyConfiguration {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<TypeCheckingApplyConfiguration> TypeChecking; /*`json:"typeChecking,omitempty"`*/
    public slice<metav1.ConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<ValidatingAdmissionPolicyStatusApplyConfiguration> ValidatingAdmissionPolicyStatus() {
    return Ꮡ(new ValidatingAdmissionPolicyStatusApplyConfiguration());
}

internal static ж<ValidatingAdmissionPolicyStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyStatusApplyConfiguration> WithTypeChecking⁔(/*this*/ ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Ꮡb, ж<TypeCheckingApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.TypeChecking = value;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
