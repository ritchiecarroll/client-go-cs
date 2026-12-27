/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.api.node;

using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

partial struct RuntimeClass {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public RuntimeClassSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
}

partial struct RuntimeClassSpec {
    public @string RuntimeHandler; /*`json:"runtimeHandler" protobuf:"bytes,1,opt,name=runtimeHandler"`*/
    public ж<Overhead> Overhead; /*`json:"overhead,omitempty" protobuf:"bytes,2,opt,name=overhead"`*/
    public ж<Scheduling> Scheduling; /*`json:"scheduling,omitempty" protobuf:"bytes,3,opt,name=scheduling"`*/
}

partial struct Overhead {
    public corev1.ResourceList PodFixed; /*`json:"podFixed,omitempty" protobuf:"bytes,1,opt,name=podFixed,casttype=k8s.io/api/core/v1.ResourceList,castkey=k8s.io/api/core/v1.ResourceName,castvalue=k8s.io/apimachinery/pkg/api/resource.Quantity"`*/
}

partial struct Scheduling {
    public map<@string, @string> NodeSelector; /*`json:"nodeSelector,omitempty" protobuf:"bytes,1,opt,name=nodeSelector"`*/
    public slice<corev1.Toleration> Tolerations; /*`json:"tolerations,omitempty" protobuf:"bytes,2,rep,name=tolerations"`*/
}

partial struct RuntimeClassList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<RuntimeClass> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1alpha1_package
