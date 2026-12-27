/*
Copyright 2016 The Kubernetes Authors.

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

using fmt = fmt_package;
using v1 = global::go.k8s.io.api.authentication.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct TokenReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public TokenReviewSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public TokenReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct TokenReviewSpec {
    public @string Token; /*`json:"token,omitempty" protobuf:"bytes,1,opt,name=token"`*/
    public slice<@string> Audiences; /*`json:"audiences,omitempty" protobuf:"bytes,2,rep,name=audiences"`*/
}

partial struct TokenReviewStatus {
    public bool Authenticated; /*`json:"authenticated,omitempty" protobuf:"varint,1,opt,name=authenticated"`*/
    public UserInfo User; /*`json:"user,omitempty" protobuf:"bytes,2,opt,name=user"`*/
    public slice<@string> Audiences; /*`json:"audiences,omitempty" protobuf:"bytes,4,rep,name=audiences"`*/
    public @string Error; /*`json:"error,omitempty" protobuf:"bytes,3,opt,name=error"`*/
}

partial struct UserInfo {
    public @string Username; /*`json:"username,omitempty" protobuf:"bytes,1,opt,name=username"`*/
    public @string UID; /*`json:"uid,omitempty" protobuf:"bytes,2,opt,name=uid"`*/
    public slice<@string> Groups; /*`json:"groups,omitempty" protobuf:"bytes,3,rep,name=groups"`*/
    public map<@string, ExtraValue> Extra; /*`json:"extra,omitempty" protobuf:"bytes,4,rep,name=extra"`*/
}

partial struct ExtraValue /*[]@string*/;

internal static @string String⁔(/*this*/ ExtraValue t) {
    return fmt.Sprintf("%v"u8, (slice<@string>)t);
}

partial struct SelfSubjectReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public SelfSubjectReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,2,opt,name=status"`*/
}

partial struct SelfSubjectReviewStatus {
    public v1.UserInfo UserInfo; /*`json:"userInfo,omitempty" protobuf:"bytes,1,opt,name=userInfo"`*/
}

} // end v1beta1_package
