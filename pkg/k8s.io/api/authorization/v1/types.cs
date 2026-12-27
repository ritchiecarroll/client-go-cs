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

namespace go.k8s.io.api.authorization;

using fmt = fmt_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct SubjectAccessReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public SubjectAccessReviewSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public SubjectAccessReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct SelfSubjectAccessReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public SelfSubjectAccessReviewSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public SubjectAccessReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct LocalSubjectAccessReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public SubjectAccessReviewSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public SubjectAccessReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ResourceAttributes {
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,1,opt,name=namespace"`*/
    public @string Verb; /*`json:"verb,omitempty" protobuf:"bytes,2,opt,name=verb"`*/
    public @string Group; /*`json:"group,omitempty" protobuf:"bytes,3,opt,name=group"`*/
    public @string Version; /*`json:"version,omitempty" protobuf:"bytes,4,opt,name=version"`*/
    public @string Resource; /*`json:"resource,omitempty" protobuf:"bytes,5,opt,name=resource"`*/
    public @string Subresource; /*`json:"subresource,omitempty" protobuf:"bytes,6,opt,name=subresource"`*/
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,7,opt,name=name"`*/
    public ж<FieldSelectorAttributes> FieldSelector; /*`json:"fieldSelector,omitempty" protobuf:"bytes,8,opt,name=fieldSelector"`*/
    public ж<LabelSelectorAttributes> LabelSelector; /*`json:"labelSelector,omitempty" protobuf:"bytes,9,opt,name=labelSelector"`*/
}

partial struct LabelSelectorAttributes {
    public @string RawSelector; /*`json:"rawSelector,omitempty" protobuf:"bytes,1,opt,name=rawSelector"`*/
    public slice<metav1.LabelSelectorRequirement> Requirements; /*`json:"requirements,omitempty" protobuf:"bytes,2,rep,name=requirements"`*/
}

partial struct FieldSelectorAttributes {
    public @string RawSelector; /*`json:"rawSelector,omitempty" protobuf:"bytes,1,opt,name=rawSelector"`*/
    public slice<metav1.FieldSelectorRequirement> Requirements; /*`json:"requirements,omitempty" protobuf:"bytes,2,rep,name=requirements"`*/
}

partial struct NonResourceAttributes {
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,1,opt,name=path"`*/
    public @string Verb; /*`json:"verb,omitempty" protobuf:"bytes,2,opt,name=verb"`*/
}

partial struct SubjectAccessReviewSpec {
    public ж<ResourceAttributes> ResourceAttributes; /*`json:"resourceAttributes,omitempty" protobuf:"bytes,1,opt,name=resourceAttributes"`*/
    public ж<NonResourceAttributes> NonResourceAttributes; /*`json:"nonResourceAttributes,omitempty" protobuf:"bytes,2,opt,name=nonResourceAttributes"`*/
    public @string User; /*`json:"user,omitempty" protobuf:"bytes,3,opt,name=user"`*/
    public slice<@string> Groups; /*`json:"groups,omitempty" protobuf:"bytes,4,rep,name=groups"`*/
    public map<@string, ExtraValue> Extra; /*`json:"extra,omitempty" protobuf:"bytes,5,rep,name=extra"`*/
    public @string UID; /*`json:"uid,omitempty" protobuf:"bytes,6,opt,name=uid"`*/
}

partial struct ExtraValue /*[]@string*/;

internal static @string String⁔(/*this*/ ExtraValue t) {
    return fmt.Sprintf("%v"u8, (slice<@string>)t);
}

partial struct SelfSubjectAccessReviewSpec {
    public ж<ResourceAttributes> ResourceAttributes; /*`json:"resourceAttributes,omitempty" protobuf:"bytes,1,opt,name=resourceAttributes"`*/
    public ж<NonResourceAttributes> NonResourceAttributes; /*`json:"nonResourceAttributes,omitempty" protobuf:"bytes,2,opt,name=nonResourceAttributes"`*/
}

partial struct SubjectAccessReviewStatus {
    public bool Allowed; /*`json:"allowed" protobuf:"varint,1,opt,name=allowed"`*/
    public bool Denied; /*`json:"denied,omitempty" protobuf:"varint,4,opt,name=denied"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,2,opt,name=reason"`*/
    public @string EvaluationError; /*`json:"evaluationError,omitempty" protobuf:"bytes,3,opt,name=evaluationError"`*/
}

partial struct SelfSubjectRulesReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public SelfSubjectRulesReviewSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public SubjectRulesReviewStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct SelfSubjectRulesReviewSpec {
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,1,opt,name=namespace"`*/
}

partial struct SubjectRulesReviewStatus {
    public slice<ResourceRule> ResourceRules; /*`json:"resourceRules" protobuf:"bytes,1,rep,name=resourceRules"`*/
    public slice<NonResourceRule> NonResourceRules; /*`json:"nonResourceRules" protobuf:"bytes,2,rep,name=nonResourceRules"`*/
    public bool Incomplete; /*`json:"incomplete" protobuf:"bytes,3,rep,name=incomplete"`*/
    public @string EvaluationError; /*`json:"evaluationError,omitempty" protobuf:"bytes,4,opt,name=evaluationError"`*/
}

partial struct ResourceRule {
    public slice<@string> Verbs; /*`json:"verbs" protobuf:"bytes,1,rep,name=verbs"`*/
    public slice<@string> APIGroups; /*`json:"apiGroups,omitempty" protobuf:"bytes,2,rep,name=apiGroups"`*/
    public slice<@string> Resources; /*`json:"resources,omitempty" protobuf:"bytes,3,rep,name=resources"`*/
    public slice<@string> ResourceNames; /*`json:"resourceNames,omitempty" protobuf:"bytes,4,rep,name=resourceNames"`*/
}

partial struct NonResourceRule {
    public slice<@string> Verbs; /*`json:"verbs" protobuf:"bytes,1,rep,name=verbs"`*/
    public slice<@string> NonResourceURLs; /*`json:"nonResourceURLs,omitempty" protobuf:"bytes,2,rep,name=nonResourceURLs"`*/
}

} // end v1_package
