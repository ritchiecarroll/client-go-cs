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

namespace go.k8s.io.api.rbac;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

public static readonly @string APIGroupAll = "*"u8;
public static readonly @string ResourceAll = "*"u8;
public static readonly @string VerbAll = "*"u8;
public static readonly @string NonResourceAll = "*"u8;
public static readonly @string GroupKind = "Group"u8;
public static readonly @string ServiceAccountKind = "ServiceAccount"u8;
public static readonly @string UserKind = "User"u8;
public static readonly @string AutoUpdateAnnotationKey = "rbac.authorization.kubernetes.io/autoupdate"u8;

partial struct PolicyRule {
    public slice<@string> Verbs; /*`json:"verbs" protobuf:"bytes,1,rep,name=verbs"`*/
    public slice<@string> APIGroups; /*`json:"apiGroups,omitempty" protobuf:"bytes,3,rep,name=apiGroups"`*/
    public slice<@string> Resources; /*`json:"resources,omitempty" protobuf:"bytes,4,rep,name=resources"`*/
    public slice<@string> ResourceNames; /*`json:"resourceNames,omitempty" protobuf:"bytes,5,rep,name=resourceNames"`*/
    public slice<@string> NonResourceURLs; /*`json:"nonResourceURLs,omitempty" protobuf:"bytes,6,rep,name=nonResourceURLs"`*/
}

partial struct Subject {
    public @string Kind; /*`json:"kind" protobuf:"bytes,1,opt,name=kind"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,2,opt,name=apiVersion"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,3,opt,name=name"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,4,opt,name=namespace"`*/
}

partial struct RoleRef {
    public @string APIGroup; /*`json:"apiGroup" protobuf:"bytes,1,opt,name=apiGroup"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,2,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,3,opt,name=name"`*/
}

partial struct Role {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PolicyRule> Rules; /*`json:"rules" protobuf:"bytes,2,rep,name=rules"`*/
}

partial struct RoleBinding {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Subject> Subjects; /*`json:"subjects,omitempty" protobuf:"bytes,2,rep,name=subjects"`*/
    public RoleRef RoleRef; /*`json:"roleRef" protobuf:"bytes,3,opt,name=roleRef"`*/
}

partial struct RoleBindingList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<RoleBinding> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct RoleList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Role> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ClusterRole {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PolicyRule> Rules; /*`json:"rules" protobuf:"bytes,2,rep,name=rules"`*/
    public ж<AggregationRule> AggregationRule; /*`json:"aggregationRule,omitempty" protobuf:"bytes,3,opt,name=aggregationRule"`*/
}

partial struct AggregationRule {
    public slice<metav1.LabelSelector> ClusterRoleSelectors; /*`json:"clusterRoleSelectors,omitempty" protobuf:"bytes,1,rep,name=clusterRoleSelectors"`*/
}

partial struct ClusterRoleBinding {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Subject> Subjects; /*`json:"subjects,omitempty" protobuf:"bytes,2,rep,name=subjects"`*/
    public RoleRef RoleRef; /*`json:"roleRef" protobuf:"bytes,3,opt,name=roleRef"`*/
}

partial struct ClusterRoleBindingList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ClusterRoleBinding> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ClusterRoleList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ClusterRole> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1alpha1_package
