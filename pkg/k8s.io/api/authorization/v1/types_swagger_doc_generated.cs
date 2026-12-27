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

namespace go.k8s.io.api.authorization;

partial class v1_package {

internal static map<@string, @string> map_FieldSelectorAttributes = new map<@string, @string>{
    [""] = "FieldSelectorAttributes indicates a field limited access. Webhook authors are encouraged to * ensure rawSelector and requirements are not both set * consider the requirements field if set * not try to parse or consider the rawSelector field if set. This is to avoid another CVE-2022-2880 (i.e. getting different systems to agree on how exactly to parse a query is not something we want), see https://www.oxeye.io/resources/golang-parameter-smuggling-attack for more details. For the *SubjectAccessReview endpoints of the kube-apiserver: * If rawSelector is empty and requirements are empty, the request is not limited. * If rawSelector is present and requirements are empty, the rawSelector will be parsed and limited if the parsing succeeds. * If rawSelector is empty and requirements are present, the requirements should be honored * If rawSelector is present and requirements are present, the request is invalid.",
    ["rawSelector"] = "rawSelector is the serialization of a field selector that would be included in a query parameter. Webhook implementations are encouraged to ignore rawSelector. The kube-apiserver's *SubjectAccessReview will parse the rawSelector as long as the requirements are not present.",
    ["requirements"] = "requirements is the parsed interpretation of a field selector. All requirements must be met for a resource instance to match the selector. Webhook implementations should handle requirements, but how to handle them is up to the webhook. Since requirements can only limit the request, it is safe to authorize as unlimited request if the requirements are not understood."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ FieldSelectorAttributes _) {
    return map_FieldSelectorAttributes;
}

internal static map<@string, @string> map_LabelSelectorAttributes = new map<@string, @string>{
    [""] = "LabelSelectorAttributes indicates a label limited access. Webhook authors are encouraged to * ensure rawSelector and requirements are not both set * consider the requirements field if set * not try to parse or consider the rawSelector field if set. This is to avoid another CVE-2022-2880 (i.e. getting different systems to agree on how exactly to parse a query is not something we want), see https://www.oxeye.io/resources/golang-parameter-smuggling-attack for more details. For the *SubjectAccessReview endpoints of the kube-apiserver: * If rawSelector is empty and requirements are empty, the request is not limited. * If rawSelector is present and requirements are empty, the rawSelector will be parsed and limited if the parsing succeeds. * If rawSelector is empty and requirements are present, the requirements should be honored * If rawSelector is present and requirements are present, the request is invalid.",
    ["rawSelector"] = "rawSelector is the serialization of a field selector that would be included in a query parameter. Webhook implementations are encouraged to ignore rawSelector. The kube-apiserver's *SubjectAccessReview will parse the rawSelector as long as the requirements are not present.",
    ["requirements"] = "requirements is the parsed interpretation of a label selector. All requirements must be met for a resource instance to match the selector. Webhook implementations should handle requirements, but how to handle them is up to the webhook. Since requirements can only limit the request, it is safe to authorize as unlimited request if the requirements are not understood."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LabelSelectorAttributes _) {
    return map_LabelSelectorAttributes;
}

internal static map<@string, @string> map_LocalSubjectAccessReview = new map<@string, @string>{
    [""] = "LocalSubjectAccessReview checks whether or not a user or group can perform an action in a given namespace. Having a namespace scoped resource makes it much easier to grant namespace scoped policy that includes permissions checking.",
    ["metadata"] = "metadata is the standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec holds information about the request being evaluated.  spec.namespace must be equal to the namespace you made the request against.  If empty, it is defaulted.",
    ["status"] = "status is filled in by the server and indicates whether the request is allowed or not"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LocalSubjectAccessReview _) {
    return map_LocalSubjectAccessReview;
}

internal static map<@string, @string> map_NonResourceAttributes = new map<@string, @string>{
    [""] = "NonResourceAttributes includes the authorization attributes available for non-resource requests to the Authorizer interface",
    ["path"] = "path is the URL path of the request",
    ["verb"] = "verb is the standard HTTP verb"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NonResourceAttributes _) {
    return map_NonResourceAttributes;
}

internal static map<@string, @string> map_NonResourceRule = new map<@string, @string>{
    [""] = "NonResourceRule holds information that describes a rule for the non-resource",
    ["verbs"] = "verbs is a list of kubernetes non-resource API verbs, like: get, post, put, delete, patch, head, options.  \"*\" means all.",
    ["nonResourceURLs"] = "nonResourceURLs is a set of partial urls that a user should have access to.  *s are allowed, but only as the full, final step in the path.  \"*\" means all."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NonResourceRule _) {
    return map_NonResourceRule;
}

[GoLazy] partial class lazyᴛmap_ResourceAttributes { internal static map<@string, @string> map_ResourceAttributes = new map<@string, @string>{
    [""] = "ResourceAttributes includes the authorization attributes available for resource requests to the Authorizer interface",
    ["namespace"] = "namespace is the namespace of the action being requested.  Currently, there is no distinction between no namespace and all namespaces \"\" (empty) is defaulted for LocalSubjectAccessReviews \"\" (empty) is empty for cluster-scoped resources \"\" (empty) means \"all\" for namespace scoped resources from a SubjectAccessReview or SelfSubjectAccessReview",
    ["verb"] = "verb is a kubernetes resource API verb, like: get, list, watch, create, update, delete, proxy.  \"*\" means all.",
    ["group"] = "group is the API Group of the Resource.  \"*\" means all.",
    ["version"] = "version is the API Version of the Resource.  \"*\" means all.",
    ["resource"] = "resource is one of the existing resource types.  \"*\" means all.",
    ["subresource"] = "subresource is one of the existing resource types.  \"\" means none.",
    ["name"] = "name is the name of the resource being requested for a \"get\" or deleted for a \"delete\". \"\" (empty) means all.",
    ["fieldSelector"] = "fieldSelector describes the limitation on access based on field.  It can only limit access, not broaden it.",
    ["labelSelector"] = "labelSelector describes the limitation on access based on labels.  It can only limit access, not broaden it."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceAttributes _) {
    return map_ResourceAttributes;
}

internal static map<@string, @string> map_ResourceRule = new map<@string, @string>{
    [""] = "ResourceRule is the list of actions the subject is allowed to perform on resources. The list ordering isn't significant, may contain duplicates, and possibly be incomplete.",
    ["verbs"] = "verbs is a list of kubernetes resource API verbs, like: get, list, watch, create, update, delete, proxy.  \"*\" means all.",
    ["apiGroups"] = "apiGroups is the name of the APIGroup that contains the resources.  If multiple API groups are specified, any action requested against one of the enumerated resources in any API group will be allowed.  \"*\" means all.",
    ["resources"] = "resources is a list of resources this rule applies to.  \"*\" means all in the specified apiGroups.\n \"*/foo\" represents the subresource 'foo' for all resources in the specified apiGroups.",
    ["resourceNames"] = "resourceNames is an optional white list of names that the rule applies to.  An empty set means that everything is allowed.  \"*\" means all."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceRule _) {
    return map_ResourceRule;
}

internal static map<@string, @string> map_SelfSubjectAccessReview = new map<@string, @string>{
    [""] = "SelfSubjectAccessReview checks whether or the current user can perform an action.  Not filling in a spec.namespace means \"in all namespaces\".  Self is a special case, because users should always be able to check whether they can perform an action",
    ["metadata"] = "metadata is the standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec holds information about the request being evaluated.  user and groups must be empty",
    ["status"] = "status is filled in by the server and indicates whether the request is allowed or not"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SelfSubjectAccessReview _) {
    return map_SelfSubjectAccessReview;
}

internal static map<@string, @string> map_SelfSubjectAccessReviewSpec = new map<@string, @string>{
    [""] = "SelfSubjectAccessReviewSpec is a description of the access request.  Exactly one of resourceAttributes and nonResourceAttributes must be set",
    ["resourceAttributes"] = "resourceAttributes describes information for a resource access request",
    ["nonResourceAttributes"] = "nonResourceAttributes describes information for a non-resource access request"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SelfSubjectAccessReviewSpec _) {
    return map_SelfSubjectAccessReviewSpec;
}

internal static map<@string, @string> map_SelfSubjectRulesReview = new map<@string, @string>{
    [""] = "SelfSubjectRulesReview enumerates the set of actions the current user can perform within a namespace. The returned list of actions may be incomplete depending on the server's authorization mode, and any errors experienced during the evaluation. SelfSubjectRulesReview should be used by UIs to show/hide actions, or to quickly let an end user reason about their permissions. It should NOT Be used by external systems to drive authorization decisions as this raises confused deputy, cache lifetime/revocation, and correctness concerns. SubjectAccessReview, and LocalAccessReview are the correct way to defer authorization decisions to the API server.",
    ["metadata"] = "metadata is the standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec holds information about the request being evaluated.",
    ["status"] = "status is filled in by the server and indicates the set of actions a user can perform."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SelfSubjectRulesReview _) {
    return map_SelfSubjectRulesReview;
}

internal static map<@string, @string> map_SelfSubjectRulesReviewSpec = new map<@string, @string>{
    [""] = "SelfSubjectRulesReviewSpec defines the specification for SelfSubjectRulesReview.",
    ["namespace"] = "namespace to evaluate rules for. Required."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SelfSubjectRulesReviewSpec _) {
    return map_SelfSubjectRulesReviewSpec;
}

internal static map<@string, @string> map_SubjectAccessReview = new map<@string, @string>{
    [""] = "SubjectAccessReview checks whether or not a user or group can perform an action.",
    ["metadata"] = "metadata is the standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec holds information about the request being evaluated",
    ["status"] = "status is filled in by the server and indicates whether the request is allowed or not"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SubjectAccessReview _) {
    return map_SubjectAccessReview;
}

[GoLazy] partial class lazyᴛmap_SubjectAccessReviewSpec { internal static map<@string, @string> map_SubjectAccessReviewSpec = new map<@string, @string>{
    [""] = "SubjectAccessReviewSpec is a description of the access request.  Exactly one of resourceAttributes and nonResourceAttributes must be set",
    ["resourceAttributes"] = "resourceAttributes describes information for a resource access request",
    ["nonResourceAttributes"] = "nonResourceAttributes describes information for a non-resource access request",
    ["user"] = "user is the user you're testing for. If you specify \"User\" but not \"Groups\", then is it interpreted as \"What if User were not a member of any groups",
    ["groups"] = "groups is the groups you're testing for.",
    ["extra"] = "extra corresponds to the user.Info.GetExtra() method from the authenticator.  Since that is input to the authorizer it needs a reflection here.",
    ["uid"] = "uid information about the requesting user."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SubjectAccessReviewSpec _) {
    return map_SubjectAccessReviewSpec;
}

internal static map<@string, @string> map_SubjectAccessReviewStatus = new map<@string, @string>{
    [""] = "SubjectAccessReviewStatus",
    ["allowed"] = "allowed is required. True if the action would be allowed, false otherwise.",
    ["denied"] = "denied is optional. True if the action would be denied, otherwise false. If both allowed is false and denied is false, then the authorizer has no opinion on whether to authorize the action. Denied may not be true if Allowed is true.",
    ["reason"] = "reason is optional.  It indicates why a request was allowed or denied.",
    ["evaluationError"] = "evaluationError is an indication that some error occurred during the authorization check. It is entirely possible to get an error and be able to continue determine authorization status in spite of it. For instance, RBAC can be missing a role, but enough roles are still present and bound to reason about the request."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SubjectAccessReviewStatus _) {
    return map_SubjectAccessReviewStatus;
}

internal static map<@string, @string> map_SubjectRulesReviewStatus = new map<@string, @string>{
    [""] = "SubjectRulesReviewStatus contains the result of a rules check. This check can be incomplete depending on the set of authorizers the server is configured with and any errors experienced during evaluation. Because authorization rules are additive, if a rule appears in a list it's safe to assume the subject has that permission, even if that list is incomplete.",
    ["resourceRules"] = "resourceRules is the list of actions the subject is allowed to perform on resources. The list ordering isn't significant, may contain duplicates, and possibly be incomplete.",
    ["nonResourceRules"] = "nonResourceRules is the list of actions the subject is allowed to perform on non-resources. The list ordering isn't significant, may contain duplicates, and possibly be incomplete.",
    ["incomplete"] = "incomplete is true when the rules returned by this call are incomplete. This is most commonly encountered when an authorizer, such as an external authorizer, doesn't support rules evaluation.",
    ["evaluationError"] = "evaluationError can appear in combination with Rules. It indicates an error occurred during rule evaluation, such as an authorizer that doesn't support rule evaluation, and that ResourceRules and/or NonResourceRules may be incomplete."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SubjectRulesReviewStatus _) {
    return map_SubjectRulesReviewStatus;
}

} // end v1_package
