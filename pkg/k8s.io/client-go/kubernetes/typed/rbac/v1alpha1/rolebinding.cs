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

namespace go.k8s.io.client_go.kubernetes.typed.rbac;

using context = context_package;
using rbacv1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsrbacv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial interface RoleBindingsGetter {
    RoleBindingInterface RoleBindings(@string @namespace);
}

partial interface RoleBindingInterface {
    (ж<rbacv1alpha1.RoleBinding>, error) Create(context.Context ctx, ж<rbacv1alpha1.RoleBinding> roleBinding, v1.CreateOptions opts);
    (ж<rbacv1alpha1.RoleBinding>, error) Update(context.Context ctx, ж<rbacv1alpha1.RoleBinding> roleBinding, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<rbacv1alpha1.RoleBinding>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<rbacv1alpha1.RoleBindingList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<rbacv1alpha1.RoleBinding> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<rbacv1alpha1.RoleBinding> result, error err) Apply(context.Context ctx, ж<applyconfigurationsrbacv1alpha1.RoleBindingApplyConfiguration> roleBinding, v1.ApplyOptions opts);
}

partial struct roleBindings {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.rbac.v1alpha1_package.RoleBinding>, ж<k8s.io.api.rbac.v1alpha1_package.RoleBindingList>, ж<k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package.RoleBindingApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.rbac.v1alpha1_package.RoleBinding>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.rbac.v1alpha1_package.RoleBindingList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package.RoleBindingApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<roleBindings> newRoleBindings(ж<RbacV1alpha1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<rbacv1alpha1.RoleBinding>, gentype.objectWithMetaΔshapeDyn<ж<rbacv1alpha1.RoleBinding>>>();
    return Ꮡ(new roleBindings(
        gentype.NewClientWithListAndApply<ж<rbacv1alpha1.RoleBinding>, ж<rbacv1alpha1.RoleBindingList>, ж<applyconfigurationsrbacv1alpha1.RoleBindingApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<rbacv1alpha1.RoleBinding>>, gentype.runtimeꓸObjectΔshapeDyn<ж<rbacv1alpha1.RoleBindingList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsrbacv1alpha1.RoleBindingApplyConfiguration>>>(
            "rolebindings",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newRoleBindings.func1")] () => Ꮡ(new rbacv1alpha1.RoleBinding()),
            [GoFunc("newRoleBindings.func2")] () => Ꮡ(new rbacv1alpha1.RoleBindingList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
