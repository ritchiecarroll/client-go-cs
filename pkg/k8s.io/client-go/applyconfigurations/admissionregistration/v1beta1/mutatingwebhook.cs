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

using admissionregistrationv1 = global::go.k8s.io.api.admissionregistration.v1_package;
using admissionregistrationv1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжMatchConditionApplyConfiguration = variadic<ж<v1beta1_package.MatchConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸRuleWithOperationsApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package.RuleWithOperationsApplyConfiguration>>;

partial class v1beta1_package {

partial struct MutatingWebhookApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<WebhookClientConfigApplyConfiguration> ClientConfig; /*`json:"clientConfig,omitempty"`*/
    public slice<v1.RuleWithOperationsApplyConfiguration> Rules; /*`json:"rules,omitempty"`*/
    public ж<admissionregistrationv1beta1.FailurePolicyType> FailurePolicy; /*`json:"failurePolicy,omitempty"`*/
    public ж<admissionregistrationv1beta1.MatchPolicyType> MatchPolicy; /*`json:"matchPolicy,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> NamespaceSelector; /*`json:"namespaceSelector,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> ObjectSelector; /*`json:"objectSelector,omitempty"`*/
    public ж<admissionregistrationv1beta1.SideEffectClass> SideEffects; /*`json:"sideEffects,omitempty"`*/
    public ж<int32> TimeoutSeconds; /*`json:"timeoutSeconds,omitempty"`*/
    public slice<@string> AdmissionReviewVersions; /*`json:"admissionReviewVersions,omitempty"`*/
    public ж<admissionregistrationv1.ReinvocationPolicyType> ReinvocationPolicy; /*`json:"reinvocationPolicy,omitempty"`*/
    public slice<MatchConditionApplyConfiguration> MatchConditions; /*`json:"matchConditions,omitempty"`*/
}

public static ж<MutatingWebhookApplyConfiguration> MutatingWebhook() {
    return Ꮡ(new MutatingWebhookApplyConfiguration());
}

internal static ж<MutatingWebhookApplyConfiguration> WithName⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithClientConfig⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, ж<WebhookClientConfigApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ClientConfig = value;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithRules⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸRuleWithOperationsApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRules");
        }
        b.Rules = append(b.Rules, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithFailurePolicy⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1beta1.FailurePolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FailurePolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithMatchPolicy⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1beta1.MatchPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MatchPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithNamespaceSelector⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NamespaceSelector = value;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithObjectSelector⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ObjectSelector = value;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithSideEffects⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1beta1.SideEffectClass valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SideEffects = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithTimeoutSeconds⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TimeoutSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithAdmissionReviewVersions⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.AdmissionReviewVersions = append(b.AdmissionReviewVersions, values[i]);
    }
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithReinvocationPolicy⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, admissionregistrationv1.ReinvocationPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReinvocationPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookApplyConfiguration> WithMatchConditions⁔(/*this*/ ж<MutatingWebhookApplyConfiguration> Ꮡb, params ꓸꓸꓸжMatchConditionApplyConfiguration valuesʗp) {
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

} // end v1beta1_package
