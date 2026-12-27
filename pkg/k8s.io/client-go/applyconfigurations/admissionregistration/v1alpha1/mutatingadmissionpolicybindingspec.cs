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

partial class v1alpha1_package {

partial struct MutatingAdmissionPolicyBindingSpecApplyConfiguration {
    public ж<@string> PolicyName; /*`json:"policyName,omitempty"`*/
    public ж<ParamRefApplyConfiguration> ParamRef; /*`json:"paramRef,omitempty"`*/
    public ж<MatchResourcesApplyConfiguration> MatchResources; /*`json:"matchResources,omitempty"`*/
}

public static ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> MutatingAdmissionPolicyBindingSpec() {
    return Ꮡ(new MutatingAdmissionPolicyBindingSpecApplyConfiguration());
}

internal static ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> WithPolicyName⁔(/*this*/ ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PolicyName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> WithParamRef⁔(/*this*/ ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<ParamRefApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ParamRef = value;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> WithMatchResources⁔(/*this*/ ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.MatchResources = value;
    return Ꮡb;
}

} // end v1alpha1_package
