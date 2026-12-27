/*
Copyright 2025 The Kubernetes Authors.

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

using v1 = global::go.k8s.io.api.core.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using validation = global::go.k8s.io.apimachinery.pkg.util.validation_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;

partial class v1_package {

public static readonly @string Finalizer = "resource.kubernetes.io/delete-protection"u8;
public static readonly @string ExtendedResourceClaimAnnotation = "resource.kubernetes.io/extended-resource-claim"u8;
public static readonly @string PodResourceClaimAnnotation = "resource.kubernetes.io/pod-claim-name"u8;
public static readonly @string ResourceDeviceClassPrefix = "deviceclass.resource.kubernetes.io/"u8;
public static readonly @string SubresourceBinding = "binding"u8;
public static readonly @string SubresourceDriver = "driver"u8;
public static readonly @string VerbPrefixAssociatedNode = "associated-node:"u8;
public static readonly @string VerbPrefixArbitraryNode = "arbitrary-node:"u8;

partial struct ResourceSlice {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ResourceSliceSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
}

public static readonly @string ResourceSliceSelectorNodeName = "spec.nodeName"u8;
public static readonly @string ResourceSliceSelectorDriver = "spec.driver"u8;
public static readonly @string ResourceSliceSelectorPoolName = "spec.pool.name"u8;

partial struct ResourceSliceSpec {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,name=driver"`*/
    public ResourcePool Pool; /*`json:"pool" protobuf:"bytes,2,name=pool"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty" protobuf:"bytes,3,opt,name=nodeName"`*/
    public ж<v1.NodeSelector> NodeSelector; /*`json:"nodeSelector,omitempty" protobuf:"bytes,4,opt,name=nodeSelector"`*/
    public ж<bool> AllNodes; /*`json:"allNodes,omitempty" protobuf:"bytes,5,opt,name=allNodes"`*/
    public slice<Device> Devices; /*`json:"devices,omitempty" protobuf:"bytes,6,name=devices"`*/
    public ж<bool> PerDeviceNodeSelection; /*`json:"perDeviceNodeSelection,omitempty" protobuf:"bytes,7,name=perDeviceNodeSelection"`*/
    public slice<CounterSet> SharedCounters; /*`json:"sharedCounters,omitempty" protobuf:"bytes,8,name=sharedCounters"`*/
    public ж<FullyQualifiedName> PartitionTypeAttribute; /*`json:"partitionTypeAttribute,omitempty" protobuf:"bytes,9,opt,name=partitionTypeAttribute"`*/
    public slice<SkipNodeOperation> SkipNodeOperations; /*`json:"skipNodeOperations,omitempty" protobuf:"bytes,10,rep,name=skipNodeOperations,casttype=SkipNodeOperation"`*/
}

partial struct SkipNodeOperation /*@string*/;

public static readonly SkipNodeOperation SkipNodeOperationNodePrepareResources = "NodePrepareResources"u8;
public static readonly SkipNodeOperation SkipNodeOperationNodeUnprepareResources = "NodeUnprepareResources"u8;
public static readonly SkipNodeOperation SkipNodeOperationAll = "*"u8;

partial struct CounterSet {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public map<@string, Counter> Counters; /*`json:"counters,omitempty" protobuf:"bytes,2,name=counters"`*/
}

public static UntypedInt DriverNameMaxLength => 63;

partial struct ResourcePool {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public int64 Generation; /*`json:"generation" protobuf:"bytes,2,name=generation"`*/
    public int64 ResourceSliceCount; /*`json:"resourceSliceCount" protobuf:"bytes,3,name=resourceSliceCount"`*/
}

public static UntypedInt ResourceSliceMaxSharedCapacity => 128;
public static UntypedInt ResourceSliceMaxDevices => 128;

public static UntypedInt ResourceSliceMaxDevicesWithAdvancedFeatures => 64;

public const nint PoolNameMaxLength = /* validation.DNS1123SubdomainMaxLength */ 253;
public static UntypedInt BindingConditionsMaxSize => 4;
public static UntypedInt BindingFailureConditionsMaxSize => 4;

public static UntypedInt ResourceSliceMaxCounterSets => 8;

public static UntypedInt ResourceSliceMaxCountersPerCounterSet => 32;

