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

partial class v1alpha1_package {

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

} // end v1alpha1_package
