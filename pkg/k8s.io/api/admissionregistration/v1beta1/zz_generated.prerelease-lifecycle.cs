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

namespace go.k8s.io.api.admissionregistration;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref MutatingAdmissionPolicy @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref MutatingAdmissionPolicy @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref MutatingAdmissionPolicy @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "MutatingAdmissionPolicy");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref MutatingAdmissionPolicy @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref MutatingAdmissionPolicyBinding @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref MutatingAdmissionPolicyBinding @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref MutatingAdmissionPolicyBinding @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "MutatingAdmissionPolicyBinding");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref MutatingAdmissionPolicyBinding @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref MutatingAdmissionPolicyBindingList @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref MutatingAdmissionPolicyBindingList @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref MutatingAdmissionPolicyBindingList @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "MutatingAdmissionPolicyBindingList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref MutatingAdmissionPolicyBindingList @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref MutatingAdmissionPolicyList @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref MutatingAdmissionPolicyList @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref MutatingAdmissionPolicyList @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "MutatingAdmissionPolicyList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref MutatingAdmissionPolicyList @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref MutatingWebhookConfiguration @in) {
    return (1, 9);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref MutatingWebhookConfiguration @in) {
    return (1, 16);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref MutatingWebhookConfiguration @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "MutatingWebhookConfiguration");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref MutatingWebhookConfiguration @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref MutatingWebhookConfigurationList @in) {
    return (1, 9);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref MutatingWebhookConfigurationList @in) {
    return (1, 16);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref MutatingWebhookConfigurationList @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "MutatingWebhookConfigurationList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref MutatingWebhookConfigurationList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ValidatingAdmissionPolicy @in) {
    return (1, 28);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ValidatingAdmissionPolicy @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ValidatingAdmissionPolicy @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ValidatingAdmissionPolicyBinding @in) {
    return (1, 28);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ValidatingAdmissionPolicyBinding @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ValidatingAdmissionPolicyBinding @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ValidatingAdmissionPolicyBindingList @in) {
    return (1, 28);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ValidatingAdmissionPolicyBindingList @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ValidatingAdmissionPolicyBindingList @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ValidatingAdmissionPolicyList @in) {
    return (1, 28);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ValidatingAdmissionPolicyList @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ValidatingAdmissionPolicyList @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ValidatingWebhookConfiguration @in) {
    return (1, 9);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ValidatingWebhookConfiguration @in) {
    return (1, 16);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ValidatingWebhookConfiguration @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "ValidatingWebhookConfiguration");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ValidatingWebhookConfiguration @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ValidatingWebhookConfigurationList @in) {
    return (1, 9);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ValidatingWebhookConfigurationList @in) {
    return (1, 16);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ValidatingWebhookConfigurationList @in) {
    return new schema.GroupVersionKind(Group: "admissionregistration.k8s.io", Version: "v1", Kind: "ValidatingWebhookConfigurationList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ValidatingWebhookConfigurationList @in) {
    return (1, 22);
}

} // end v1beta1_package
