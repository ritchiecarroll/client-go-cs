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

namespace go.k8s.io.api.rbac;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterRole @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ClusterRole @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ClusterRole @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "ClusterRole");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ClusterRole @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterRoleBinding @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ClusterRoleBinding @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ClusterRoleBinding @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "ClusterRoleBinding");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ClusterRoleBinding @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterRoleBindingList @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ClusterRoleBindingList @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ClusterRoleBindingList @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "ClusterRoleBindingList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ClusterRoleBindingList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterRoleList @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ClusterRoleList @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ClusterRoleList @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "ClusterRoleList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ClusterRoleList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Role @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Role @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Role @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "Role");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Role @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref RoleBinding @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref RoleBinding @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref RoleBinding @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "RoleBinding");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref RoleBinding @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref RoleBindingList @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref RoleBindingList @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref RoleBindingList @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "RoleBindingList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref RoleBindingList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref RoleList @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref RoleList @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref RoleList @in) {
    return new schema.GroupVersionKind(Group: "rbac.authorization.k8s.io", Version: "v1", Kind: "RoleList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref RoleList @in) {
    return (1, 22);
}

} // end v1beta1_package
