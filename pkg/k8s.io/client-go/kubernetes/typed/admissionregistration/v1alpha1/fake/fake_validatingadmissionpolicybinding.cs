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

namespace go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedadmissionregistrationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeValidatingAdmissionPolicyBindings {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAdmissionregistrationV1alpha1> Fake;
}

internal static typedadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingInterface newFakeValidatingAdmissionPolicyBindings(ж<FakeAdmissionregistrationV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("validatingadmissionpolicybindings");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyBinding");
    return new fakeValidatingAdmissionPolicyBindingsжValidatingAdmissionPolicyBindingInterface(Ꮡ(new fakeValidatingAdmissionPolicyBindings(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.ValidatingAdmissionPolicyBinding>, ж<v1alpha1.ValidatingAdmissionPolicyBindingList>, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.ValidatingAdmissionPolicyBinding>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.ValidatingAdmissionPolicyBindingList>>, gentype.namedObjectΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeValidatingAdmissionPolicyBindings.func1")] () => Ꮡ(new v1alpha1.ValidatingAdmissionPolicyBinding()),
            [GoFunc("newFakeValidatingAdmissionPolicyBindings.func2")] () => Ꮡ(new v1alpha1.ValidatingAdmissionPolicyBindingList()),
            [GoFunc("newFakeValidatingAdmissionPolicyBindings.func3")] (ж<v1alpha1.ValidatingAdmissionPolicyBindingList> dst, ж<v1alpha1.ValidatingAdmissionPolicyBindingList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeValidatingAdmissionPolicyBindings.func4")] (ж<v1alpha1.ValidatingAdmissionPolicyBindingList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeValidatingAdmissionPolicyBindings.func5")] (ж<v1alpha1.ValidatingAdmissionPolicyBindingList> list, slice<ж<v1alpha1.ValidatingAdmissionPolicyBinding>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
