/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.api.resource;

using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha3_package {

partial struct DeviceSelector {
    public ж<CELDeviceSelector> CEL; /*`json:"cel,omitempty" protobuf:"bytes,1,opt,name=cel"`*/
}

partial struct CELDeviceSelector {
    public @string Expression; /*`json:"expression" protobuf:"bytes,1,name=expression"`*/
}

public static UntypedInt CELSelectorExpressionMaxCost => 1000000;

public static UntypedInt CELSelectorExpressionMaxLength => /* 10 * 1024 */ 10240;

partial struct DeviceTaint {
    public @string Key; /*`json:"key" protobuf:"bytes,1,name=key"`*/
    public @string Value; /*`json:"value,omitempty" protobuf:"bytes,2,opt,name=value"`*/
    public DeviceTaintEffect Effect; /*`json:"effect" protobuf:"bytes,3,name=effect,casttype=DeviceTaintEffect"`*/
    public ж<metav1.Time> TimeAdded; /*`json:"timeAdded,omitempty" protobuf:"bytes,4,opt,name=timeAdded"`*/
}

partial struct DeviceTaintEffect /*@string*/;

public static readonly DeviceTaintEffect DeviceTaintEffectNone = "None"u8;
public static readonly DeviceTaintEffect DeviceTaintEffectNoSchedule = "NoSchedule"u8;
public static readonly DeviceTaintEffect DeviceTaintEffectNoExecute = "NoExecute"u8;

partial struct DeviceTaintRule {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public DeviceTaintRuleSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
    public DeviceTaintRuleStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct DeviceTaintRuleSpec {
    public ж<DeviceTaintSelector> DeviceSelector; /*`json:"deviceSelector,omitempty" protobuf:"bytes,1,opt,name=deviceSelector"`*/
    public DeviceTaint Taint; /*`json:"taint,omitempty" protobuf:"bytes,2,rep,name=taint"`*/
}

partial struct DeviceTaintSelector {
    public ж<@string> Driver; /*`json:"driver,omitempty" protobuf:"bytes,2,opt,name=driver"`*/
    public ж<@string> Pool; /*`json:"pool,omitempty" protobuf:"bytes,3,opt,name=pool"`*/
    public ж<@string> Device; /*`json:"device,omitempty" protobuf:"bytes,4,opt,name=device"`*/
}

partial struct DeviceTaintRuleStatus {
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
}

public static UntypedInt DeviceTaintRuleStatusMaxConditions => 8;

public static readonly @string DeviceTaintConditionEvictionInProgress = "EvictionInProgress"u8;

partial struct DeviceTaintRuleList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<DeviceTaintRule> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ResourcePoolStatusRequest {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ResourcePoolStatusRequestSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
    public ж<ResourcePoolStatusRequestStatus> Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ResourcePoolStatusRequestSpec {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,name=driver"`*/
    public ж<@string> PoolName; /*`json:"poolName,omitempty" protobuf:"bytes,2,opt,name=poolName"`*/
    public ж<int32> Limit; /*`json:"limit,omitempty" protobuf:"varint,3,opt,name=limit"`*/
    public ж<@string> DefaultPartitionTypeAttribute; /*`json:"defaultPartitionTypeAttribute,omitempty" protobuf:"bytes,4,opt,name=defaultPartitionTypeAttribute"`*/
}

public const int32 ResourcePoolStatusRequestLimitDefault = 100;

public const int32 ResourcePoolStatusRequestLimitMax = 1000;

partial struct ResourcePoolStatusRequestStatus {
    public ж<int32> PoolCount; /*`json:"poolCount,omitempty" protobuf:"varint,6,opt,name=poolCount"`*/
    public slice<PoolStatus> Pools; /*`json:"pools,omitempty" protobuf:"bytes,2,rep,name=pools"`*/
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,3,rep,name=conditions"`*/
}

partial struct PoolStatus {
    public @string Driver; /*`json:"driver,omitempty" protobuf:"bytes,1,name=driver"`*/
    public @string PoolName; /*`json:"poolName,omitempty" protobuf:"bytes,2,name=poolName"`*/
    public int64 Generation; /*`json:"generation" protobuf:"varint,9,opt,name=generation"`*/
    public ж<int32> ResourceSliceCount; /*`json:"resourceSliceCount,omitempty" protobuf:"varint,8,opt,name=resourceSliceCount"`*/
    public ж<int32> TotalDevices; /*`json:"totalDevices,omitempty" protobuf:"varint,4,opt,name=totalDevices"`*/
    public ж<int32> AllocatedDevices; /*`json:"allocatedDevices,omitempty" protobuf:"varint,5,opt,name=allocatedDevices"`*/
    public ж<int32> AvailableDevices; /*`json:"availableDevices,omitempty" protobuf:"varint,6,opt,name=availableDevices"`*/
    public ж<int32> UnavailableDevices; /*`json:"unavailableDevices,omitempty" protobuf:"varint,7,opt,name=unavailableDevices"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty" protobuf:"bytes,3,opt,name=nodeName"`*/
    public ж<@string> ValidationError; /*`json:"validationError,omitempty" protobuf:"bytes,10,opt,name=validationError"`*/
    public slice<PartitionTypeStatus> PartitionSummary; /*`json:"partitionSummary,omitempty" protobuf:"bytes,11,rep,name=partitionSummary"`*/
    public ж<ShareableSummaryStatus> ShareableSummary; /*`json:"shareableSummary,omitempty" protobuf:"bytes,13,opt,name=shareableSummary"`*/
}

partial struct PartitionTypeStatus {
    public @string Attribute; /*`json:"attribute,omitempty" protobuf:"bytes,4,name=attribute"`*/
    public @string Type; /*`json:"type,omitempty" protobuf:"bytes,1,name=type"`*/
    public ж<int32> Total; /*`json:"total,omitempty" protobuf:"varint,2,opt,name=total"`*/
    public ж<int32> Allocatable; /*`json:"allocatable,omitempty" protobuf:"varint,3,opt,name=allocatable"`*/
}

partial struct ShareableSummaryStatus {
    public ж<int32> FullyAvailableDevices; /*`json:"fullyAvailableDevices,omitempty" protobuf:"varint,1,opt,name=fullyAvailableDevices"`*/
    public ж<int32> PartiallyAvailableDevices; /*`json:"partiallyAvailableDevices,omitempty" protobuf:"varint,2,opt,name=partiallyAvailableDevices"`*/
    public slice<ShareableCapacityStatus> Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,3,rep,name=capacity"`*/
}

partial struct ShareableCapacityStatus {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,name=name"`*/
    public ж<resource.Quantity> Total; /*`json:"total,omitempty" protobuf:"bytes,2,opt,name=total"`*/
    public ж<resource.Quantity> Consumed; /*`json:"consumed,omitempty" protobuf:"bytes,3,opt,name=consumed"`*/
    public ж<resource.Quantity> Available; /*`json:"available,omitempty" protobuf:"bytes,4,opt,name=available"`*/
}

public static readonly @string ResourcePoolStatusRequestConditionComplete = "Complete"u8;

public static readonly @string ResourcePoolStatusRequestConditionFailed = "Failed"u8;

partial struct ResourcePoolStatusRequestList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ResourcePoolStatusRequest> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1alpha3_package
