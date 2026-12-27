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

using admissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using ꓸꓸꓸv1alpha1ꓸValidationAction = variadic<global::go.k8s.io.api.admissionregistration.v1alpha1_package.ValidationAction>;

partial class v1alpha1_package {

partial struct ValidatingAdmissionPolicyBindingSpecApplyConfiguration {
    public ж<@string> PolicyName; /*`json:"policyName,omitempty"`*/
    public ж<ParamRefApplyConfiguration> ParamRef; /*`json:"paramRef,omitempty"`*/
    public ж<MatchResourcesApplyConfiguration> MatchResources; /*`json:"matchResources,omitempty"`*/
    public slice<admissionregistrationv1alpha1.ValidationAction> ValidationActions; /*`json:"validationActions,omitempty"`*/
}

public static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> ValidatingAdmissionPolicyBindingSpec() {
    return Ꮡ(new ValidatingAdmissionPolicyBindingSpecApplyConfiguration());
}

internal static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithPolicyName⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PolicyName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithParamRef⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<ParamRefApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ParamRef = value;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithMatchResources⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.MatchResources = value;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> WithValidationActions⁔(/*this*/ ж<ValidatingAdmissionPolicyBindingSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1alpha1ꓸValidationAction valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ValidationActions = append(b.ValidationActions, values[i]);
    }
    return Ꮡb;
}

} // end v1alpha1_package
