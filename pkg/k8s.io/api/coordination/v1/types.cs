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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct CoordinatedLeaseStrategy /*@string*/;

public static readonly CoordinatedLeaseStrategy OldestEmulationVersion = "OldestEmulationVersion"u8;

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
    public ж<CoordinatedLeaseStrategy> Strategy; /*`json:"strategy,omitempty" protobuf:"bytes,6,opt,name=strategy"`*/
    public ж<@string> PreferredHolder; /*`json:"preferredHolder,omitempty" protobuf:"bytes,7,opt,name=preferredHolder"`*/
}

partial struct LeaseList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Lease> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1_package
