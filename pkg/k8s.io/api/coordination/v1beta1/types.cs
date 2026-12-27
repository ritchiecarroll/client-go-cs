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

namespace go.k8s.io.api.coordination;

using v1 = global::go.k8s.io.api.coordination.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct Lease {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public LeaseSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct LeaseSpec {
    public ж<@string> HolderIdentity; /*`json:"holderIdentity,omitempty" protobuf:"bytes,1,opt,name=holderIdentity"`*/
    public ж<int32> LeaseDurationSeconds; /*`json:"leaseDurationSeconds,omitempty" protobuf:"varint,2,opt,name=leaseDurationSeconds"`*/
    public ж<metav1.MicroTime> AcquireTime; /*`json:"acquireTime,omitempty" protobuf:"bytes,3,opt,name=acquireTime"`*/
    public ж<metav1.MicroTime> RenewTime; /*`json:"renewTime,omitempty" protobuf:"bytes,4,opt,name=renewTime"`*/
    public ж<int32> LeaseTransitions; /*`json:"leaseTransitions,omitempty" protobuf:"varint,5,opt,name=leaseTransitions"`*/
    public ж<v1.CoordinatedLeaseStrategy> Strategy; /*`json:"strategy,omitempty" protobuf:"bytes,6,opt,name=strategy"`*/
    public ж<@string> PreferredHolder; /*`json:"preferredHolder,omitempty" protobuf:"bytes,7,opt,name=preferredHolder"`*/
}

partial struct LeaseList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Lease> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct LeaseCandidate {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public LeaseCandidateSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct LeaseCandidateSpec {
    public @string LeaseName; /*`json:"leaseName" protobuf:"bytes,1,name=leaseName"`*/
    public ж<metav1.MicroTime> PingTime; /*`json:"pingTime,omitempty" protobuf:"bytes,2,opt,name=pingTime"`*/
    public ж<metav1.MicroTime> RenewTime; /*`json:"renewTime,omitempty" protobuf:"bytes,3,opt,name=renewTime"`*/
    public @string BinaryVersion; /*`json:"binaryVersion" protobuf:"bytes,4,name=binaryVersion"`*/
    public @string EmulationVersion; /*`json:"emulationVersion,omitempty" protobuf:"bytes,5,opt,name=emulationVersion"`*/
    public v1.CoordinatedLeaseStrategy Strategy; /*`json:"strategy,omitempty" protobuf:"bytes,6,opt,name=strategy"`*/
}

partial struct LeaseCandidateList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<LeaseCandidate> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1beta1_package
