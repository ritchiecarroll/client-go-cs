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

using corev1 = global::go.k8s.io.api.core.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<AllocatedDeviceStatus> Ꮡin, ж<AllocatedDeviceStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ShareID != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑShareID, Ꮡout.ᏑShareID);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Conditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ2.ValueSlot = new slice<metav1.Condition>(len(inΔ2.ValueSlot), () => new());
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            (inΔ2.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Data != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑData, Ꮡout.ᏑData);
        outΔ3.ValueSlot = @new<runtime.RawExtension>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.NetworkData != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNetworkData, Ꮡout.ᏑNetworkData);
        outΔ4.ValueSlot = @new<NetworkDeviceData>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    return;
}

internal static ж<AllocatedDeviceStatus> DeepCopy⁔(/*this*/ ж<AllocatedDeviceStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AllocatedDeviceStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AllocationResult> Ꮡin, ж<AllocationResult> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑDevices.DeepCopyInto(Ꮡout.ᏑDevices);
    if (@in.NodeSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNodeSelector, Ꮡout.ᏑNodeSelector);
        outΔ1.ValueSlot = @new<corev1.NodeSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.AllocationTimestamp != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAllocationTimestamp, Ꮡout.ᏑAllocationTimestamp);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<AllocationResult> DeepCopy⁔(/*this*/ ж<AllocationResult> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AllocationResult>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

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

internal static void DeepCopyInto⁔(/*this*/ ж<CapacityRequestPolicy> Ꮡin, ж<CapacityRequestPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Default != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDefault, Ꮡout.ᏑDefault);
        ref var x = ref heap<resource.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.ValidValues != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑValidValues, Ꮡout.ᏑValidValues);
        outΔ2.ValueSlot = new slice<resource.Quantity>(len(inΔ2.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.ValidRange != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑValidRange, Ꮡout.ᏑValidRange);
        outΔ3.ValueSlot = @new<CapacityRequestPolicyRange>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<CapacityRequestPolicy> DeepCopy⁔(/*this*/ ж<CapacityRequestPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CapacityRequestPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CapacityRequestPolicyRange> Ꮡin, ж<CapacityRequestPolicyRange> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Min != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMin, Ꮡout.ᏑMin);
        ref var x = ref heap<resource.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.Max != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMax, Ꮡout.ᏑMax);
        ref var x = ref heap<resource.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    if (@in.Step != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑStep, Ꮡout.ᏑStep);
        ref var x = ref heap<resource.Quantity>((inΔ3.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ3.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<CapacityRequestPolicyRange> DeepCopy⁔(/*this*/ ж<CapacityRequestPolicyRange> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CapacityRequestPolicyRange>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CapacityRequirements> Ꮡin, ж<CapacityRequirements> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Requests != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequests, Ꮡout.ᏑRequests);
        outΔ1.ValueSlot = new map<QualifiedName, resource.Quantity>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    return;
}

internal static ж<CapacityRequirements> DeepCopy⁔(/*this*/ ж<CapacityRequirements> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CapacityRequirements>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref Counter @in, ж<Counter> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Value = @in.Value.DeepCopy();
    return;
}

internal static ж<Counter> DeepCopy⁔(/*this*/ ж<Counter> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Counter>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CounterSet> Ꮡin, ж<CounterSet> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Counters != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCounters, Ꮡout.ᏑCounters);
        outΔ1.ValueSlot = new map<@string, Counter>(len(inΔ1.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ1.ValueSlot) {
            ref var val = ref heap(new Counter(), out var Ꮡval);
            val = vᴛ1;

            var evalᴛ1 = Ꮡval.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1.Value;
        }
    }
    return;
}

