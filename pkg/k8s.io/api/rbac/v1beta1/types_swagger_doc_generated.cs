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

partial class v1beta1_package {

internal static map<@string, @string> map_AggregationRule = new map<@string, @string>{
    [""] = "AggregationRule describes how to locate ClusterRoles to aggregate into the ClusterRole",
    ["clusterRoleSelectors"] = "clusterRoleSelectors holds a list of selectors which will be used to find ClusterRoles and create the rules. If any of the selectors match, then the ClusterRole's permissions will be added"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AggregationRule _) {
    return map_AggregationRule;
}

internal static map<@string, @string> map_ClusterRole = new map<@string, @string>{
    [""] = "ClusterRole is a cluster level, logical grouping of PolicyRules that can be referenced as a unit by a RoleBinding or ClusterRoleBinding. Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 ClusterRole, and will no longer be served in v1.22.",
    ["metadata"] = "metadata is the standard object's metadata.",
    ["rules"] = "rules holds all the PolicyRules for this ClusterRole",
    ["aggregationRule"] = "aggregationRule is an optional field that describes how to build the Rules for this ClusterRole. If AggregationRule is set, then the Rules are controller managed and direct changes to Rules will be stomped by the controller."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ClusterRole _) {
    return map_ClusterRole;
}

internal static map<@string, @string> map_ClusterRoleBinding = new map<@string, @string>{
    [""] = "ClusterRoleBinding references a ClusterRole, but not contain it.  It can reference a ClusterRole in the global namespace, and adds who information via Subject. Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 ClusterRoleBinding, and will no longer be served in v1.22.",
    ["metadata"] = "metadata is the standard object's metadata.",
    ["subjects"] = "subjects holds references to the objects the role applies to.",
    ["roleRef"] = "roleRef can only reference a ClusterRole in the global namespace. If the RoleRef cannot be resolved, the Authorizer must return an error."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ClusterRoleBinding _) {
    return map_ClusterRoleBinding;
}

internal static map<@string, @string> map_ClusterRoleBindingList = new map<@string, @string>{
    [""] = "ClusterRoleBindingList is a collection of ClusterRoleBindings. Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 ClusterRoleBindingList, and will no longer be served in v1.22.",
    ["metadata"] = "Standard object's metadata.",
    ["items"] = "Items is a list of ClusterRoleBindings"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ClusterRoleBindingList _) {
    return map_ClusterRoleBindingList;
}

internal static map<@string, @string> map_ClusterRoleList = new map<@string, @string>{
    [""] = "ClusterRoleList is a collection of ClusterRoles. Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 ClusterRoles, and will no longer be served in v1.22.",
    ["metadata"] = "Standard object's metadata.",
    ["items"] = "Items is a list of ClusterRoles"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ClusterRoleList _) {
    return map_ClusterRoleList;
}

[GoLazy] partial class lazyᴛmap_PolicyRule { internal static map<@string, @string> map_PolicyRule = new map<@string, @string>{
    [""] = "PolicyRule holds information that describes a policy rule, but does not contain information about who the rule applies to or which namespace the rule applies to.",
    ["verbs"] = "verbs is a list of Verbs that apply to ALL the ResourceKinds contained in this rule. '*' represents all verbs.",
    ["apiGroups"] = "apiGroups is the name of the APIGroup that contains the resources.  If multiple API groups are specified, any action requested against one of the enumerated resources in any API group will be allowed. \"\" represents the core API group and \"*\" represents all API groups.",
    ["resources"] = "resources is a list of resources this rule applies to.  '*' represents all resources in the specified apiGroups. '*/foo' represents the subresource 'foo' for all resources in the specified apiGroups.",
    ["resourceNames"] = "resourceNames is an optional white list of names that the rule applies to.  An empty set means that everything is allowed.",
    ["nonResourceURLs"] = "nonResourceURLs is a set of partial urls that a user should have access to.  *s are allowed, but only as the full, final step in the path Since non-resource URLs are not namespaced, this field is only applicable for ClusterRoles referenced from a ClusterRoleBinding. Rules can either apply to API resources (such as \"pods\" or \"secrets\") or non-resource URL paths (such as \"/api\"),  but not both."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PolicyRule _) {
    return map_PolicyRule;
}

internal static map<@string, @string> map_Role = new map<@string, @string>{
    [""] = "Role is a namespaced, logical grouping of PolicyRules that can be referenced as a unit by a RoleBinding. Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 Role, and will no longer be served in v1.22.",
    ["metadata"] = "metadata is the standard object's metadata.",
    ["rules"] = "rules holds all the PolicyRules for this Role"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Role _) {
    return map_Role;
}

internal static map<@string, @string> map_RoleBinding = new map<@string, @string>{
    [""] = "RoleBinding references a role, but does not contain it.  It can reference a Role in the same namespace or a ClusterRole in the global namespace. It adds who information via Subjects and namespace information by which namespace it exists in.  RoleBindings in a given namespace only have effect in that namespace. Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 RoleBinding, and will no longer be served in v1.22.",
    ["metadata"] = "metadata is the standard object's metadata.",
    ["subjects"] = "subjects holds references to the objects the role applies to.",
    ["roleRef"] = "roleRef can reference a Role in the current namespace or a ClusterRole in the global namespace. If the RoleRef cannot be resolved, the Authorizer must return an error."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RoleBinding _) {
    return map_RoleBinding;
}

internal static map<@string, @string> map_RoleBindingList = new map<@string, @string>{
    [""] = "RoleBindingList is a collection of RoleBindings Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 RoleBindingList, and will no longer be served in v1.22.",
    ["metadata"] = "Standard object's metadata.",
    ["items"] = "Items is a list of RoleBindings"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RoleBindingList _) {
    return map_RoleBindingList;
}

internal static map<@string, @string> map_RoleList = new map<@string, @string>{
    [""] = "RoleList is a collection of Roles Deprecated in v1.17 in favor of rbac.authorization.k8s.io/v1 RoleList, and will no longer be served in v1.22.",
    ["metadata"] = "Standard object's metadata.",
    ["items"] = "Items is a list of Roles"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RoleList _) {
    return map_RoleList;
}

internal static map<@string, @string> map_RoleRef = new map<@string, @string>{
    [""] = "RoleRef contains information that points to the role being used",
    ["apiGroup"] = "apiGroup is the group for the resource being referenced",
    ["kind"] = "kind is the type of resource being referenced",
    ["name"] = "name is the name of resource being referenced"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RoleRef _) {
    return map_RoleRef;
}

internal static map<@string, @string> map_Subject = new map<@string, @string>{
    [""] = "Subject contains a reference to the object or user identities a role binding applies to.  This can either hold a direct API object reference, or a value for non-objects such as user and group names.",
    ["kind"] = "kind of object being referenced. Values defined by this API group are \"User\", \"Group\", and \"ServiceAccount\". If the Authorizer does not recognized the kind value, the Authorizer should report an error.",
    ["apiGroup"] = "apiGroup holds the API group of the referenced subject. Defaults to \"\" for ServiceAccount subjects. Defaults to \"rbac.authorization.k8s.io\" for User and Group subjects.",
    ["name"] = "name of the object being referenced.",
    ["namespace"] = "namespace of the referenced object.  If the object kind is non-namespace, such as \"User\" or \"Group\", and this value is not empty the Authorizer should report an error."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Subject _) {
    return map_Subject;
}

} // end v1beta1_package
