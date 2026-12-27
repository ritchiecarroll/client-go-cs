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

partial struct fakeValidatingAdmissionPolicies {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAdmissionregistrationV1alpha1> Fake;
}

internal static typedadmissionregistrationv1alpha1.ValidatingAdmissionPolicyInterface newFakeValidatingAdmissionPolicies(ж<FakeAdmissionregistrationV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("validatingadmissionpolicies");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicy");
    return new fakeValidatingAdmissionPoliciesжValidatingAdmissionPolicyInterface(Ꮡ(new fakeValidatingAdmissionPolicies(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.ValidatingAdmissionPolicy>, ж<v1alpha1.ValidatingAdmissionPolicyList>, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.ValidatingAdmissionPolicy>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.ValidatingAdmissionPolicyList>>, gentype.namedObjectΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeValidatingAdmissionPolicies.func1")] () => Ꮡ(new v1alpha1.ValidatingAdmissionPolicy()),
            [GoFunc("newFakeValidatingAdmissionPolicies.func2")] () => Ꮡ(new v1alpha1.ValidatingAdmissionPolicyList()),
            [GoFunc("newFakeValidatingAdmissionPolicies.func3")] (ж<v1alpha1.ValidatingAdmissionPolicyList> dst, ж<v1alpha1.ValidatingAdmissionPolicyList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeValidatingAdmissionPolicies.func4")] (ж<v1alpha1.ValidatingAdmissionPolicyList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeValidatingAdmissionPolicies.func5")] (ж<v1alpha1.ValidatingAdmissionPolicyList> list, slice<ж<v1alpha1.ValidatingAdmissionPolicy>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