internal static ж<CounterSet> DeepCopy⁔(/*this*/ ж<CounterSet> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CounterSet>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Device> Ꮡin, ж<Device> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Attributes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAttributes, Ꮡout.ᏑAttributes);
        outΔ1.ValueSlot = new map<QualifiedName, DeviceAttribute>(len(inΔ1.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ1.ValueSlot) {
            ref var val = ref heap(new DeviceAttribute(), out var Ꮡval);
            val = vᴛ1;

            var evalᴛ1 = Ꮡval.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1.Value;
        }
    }
    if (@in.Capacity != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ2.ValueSlot = new map<QualifiedName, DeviceCapacity>(len(inΔ2.ValueSlot));
        foreach (var (key, vᴛ2) in inΔ2.ValueSlot) {
            ref var val = ref heap(new DeviceCapacity(), out var Ꮡval);
            val = vᴛ2;

            var evalᴛ2 = Ꮡval.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ2.Value;
        }
    }
    if (@in.ConsumesCounters != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConsumesCounters, Ꮡout.ᏑConsumesCounters);
        outΔ3.ValueSlot = new slice<DeviceCounterConsumption>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.NodeName != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNodeName, Ꮡout.ᏑNodeName);
        outΔ4.ValueSlot = @new<@string>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.NodeSelector != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑNodeSelector, Ꮡout.ᏑNodeSelector);
        outΔ5.ValueSlot = @new<corev1.NodeSelector>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.AllNodes != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑAllNodes, Ꮡout.ᏑAllNodes);
        outΔ6.ValueSlot = @new<bool>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.Taints != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑTaints, Ꮡout.ᏑTaints);
        outΔ7.ValueSlot = new slice<DeviceTaint>(len(inΔ7.ValueSlot));
        foreach (var i in range(len(inΔ7.ValueSlot))) {
            Ꮡ((inΔ7.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ7.ValueSlot), i));
        }
    }
    if (@in.BindsToNode != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑBindsToNode, Ꮡout.ᏑBindsToNode);
        outΔ8.ValueSlot = @new<bool>();
        (outΔ8.ValueSlot).Value = (inΔ8.ValueSlot).Value;
    }
    if (@in.BindingConditions != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑBindingConditions, Ꮡout.ᏑBindingConditions);
        outΔ9.ValueSlot = new slice<@string>(len(inΔ9.ValueSlot));
        copy(outΔ9.ValueSlot, inΔ9.ValueSlot);
    }
    if (@in.BindingFailureConditions != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑBindingFailureConditions, Ꮡout.ᏑBindingFailureConditions);
        outΔ10.ValueSlot = new slice<@string>(len(inΔ10.ValueSlot));
        copy(outΔ10.ValueSlot, inΔ10.ValueSlot);
    }
    if (@in.AllowMultipleAllocations != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑAllowMultipleAllocations, Ꮡout.ᏑAllowMultipleAllocations);
        outΔ11.ValueSlot = @new<bool>();
        (outΔ11.ValueSlot).Value = (inΔ11.ValueSlot).Value;
    }
    if (@in.NodeAllocatableResources != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑNodeAllocatableResources, Ꮡout.ᏑNodeAllocatableResources);
        outΔ12.ValueSlot = new map<corev1.ResourceName, NodeAllocatableResource>(len(inΔ12.ValueSlot));
        foreach (var (key, vᴛ3) in inΔ12.ValueSlot) {
            ref var val = ref heap(new NodeAllocatableResource(), out var Ꮡval);
            val = vᴛ3;

            var evalᴛ3 = Ꮡval.DeepCopy();
            (outΔ12.ValueSlot)[key] = evalᴛ3.Value;
        }
    }
    return;
}

internal static ж<Device> DeepCopy⁔(/*this*/ ж<Device> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Device>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceAllocationConfiguration> Ꮡin, ж<DeviceAllocationConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Requests != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequests, Ꮡout.ᏑRequests);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    Ꮡin.ᏑDeviceConfiguration.DeepCopyInto(Ꮡout.ᏑDeviceConfiguration);
    return;
}

