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

using v1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using admissionregistrationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedadmissionregistrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeValidatingWebhookConfigurations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>, ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.ValidatingWebhookConfigurationApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAdmissionregistrationV1beta1> Fake;
}

internal static typedadmissionregistrationv1beta1.ValidatingWebhookConfigurationInterface newFakeValidatingWebhookConfigurations(ж<FakeAdmissionregistrationV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("validatingwebhookconfigurations");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("ValidatingWebhookConfiguration");
    return new fakeValidatingWebhookConfigurationsжValidatingWebhookConfigurationInterface(Ꮡ(new fakeValidatingWebhookConfigurations(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.ValidatingWebhookConfiguration>, ж<v1beta1.ValidatingWebhookConfigurationList>, ж<admissionregistrationv1beta1.ValidatingWebhookConfigurationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.ValidatingWebhookConfiguration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.ValidatingWebhookConfigurationList>>, gentype.namedObjectΔshapeDyn<ж<admissionregistrationv1beta1.ValidatingWebhookConfigurationApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeValidatingWebhookConfigurations.func1")] () => Ꮡ(new v1beta1.ValidatingWebhookConfiguration()),
            [GoFunc("newFakeValidatingWebhookConfigurations.func2")] () => Ꮡ(new v1beta1.ValidatingWebhookConfigurationList()),
            [GoFunc("newFakeValidatingWebhookConfigurations.func3")] (ж<v1beta1.ValidatingWebhookConfigurationList> dst, ж<v1beta1.ValidatingWebhookConfigurationList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeValidatingWebhookConfigurations.func4")] (ж<v1beta1.ValidatingWebhookConfigurationList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeValidatingWebhookConfigurations.func5")] (ж<v1beta1.ValidatingWebhookConfigurationList> list, slice<ж<v1beta1.ValidatingWebhookConfiguration>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