public static UntypedInt ResourceSliceMaxDeviceCounterConsumptionsPerDevice => 2;

public static UntypedInt ResourceSliceMaxCountersPerDeviceCounterConsumption => 32;

public static UntypedInt DeviceCompatibilityGroupsMaxSize => 2;

partial struct Device {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public map<QualifiedName, DeviceAttribute> Attributes; /*`json:"attributes,omitempty" protobuf:"bytes,2,rep,name=attributes"`*/
    public map<QualifiedName, DeviceCapacity> Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,3,rep,name=capacity"`*/
    public slice<DeviceCounterConsumption> ConsumesCounters; /*`json:"consumesCounters,omitempty" protobuf:"bytes,4,rep,name=consumesCounters"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty" protobuf:"bytes,5,opt,name=nodeName"`*/
    public ж<v1.NodeSelector> NodeSelector; /*`json:"nodeSelector,omitempty" protobuf:"bytes,6,opt,name=nodeSelector"`*/
    public ж<bool> AllNodes; /*`json:"allNodes,omitempty" protobuf:"bytes,7,opt,name=allNodes"`*/
    public slice<DeviceTaint> Taints; /*`json:"taints,omitempty" protobuf:"bytes,8,rep,name=taints"`*/
    public ж<bool> BindsToNode; /*`json:"bindsToNode,omitempty" protobuf:"varint,9,opt,name=bindsToNode"`*/
    public slice<@string> BindingConditions; /*`json:"bindingConditions,omitempty" protobuf:"bytes,10,rep,name=bindingConditions"`*/
    public slice<@string> BindingFailureConditions; /*`json:"bindingFailureConditions,omitempty" protobuf:"bytes,11,rep,name=bindingFailureConditions"`*/
    public ж<bool> AllowMultipleAllocations; /*`json:"allowMultipleAllocations,omitempty" protobuf:"bytes,12,opt,name=allowMultipleAllocations"`*/
    public map<v1.ResourceName, NodeAllocatableResource> NodeAllocatableResources; /*`json:"nodeAllocatableResources,omitempty" protobuf:"bytes,14,opt,name=nodeAllocatableResources"`*/
}

partial struct NodeAllocatableResource {
    public ж<NodeAllocatableMapping> Mapping; /*`json:"mapping,omitempty" protobuf:"bytes,3,opt,name=mapping"`*/
    public ж<NodeAllocatableOverhead> Overhead; /*`json:"overhead,omitempty" protobuf:"bytes,4,opt,name=overhead"`*/
}

partial struct NodeAllocatableMapping {
    public ж<QualifiedName> CapacityKey; /*`json:"capacityKey,omitempty" protobuf:"bytes,1,opt,name=capacityKey"`*/
    public ж<resource.Quantity> CapacityMultiplier; /*`json:"capacityMultiplier,omitempty" protobuf:"bytes,2,opt,name=capacityMultiplier"`*/
    public ж<resource.Quantity> DeviceMultiplier; /*`json:"deviceMultiplier,omitempty" protobuf:"bytes,3,opt,name=deviceMultiplier"`*/
}

partial struct NodeAllocatableOverhead {
    public ж<resource.Quantity> PerPod; /*`json:"perPod,omitempty" protobuf:"bytes,1,opt,name=perPod"`*/
    public ж<resource.Quantity> PerContainer; /*`json:"perContainer,omitempty" protobuf:"bytes,2,opt,name=perContainer"`*/
}

partial struct DeviceCounterConsumption {
    public @string CounterSet; /*`json:"counterSet" protobuf:"bytes,1,opt,name=counterSet"`*/
    public map<@string, Counter> Counters; /*`json:"counters,omitempty" protobuf:"bytes,2,opt,name=counters"`*/
    public slice<@string> CompatibilityGroups; /*`json:"compatibilityGroups,omitempty" protobuf:"bytes,3,rep,name=compatibilityGroups"`*/
}

partial struct DeviceCapacity {
    public resource.Quantity Value; /*`json:"value" protobuf:"bytes,1,rep,name=value"`*/
    public ж<CapacityRequestPolicy> RequestPolicy; /*`json:"requestPolicy,omitempty" protobuf:"bytes,2,opt,name=requestPolicy"`*/
}

partial struct Counter {
    public resource.Quantity Value; /*`json:"value" protobuf:"bytes,1,rep,name=value"`*/
}

