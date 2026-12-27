/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.api.scheduling;

using apiv1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct PriorityClass {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public int32 Value; /*`json:"value" protobuf:"bytes,2,opt,name=value"`*/
    public bool GlobalDefault; /*`json:"globalDefault,omitempty" protobuf:"bytes,3,opt,name=globalDefault"`*/
    public @string Description; /*`json:"description,omitempty" protobuf:"bytes,4,opt,name=description"`*/
    public ж<apiv1.PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty" protobuf:"bytes,5,opt,name=preemptionPolicy"`*/
}

partial struct PriorityClassList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PriorityClass> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1_package
