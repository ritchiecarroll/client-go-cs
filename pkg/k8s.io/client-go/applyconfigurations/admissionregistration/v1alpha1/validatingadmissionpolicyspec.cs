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
using ꓸꓸꓸжAuditAnnotationApplyConfiguration = variadic<ж<v1alpha1_package.AuditAnnotationApplyConfiguration>>;
using ꓸꓸꓸжMatchConditionApplyConfiguration = variadic<ж<v1alpha1_package.MatchConditionApplyConfiguration>>;
using ꓸꓸꓸжValidationApplyConfiguration = variadic<ж<v1alpha1_package.ValidationApplyConfiguration>>;
using ꓸꓸꓸжVariableApplyConfiguration = variadic<ж<v1alpha1_package.VariableApplyConfiguration>>;

partial class v1alpha1_package {

partial struct ValidatingAdmissionPolicySpecApplyConfiguration {
    public ж<ParamKindApplyConfiguration> ParamKind; /*`json:"paramKind,omitempty"`*/
    public ж<MatchResourcesApplyConfiguration> MatchConstraints; /*`json:"matchConstraints,omitempty"`*/
    public slice<ValidationApplyConfiguration> Validations; /*`json:"validations,omitempty"`*/
    public ж<admissionregistrationv1alpha1.FailurePolicyType> FailurePolicy; /*`json:"failurePolicy,omitempty"`*/
    public slice<AuditAnnotationApplyConfiguration> AuditAnnotations; /*`json:"auditAnnotations,omitempty"`*/
    public slice<MatchConditionApplyConfiguration> MatchConditions; /*`json:"matchConditions,omitempty"`*/
    public slice<VariableApplyConfiguration> Variables; /*`json:"variables,omitempty"`*/
}

public static ж<ValidatingAdmissionPolicySpecApplyConfiguration> ValidatingAdmissionPolicySpec() {
    return Ꮡ(new ValidatingAdmissionPolicySpecApplyConfiguration());
}

internal static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithParamKind⁔(/*this*/ ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<ParamKindApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ParamKind = value;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithMatchConstraints⁔(/*this*/ ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, ж<MatchResourcesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.MatchConstraints = value;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithValidations⁔(/*this*/ ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжValidationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithValidations");
        }
        b.Validations = append(b.Validations, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithFailurePolicy⁔(/*this*/ ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, admissionregistrationv1alpha1.FailurePolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FailurePolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithAuditAnnotations⁔(/*this*/ ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжAuditAnnotationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithAuditAnnotations");
        }
        b.AuditAnnotations = append(b.AuditAnnotations, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithMatchConditions⁔(/*this*/ ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMatchConditionApplyConfiguration valuesʗp) {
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

internal static ж<ValidatingAdmissionPolicySpecApplyConfiguration> WithVariables⁔(/*this*/ ж<ValidatingAdmissionPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжVariableApplyConfiguration valuesʗp) {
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

} // end v1alpha1_package