internal static ж<DeviceAllocationConfiguration> DeepCopy⁔(/*this*/ ж<DeviceAllocationConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceAllocationConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceAllocationResult> Ꮡin, ж<DeviceAllocationResult> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Results != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResults, Ꮡout.ᏑResults);
        outΔ1.ValueSlot = new slice<DeviceRequestAllocationResult>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Config != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConfig, Ꮡout.ᏑConfig);
        outΔ2.ValueSlot = new slice<DeviceAllocationConfiguration>(len(inΔ2.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DeviceAllocationResult> DeepCopy⁔(/*this*/ ж<DeviceAllocationResult> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceAllocationResult>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceAttribute> Ꮡin, ж<DeviceAttribute> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.IntValue != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIntValue, Ꮡout.ᏑIntValue);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.BoolValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑBoolValue, Ꮡout.ᏑBoolValue);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.StringValue != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑStringValue, Ꮡout.ᏑStringValue);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.VersionValue != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑVersionValue, Ꮡout.ᏑVersionValue);
        outΔ4.ValueSlot = @new<@string>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.IntValues != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑIntValues, Ꮡout.ᏑIntValues);
        outΔ5.ValueSlot = new slice<int64>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    if (@in.BoolValues != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑBoolValues, Ꮡout.ᏑBoolValues);
        outΔ6.ValueSlot = new slice<bool>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    if (@in.StringValues != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑStringValues, Ꮡout.ᏑStringValues);
        outΔ7.ValueSlot = new slice<@string>(len(inΔ7.ValueSlot));
        copy(outΔ7.ValueSlot, inΔ7.ValueSlot);
    }
    if (@in.VersionValues != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑVersionValues, Ꮡout.ᏑVersionValues);
        outΔ8.ValueSlot = new slice<@string>(len(inΔ8.ValueSlot));
        copy(outΔ8.ValueSlot, inΔ8.ValueSlot);
    }
    return;
}