partial struct CapacityRequestPolicy {
    public ж<resource.Quantity> Default; /*`json:"default" protobuf:"bytes,1,opt,name=default"`*/
    public slice<resource.Quantity> ValidValues; /*`json:"validValues,omitempty" protobuf:"bytes,3,opt,name=validValues"`*/
    public ж<CapacityRequestPolicyRange> ValidRange; /*`json:"validRange,omitempty" protobuf:"bytes,4,opt,name=validRange"`*/
}

partial struct CapacityRequestPolicyRange {
    public ж<resource.Quantity> Min; /*`json:"min,omitempty" protobuf:"bytes,1,opt,name=min"`*/
    public ж<resource.Quantity> Max; /*`json:"max,omitempty" protobuf:"bytes,2,opt,name=max"`*/
    public ж<resource.Quantity> Step; /*`json:"step,omitempty" protobuf:"bytes,3,opt,name=step"`*/
}

public static UntypedInt ResourceSliceMaxAttributesAndCapacitiesPerDevice => 32;

public static UntypedInt ResourceSliceMaxAttributeValuesPerDevice => 48;

partial struct QualifiedName /*@string*/;

partial struct FullyQualifiedName /*@string*/;

public static UntypedInt DeviceMaxDomainLength => 63;

public static UntypedInt DeviceMaxIDLength => 32;

partial struct DeviceAttribute {
    public ж<int64> IntValue; /*`json:"int,omitempty" protobuf:"varint,2,opt,name=int"`*/
    public ж<bool> BoolValue; /*`json:"bool,omitempty" protobuf:"varint,3,opt,name=bool"`*/
    public ж<@string> StringValue; /*`json:"string,omitempty" protobuf:"bytes,4,opt,name=string"`*/
    public ж<@string> VersionValue; /*`json:"version,omitempty" protobuf:"bytes,5,opt,name=version"`*/
    public slice<int64> IntValues; /*`json:"ints,omitempty" protobuf:"varint,6,opt,name=ints"`*/
    public slice<bool> BoolValues; /*`json:"bools,omitempty" protobuf:"varint,7,opt,name=bools"`*/
    public slice<@string> StringValues; /*`json:"strings,omitempty" protobuf:"bytes,8,opt,name=strings"`*/
    public slice<@string> VersionValues; /*`json:"versions,omitempty" protobuf:"bytes,9,opt,name=versions"`*/
}

public static UntypedInt DeviceAttributeMaxValueLength => 64;

public static UntypedInt DeviceTaintsMaxLength => 16;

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

