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

namespace go.k8s.io.client_go.listers.rbac;

using rbacv1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;

partial class v1alpha1_package {

partial interface RoleBindingLister {
    (slice<ж<rbacv1alpha1.RoleBinding>> ret, error err) List(labels.Selector selector);
    RoleBindingNamespaceLister RoleBindings(@string @namespace);
}

partial struct roleBindingLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.rbac.v1alpha1_package.RoleBinding>> ResourceIndexer;
}

public static RoleBindingLister NewRoleBindingLister(cache.Indexer indexer) {
    return new roleBindingListerжRoleBindingLister(Ꮡ(new roleBindingLister(listers.New<ж<rbacv1alpha1.RoleBinding>, listers.runtimeꓸObjectΔshapeDyn<ж<rbacv1alpha1.RoleBinding>>>(indexer, rbacv1alpha1.Resource("rolebinding")))));
}

internal static RoleBindingNamespaceLister RoleBindings⁔(/*this*/ ref roleBindingLister s, @string @namespace) {
    return new roleBindingNamespaceLister(listers.NewNamespaced<ж<rbacv1alpha1.RoleBinding>, listers.runtimeꓸObjectΔshapeDyn<ж<rbacv1alpha1.RoleBinding>>>(s.ResourceIndexer, @namespace));
}

partial interface RoleBindingNamespaceLister {
    (slice<ж<rbacv1alpha1.RoleBinding>> ret, error err) List(labels.Selector selector);
    (ж<rbacv1alpha1.RoleBinding>, error) Get(@string name);
}

partial struct roleBindingNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.rbac.v1alpha1_package.RoleBinding>> ResourceIndexer;
}

} // end v1alpha1_package
