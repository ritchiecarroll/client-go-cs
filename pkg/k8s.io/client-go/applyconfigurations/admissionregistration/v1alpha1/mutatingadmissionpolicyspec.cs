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

using v1 = global::go.k8s.io.api.admissionregistration.v1_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using ꓸꓸꓸжMatchConditionApplyConfiguration = variadic<ж<v1alpha1_package.MatchConditionApplyConfiguration>>;
using ꓸꓸꓸжMutationApplyConfiguration = variadic<ж<v1alpha1_package.MutationApplyConfiguration>>;
using ꓸꓸꓸжVariableApplyConfiguration = variadic<ж<v1alpha1_package.VariableApplyConfiguration>>;

partial class v1alpha1_package {

partial struct MutatingAdmissionPolicySpecApplyConfiguration {
    public ж<ParamKindApplyConfiguration> ParamKind; /*`json:"paramKind,omitempty"`*/
    public ж<MatchResourcesApplyConfiguration> MatchConstraints; /*`json:"matchConstraints,omitempty"`*/
    public slice<VariableApplyConfiguration> Variables; /*`json:"variables,omitempty"`*/
    public slice<MutationApplyConfiguration> Mutations; /*`json:"mutations,omitempty"`*/
    public ж<admissionregistrationv1alpha1.FailurePolicyType> FailurePolicy; /*`json:"failurePolicy,omitempty"`*/
    public slice<MatchConditionApplyConfiguration> MatchConditions; /*`json:"matchConditions,omitempty"`*/
    public ж<v1.ReinvocationPolicyType> ReinvocationPolicy; /*`json:"reinvocationPolicy,omitempty"`*/
}

public static ж<MutatingAdmissionPolicySpecApplyConfiguration> MutatingAdmissionPolicySpec() {
    return Ꮡ(new MutatingAdmissionPolicySpecApplyConfiguration());
}

internal static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithParamKind⁔(/*this*/ ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<ParamKindApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ParamKind = value;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithMatchConstraints⁔(/*this*/ ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.MatchConstraints = value;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithVariables⁔(/*this*/ ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжVariableApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVariables");
        }
        b.Variables = append(b.Variables, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithMutations⁔(/*this*/ ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMutationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithMutations");
        }
        b.Mutations = append(b.Mutations, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithFailurePolicy⁔(/*this*/ ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, admissionregistrationv1alpha1.FailurePolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FailurePolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithMatchConditions⁔(/*this*/ ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMatchConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithMatchConditions");
        }
        b.MatchConditions = append(b.MatchConditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicySpecApplyConfiguration> WithReinvocationPolicy⁔(/*this*/ ж<MutatingAdmissionPolicySpecApplyConfiguration> Ꮡb, v1.ReinvocationPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReinvocationPolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