partial struct ResourceSliceList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ResourceSlice> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ResourceClaim {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ResourceClaimSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
    public ResourceClaimStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ResourceClaimSpec {
    public DeviceClaim Devices; /*`json:"devices" protobuf:"bytes,1,name=devices"`*/
}

partial struct DeviceClaim {
    public slice<DeviceRequest> Requests; /*`json:"requests" protobuf:"bytes,1,name=requests"`*/
    public slice<DeviceConstraint> Constraints; /*`json:"constraints,omitempty" protobuf:"bytes,2,opt,name=constraints"`*/
    public slice<DeviceClaimConfiguration> Config; /*`json:"config,omitempty" protobuf:"bytes,3,opt,name=config"`*/
}

public static UntypedInt DeviceRequestsMaxSize => /* AllocationResultsMaxSize */ 32;
public static UntypedInt DeviceConstraintsMaxSize => 32;
public static UntypedInt DeviceConfigMaxSize => 32;

public static readonly @string DRAAdminNamespaceLabelKey = "resource.kubernetes.io/admin-access"u8;

partial struct DeviceRequest {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<ExactDeviceRequest> Exactly; /*`json:"exactly,omitempty" protobuf:"bytes,2,name=exactly"`*/
    public slice<DeviceSubRequest> FirstAvailable; /*`json:"firstAvailable,omitempty" protobuf:"bytes,3,name=firstAvailable"`*/
}

partial struct ExactDeviceRequest {
    public @string DeviceClassName; /*`json:"deviceClassName" protobuf:"bytes,1,name=deviceClassName"`*/
    public slice<DeviceSelector> Selectors; /*`json:"selectors,omitempty" protobuf:"bytes,2,name=selectors"`*/
    public DeviceAllocationMode AllocationMode; /*`json:"allocationMode,omitempty" protobuf:"bytes,3,opt,name=allocationMode"`*/
    public int64 Count; /*`json:"count,omitempty" protobuf:"bytes,4,opt,name=count"`*/
    public ж<bool> AdminAccess; /*`json:"adminAccess,omitempty" protobuf:"bytes,5,opt,name=adminAccess"`*/
    public slice<DeviceToleration> Tolerations; /*`json:"tolerations,omitempty" protobuf:"bytes,6,opt,name=tolerations"`*/
    public ж<CapacityRequirements> Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,7,opt,name=capacity"`*/
    public slice<DeviceDerivedAttribute> DerivedAttributes; /*`json:"derivedAttributes,omitempty" protobuf:"bytes,8,rep,name=derivedAttributes"`*/
}

partial struct DeviceSubRequest {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public @string DeviceClassName; /*`json:"deviceClassName" protobuf:"bytes,2,name=deviceClassName"`*/
    public slice<DeviceSelector> Selectors; /*`json:"selectors,omitempty" protobuf:"bytes,3,name=selectors"`*/
    public DeviceAllocationMode AllocationMode; /*`json:"allocationMode,omitempty" protobuf:"bytes,4,opt,name=allocationMode"`*/
    public int64 Count; /*`json:"count,omitempty" protobuf:"bytes,5,opt,name=count"`*/
    public slice<DeviceToleration> Tolerations; /*`json:"tolerations,omitempty" protobuf:"bytes,6,opt,name=tolerations"`*/
    public ж<CapacityRequirements> Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,7,opt,name=capacity"`*/
    public slice<DeviceDerivedAttribute> DerivedAttributes; /*`json:"derivedAttributes,omitempty" protobuf:"bytes,8,rep,name=derivedAttributes"`*/
}

partial struct CapacityRequirements {
    public map<QualifiedName, resource.Quantity> Requests; /*`json:"requests,omitempty" protobuf:"bytes,1,rep,name=requests,castkey=QualifiedName"`*/
}

public static UntypedInt DeviceSelectorsMaxSize => 32;
public static UntypedInt FirstAvailableDeviceRequestMaxSize => 8;
public static UntypedInt DeviceTolerationsMaxLength => 16;
public static UntypedInt DeviceDerivedAttributesMaxSize => 32;

partial struct DeviceAllocationMode /*@string*/;

public static readonly DeviceAllocationMode DeviceAllocationModeExactCount = "ExactCount"u8;
public static readonly DeviceAllocationMode DeviceAllocationModeAll = "All"u8;

partial struct DeviceSelector {
    public ж<CELDeviceSelector> CEL; /*`json:"cel,omitempty" protobuf:"bytes,1,opt,name=cel"`*/
}

partial struct CELDeviceSelector {
    public @string Expression; /*`json:"expression" protobuf:"bytes,1,name=expression"`*/
}

partial struct DeviceDerivedAttribute {
    public FullyQualifiedName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public @string Expression; /*`json:"expression" protobuf:"bytes,2,name=expression"`*/
}

public static UntypedInt CELSelectorExpressionMaxCost => 1000000;

public static UntypedInt DeviceClaimDerivedAttributeCELMaxCost => 1000000;

public static UntypedInt CELSelectorExpressionMaxLength => /* 10 * 1024 */ 10240;

partial struct DeviceConstraint {
    public slice<@string> Requests; /*`json:"requests,omitempty" protobuf:"bytes,1,opt,name=requests"`*/
    public ж<FullyQualifiedName> MatchAttribute; /*`json:"matchAttribute,omitempty" protobuf:"bytes,2,opt,name=matchAttribute"`*/
    public ж<FullyQualifiedName> DistinctAttribute; /*`json:"distinctAttribute,omitempty" protobuf:"bytes,3,opt,name=distinctAttribute"`*/
}

partial struct DeviceClaimConfiguration {
    public slice<@string> Requests; /*`json:"requests,omitempty" protobuf:"bytes,1,opt,name=requests"`*/
    /*embed*/ public DeviceConfiguration DeviceConfiguration; /*`json:"" protobuf:"bytes,2,name=deviceConfiguration"`*/
}

partial struct DeviceConfiguration {
    public ж<OpaqueDeviceConfiguration> Opaque; /*`json:"opaque,omitempty" protobuf:"bytes,1,opt,name=opaque"`*/
}

partial struct OpaqueDeviceConfiguration {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,name=driver"`*/
    public runtime.RawExtension Parameters; /*`json:"parameters" protobuf:"bytes,2,name=parameters"`*/
}

public static UntypedInt OpaqueParametersMaxLength => /* 10 * 1024 */ 10240;

partial struct DeviceToleration {
    public @string Key; /*`json:"key,omitempty" protobuf:"bytes,1,opt,name=key"`*/
    public DeviceTolerationOperator Operator; /*`json:"operator,omitempty" protobuf:"bytes,2,opt,name=operator,casttype=DeviceTolerationOperator"`*/
    public @string Value; /*`json:"value,omitempty" protobuf:"bytes,3,opt,name=value"`*/
    public DeviceTaintEffect Effect; /*`json:"effect,omitempty" protobuf:"bytes,4,opt,name=effect,casttype=DeviceTaintEffect"`*/
    public ж<int64> TolerationSeconds; /*`json:"tolerationSeconds,omitempty" protobuf:"varint,5,opt,name=tolerationSeconds"`*/
}

partial struct DeviceTolerationOperator /*@string*/;

public static readonly DeviceTolerationOperator DeviceTolerationOpExists = "Exists"u8;
public static readonly DeviceTolerationOperator DeviceTolerationOpEqual = "Equal"u8;

partial struct ResourceClaimStatus {
    public ж<AllocationResult> Allocation; /*`json:"allocation,omitempty" protobuf:"bytes,1,opt,name=allocation"`*/
    public slice<ResourceClaimConsumerReference> ReservedFor; /*`json:"reservedFor,omitempty" protobuf:"bytes,2,opt,name=reservedFor" patchStrategy:"merge" patchMergeKey:"uid"`*/
    public slice<AllocatedDeviceStatus> Devices; /*`json:"devices,omitempty" protobuf:"bytes,4,opt,name=devices"`*/
}

public static UntypedInt ResourceClaimReservedForMaxSize => 256;

partial struct ResourceClaimConsumerReference {
    public @string APIGroup; /*`json:"apiGroup,omitempty" protobuf:"bytes,1,opt,name=apiGroup"`*/
    public @string Resource; /*`json:"resource" protobuf:"bytes,3,name=resource"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,4,name=name"`*/
    public types.UID UID; /*`json:"uid" protobuf:"bytes,5,name=uid"`*/
}

partial struct AllocationResult {
    public DeviceAllocationResult Devices; /*`json:"devices,omitempty" protobuf:"bytes,1,opt,name=devices"`*/
    public ж<v1.NodeSelector> NodeSelector; /*`json:"nodeSelector,omitempty" protobuf:"bytes,3,opt,name=nodeSelector"`*/
    public ж<metav1.Time> AllocationTimestamp; /*`json:"allocationTimestamp,omitempty" protobuf:"bytes,5,opt,name=allocationTimestamp"`*/
}

partial struct DeviceAllocationResult {
    public slice<DeviceRequestAllocationResult> Results; /*`json:"results,omitempty" protobuf:"bytes,1,opt,name=results"`*/
    public slice<DeviceAllocationConfiguration> Config; /*`json:"config,omitempty" protobuf:"bytes,2,opt,name=config"`*/
}

public static UntypedInt AllocationResultsMaxSize => 32;

partial struct DeviceRequestAllocationResult {
    public @string Request; /*`json:"request" protobuf:"bytes,1,name=request"`*/
    public @string Driver; /*`json:"driver" protobuf:"bytes,2,name=driver"`*/
    public @string Pool; /*`json:"pool" protobuf:"bytes,3,name=pool"`*/
    public @string Device; /*`json:"device" protobuf:"bytes,4,name=device"`*/
    public ж<bool> AdminAccess; /*`json:"adminAccess,omitempty" protobuf:"bytes,5,opt,name=adminAccess"`*/
    public slice<DeviceToleration> Tolerations; /*`json:"tolerations,omitempty" protobuf:"bytes,6,opt,name=tolerations"`*/
    public slice<@string> BindingConditions; /*`json:"bindingConditions,omitempty" protobuf:"bytes,7,rep,name=bindingConditions"`*/
    public slice<@string> BindingFailureConditions; /*`json:"bindingFailureConditions,omitempty" protobuf:"bytes,8,rep,name=bindingFailureConditions"`*/
    public ж<types.UID> ShareID; /*`json:"shareID,omitempty" protobuf:"bytes,9,opt,name=shareID"`*/
    public map<QualifiedName, resource.Quantity> ConsumedCapacity; /*`json:"consumedCapacity,omitempty" protobuf:"bytes,10,rep,name=consumedCapacity"`*/
    public slice<SkipNodeOperation> SkipNodeOperations; /*`json:"skipNodeOperations,omitempty" protobuf:"bytes,11,rep,name=skipNodeOperations,casttype=SkipNodeOperation"`*/
}

partial struct DeviceAllocationConfiguration {
    public AllocationConfigSource Source; /*`json:"source" protobuf:"bytes,1,name=source"`*/
    public slice<@string> Requests; /*`json:"requests,omitempty" protobuf:"bytes,2,opt,name=requests"`*/
    /*embed*/ public DeviceConfiguration DeviceConfiguration; /*`json:"" protobuf:"bytes,3,name=deviceConfiguration"`*/
}

partial struct AllocationConfigSource /*@string*/;

public static readonly AllocationConfigSource AllocationConfigSourceClass = "FromClass"u8;
public static readonly AllocationConfigSource AllocationConfigSourceClaim = "FromClaim"u8;

partial struct ResourceClaimList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ResourceClaim> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct DeviceClass {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public DeviceClassSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
}

partial struct DeviceClassSpec {
    public slice<DeviceSelector> Selectors; /*`json:"selectors,omitempty" protobuf:"bytes,1,opt,name=selectors"`*/
    public slice<DeviceClassConfiguration> Config; /*`json:"config,omitempty" protobuf:"bytes,2,opt,name=config"`*/
    public ж<@string> ExtendedResourceName; /*`json:"extendedResourceName,omitempty" protobuf:"bytes,4,opt,name=extendedResourceName"`*/
}

partial struct DeviceClassConfiguration {
    /*embed*/ public DeviceConfiguration DeviceConfiguration; /*`json:"" protobuf:"bytes,1,opt,name=deviceConfiguration"`*/
}

partial struct DeviceClassList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<DeviceClass> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ResourceClaimTemplate {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ResourceClaimTemplateSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
}

partial struct ResourceClaimTemplateSpec {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ResourceClaimSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
}

partial struct ResourceClaimTemplateList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ResourceClaimTemplate> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

public const nint AllocatedDeviceStatusMaxConditions = 8;
public const nint AllocatedDeviceStatusDataMaxLength = /* 10 * 1024 */ 10240;
public const nint NetworkDeviceDataMaxIPs = 16;
public const nint NetworkDeviceDataInterfaceNameMaxLength = 256;
public const nint NetworkDeviceDataHardwareAddressMaxLength = 128;

partial struct AllocatedDeviceStatus {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,rep,name=driver"`*/
    public @string Pool; /*`json:"pool" protobuf:"bytes,2,rep,name=pool"`*/
    public @string Device; /*`json:"device" protobuf:"bytes,3,rep,name=device"`*/
    public ж<@string> ShareID; /*`json:"shareID,omitempty" protobuf:"bytes,7,opt,name=shareID"`*/
    public slice<metav1.Condition> Conditions; /*`json:"conditions" protobuf:"bytes,4,opt,name=conditions"`*/
    public ж<runtime.RawExtension> Data; /*`json:"data,omitempty" protobuf:"bytes,5,opt,name=data"`*/
    public ж<NetworkDeviceData> NetworkData; /*`json:"networkData,omitempty" protobuf:"bytes,6,opt,name=networkData"`*/
}

partial struct NetworkDeviceData {
    public @string InterfaceName; /*`json:"interfaceName,omitempty" protobuf:"bytes,1,opt,name=interfaceName"`*/
    public slice<@string> IPs; /*`json:"ips,omitempty" protobuf:"bytes,2,opt,name=ips"`*/
    public @string HardwareAddress; /*`json:"hardwareAddress,omitempty" protobuf:"bytes,3,opt,name=hardwareAddress"`*/
}

} // end v1_package
