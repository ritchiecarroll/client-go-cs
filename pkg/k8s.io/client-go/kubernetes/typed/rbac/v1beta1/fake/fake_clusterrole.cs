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

partial struct fakeClusterRoles {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.rbac.v1beta1_package.ClusterRole>, ж<k8s.io.api.rbac.v1beta1_package.ClusterRoleList>, ж<k8s.io.client_go.applyconfigurations.rbac.v1beta1_package.ClusterRoleApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.rbac.v1beta1_package.ClusterRole>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.rbac.v1beta1_package.ClusterRoleList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.rbac.v1beta1_package.ClusterRoleApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeRbacV1beta1> Fake;
}

internal static typedrbacv1beta1.ClusterRoleInterface newFakeClusterRoles(ж<FakeRbacV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("clusterroles");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("ClusterRole");
    return new fakeClusterRolesжClusterRoleInterface(Ꮡ(new fakeClusterRoles(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.ClusterRole>, ж<v1beta1.ClusterRoleList>, ж<rbacv1beta1.ClusterRoleApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.ClusterRole>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.ClusterRoleList>>, gentype.namedObjectΔshapeDyn<ж<rbacv1beta1.ClusterRoleApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeClusterRoles.func1")] () => Ꮡ(new v1beta1.ClusterRole()),
            [GoFunc("newFakeClusterRoles.func2")] () => Ꮡ(new v1beta1.ClusterRoleList()),
            [GoFunc("newFakeClusterRoles.func3")] (ж<v1beta1.ClusterRoleList> dst, ж<v1beta1.ClusterRoleList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeClusterRoles.func4")] (ж<v1beta1.ClusterRoleList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeClusterRoles.func5")] (ж<v1beta1.ClusterRoleList> list, slice<ж<v1beta1.ClusterRole>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
