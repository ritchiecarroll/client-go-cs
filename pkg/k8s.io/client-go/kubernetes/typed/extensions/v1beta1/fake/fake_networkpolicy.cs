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

namespace go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1;

using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedextensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeNetworkPolicies {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, ж<k8s.io.api.extensions.v1beta1_package.NetworkPolicyList>, ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.NetworkPolicyApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.NetworkPolicyList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.NetworkPolicyApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeExtensionsV1beta1> Fake;
}

internal static typedextensionsv1beta1.NetworkPolicyInterface newFakeNetworkPolicies(ж<FakeExtensionsV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("networkpolicies");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("NetworkPolicy");
    return new fakeNetworkPoliciesжNetworkPolicyInterface(Ꮡ(new fakeNetworkPolicies(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.NetworkPolicy>, ж<v1beta1.NetworkPolicyList>, ж<extensionsv1beta1.NetworkPolicyApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.NetworkPolicy>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.NetworkPolicyList>>, gentype.namedObjectΔshapeDyn<ж<extensionsv1beta1.NetworkPolicyApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeNetworkPolicies.func1")] () => Ꮡ(new v1beta1.NetworkPolicy()),
            [GoFunc("newFakeNetworkPolicies.func2")] () => Ꮡ(new v1beta1.NetworkPolicyList()),
            [GoFunc("newFakeNetworkPolicies.func3")] (ж<v1beta1.NetworkPolicyList> dst, ж<v1beta1.NetworkPolicyList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeNetworkPolicies.func4")] (ж<v1beta1.NetworkPolicyList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeNetworkPolicies.func5")] (ж<v1beta1.NetworkPolicyList> list, slice<ж<v1beta1.NetworkPolicy>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