internal static ж<DeviceAttribute> DeepCopy⁔(/*this*/ ж<DeviceAttribute> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceAttribute>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceCapacity> Ꮡin, ж<DeviceCapacity> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Value = @in.Value.DeepCopy();
    if (@in.RequestPolicy != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequestPolicy, Ꮡout.ᏑRequestPolicy);
        outΔ1.ValueSlot = @new<CapacityRequestPolicy>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<DeviceCapacity> DeepCopy⁔(/*this*/ ж<DeviceCapacity> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceCapacity>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceClaim> Ꮡin, ж<DeviceClaim> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Requests != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequests, Ꮡout.ᏑRequests);
        outΔ1.ValueSlot = new slice<DeviceRequest>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Constraints != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConstraints, Ꮡout.ᏑConstraints);
        outΔ2.ValueSlot = new slice<DeviceConstraint>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Config != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConfig, Ꮡout.ᏑConfig);
        outΔ3.ValueSlot = new slice<DeviceClaimConfiguration>(len(inΔ3.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DeviceClaim> DeepCopy⁔(/*this*/ ж<DeviceClaim> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceClaim>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceClaimConfiguration> Ꮡin, ж<DeviceClaimConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Requests != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequests, Ꮡout.ᏑRequests);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    Ꮡin.ᏑDeviceConfiguration.DeepCopyInto(Ꮡout.ᏑDeviceConfiguration);
    return;
}

internal static ж<DeviceClaimConfiguration> DeepCopy⁔(/*this*/ ж<DeviceClaimConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceClaimConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceClass> Ꮡin, ж<DeviceClass> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<DeviceClass> DeepCopy⁔(/*this*/ ж<DeviceClass> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceClass>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DeviceClass> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeviceClassжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceClassConfiguration> Ꮡin, ж<DeviceClassConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑDeviceConfiguration.DeepCopyInto(Ꮡout.ᏑDeviceConfiguration);
    return;
}

internal static ж<DeviceClassConfiguration> DeepCopy⁔(/*this*/ ж<DeviceClassConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceClassConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceClassList> Ꮡin, ж<DeviceClassList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<DeviceClass>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DeviceClassList> DeepCopy⁔(/*this*/ ж<DeviceClassList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceClassList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DeviceClassList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeviceClassListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceClassSpec> Ꮡin, ж<DeviceClassSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Selectors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelectors, Ꮡout.ᏑSelectors);
        outΔ1.ValueSlot = new slice<DeviceSelector>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Config != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConfig, Ꮡout.ᏑConfig);
        outΔ2.ValueSlot = new slice<DeviceClassConfiguration>(len(inΔ2.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.ExtendedResourceName != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑExtendedResourceName, Ꮡout.ᏑExtendedResourceName);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<DeviceClassSpec> DeepCopy⁔(/*this*/ ж<DeviceClassSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceClassSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceConfiguration> Ꮡin, ж<DeviceConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Opaque != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOpaque, Ꮡout.ᏑOpaque);
        outΔ1.ValueSlot = @new<OpaqueDeviceConfiguration>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<DeviceConfiguration> DeepCopy⁔(/*this*/ ж<DeviceConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceConstraint> Ꮡin, ж<DeviceConstraint> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Requests != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequests, Ꮡout.ᏑRequests);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.MatchAttribute != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMatchAttribute, Ꮡout.ᏑMatchAttribute);
        outΔ2.ValueSlot = @new<FullyQualifiedName>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.DistinctAttribute != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDistinctAttribute, Ꮡout.ᏑDistinctAttribute);
        outΔ3.ValueSlot = @new<FullyQualifiedName>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<DeviceConstraint> DeepCopy⁔(/*this*/ ж<DeviceConstraint> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceConstraint>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceCounterConsumption> Ꮡin, ж<DeviceCounterConsumption> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Counters != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCounters, Ꮡout.ᏑCounters);
        outΔ1.ValueSlot = new map<@string, Counter>(len(inΔ1.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ1.ValueSlot) {
            ref var val = ref heap(new Counter(), out var Ꮡval);
            val = vᴛ1;

            var evalᴛ1 = Ꮡval.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1.Value;
        }
    }
    if (@in.CompatibilityGroups != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCompatibilityGroups, Ꮡout.ᏑCompatibilityGroups);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<DeviceCounterConsumption> DeepCopy⁔(/*this*/ ж<DeviceCounterConsumption> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceCounterConsumption>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref DeviceDerivedAttribute @in, ж<DeviceDerivedAttribute> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<DeviceDerivedAttribute> DeepCopy⁔(/*this*/ ж<DeviceDerivedAttribute> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceDerivedAttribute>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceRequest> Ꮡin, ж<DeviceRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Exactly != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExactly, Ꮡout.ᏑExactly);
        outΔ1.ValueSlot = @new<ExactDeviceRequest>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.FirstAvailable != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFirstAvailable, Ꮡout.ᏑFirstAvailable);
        outΔ2.ValueSlot = new slice<DeviceSubRequest>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DeviceRequest> DeepCopy⁔(/*this*/ ж<DeviceRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceRequestAllocationResult> Ꮡin, ж<DeviceRequestAllocationResult> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AdminAccess != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAdminAccess, Ꮡout.ᏑAdminAccess);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Tolerations != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTolerations, Ꮡout.ᏑTolerations);
        outΔ2.ValueSlot = new slice<DeviceToleration>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.BindingConditions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑBindingConditions, Ꮡout.ᏑBindingConditions);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.BindingFailureConditions != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑBindingFailureConditions, Ꮡout.ᏑBindingFailureConditions);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.ShareID != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑShareID, Ꮡout.ᏑShareID);
        outΔ5.ValueSlot = @new<types.UID>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.ConsumedCapacity != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑConsumedCapacity, Ꮡout.ᏑConsumedCapacity);
        outΔ6.ValueSlot = new map<QualifiedName, resource.Quantity>(len(inΔ6.ValueSlot));
        foreach (var (key, val) in inΔ6.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ6.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.SkipNodeOperations != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑSkipNodeOperations, Ꮡout.ᏑSkipNodeOperations);
        outΔ7.ValueSlot = new slice<SkipNodeOperation>(len(inΔ7.ValueSlot));
        copy(outΔ7.ValueSlot, inΔ7.ValueSlot);
    }
    return;
}

internal static ж<DeviceRequestAllocationResult> DeepCopy⁔(/*this*/ ж<DeviceRequestAllocationResult> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceRequestAllocationResult>();
    Ꮡin.DeepCopyInto(@out);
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

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceSubRequest> Ꮡin, ж<DeviceSubRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Selectors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelectors, Ꮡout.ᏑSelectors);
        outΔ1.ValueSlot = new slice<DeviceSelector>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Tolerations != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTolerations, Ꮡout.ᏑTolerations);
        outΔ2.ValueSlot = new slice<DeviceToleration>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Capacity != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ3.ValueSlot = @new<CapacityRequirements>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.DerivedAttributes != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑDerivedAttributes, Ꮡout.ᏑDerivedAttributes);
        outΔ4.ValueSlot = new slice<DeviceDerivedAttribute>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    return;
}

