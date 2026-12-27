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

namespace go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using rbacv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedrbacv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeRoles {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.rbac.v1alpha1_package.Role>, ж<k8s.io.api.rbac.v1alpha1_package.RoleList>, ж<k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package.RoleApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.rbac.v1alpha1_package.Role>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.rbac.v1alpha1_package.RoleList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package.RoleApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeRbacV1alpha1> Fake;
}

internal static typedrbacv1alpha1.RoleInterface newFakeRoles(ж<FakeRbacV1alpha1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("roles");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("Role");
    return new fakeRolesжRoleInterface(Ꮡ(new fakeRoles(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.Role>, ж<v1alpha1.RoleList>, ж<rbacv1alpha1.RoleApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.Role>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.RoleList>>, gentype.namedObjectΔshapeDyn<ж<rbacv1alpha1.RoleApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeRoles.func1")] () => Ꮡ(new v1alpha1.Role()),
            [GoFunc("newFakeRoles.func2")] () => Ꮡ(new v1alpha1.RoleList()),
            [GoFunc("newFakeRoles.func3")] (ж<v1alpha1.RoleList> dst, ж<v1alpha1.RoleList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeRoles.func4")] (ж<v1alpha1.RoleList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeRoles.func5")] (ж<v1alpha1.RoleList> list, slice<ж<v1alpha1.Role>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
