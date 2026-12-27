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

partial interface RoleLister {
    (slice<ж<rbacv1alpha1.Role>> ret, error err) List(labels.Selector selector);
    RoleNamespaceLister Roles(@string @namespace);
}

partial struct roleLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.rbac.v1alpha1_package.Role>> ResourceIndexer;
}

public static RoleLister NewRoleLister(cache.Indexer indexer) {
    return new roleListerжRoleLister(Ꮡ(new roleLister(listers.New<ж<rbacv1alpha1.Role>, listers.runtimeꓸObjectΔshapeDyn<ж<rbacv1alpha1.Role>>>(indexer, rbacv1alpha1.Resource("role")))));
}

internal static RoleNamespaceLister Roles⁔(/*this*/ ref roleLister s, @string @namespace) {
    return new roleNamespaceLister(listers.NewNamespaced<ж<rbacv1alpha1.Role>, listers.runtimeꓸObjectΔshapeDyn<ж<rbacv1alpha1.Role>>>(s.ResourceIndexer, @namespace));
}

partial interface RoleNamespaceLister {
    (slice<ж<rbacv1alpha1.Role>> ret, error err) List(labels.Selector selector);
    (ж<rbacv1alpha1.Role>, error) Get(@string name);
}

partial struct roleNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.rbac.v1alpha1_package.Role>> ResourceIndexer;
}

} // end v1alpha1_package
