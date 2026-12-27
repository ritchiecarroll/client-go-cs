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

partial struct fakeMutatingWebhookConfigurations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>, ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfigurationList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.MutatingWebhookConfigurationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfigurationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.MutatingWebhookConfigurationApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAdmissionregistrationV1beta1> Fake;
}

internal static typedadmissionregistrationv1beta1.MutatingWebhookConfigurationInterface newFakeMutatingWebhookConfigurations(ж<FakeAdmissionregistrationV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("mutatingwebhookconfigurations");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("MutatingWebhookConfiguration");
    return new fakeMutatingWebhookConfigurationsжMutatingWebhookConfigurationInterface(Ꮡ(new fakeMutatingWebhookConfigurations(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.MutatingWebhookConfiguration>, ж<v1beta1.MutatingWebhookConfigurationList>, ж<admissionregistrationv1beta1.MutatingWebhookConfigurationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.MutatingWebhookConfiguration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.MutatingWebhookConfigurationList>>, gentype.namedObjectΔshapeDyn<ж<admissionregistrationv1beta1.MutatingWebhookConfigurationApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeMutatingWebhookConfigurations.func1")] () => Ꮡ(new v1beta1.MutatingWebhookConfiguration()),
            [GoFunc("newFakeMutatingWebhookConfigurations.func2")] () => Ꮡ(new v1beta1.MutatingWebhookConfigurationList()),
            [GoFunc("newFakeMutatingWebhookConfigurations.func3")] (ж<v1beta1.MutatingWebhookConfigurationList> dst, ж<v1beta1.MutatingWebhookConfigurationList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeMutatingWebhookConfigurations.func4")] (ж<v1beta1.MutatingWebhookConfigurationList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeMutatingWebhookConfigurations.func5")] (ж<v1beta1.MutatingWebhookConfigurationList> list, slice<ж<v1beta1.MutatingWebhookConfiguration>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
