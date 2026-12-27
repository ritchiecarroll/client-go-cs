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

partial struct fakeMutatingAdmissionPolicyBindings {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBindingList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBindingApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBindingList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBindingApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAdmissionregistrationV1alpha1> Fake;
}

internal static typedadmissionregistrationv1alpha1.MutatingAdmissionPolicyBindingInterface newFakeMutatingAdmissionPolicyBindings(ж<FakeAdmissionregistrationV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("mutatingadmissionpolicybindings");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicyBinding");
    return new fakeMutatingAdmissionPolicyBindingsжMutatingAdmissionPolicyBindingInterface(Ꮡ(new fakeMutatingAdmissionPolicyBindings(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.MutatingAdmissionPolicyBinding>, ж<v1alpha1.MutatingAdmissionPolicyBindingList>, ж<admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.MutatingAdmissionPolicyBinding>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.MutatingAdmissionPolicyBindingList>>, gentype.namedObjectΔshapeDyn<ж<admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeMutatingAdmissionPolicyBindings.func1")] () => Ꮡ(new v1alpha1.MutatingAdmissionPolicyBinding()),
            [GoFunc("newFakeMutatingAdmissionPolicyBindings.func2")] () => Ꮡ(new v1alpha1.MutatingAdmissionPolicyBindingList()),
            [GoFunc("newFakeMutatingAdmissionPolicyBindings.func3")] (ж<v1alpha1.MutatingAdmissionPolicyBindingList> dst, ж<v1alpha1.MutatingAdmissionPolicyBindingList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeMutatingAdmissionPolicyBindings.func4")] (ж<v1alpha1.MutatingAdmissionPolicyBindingList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeMutatingAdmissionPolicyBindings.func5")] (ж<v1alpha1.MutatingAdmissionPolicyBindingList> list, slice<ж<v1alpha1.MutatingAdmissionPolicyBinding>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
