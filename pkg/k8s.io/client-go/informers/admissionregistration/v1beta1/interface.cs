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

namespace go.k8s.io.client_go.informers.admissionregistration;

using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;

partial class v1beta1_package {

partial interface Interface {
    TypedMutatingAdmissionPolicyInformer MutatingAdmissionPolicies();
    TypedMutatingAdmissionPolicyBindingInformer MutatingAdmissionPolicyBindings();
    TypedMutatingWebhookConfigurationInformer MutatingWebhookConfigurations();
    TypedValidatingAdmissionPolicyInformer ValidatingAdmissionPolicies();
    TypedValidatingAdmissionPolicyBindingInformer ValidatingAdmissionPolicyBindings();
    TypedValidatingWebhookConfigurationInformer ValidatingWebhookConfigurations();
}

partial struct version {
    internal internalinterfaces.SharedInformerFactory factory;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static Interface New(internalinterfaces.SharedInformerFactory f, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return new versionжInterface(Ꮡ(new version(factory: f, @namespace: @namespace, tweakListOptions: tweakListOptions)));
}

internal static TypedMutatingAdmissionPolicyInformer MutatingAdmissionPolicies⁔(/*this*/ ref version v) {
    return new mutatingAdmissionPolicyInformerжTypedMutatingAdmissionPolicyInformer(Ꮡ(new mutatingAdmissionPolicyInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedMutatingAdmissionPolicyBindingInformer MutatingAdmissionPolicyBindings⁔(/*this*/ ref version v) {
    return new mutatingAdmissionPolicyBindingInformerжTypedMutatingAdmissionPolicyBindingInformer(Ꮡ(new mutatingAdmissionPolicyBindingInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedMutatingWebhookConfigurationInformer MutatingWebhookConfigurations⁔(/*this*/ ref version v) {
    return new mutatingWebhookConfigurationInformerжTypedMutatingWebhookConfigurationInformer(Ꮡ(new mutatingWebhookConfigurationInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedValidatingAdmissionPolicyInformer ValidatingAdmissionPolicies⁔(/*this*/ ref version v) {
    return new validatingAdmissionPolicyInformerжTypedValidatingAdmissionPolicyInformer(Ꮡ(new validatingAdmissionPolicyInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedValidatingAdmissionPolicyBindingInformer ValidatingAdmissionPolicyBindings⁔(/*this*/ ref version v) {
    return new validatingAdmissionPolicyBindingInformerжTypedValidatingAdmissionPolicyBindingInformer(Ꮡ(new validatingAdmissionPolicyBindingInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedValidatingWebhookConfigurationInformer ValidatingWebhookConfigurations⁔(/*this*/ ref version v) {
    return new validatingWebhookConfigurationInformerжTypedValidatingWebhookConfigurationInformer(Ꮡ(new validatingWebhookConfigurationInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

} // end v1beta1_package
