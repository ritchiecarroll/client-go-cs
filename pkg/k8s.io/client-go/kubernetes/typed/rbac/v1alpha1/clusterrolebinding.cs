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

partial interface ClusterRoleBindingsGetter {
    ClusterRoleBindingInterface ClusterRoleBindings();
}

partial interface ClusterRoleBindingInterface {
    (ж<rbacv1alpha1.ClusterRoleBinding>, error) Create(context.Context ctx, ж<rbacv1alpha1.ClusterRoleBinding> clusterRoleBinding, v1.CreateOptions opts);
    (ж<rbacv1alpha1.ClusterRoleBinding>, error) Update(context.Context ctx, ж<rbacv1alpha1.ClusterRoleBinding> clusterRoleBinding, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<rbacv1alpha1.ClusterRoleBinding>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<rbacv1alpha1.ClusterRoleBindingList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<rbacv1alpha1.ClusterRoleBinding> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<rbacv1alpha1.ClusterRoleBinding> result, error err) Apply(context.Context ctx, ж<applyconfigurationsrbacv1alpha1.ClusterRoleBindingApplyConfiguration> clusterRoleBinding, v1.ApplyOptions opts);
}

partial struct clusterRoleBindings {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, ж<k8s.io.api.rbac.v1alpha1_package.ClusterRoleBindingList>, ж<k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package.ClusterRoleBindingApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.rbac.v1alpha1_package.ClusterRoleBindingList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package.ClusterRoleBindingApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<clusterRoleBindings> newClusterRoleBindings(ж<RbacV1alpha1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<rbacv1alpha1.ClusterRoleBinding>, gentype.objectWithMetaΔshapeDyn<ж<rbacv1alpha1.ClusterRoleBinding>>>();
    return Ꮡ(new clusterRoleBindings(
        gentype.NewClientWithListAndApply<ж<rbacv1alpha1.ClusterRoleBinding>, ж<rbacv1alpha1.ClusterRoleBindingList>, ж<applyconfigurationsrbacv1alpha1.ClusterRoleBindingApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<rbacv1alpha1.ClusterRoleBinding>>, gentype.runtimeꓸObjectΔshapeDyn<ж<rbacv1alpha1.ClusterRoleBindingList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsrbacv1alpha1.ClusterRoleBindingApplyConfiguration>>>(
            "clusterrolebindings",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newClusterRoleBindings.func1")] () => Ꮡ(new rbacv1alpha1.ClusterRoleBinding()),
            [GoFunc("newClusterRoleBindings.func2")] () => Ꮡ(new rbacv1alpha1.ClusterRoleBindingList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