internal static ж<DeviceSubRequest> DeepCopy⁔(/*this*/ ж<DeviceSubRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceSubRequest>();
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
        outΔ1.ValueSlot = new slice<metav1.Condition>(len(inΔ1.ValueSlot), () => new());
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

internal static void DeepCopyInto⁔(/*this*/ ж<DeviceToleration> Ꮡin, ж<DeviceToleration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TolerationSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTolerationSeconds, Ꮡout.ᏑTolerationSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<DeviceToleration> DeepCopy⁔(/*this*/ ж<DeviceToleration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeviceToleration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExactDeviceRequest> Ꮡin, ж<ExactDeviceRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Selectors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelectors, Ꮡout.ᏑSelectors);
        outΔ1.ValueSlot = new slice<DeviceSelector>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.AdminAccess != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAdminAccess, Ꮡout.ᏑAdminAccess);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Tolerations != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTolerations, Ꮡout.ᏑTolerations);
        outΔ3.ValueSlot = new slice<DeviceToleration>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.Capacity != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ4.ValueSlot = @new<CapacityRequirements>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.DerivedAttributes != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑDerivedAttributes, Ꮡout.ᏑDerivedAttributes);
        outΔ5.ValueSlot = new slice<DeviceDerivedAttribute>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    return;
}

internal static ж<ExactDeviceRequest> DeepCopy⁔(/*this*/ ж<ExactDeviceRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExactDeviceRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkDeviceData> Ꮡin, ж<NetworkDeviceData> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.IPs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIPs, Ꮡout.ᏑIPs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<NetworkDeviceData> DeepCopy⁔(/*this*/ ж<NetworkDeviceData> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkDeviceData>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeAllocatableMapping> Ꮡin, ж<NodeAllocatableMapping> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CapacityKey != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCapacityKey, Ꮡout.ᏑCapacityKey);
        outΔ1.ValueSlot = @new<QualifiedName>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.CapacityMultiplier != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCapacityMultiplier, Ꮡout.ᏑCapacityMultiplier);
        ref var x = ref heap<resource.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    if (@in.DeviceMultiplier != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDeviceMultiplier, Ꮡout.ᏑDeviceMultiplier);
        ref var x = ref heap<resource.Quantity>((inΔ3.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ3.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<NodeAllocatableMapping> DeepCopy⁔(/*this*/ ж<NodeAllocatableMapping> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAllocatableMapping>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeAllocatableOverhead> Ꮡin, ж<NodeAllocatableOverhead> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PerPod != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPerPod, Ꮡout.ᏑPerPod);
        ref var x = ref heap<resource.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.PerContainer != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPerContainer, Ꮡout.ᏑPerContainer);
        ref var x = ref heap<resource.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<NodeAllocatableOverhead> DeepCopy⁔(/*this*/ ж<NodeAllocatableOverhead> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAllocatableOverhead>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeAllocatableResource> Ꮡin, ж<NodeAllocatableResource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Mapping != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMapping, Ꮡout.ᏑMapping);
        outΔ1.ValueSlot = @new<NodeAllocatableMapping>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Overhead != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑOverhead, Ꮡout.ᏑOverhead);
        outΔ2.ValueSlot = @new<NodeAllocatableOverhead>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<NodeAllocatableResource> DeepCopy⁔(/*this*/ ж<NodeAllocatableResource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAllocatableResource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<OpaqueDeviceConfiguration> Ꮡin, ж<OpaqueDeviceConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑParameters.DeepCopyInto(Ꮡout.ᏑParameters);
    return;
}

