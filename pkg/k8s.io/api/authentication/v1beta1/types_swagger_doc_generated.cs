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

namespace go.k8s.io.api.authentication;

partial class v1beta1_package {

internal static map<@string, @string> map_SelfSubjectReview = new map<@string, @string>{
    [""] = "SelfSubjectReview contains the user information that the kube-apiserver has about the user making this request. When using impersonation, users will receive the user info of the user being impersonated.  If impersonation or request header authentication is used, any extra keys will have their case ignored and returned as lowercase.",
    ["metadata"] = "metadata is the standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["status"] = "status is filled in by the server with the user attributes."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SelfSubjectReview _) {
    return map_SelfSubjectReview;
}

internal static map<@string, @string> map_SelfSubjectReviewStatus = new map<@string, @string>{
    [""] = "SelfSubjectReviewStatus is filled by the kube-apiserver and sent back to a user.",
    ["userInfo"] = "userInfo is a set of attributes belonging to the user making this request."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SelfSubjectReviewStatus _) {
    return map_SelfSubjectReviewStatus;
}

internal static map<@string, @string> map_TokenReview = new map<@string, @string>{
    [""] = "TokenReview attempts to authenticate a token to a known user. Note: TokenReview requests may be cached by the webhook token authenticator plugin in the kube-apiserver.",
    ["metadata"] = "metadata is the standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec holds information about the request being evaluated",
    ["status"] = "status is filled in by the server and indicates whether the token can be authenticated."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TokenReview _) {
    return map_TokenReview;
}

internal static map<@string, @string> map_TokenReviewSpec = new map<@string, @string>{
    [""] = "TokenReviewSpec is a description of the token authentication request.",
    ["token"] = "token is the opaque bearer token.",
    ["audiences"] = "audiences is a list of the identifiers that the resource server presented with the token identifies as. Audience-aware token authenticators will verify that the token was intended for at least one of the audiences in this list. If no audiences are provided, the audience will default to the audience of the Kubernetes apiserver."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TokenReviewSpec _) {
    return map_TokenReviewSpec;
}

internal static map<@string, @string> map_TokenReviewStatus = new map<@string, @string>{
    [""] = "TokenReviewStatus is the result of the token authentication request.",
    ["authenticated"] = "authenticated indicates that the token was associated with a known user.",
    ["user"] = "user is the UserInfo associated with the provided token.",
    ["audiences"] = "audiences are audience identifiers chosen by the authenticator that are compatible with both the TokenReview and token. An identifier is any identifier in the intersection of the TokenReviewSpec audiences and the token's audiences. A client of the TokenReview API that sets the spec.audiences field should validate that a compatible audience identifier is returned in the status.audiences field to ensure that the TokenReview server is audience aware. If a TokenReview returns an empty status.audience field where status.authenticated is \"true\", the token is valid against the audience of the Kubernetes API server.",
    ["error"] = "error indicates that the token couldn't be checked"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TokenReviewStatus _) {
    return map_TokenReviewStatus;
}

internal static map<@string, @string> map_UserInfo = new map<@string, @string>{
    [""] = "UserInfo holds the information about the user needed to implement the user.Info interface.",
    ["username"] = "username is the name that uniquely identifies this user among all active users.",
    ["uid"] = "uid is a unique value that identifies this user across time. If this user is deleted and another user by the same name is added, they will have different UIDs.",
    ["groups"] = "groups is the names of groups this user is a part of.",
    ["extra"] = "extra is any additional information provided by the authenticator."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ UserInfo _) {
    return map_UserInfo;
}

} // end v1beta1_package
