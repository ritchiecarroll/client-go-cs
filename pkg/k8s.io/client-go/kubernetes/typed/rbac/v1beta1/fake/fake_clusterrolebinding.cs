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

namespace go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1;

using v1beta1 = global::go.k8s.io.api.rbac.v1beta1_package;
using rbacv1beta1 = global::go.k8s.io.client_go.applyconfigurations.rbac.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedrbacv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeClusterRoleBindings {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.rbac.v1beta1_package.ClusterRoleBinding>, ж<k8s.io.api.rbac.v1beta1_package.ClusterRoleBindingList>, ж<k8s.io.client_go.applyconfigurations.rbac.v1beta1_package.ClusterRoleBindingApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.rbac.v1beta1_package.ClusterRoleBinding>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.rbac.v1beta1_package.ClusterRoleBindingList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.rbac.v1beta1_package.ClusterRoleBindingApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeRbacV1beta1> Fake;
}

internal static typedrbacv1beta1.ClusterRoleBindingInterface newFakeClusterRoleBindings(ж<FakeRbacV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("clusterrolebindings");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("ClusterRoleBinding");
    return new fakeClusterRoleBindingsжClusterRoleBindingInterface(Ꮡ(new fakeClusterRoleBindings(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.ClusterRoleBinding>, ж<v1beta1.ClusterRoleBindingList>, ж<rbacv1beta1.ClusterRoleBindingApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.ClusterRoleBinding>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.ClusterRoleBindingList>>, gentype.namedObjectΔshapeDyn<ж<rbacv1beta1.ClusterRoleBindingApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeClusterRoleBindings.func1")] () => Ꮡ(new v1beta1.ClusterRoleBinding()),
            [GoFunc("newFakeClusterRoleBindings.func2")] () => Ꮡ(new v1beta1.ClusterRoleBindingList()),
            [GoFunc("newFakeClusterRoleBindings.func3")] (ж<v1beta1.ClusterRoleBindingList> dst, ж<v1beta1.ClusterRoleBindingList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeClusterRoleBindings.func4")] (ж<v1beta1.ClusterRoleBindingList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeClusterRoleBindings.func5")] (ж<v1beta1.ClusterRoleBindingList> list, slice<ж<v1beta1.ClusterRoleBinding>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