internal static ж<OpaqueDeviceConfiguration> DeepCopy⁔(/*this*/ ж<OpaqueDeviceConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<OpaqueDeviceConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceClaim> Ꮡin, ж<ResourceClaim> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<ResourceClaim> DeepCopy⁔(/*this*/ ж<ResourceClaim> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaim>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceClaim> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceClaimжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ResourceClaimConsumerReference @in, ж<ResourceClaimConsumerReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ResourceClaimConsumerReference> DeepCopy⁔(/*this*/ ж<ResourceClaimConsumerReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaimConsumerReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceClaimList> Ꮡin, ж<ResourceClaimList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ResourceClaim>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourceClaimList> DeepCopy⁔(/*this*/ ж<ResourceClaimList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaimList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceClaimList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceClaimListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceClaimSpec> Ꮡin, ж<ResourceClaimSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑDevices.DeepCopyInto(Ꮡout.ᏑDevices);
    return;
}

internal static ж<ResourceClaimSpec> DeepCopy⁔(/*this*/ ж<ResourceClaimSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaimSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceClaimStatus> Ꮡin, ж<ResourceClaimStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Allocation != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAllocation, Ꮡout.ᏑAllocation);
        outΔ1.ValueSlot = @new<AllocationResult>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.ReservedFor != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑReservedFor, Ꮡout.ᏑReservedFor);
        outΔ2.ValueSlot = new slice<ResourceClaimConsumerReference>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Devices != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDevices, Ꮡout.ᏑDevices);
        outΔ3.ValueSlot = new slice<AllocatedDeviceStatus>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourceClaimStatus> DeepCopy⁔(/*this*/ ж<ResourceClaimStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaimStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceClaimTemplate> Ꮡin, ж<ResourceClaimTemplate> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<ResourceClaimTemplate> DeepCopy⁔(/*this*/ ж<ResourceClaimTemplate> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaimTemplate>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceClaimTemplate> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceClaimTemplateжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceClaimTemplateList> Ꮡin, ж<ResourceClaimTemplateList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ResourceClaimTemplate>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourceClaimTemplateList> DeepCopy⁔(/*this*/ ж<ResourceClaimTemplateList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaimTemplateList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceClaimTemplateList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceClaimTemplateListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceClaimTemplateSpec> Ꮡin, ж<ResourceClaimTemplateSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<ResourceClaimTemplateSpec> DeepCopy⁔(/*this*/ ж<ResourceClaimTemplateSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaimTemplateSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ResourcePool @in, ж<ResourcePool> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ResourcePool> DeepCopy⁔(/*this*/ ж<ResourcePool> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourcePool>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceSlice> Ꮡin, ж<ResourceSlice> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<ResourceSlice> DeepCopy⁔(/*this*/ ж<ResourceSlice> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceSlice>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceSlice> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceSliceжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceSliceList> Ꮡin, ж<ResourceSliceList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ResourceSlice>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourceSliceList> DeepCopy⁔(/*this*/ ж<ResourceSliceList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceSliceList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceSliceList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceSliceListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceSliceSpec> Ꮡin, ж<ResourceSliceSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Pool = @in.Pool;
    if (@in.NodeName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNodeName, Ꮡout.ᏑNodeName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.NodeSelector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNodeSelector, Ꮡout.ᏑNodeSelector);
        outΔ2.ValueSlot = @new<corev1.NodeSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.AllNodes != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑAllNodes, Ꮡout.ᏑAllNodes);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.Devices != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑDevices, Ꮡout.ᏑDevices);
        outΔ4.ValueSlot = new slice<Device>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.PerDeviceNodeSelection != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑPerDeviceNodeSelection, Ꮡout.ᏑPerDeviceNodeSelection);
        outΔ5.ValueSlot = @new<bool>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.SharedCounters != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑSharedCounters, Ꮡout.ᏑSharedCounters);
        outΔ6.ValueSlot = new slice<CounterSet>(len(inΔ6.ValueSlot));
        foreach (var i in range(len(inΔ6.ValueSlot))) {
            Ꮡ((inΔ6.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ6.ValueSlot), i));
        }
    }
    if (@in.PartitionTypeAttribute != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑPartitionTypeAttribute, Ꮡout.ᏑPartitionTypeAttribute);
        outΔ7.ValueSlot = @new<FullyQualifiedName>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.SkipNodeOperations != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑSkipNodeOperations, Ꮡout.ᏑSkipNodeOperations);
        outΔ8.ValueSlot = new slice<SkipNodeOperation>(len(inΔ8.ValueSlot));
        copy(outΔ8.ValueSlot, inΔ8.ValueSlot);
    }
    return;
}

internal static ж<ResourceSliceSpec> DeepCopy⁔(/*this*/ ж<ResourceSliceSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceSliceSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
