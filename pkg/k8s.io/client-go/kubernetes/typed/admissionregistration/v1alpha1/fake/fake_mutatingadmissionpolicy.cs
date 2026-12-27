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

partial struct fakeMutatingAdmissionPolicies {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAdmissionregistrationV1alpha1> Fake;
}

internal static typedadmissionregistrationv1alpha1.MutatingAdmissionPolicyInterface newFakeMutatingAdmissionPolicies(ж<FakeAdmissionregistrationV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("mutatingadmissionpolicies");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicy");
    return new fakeMutatingAdmissionPoliciesжMutatingAdmissionPolicyInterface(Ꮡ(new fakeMutatingAdmissionPolicies(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.MutatingAdmissionPolicy>, ж<v1alpha1.MutatingAdmissionPolicyList>, ж<admissionregistrationv1alpha1.MutatingAdmissionPolicyApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.MutatingAdmissionPolicy>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.MutatingAdmissionPolicyList>>, gentype.namedObjectΔshapeDyn<ж<admissionregistrationv1alpha1.MutatingAdmissionPolicyApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeMutatingAdmissionPolicies.func1")] () => Ꮡ(new v1alpha1.MutatingAdmissionPolicy()),
            [GoFunc("newFakeMutatingAdmissionPolicies.func2")] () => Ꮡ(new v1alpha1.MutatingAdmissionPolicyList()),
            [GoFunc("newFakeMutatingAdmissionPolicies.func3")] (ж<v1alpha1.MutatingAdmissionPolicyList> dst, ж<v1alpha1.MutatingAdmissionPolicyList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeMutatingAdmissionPolicies.func4")] (ж<v1alpha1.MutatingAdmissionPolicyList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeMutatingAdmissionPolicies.func5")] (ж<v1alpha1.MutatingAdmissionPolicyList> list, slice<ж<v1alpha1.MutatingAdmissionPolicy>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
