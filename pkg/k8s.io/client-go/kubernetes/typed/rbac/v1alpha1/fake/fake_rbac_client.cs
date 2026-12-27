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

using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct FakeRbacV1alpha1 {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
}

internal static v1alpha1.ClusterRoleInterface ClusterRoles⁔(/*this*/ ж<FakeRbacV1alpha1> Ꮡc) {
    return newFakeClusterRoles(Ꮡc);
}

internal static v1alpha1.ClusterRoleBindingInterface ClusterRoleBindings⁔(/*this*/ ж<FakeRbacV1alpha1> Ꮡc) {
    return newFakeClusterRoleBindings(Ꮡc);
}

internal static v1alpha1.RoleInterface Roles⁔(/*this*/ ж<FakeRbacV1alpha1> Ꮡc, @string @namespace) {
    return newFakeRoles(Ꮡc, @namespace);
}

internal static v1alpha1.RoleBindingInterface RoleBindings⁔(/*this*/ ж<FakeRbacV1alpha1> Ꮡc, @string @namespace) {
    return newFakeRoleBindings(Ꮡc, @namespace);
}

internal static rest.Interface RESTClient⁔(/*this*/ ref FakeRbacV1alpha1 c) {
    ж<rest.RESTClient> ret = default;
    return new rest.RESTClientжInterface(ret);
}

} // end fake_package
