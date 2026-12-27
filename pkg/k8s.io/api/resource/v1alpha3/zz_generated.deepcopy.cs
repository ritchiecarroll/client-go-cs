/*
Copyright The Kubernetes Authors.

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

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;

partial class v1alpha3_package {

internal static void DeepCopyInto⁔(/*this*/ ref CELDeviceSelector @in, ж<CELDeviceSelector> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<CELDeviceSelector> DeepCopy⁔(/*this*/ ж<CELDeviceSelector> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CELDeviceSelector>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceSelector> Ꮡin, ж<DeviceSelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CEL != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCEL, Ꮡout.ᏑCEL);
        outΔ1.ValueSlot = @new<CELDeviceSelector>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<DeviceSelector> DeepCopy⁔(/*this*/ ж<DeviceSelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceSelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceTaint> Ꮡin, ж<DeviceTaint> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TimeAdded != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTimeAdded, Ꮡout.ᏑTimeAdded);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<DeviceTaint> DeepCopy⁔(/*this*/ ж<DeviceTaint> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceTaint>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceTaintRule> Ꮡin, ж<DeviceTaintRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<DeviceTaintRule> DeepCopy⁔(/*this*/ ж<DeviceTaintRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceTaintRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DeviceTaintRule> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeviceTaintRuleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceTaintRuleList> Ꮡin, ж<DeviceTaintRuleList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<DeviceTaintRule>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DeviceTaintRuleList> DeepCopy⁔(/*this*/ ж<DeviceTaintRuleList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceTaintRuleList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DeviceTaintRuleList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeviceTaintRuleListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceTaintRuleSpec> Ꮡin, ж<DeviceTaintRuleSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.DeviceSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDeviceSelector, Ꮡout.ᏑDeviceSelector);
        outΔ1.ValueSlot = @new<DeviceTaintSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    Ꮡin.ᏑTaint.DeepCopyInto(Ꮡout.ᏑTaint);
    return;
}

internal static ж<DeviceTaintRuleSpec> DeepCopy⁔(/*this*/ ж<DeviceTaintRuleSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceTaintRuleSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceTaintRuleStatus> Ꮡin, ж<DeviceTaintRuleStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<v1.Condition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DeviceTaintRuleStatus> DeepCopy⁔(/*this*/ ж<DeviceTaintRuleStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceTaintRuleStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceTaintSelector> Ꮡin, ж<DeviceTaintSelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Driver != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDriver, Ꮡout.ᏑDriver);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Pool != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPool, Ꮡout.ᏑPool);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Device != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDevice, Ꮡout.ᏑDevice);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<DeviceTaintSelector> DeepCopy⁔(/*this*/ ж<DeviceTaintSelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceTaintSelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PartitionTypeStatus> Ꮡin, ж<PartitionTypeStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Total != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTotal, Ꮡout.ᏑTotal);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Allocatable != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAllocatable, Ꮡout.ᏑAllocatable);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<PartitionTypeStatus> DeepCopy⁔(/*this*/ ж<PartitionTypeStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PartitionTypeStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PoolStatus> Ꮡin, ж<PoolStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceSliceCount != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceSliceCount, Ꮡout.ᏑResourceSliceCount);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.TotalDevices != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTotalDevices, Ꮡout.ᏑTotalDevices);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.AllocatedDevices != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑAllocatedDevices, Ꮡout.ᏑAllocatedDevices);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.AvailableDevices != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAvailableDevices, Ꮡout.ᏑAvailableDevices);
        outΔ4.ValueSlot = @new<int32>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.UnavailableDevices != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑUnavailableDevices, Ꮡout.ᏑUnavailableDevices);
        outΔ5.ValueSlot = @new<int32>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.NodeName != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑNodeName, Ꮡout.ᏑNodeName);
        outΔ6.ValueSlot = @new<@string>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.ValidationError != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑValidationError, Ꮡout.ᏑValidationError);
        outΔ7.ValueSlot = @new<@string>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.PartitionSummary != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑPartitionSummary, Ꮡout.ᏑPartitionSummary);
        outΔ8.ValueSlot = new slice<PartitionTypeStatus>(len(inΔ8.ValueSlot));
        foreach (var i in range(len(inΔ8.ValueSlot))) {
            Ꮡ((inΔ8.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ8.ValueSlot), i));
        }
    }
    if (@in.ShareableSummary != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑShareableSummary, Ꮡout.ᏑShareableSummary);
        outΔ9.ValueSlot = @new<ShareableSummaryStatus>();
        (inΔ9.ValueSlot).DeepCopyInto(outΔ9.ValueSlot);
    }
    return;
}

internal static ж<PoolStatus> DeepCopy⁔(/*this*/ ж<PoolStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PoolStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourcePoolStatusRequest> Ꮡin, ж<ResourcePoolStatusRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    if (@in.Status != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑStatus, Ꮡout.ᏑStatus);
        outΔ1.ValueSlot = @new<ResourcePoolStatusRequestStatus>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<ResourcePoolStatusRequest> DeepCopy⁔(/*this*/ ж<ResourcePoolStatusRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourcePoolStatusRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourcePoolStatusRequest> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourcePoolStatusRequestжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourcePoolStatusRequestList> Ꮡin, ж<ResourcePoolStatusRequestList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ResourcePoolStatusRequest>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourcePoolStatusRequestList> DeepCopy⁔(/*this*/ ж<ResourcePoolStatusRequestList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourcePoolStatusRequestList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourcePoolStatusRequestList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourcePoolStatusRequestListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourcePoolStatusRequestSpec> Ꮡin, ж<ResourcePoolStatusRequestSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PoolName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPoolName, Ꮡout.ᏑPoolName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Limit != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLimit, Ꮡout.ᏑLimit);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.DefaultPartitionTypeAttribute != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDefaultPartitionTypeAttribute, Ꮡout.ᏑDefaultPartitionTypeAttribute);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<ResourcePoolStatusRequestSpec> DeepCopy⁔(/*this*/ ж<ResourcePoolStatusRequestSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourcePoolStatusRequestSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourcePoolStatusRequestStatus> Ꮡin, ж<ResourcePoolStatusRequestStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PoolCount != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPoolCount, Ꮡout.ᏑPoolCount);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Pools != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPools, Ꮡout.ᏑPools);
        outΔ2.ValueSlot = new slice<PoolStatus>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Conditions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ3.ValueSlot = new slice<v1.Condition>(len(inΔ3.ValueSlot), () => new());
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            (inΔ3.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourcePoolStatusRequestStatus> DeepCopy⁔(/*this*/ ж<ResourcePoolStatusRequestStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourcePoolStatusRequestStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ShareableCapacityStatus> Ꮡin, ж<ShareableCapacityStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Total != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTotal, Ꮡout.ᏑTotal);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.Consumed != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConsumed, Ꮡout.ᏑConsumed);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    if (@in.Available != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑAvailable, Ꮡout.ᏑAvailable);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ3.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ3.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<ShareableCapacityStatus> DeepCopy⁔(/*this*/ ж<ShareableCapacityStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ShareableCapacityStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ShareableSummaryStatus> Ꮡin, ж<ShareableSummaryStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.FullyAvailableDevices != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑFullyAvailableDevices, Ꮡout.ᏑFullyAvailableDevices);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.PartiallyAvailableDevices != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPartiallyAvailableDevices, Ꮡout.ᏑPartiallyAvailableDevices);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Capacity != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ3.ValueSlot = new slice<ShareableCapacityStatus>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ShareableSummaryStatus> DeepCopy⁔(/*this*/ ж<ShareableSummaryStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ShareableSummaryStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha3_package
