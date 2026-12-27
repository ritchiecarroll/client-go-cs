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

namespace go.k8s.io.api.imagepolicy;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

partial struct ImageReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ImageReviewSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public ImageReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ImageReviewSpec {
    public slice<ImageReviewContainerSpec> Containers; /*`json:"containers,omitempty" protobuf:"bytes,1,rep,name=containers"`*/
    public map<@string, @string> Annotations; /*`json:"annotations,omitempty" protobuf:"bytes,2,rep,name=annotations"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,3,opt,name=namespace"`*/
}

partial struct ImageReviewContainerSpec {
    public @string Image; /*`json:"image,omitempty" protobuf:"bytes,1,opt,name=image"`*/
}

partial struct ImageReviewStatus {
    public bool Allowed; /*`json:"allowed" protobuf:"varint,1,opt,name=allowed"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,2,opt,name=reason"`*/
    public map<@string, @string> AuditAnnotations; /*`json:"auditAnnotations,omitempty" protobuf:"bytes,3,rep,name=auditAnnotations"`*/
}

} // end v1alpha1_package
