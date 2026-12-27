/*
Copyright 2017 The Kubernetes Authors.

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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

public static readonly @string ImpersonateUserHeader = "Impersonate-User"u8;
public static readonly @string ImpersonateGroupHeader = "Impersonate-Group"u8;
public static readonly @string ImpersonateUIDHeader = "Impersonate-Uid"u8;
public static readonly @string ImpersonateUserExtraHeaderPrefix = "Impersonate-Extra-"u8;
public static readonly @string AttestationAdmissionReviewAPIGroups = "admissionReviewAPIGroups"u8;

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

partial struct AttestationValue /*[]@string*/;

internal static @string String⁔(/*this*/ AttestationValue a) {
    return fmt.Sprintf("%v"u8, (slice<@string>)a);
}

partial struct TokenRequest {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public TokenRequestSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public TokenRequestStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct TokenRequestSpec {
    public slice<@string> Audiences; /*`json:"audiences" protobuf:"bytes,1,rep,name=audiences"`*/
    public ж<int64> ExpirationSeconds; /*`json:"expirationSeconds" protobuf:"varint,4,opt,name=expirationSeconds"`*/
    public ж<BoundObjectReference> BoundObjectRef; /*`json:"boundObjectRef" protobuf:"bytes,3,opt,name=boundObjectRef"`*/
    public map<@string, AttestationValue> Attestations; /*`json:"attestations,omitempty" protobuf:"bytes,5,rep,name=attestations"`*/
}

partial struct TokenRequestStatus {
    public @string Token; /*`json:"token" protobuf:"bytes,1,opt,name=token"`*/
    public metav1.Time ExpirationTimestamp; /*`json:"expirationTimestamp" protobuf:"bytes,2,opt,name=expirationTimestamp"`*/
}

partial struct BoundObjectReference {
    public @string Kind; /*`json:"kind,omitempty" protobuf:"bytes,1,opt,name=kind"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,2,opt,name=apiVersion"`*/
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,3,opt,name=name"`*/
    public types.UID UID; /*`json:"uid,omitempty" protobuf:"bytes,4,opt,name=uID,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
}

partial struct SelfSubjectReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public SelfSubjectReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,2,opt,name=status"`*/
}

partial struct SelfSubjectReviewStatus {
    public UserInfo UserInfo; /*`json:"userInfo,omitempty" protobuf:"bytes,1,opt,name=userInfo"`*/
}

} // end v1_package
