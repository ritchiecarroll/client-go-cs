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

namespace go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1;

using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct FakeAdmissionregistrationV1beta1 {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
}

internal static v1beta1.MutatingAdmissionPolicyInterface MutatingAdmissionPolicies⁔(/*this*/ ж<FakeAdmissionregistrationV1beta1> Ꮡc) {
    return newFakeMutatingAdmissionPolicies(Ꮡc);
}

internal static v1beta1.MutatingAdmissionPolicyBindingInterface MutatingAdmissionPolicyBindings⁔(/*this*/ ж<FakeAdmissionregistrationV1beta1> Ꮡc) {
    return newFakeMutatingAdmissionPolicyBindings(Ꮡc);
}

internal static v1beta1.MutatingWebhookConfigurationInterface MutatingWebhookConfigurations⁔(/*this*/ ж<FakeAdmissionregistrationV1beta1> Ꮡc) {
    return newFakeMutatingWebhookConfigurations(Ꮡc);
}

internal static v1beta1.ValidatingAdmissionPolicyInterface ValidatingAdmissionPolicies⁔(/*this*/ ж<FakeAdmissionregistrationV1beta1> Ꮡc) {
    return newFakeValidatingAdmissionPolicies(Ꮡc);
}

internal static v1beta1.ValidatingAdmissionPolicyBindingInterface ValidatingAdmissionPolicyBindings⁔(/*this*/ ж<FakeAdmissionregistrationV1beta1> Ꮡc) {
    return newFakeValidatingAdmissionPolicyBindings(Ꮡc);
}

internal static v1beta1.ValidatingWebhookConfigurationInterface ValidatingWebhookConfigurations⁔(/*this*/ ж<FakeAdmissionregistrationV1beta1> Ꮡc) {
    return newFakeValidatingWebhookConfigurations(Ꮡc);
}

internal static rest.Interface RESTClient⁔(/*this*/ ref FakeAdmissionregistrationV1beta1 c) {
    ж<rest.RESTClient> ret = default;
    return new rest.RESTClientжInterface(ret);
}

} // end fake_package
