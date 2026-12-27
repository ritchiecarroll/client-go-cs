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

namespace go.k8s.io.client_go.informers.rbac;

using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;

partial class v1alpha1_package {

partial interface Interface {
    TypedClusterRoleInformer ClusterRoles();
    TypedClusterRoleBindingInformer ClusterRoleBindings();
    TypedRoleInformer Roles();
    TypedRoleBindingInformer RoleBindings();
}

partial struct version {
    internal internalinterfaces.SharedInformerFactory factory;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static Interface New(internalinterfaces.SharedInformerFactory f, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return new versionжInterface(Ꮡ(new version(factory: f, @namespace: @namespace, tweakListOptions: tweakListOptions)));
}

internal static TypedClusterRoleInformer ClusterRoles⁔(/*this*/ ref version v) {
    return new clusterRoleInformerжTypedClusterRoleInformer(Ꮡ(new clusterRoleInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedClusterRoleBindingInformer ClusterRoleBindings⁔(/*this*/ ref version v) {
    return new clusterRoleBindingInformerжTypedClusterRoleBindingInformer(Ꮡ(new clusterRoleBindingInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedRoleInformer Roles⁔(/*this*/ ref version v) {
    return new roleInformerжTypedRoleInformer(Ꮡ(new roleInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedRoleBindingInformer RoleBindings⁔(/*this*/ ref version v) {
    return new roleBindingInformerжTypedRoleBindingInformer(Ꮡ(new roleBindingInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

} // end v1alpha1_package
