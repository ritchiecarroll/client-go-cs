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

using context = context_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using equality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using @safe = global::go.k8s.io.apimachinery.pkg.api.safe_package;
using validate = global::go.k8s.io.apimachinery.pkg.api.validate_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using validation = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.validation_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.apimachinery.third_party.forked.golang;

partial class v1_package {

public static field.ErrorList /*errs*/ Validate_AllocatedDeviceStatus(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<AllocatedDeviceStatus> Ꮡobj, ж<AllocatedDeviceStatus> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_AllocatedDeviceStatus.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.UUID(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_AllocatedDeviceStatus.func2")] ж<@string> (ж<AllocatedDeviceStatus> oldObjΔ2) => oldObjΔ2.ShareID);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("shareID"), obj.ShareID, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_AllocatedDeviceStatus.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<metav1.Condition> objΔ2, slice<metav1.Condition> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_AllocatedDeviceStatus.func3.1")] (ж<metav1.Condition> a, ж<metav1.Condition> b) => a.Type == b.Type).MarkAlpha(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            {
                var e = validate.EachValSliceVal<metav1.Condition>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_AllocatedDeviceStatus.func3.2")] (ж<metav1.Condition> a, ж<metav1.Condition> b) => a.Type == b.Type, new validate.MatchFunc<ж<metav1.Condition>>(validate.SemanticDeepEqual<ж<metav1.Condition>>), new validate.ValidateFunc<ж<metav1.Condition>>(validation.Validate_Condition)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_AllocatedDeviceStatus.func4")] slice<metav1.Condition> (ж<AllocatedDeviceStatus> oldObjΔ4) => oldObjΔ4.Conditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("conditions"), obj.Conditions, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_AllocatedDeviceStatus.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<NetworkDeviceData> objΔ3, ж<NetworkDeviceData> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_NetworkDeviceData(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_AllocatedDeviceStatus.func6")] ж<NetworkDeviceData> (ж<AllocatedDeviceStatus> oldObjΔ6) => oldObjΔ6.NetworkData);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("networkData"), obj.NetworkData, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<AllocationConfigSource> symbolsForAllocationConfigSource;
internal static void initᴛsymbolsForAllocationConfigSource() { symbolsForAllocationConfigSource = sets.New<AllocationConfigSource>(AllocationConfigSourceClaim, AllocationConfigSourceClass); }

public static field.ErrorList /*errs*/ Validate_AllocationConfigSource(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<AllocationConfigSource> obj, ж<AllocationConfigSource> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForAllocationConfigSource, default).MarkBeta(); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_AllocationResult(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<AllocationResult> obj, ж<AllocationResult> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_AllocationResult.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<DeviceAllocationResult> objΔ1, ж<DeviceAllocationResult> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_DeviceAllocationResult(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_AllocationResult.func2")] ж<DeviceAllocationResult> (ж<AllocationResult> oldObjΔ2) => oldObjΔ2.ᏑDevices);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("devices"), obj.ᏑDevices, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_CounterSet(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CounterSet> Ꮡobj, ж<CounterSet> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_CounterSet.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ShortName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CounterSet.func2")] ж<@string> (ж<CounterSet> oldObjΔ2) => oldObjΔ2.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), Ꮡobj.ᏑName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_CounterSet.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, map<@string, Counter> objΔ2, map<@string, Counter> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredMap(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.EachMapKey<@string, Counter>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, new validate.ValidateFunc<ж<@string>>(validate.ShortName<@string>)).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CounterSet.func4")] map<@string, Counter> (ж<CounterSet> oldObjΔ4) => oldObjΔ4.Counters);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("counters"), obj.Counters, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_Device(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<Device> Ꮡobj, ж<Device> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_Device.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, map<QualifiedName, DeviceAttribute> objΔ1, map<QualifiedName, DeviceAttribute> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalMap(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.EachMapVal<QualifiedName, DeviceAttribute>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, new validate.MatchFunc<ж<DeviceAttribute>>(validate.SemanticDeepEqual<ж<DeviceAttribute>>), new validate.ValidateFunc<ж<DeviceAttribute>>(Validate_DeviceAttribute)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Device.func2")] map<QualifiedName, DeviceAttribute> (ж<Device> oldObjΔ2) => oldObjΔ2.Attributes);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("attributes"), obj.Attributes, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_Device.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<DeviceCounterConsumption> objΔ2, slice<DeviceCounterConsumption> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 2).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_Device.func3.1")] (ж<DeviceCounterConsumption> a, ж<DeviceCounterConsumption> b) => a.CounterSet == b.CounterSet).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            {
                var e = validate.EachValSliceVal<DeviceCounterConsumption>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_Device.func3.2")] (ж<DeviceCounterConsumption> a, ж<DeviceCounterConsumption> b) => a.CounterSet == b.CounterSet, new validate.MatchFunc<ж<DeviceCounterConsumption>>(validate.SemanticDeepEqual<ж<DeviceCounterConsumption>>), new validate.ValidateFunc<ж<DeviceCounterConsumption>>(Validate_DeviceCounterConsumption)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Device.func4")] slice<DeviceCounterConsumption> (ж<Device> oldObjΔ4) => oldObjΔ4.ConsumesCounters);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("consumesCounters"), obj.ConsumesCounters, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_Device.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, slice<DeviceTaint> objΔ3, slice<DeviceTaint> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3, oldObjΔ5)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.EachValSliceVal<DeviceTaint>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, default, default, new validate.ValidateFunc<ж<DeviceTaint>>(Validate_DeviceTaint)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Device.func6")] slice<DeviceTaint> (ж<Device> oldObjΔ6) => oldObjΔ6.Taints);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("taints"), obj.Taints, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_Device.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, slice<@string> objΔ4, slice<@string> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4, oldObjΔ7)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, 4).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Device.func8")] slice<@string> (ж<Device> oldObjΔ8) => oldObjΔ8.BindingConditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("bindingConditions"), obj.BindingConditions, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_Device.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, slice<@string> objΔ5, slice<@string> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ5, oldObjΔ9)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9, 4).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Device.func10")] slice<@string> (ж<Device> oldObjΔ10) => oldObjΔ10.BindingFailureConditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("bindingFailureConditions"), obj.BindingFailureConditions, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_Device.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, map<corev1.ResourceName, NodeAllocatableResource> objΔ6, map<corev1.ResourceName, NodeAllocatableResource> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ6, oldObjΔ11)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalMap(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            {
                var e = validate.EachMapVal<corev1.ResourceName, NodeAllocatableResource>(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11, new validate.MatchFunc<ж<NodeAllocatableResource>>(validate.SemanticDeepEqual<ж<NodeAllocatableResource>>), new validate.ValidateFunc<ж<NodeAllocatableResource>>(Validate_NodeAllocatableResource)); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                }
            }
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Device.func12")] map<corev1.ResourceName, NodeAllocatableResource> (ж<Device> oldObjΔ12) => oldObjΔ12.NodeAllocatableResources);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("nodeAllocatableResources"), obj.NodeAllocatableResources, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceAllocationConfiguration(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceAllocationConfiguration> Ꮡobj, ж<DeviceAllocationConfiguration> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceAllocationConfiguration.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<AllocationConfigSource> objΔ1, ж<AllocationConfigSource> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_AllocationConfigSource(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAllocationConfiguration.func2")] ж<AllocationConfigSource> (ж<DeviceAllocationConfiguration> oldObjΔ2) => oldObjΔ2.ᏑSource);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("source"), Ꮡobj.ᏑSource, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceAllocationConfiguration.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<@string> objΔ2, slice<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique<@string>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, new validate.MatchFunc<ж<@string>>(validate.DirectEqual<@string>)).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAllocationConfiguration.func4")] slice<@string> (ж<DeviceAllocationConfiguration> oldObjΔ4) => oldObjΔ4.Requests);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("requests"), obj.Requests, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceAllocationConfiguration.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<DeviceConfiguration> objΔ3, ж<DeviceConfiguration> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_DeviceConfiguration(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAllocationConfiguration.func6")] ж<DeviceConfiguration> (ж<DeviceAllocationConfiguration> oldObjΔ6) => oldObjΔ6.ᏑDeviceConfiguration);
        errs = appendꓸꓸꓸ(errs, fn(@safe.Value(fldPath, [GoFunc("Validate_DeviceAllocationConfiguration.func7")] ж<field.Path> () => fldPath.Child("DeviceConfiguration")), Ꮡobj.ᏑDeviceConfiguration, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<DeviceAllocationMode> symbolsForDeviceAllocationMode;
internal static void initᴛsymbolsForDeviceAllocationMode() { symbolsForDeviceAllocationMode = sets.New<DeviceAllocationMode>(DeviceAllocationModeAll, DeviceAllocationModeExactCount); }

public static field.ErrorList /*errs*/ Validate_DeviceAllocationMode(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceAllocationMode> obj, ж<DeviceAllocationMode> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForDeviceAllocationMode, default).MarkBeta(); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceAllocationResult(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceAllocationResult> Ꮡobj, ж<DeviceAllocationResult> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceAllocationResult.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<DeviceRequestAllocationResult> objΔ1, slice<DeviceRequestAllocationResult> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.EachValSliceVal<DeviceRequestAllocationResult>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, default, default, new validate.ValidateFunc<ж<DeviceRequestAllocationResult>>(Validate_DeviceRequestAllocationResult)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAllocationResult.func2")] slice<DeviceRequestAllocationResult> (ж<DeviceAllocationResult> oldObjΔ2) => oldObjΔ2.Results);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("results"), obj.Results, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceAllocationResult.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<DeviceAllocationConfiguration> objΔ2, slice<DeviceAllocationConfiguration> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 64).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.EachValSliceVal<DeviceAllocationConfiguration>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, default, default, new validate.ValidateFunc<ж<DeviceAllocationConfiguration>>(Validate_DeviceAllocationConfiguration)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAllocationResult.func4")] slice<DeviceAllocationConfiguration> (ж<DeviceAllocationResult> oldObjΔ4) => oldObjΔ4.Config);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("config"), obj.Config, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_resource_v1_DeviceAttribute_;
internal static void initᴛunionMembershipFor_k8s_io_api_resource_v1_DeviceAttribute_() { unionMembershipFor_k8s_io_api_resource_v1_DeviceAttribute_ = validate.NewUnionMembership(validate.NewUnionMember("int"), validate.NewUnionMember("bool"), validate.NewUnionMember("string"), validate.NewUnionMember("version"), validate.NewUnionMember("ints"), validate.NewUnionMember("bools"), validate.NewUnionMember("strings"), validate.NewUnionMember("versions")); }

public static field.ErrorList /*errs*/ Validate_DeviceAttribute(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceAttribute> Ꮡobj, ж<DeviceAttribute> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_resource_v1_DeviceAttribute_,
            [GoFunc("Validate_DeviceAttribute.func1")] (ж<DeviceAttribute> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.IntValue != nil;
            },
            [GoFunc("Validate_DeviceAttribute.func2")] (ж<DeviceAttribute> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.BoolValue != nil;
            },
            [GoFunc("Validate_DeviceAttribute.func3")] (ж<DeviceAttribute> objΔ3) => {
                if (objΔ3 == nil) {
                    return false;
                }
                return objΔ3.StringValue != nil;
            },
            [GoFunc("Validate_DeviceAttribute.func4")] (ж<DeviceAttribute> objΔ4) => {
                if (objΔ4 == nil) {
                    return false;
                }
                return objΔ4.VersionValue != nil;
            },
            [GoFunc("Validate_DeviceAttribute.func5")] (ж<DeviceAttribute> objΔ5) => {
                if (objΔ5 == nil) {
                    return false;
                }
                return len(objΔ5.IntValues) != 0;
            },
            [GoFunc("Validate_DeviceAttribute.func6")] (ж<DeviceAttribute> objΔ6) => {
                if (objΔ6 == nil) {
                    return false;
                }
                return len(objΔ6.BoolValues) != 0;
            },
            [GoFunc("Validate_DeviceAttribute.func7")] (ж<DeviceAttribute> objΔ7) => {
                if (objΔ7 == nil) {
                    return false;
                }
                return len(objΔ7.StringValues) != 0;
            },
            [GoFunc("Validate_DeviceAttribute.func8")] (ж<DeviceAttribute> objΔ8) => {
                if (objΔ8 == nil) {
                    return false;
                }
                return len(objΔ8.VersionValues) != 0;
            }).MarkBeta(); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceAttribute.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<int64> objΔ9, ж<int64> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ9 == oldObjΔ1 || (objΔ9 != nil && oldObjΔ1 != nil && objΔ9.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ9, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func10")] ж<int64> (ж<DeviceAttribute> oldObjΔ2) => oldObjΔ2.IntValue);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("int"), obj.IntValue, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceAttribute.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<bool> objΔ10, ж<bool> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ10 == oldObjΔ3 || (objΔ10 != nil && oldObjΔ3 != nil && objΔ10.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ10, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func12")] ж<bool> (ж<DeviceAttribute> oldObjΔ4) => oldObjΔ4.BoolValue);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("bool"), obj.BoolValue, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceAttribute.func13")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<@string> objΔ11, ж<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ11 == oldObjΔ5 || (objΔ11 != nil && oldObjΔ5 != nil && objΔ11.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ11, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func14")] ж<@string> (ж<DeviceAttribute> oldObjΔ6) => oldObjΔ6.StringValue);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("string"), obj.StringValue, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_DeviceAttribute.func15")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, ж<@string> objΔ12, ж<@string> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (objΔ12 == oldObjΔ7 || (objΔ12 != nil && oldObjΔ7 != nil && objΔ12.Value == oldObjΔ7.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ4, fldPathΔ4, objΔ12, oldObjΔ7).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func16")] ж<@string> (ж<DeviceAttribute> oldObjΔ8) => oldObjΔ8.VersionValue);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("version"), obj.VersionValue, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_DeviceAttribute.func17")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, slice<int64> objΔ13, slice<int64> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ13, oldObjΔ9)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalSlice(ctx, opʗ5, fldPathΔ5, objΔ13, oldObjΔ9).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func18")] slice<int64> (ж<DeviceAttribute> oldObjΔ10) => oldObjΔ10.IntValues);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("ints"), obj.IntValues, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_DeviceAttribute.func19")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, slice<bool> objΔ14, slice<bool> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ14, oldObjΔ11)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalSlice(ctx, opʗ6, fldPathΔ6, objΔ14, oldObjΔ11).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func20")] slice<bool> (ж<DeviceAttribute> oldObjΔ12) => oldObjΔ12.BoolValues);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("bools"), obj.BoolValues, oldVal, oldObj != nil));
    }

    {
        var opʗ7 = op;
        [GoFunc("Validate_DeviceAttribute.func21")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ7, slice<@string> objΔ15, slice<@string> oldObjΔ13, bool oldValueCorrelated) {
            field.ErrorList errsΔ7 = default;
            if (oldValueCorrelated && opʗ7.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ15, oldObjΔ13)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ7, fldPathΔ7, objΔ15, oldObjΔ13).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ7;
            }
            {
                var e = validate.EachValSliceVal(ctx, opʗ7, fldPathΔ7, objΔ15, oldObjΔ13, default, default,
                    [GoFunc("Validate_DeviceAttribute.func21.1")] (context.Context ctxΔ1, operation.Operation opΔ1, ж<field.Path> fldPathΔ8, ж<@string> objΔ16, ж<@string> oldObjΔ14) => validate.MaxBytes(ctxΔ1, opΔ1, fldPathΔ8, objΔ16, oldObjΔ14, 64)).MarkAlpha(); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                }
            }
            return errsΔ7;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func22")] slice<@string> (ж<DeviceAttribute> oldObjΔ15) => oldObjΔ15.StringValues);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("strings"), obj.StringValues, oldVal, oldObj != nil));
    }

    {
        var opʗ8 = op;
        [GoFunc("Validate_DeviceAttribute.func23")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ9, slice<@string> objΔ17, slice<@string> oldObjΔ16, bool oldValueCorrelated) {
            field.ErrorList errsΔ8 = default;
            if (oldValueCorrelated && opʗ8.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ17, oldObjΔ16)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalSlice(ctx, opʗ8, fldPathΔ9, objΔ17, oldObjΔ16).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ8;
            }
            return errsΔ8;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceAttribute.func24")] slice<@string> (ж<DeviceAttribute> oldObjΔ17) => oldObjΔ17.VersionValues);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("versions"), obj.VersionValues, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceClaim(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceClaim> Ꮡobj, ж<DeviceClaim> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceClaim.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<DeviceRequest> objΔ1, slice<DeviceRequest> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1,
                    [GoFunc("Validate_DeviceClaim.func1.1")] (ж<DeviceRequest> a, ж<DeviceRequest> b) => a.Name == b.Name).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            {
                var e = validate.EachValSliceVal<DeviceRequest>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1,
                    [GoFunc("Validate_DeviceClaim.func1.2")] (ж<DeviceRequest> a, ж<DeviceRequest> b) => a.Name == b.Name, new validate.MatchFunc<ж<DeviceRequest>>(validate.SemanticDeepEqual<ж<DeviceRequest>>), new validate.ValidateFunc<ж<DeviceRequest>>(Validate_DeviceRequest)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClaim.func2")] slice<DeviceRequest> (ж<DeviceClaim> oldObjΔ2) => oldObjΔ2.Requests);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("requests"), obj.Requests, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceClaim.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<DeviceConstraint> objΔ2, slice<DeviceConstraint> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.EachValSliceVal<DeviceConstraint>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, default, default, new validate.ValidateFunc<ж<DeviceConstraint>>(Validate_DeviceConstraint)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClaim.func4")] slice<DeviceConstraint> (ж<DeviceClaim> oldObjΔ4) => oldObjΔ4.Constraints);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("constraints"), obj.Constraints, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceClaim.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, slice<DeviceClaimConfiguration> objΔ3, slice<DeviceClaimConfiguration> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3, oldObjΔ5)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.EachValSliceVal<DeviceClaimConfiguration>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, default, default, new validate.ValidateFunc<ж<DeviceClaimConfiguration>>(Validate_DeviceClaimConfiguration)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClaim.func6")] slice<DeviceClaimConfiguration> (ж<DeviceClaim> oldObjΔ6) => oldObjΔ6.Config);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("config"), obj.Config, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceClaimConfiguration(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceClaimConfiguration> Ꮡobj, ж<DeviceClaimConfiguration> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceClaimConfiguration.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<@string> objΔ1, slice<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ValSliceUnique<@string>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, new validate.MatchFunc<ж<@string>>(validate.DirectEqual<@string>)).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClaimConfiguration.func2")] slice<@string> (ж<DeviceClaimConfiguration> oldObjΔ2) => oldObjΔ2.Requests);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("requests"), obj.Requests, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceClaimConfiguration.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<DeviceConfiguration> objΔ2, ж<DeviceConfiguration> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_DeviceConfiguration(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClaimConfiguration.func4")] ж<DeviceConfiguration> (ж<DeviceClaimConfiguration> oldObjΔ4) => oldObjΔ4.ᏑDeviceConfiguration);
        errs = appendꓸꓸꓸ(errs, fn(@safe.Value(fldPath, [GoFunc("Validate_DeviceClaimConfiguration.func5")] ж<field.Path> () => fldPath.Child("DeviceConfiguration")), Ꮡobj.ᏑDeviceConfiguration, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceClassConfiguration(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceClassConfiguration> obj, ж<DeviceClassConfiguration> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceClassConfiguration.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<DeviceConfiguration> objΔ1, ж<DeviceConfiguration> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_DeviceConfiguration(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClassConfiguration.func2")] ж<DeviceConfiguration> (ж<DeviceClassConfiguration> oldObjΔ2) => oldObjΔ2.ᏑDeviceConfiguration);
        errs = appendꓸꓸꓸ(errs, fn(@safe.Value(fldPath, [GoFunc("Validate_DeviceClassConfiguration.func3")] ж<field.Path> () => fldPath.Child("DeviceConfiguration")), obj.ᏑDeviceConfiguration, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceClassSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceClassSpec> Ꮡobj, ж<DeviceClassSpec> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceClassSpec.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<DeviceSelector> objΔ1, slice<DeviceSelector> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClassSpec.func2")] slice<DeviceSelector> (ж<DeviceClassSpec> oldObjΔ2) => oldObjΔ2.Selectors);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("selectors"), obj.Selectors, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceClassSpec.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<DeviceClassConfiguration> objΔ2, slice<DeviceClassConfiguration> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.EachValSliceVal<DeviceClassConfiguration>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, default, default, new validate.ValidateFunc<ж<DeviceClassConfiguration>>(Validate_DeviceClassConfiguration)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClassSpec.func4")] slice<DeviceClassConfiguration> (ж<DeviceClassSpec> oldObjΔ4) => oldObjΔ4.Config);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("config"), obj.Config, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceClassSpec.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<@string> objΔ3, ж<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.ExtendedResourceName(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceClassSpec.func6")] ж<@string> (ж<DeviceClassSpec> oldObjΔ6) => oldObjΔ6.ExtendedResourceName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("extendedResourceName"), obj.ExtendedResourceName, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceConfiguration(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceConfiguration> Ꮡobj, ж<DeviceConfiguration> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceConfiguration.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<OpaqueDeviceConfiguration> objΔ1, ж<OpaqueDeviceConfiguration> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_OpaqueDeviceConfiguration(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceConfiguration.func2")] ж<OpaqueDeviceConfiguration> (ж<DeviceConfiguration> oldObjΔ2) => oldObjΔ2.Opaque);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("opaque"), obj.Opaque, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceConstraint(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceConstraint> Ꮡobj, ж<DeviceConstraint> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceConstraint.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<@string> objΔ1, slice<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ValSliceUnique<@string>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, new validate.MatchFunc<ж<@string>>(validate.DirectEqual<@string>)).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceConstraint.func2")] slice<@string> (ж<DeviceConstraint> oldObjΔ2) => oldObjΔ2.Requests);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("requests"), obj.Requests, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceConstraint.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<FullyQualifiedName> objΔ2, ж<FullyQualifiedName> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ResourceFullyQualifiedName(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceConstraint.func4")] ж<FullyQualifiedName> (ж<DeviceConstraint> oldObjΔ4) => oldObjΔ4.MatchAttribute);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("matchAttribute"), obj.MatchAttribute, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceConstraint.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<FullyQualifiedName> objΔ3, ж<FullyQualifiedName> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.ResourceFullyQualifiedName(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceConstraint.func6")] ж<FullyQualifiedName> (ж<DeviceConstraint> oldObjΔ6) => oldObjΔ6.DistinctAttribute);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("distinctAttribute"), obj.DistinctAttribute, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceCounterConsumption(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceCounterConsumption> Ꮡobj, ж<DeviceCounterConsumption> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceCounterConsumption.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ShortName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceCounterConsumption.func2")] ж<@string> (ж<DeviceCounterConsumption> oldObjΔ2) => oldObjΔ2.ᏑCounterSet);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("counterSet"), Ꮡobj.ᏑCounterSet, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceCounterConsumption.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, map<@string, Counter> objΔ2, map<@string, Counter> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredMap(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.EachMapKey<@string, Counter>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, new validate.ValidateFunc<ж<@string>>(validate.ShortName<@string>)).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceCounterConsumption.func4")] map<@string, Counter> (ж<DeviceCounterConsumption> oldObjΔ4) => oldObjΔ4.Counters);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("counters"), obj.Counters, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceCounterConsumption.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, slice<@string> objΔ3, slice<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3, oldObjΔ5)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, 2).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.EachValSliceVal<@string>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, new validate.MatchFunc<ж<@string>>(validate.DirectEqual<@string>), default, new validate.ValidateFunc<ж<@string>>(validate.ShortName<@string>)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            {
                var e = validate.ValSliceUnique<@string>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, new validate.MatchFunc<ж<@string>>(validate.DirectEqual<@string>)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceCounterConsumption.func6")] slice<@string> (ж<DeviceCounterConsumption> oldObjΔ6) => oldObjΔ6.CompatibilityGroups);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("compatibilityGroups"), obj.CompatibilityGroups, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceDerivedAttribute(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceDerivedAttribute> obj, ж<DeviceDerivedAttribute> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceDerivedAttribute.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<FullyQualifiedName> objΔ1, ж<FullyQualifiedName> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ResourceFullyQualifiedName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceDerivedAttribute.func2")] ж<FullyQualifiedName> (ж<DeviceDerivedAttribute> oldObjΔ2) => oldObjΔ2.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), obj.ᏑName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceDerivedAttribute.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<@string> objΔ2, ж<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceDerivedAttribute.func4")] ж<@string> (ж<DeviceDerivedAttribute> oldObjΔ4) => oldObjΔ4.ᏑExpression);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("expression"), obj.ᏑExpression, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceRequest(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceRequest> Ꮡobj, ж<DeviceRequest> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceRequest.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<ExactDeviceRequest> objΔ1, ж<ExactDeviceRequest> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_ExactDeviceRequest(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequest.func2")] ж<ExactDeviceRequest> (ж<DeviceRequest> oldObjΔ2) => oldObjΔ2.Exactly);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("exactly"), obj.Exactly, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceRequest.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<DeviceSubRequest> objΔ2, slice<DeviceSubRequest> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 8).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_DeviceRequest.func3.1")] (ж<DeviceSubRequest> a, ж<DeviceSubRequest> b) => a.Name == b.Name).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            {
                var e = validate.EachValSliceVal<DeviceSubRequest>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_DeviceRequest.func3.2")] (ж<DeviceSubRequest> a, ж<DeviceSubRequest> b) => a.Name == b.Name, new validate.MatchFunc<ж<DeviceSubRequest>>(validate.SemanticDeepEqual<ж<DeviceSubRequest>>), new validate.ValidateFunc<ж<DeviceSubRequest>>(Validate_DeviceSubRequest)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequest.func4")] slice<DeviceSubRequest> (ж<DeviceRequest> oldObjΔ4) => oldObjΔ4.FirstAvailable);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("firstAvailable"), obj.FirstAvailable, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceRequestAllocationResult(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceRequestAllocationResult> Ꮡobj, ж<DeviceRequestAllocationResult> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceRequestAllocationResult.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LongNameCaseless(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            {
                var e = validate.MaxLength(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 63).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequestAllocationResult.func2")] ж<@string> (ж<DeviceRequestAllocationResult> oldObjΔ2) => oldObjΔ2.ᏑDriver);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("driver"), Ꮡobj.ᏑDriver, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceRequestAllocationResult.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<@string> objΔ2, ж<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ResourcePoolName(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequestAllocationResult.func4")] ж<@string> (ж<DeviceRequestAllocationResult> oldObjΔ4) => oldObjΔ4.ᏑPool);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("pool"), Ꮡobj.ᏑPool, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceRequestAllocationResult.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, slice<DeviceToleration> objΔ3, slice<DeviceToleration> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3, oldObjΔ5)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.EachValSliceVal<DeviceToleration>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, default, default, new validate.ValidateFunc<ж<DeviceToleration>>(Validate_DeviceToleration)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequestAllocationResult.func6")] slice<DeviceToleration> (ж<DeviceRequestAllocationResult> oldObjΔ6) => oldObjΔ6.Tolerations);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("tolerations"), obj.Tolerations, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_DeviceRequestAllocationResult.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, slice<@string> objΔ4, slice<@string> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4, oldObjΔ7)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, 4).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequestAllocationResult.func8")] slice<@string> (ж<DeviceRequestAllocationResult> oldObjΔ8) => oldObjΔ8.BindingConditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("bindingConditions"), obj.BindingConditions, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_DeviceRequestAllocationResult.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, slice<@string> objΔ5, slice<@string> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ5, oldObjΔ9)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9, 4).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequestAllocationResult.func10")] slice<@string> (ж<DeviceRequestAllocationResult> oldObjΔ10) => oldObjΔ10.BindingFailureConditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("bindingFailureConditions"), obj.BindingFailureConditions, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_DeviceRequestAllocationResult.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, ж<types.UID> objΔ6, ж<types.UID> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (objΔ6 == oldObjΔ11 || (objΔ6 != nil && oldObjΔ11 != nil && objΔ6.Value == oldObjΔ11.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            {
                var e = validate.UUID(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkBeta(); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                }
            }
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequestAllocationResult.func12")] ж<types.UID> (ж<DeviceRequestAllocationResult> oldObjΔ12) => oldObjΔ12.ShareID);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("shareID"), obj.ShareID, oldVal, oldObj != nil));
    }

    {
        var opʗ7 = op;
        [GoFunc("Validate_DeviceRequestAllocationResult.func13")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ7, slice<SkipNodeOperation> objΔ7, slice<SkipNodeOperation> oldObjΔ13, bool oldValueCorrelated) {
            field.ErrorList errsΔ7 = default;
            if (oldValueCorrelated && opʗ7.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ7, oldObjΔ13)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ7;
            }
            {
                var e = validate.ValSliceUnique<SkipNodeOperation>(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, new validate.MatchFunc<ж<SkipNodeOperation>>(validate.DirectEqual<SkipNodeOperation>)); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                }
            }
            {
                var e = validate.EachValSliceVal<SkipNodeOperation>(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, new validate.MatchFunc<ж<SkipNodeOperation>>(validate.DirectEqual<SkipNodeOperation>), default, new validate.ValidateFunc<ж<SkipNodeOperation>>(Validate_SkipNodeOperation)); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                }
            }
            return errsΔ7;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceRequestAllocationResult.func14")] slice<SkipNodeOperation> (ж<DeviceRequestAllocationResult> oldObjΔ14) => oldObjΔ14.SkipNodeOperations);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("skipNodeOperations"), obj.SkipNodeOperations, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceSubRequest(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceSubRequest> Ꮡobj, ж<DeviceSubRequest> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceSubRequest.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LongName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceSubRequest.func2")] ж<@string> (ж<DeviceSubRequest> oldObjΔ2) => oldObjΔ2.ᏑDeviceClassName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("deviceClassName"), Ꮡobj.ᏑDeviceClassName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceSubRequest.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<DeviceSelector> objΔ2, slice<DeviceSelector> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceSubRequest.func4")] slice<DeviceSelector> (ж<DeviceSubRequest> oldObjΔ4) => oldObjΔ4.Selectors);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("selectors"), obj.Selectors, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceSubRequest.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<DeviceAllocationMode> objΔ3, ж<DeviceAllocationMode> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalValue(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_DeviceAllocationMode(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceSubRequest.func6")] ж<DeviceAllocationMode> (ж<DeviceSubRequest> oldObjΔ6) => oldObjΔ6.ᏑAllocationMode);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("allocationMode"), Ꮡobj.ᏑAllocationMode, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_DeviceSubRequest.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, slice<DeviceToleration> objΔ4, slice<DeviceToleration> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4, oldObjΔ7)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            {
                var e = validate.EachValSliceVal<DeviceToleration>(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, default, default, new validate.ValidateFunc<ж<DeviceToleration>>(Validate_DeviceToleration)); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                }
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceSubRequest.func8")] slice<DeviceToleration> (ж<DeviceSubRequest> oldObjΔ8) => oldObjΔ8.Tolerations);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("tolerations"), obj.Tolerations, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_DeviceSubRequest.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, slice<DeviceDerivedAttribute> objΔ5, slice<DeviceDerivedAttribute> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ5, oldObjΔ9)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9, 32).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            {
                var e = validate.EachValSliceVal<DeviceDerivedAttribute>(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9, default, default, new validate.ValidateFunc<ж<DeviceDerivedAttribute>>(Validate_DeviceDerivedAttribute)); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                }
            }
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceSubRequest.func10")] slice<DeviceDerivedAttribute> (ж<DeviceSubRequest> oldObjΔ10) => oldObjΔ10.DerivedAttributes);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("derivedAttributes"), obj.DerivedAttributes, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceTaint(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceTaint> obj, ж<DeviceTaint> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceTaint.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<DeviceTaintEffect> objΔ1, ж<DeviceTaintEffect> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_DeviceTaintEffect(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceTaint.func2")] ж<DeviceTaintEffect> (ж<DeviceTaint> oldObjΔ2) => oldObjΔ2.ᏑEffect);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("effect"), obj.ᏑEffect, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<DeviceTaintEffect> symbolsForDeviceTaintEffect;
internal static void initᴛsymbolsForDeviceTaintEffect() { symbolsForDeviceTaintEffect = sets.New<DeviceTaintEffect>(DeviceTaintEffectNoExecute, DeviceTaintEffectNoSchedule, DeviceTaintEffectNone); }

public static field.ErrorList /*errs*/ Validate_DeviceTaintEffect(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceTaintEffect> obj, ж<DeviceTaintEffect> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForDeviceTaintEffect, default).MarkBeta(); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceTaintRuleSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceTaintRuleSpec> obj, ж<DeviceTaintRuleSpec> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceTaintRuleSpec.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<DeviceTaint> objΔ1, ж<DeviceTaint> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_DeviceTaint(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceTaintRuleSpec.func2")] ж<DeviceTaint> (ж<DeviceTaintRuleSpec> oldObjΔ2) => oldObjΔ2.ᏑTaint);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("taint"), obj.ᏑTaint, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceTaintRuleStatus(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceTaintRuleStatus> Ꮡobj, ж<DeviceTaintRuleStatus> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceTaintRuleStatus.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<metav1.Condition> objΔ1, slice<metav1.Condition> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1,
                    [GoFunc("Validate_DeviceTaintRuleStatus.func1.1")] (ж<metav1.Condition> a, ж<metav1.Condition> b) => a.Type == b.Type).MarkAlpha(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            {
                var e = validate.EachValSliceVal<metav1.Condition>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1,
                    [GoFunc("Validate_DeviceTaintRuleStatus.func1.2")] (ж<metav1.Condition> a, ж<metav1.Condition> b) => a.Type == b.Type, new validate.MatchFunc<ж<metav1.Condition>>(validate.SemanticDeepEqual<ж<metav1.Condition>>), new validate.ValidateFunc<ж<metav1.Condition>>(validation.Validate_Condition)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceTaintRuleStatus.func2")] slice<metav1.Condition> (ж<DeviceTaintRuleStatus> oldObjΔ2) => oldObjΔ2.Conditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("conditions"), obj.Conditions, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_DeviceToleration(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceToleration> obj, ж<DeviceToleration> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_DeviceToleration.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LabelKey(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceToleration.func2")] ж<@string> (ж<DeviceToleration> oldObjΔ2) => oldObjΔ2.ᏑKey);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("key"), obj.ᏑKey, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DeviceToleration.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<DeviceTolerationOperator> objΔ2, ж<DeviceTolerationOperator> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_DeviceTolerationOperator(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceToleration.func4")] ж<DeviceTolerationOperator> (ж<DeviceToleration> oldObjΔ4) => oldObjΔ4.ᏑOperator);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("operator"), obj.ᏑOperator, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_DeviceToleration.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<DeviceTaintEffect> objΔ3, ж<DeviceTaintEffect> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalValue(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_DeviceTaintEffect(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DeviceToleration.func6")] ж<DeviceTaintEffect> (ж<DeviceToleration> oldObjΔ6) => oldObjΔ6.ᏑEffect);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("effect"), obj.ᏑEffect, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<DeviceTolerationOperator> symbolsForDeviceTolerationOperator;
internal static void initᴛsymbolsForDeviceTolerationOperator() { symbolsForDeviceTolerationOperator = sets.New<DeviceTolerationOperator>(DeviceTolerationOpEqual, DeviceTolerationOpExists); }

public static field.ErrorList /*errs*/ Validate_DeviceTolerationOperator(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DeviceTolerationOperator> obj, ж<DeviceTolerationOperator> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForDeviceTolerationOperator, default).MarkBeta(); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_ExactDeviceRequest(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<ExactDeviceRequest> Ꮡobj, ж<ExactDeviceRequest> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_ExactDeviceRequest.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<DeviceSelector> objΔ1, slice<DeviceSelector> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 32).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ExactDeviceRequest.func2")] slice<DeviceSelector> (ж<ExactDeviceRequest> oldObjΔ2) => oldObjΔ2.Selectors);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("selectors"), obj.Selectors, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_ExactDeviceRequest.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<DeviceAllocationMode> objΔ2, ж<DeviceAllocationMode> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_DeviceAllocationMode(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ExactDeviceRequest.func4")] ж<DeviceAllocationMode> (ж<ExactDeviceRequest> oldObjΔ4) => oldObjΔ4.ᏑAllocationMode);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("allocationMode"), Ꮡobj.ᏑAllocationMode, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_ExactDeviceRequest.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, slice<DeviceToleration> objΔ3, slice<DeviceToleration> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3, oldObjΔ5)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.EachValSliceVal<DeviceToleration>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, default, default, new validate.ValidateFunc<ж<DeviceToleration>>(Validate_DeviceToleration)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ExactDeviceRequest.func6")] slice<DeviceToleration> (ж<ExactDeviceRequest> oldObjΔ6) => oldObjΔ6.Tolerations);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("tolerations"), obj.Tolerations, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_ExactDeviceRequest.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, slice<DeviceDerivedAttribute> objΔ4, slice<DeviceDerivedAttribute> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4, oldObjΔ7)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, 32).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            {
                var e = validate.EachValSliceVal<DeviceDerivedAttribute>(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, default, default, new validate.ValidateFunc<ж<DeviceDerivedAttribute>>(Validate_DeviceDerivedAttribute)); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                }
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ExactDeviceRequest.func8")] slice<DeviceDerivedAttribute> (ж<ExactDeviceRequest> oldObjΔ8) => oldObjΔ8.DerivedAttributes);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("derivedAttributes"), obj.DerivedAttributes, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_NetworkDeviceData(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<NetworkDeviceData> Ꮡobj, ж<NetworkDeviceData> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_NetworkDeviceData.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.MaxBytes(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 256).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NetworkDeviceData.func2")] ж<@string> (ж<NetworkDeviceData> oldObjΔ2) => oldObjΔ2.ᏑInterfaceName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("interfaceName"), Ꮡobj.ᏑInterfaceName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_NetworkDeviceData.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<@string> objΔ2, slice<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 16).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique<@string>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, new validate.MatchFunc<ж<@string>>(validate.DirectEqual<@string>)).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NetworkDeviceData.func4")] slice<@string> (ж<NetworkDeviceData> oldObjΔ4) => oldObjΔ4.IPs);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("ips"), obj.IPs, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_NetworkDeviceData.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<@string> objΔ3, ж<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalValue(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.MaxBytes(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, 128).MarkBeta(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NetworkDeviceData.func6")] ж<@string> (ж<NetworkDeviceData> oldObjΔ6) => oldObjΔ6.ᏑHardwareAddress);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("hardwareAddress"), Ꮡobj.ᏑHardwareAddress, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_resource_v1_NodeAllocatableMapping_;
internal static void initᴛunionMembershipFor_k8s_io_api_resource_v1_NodeAllocatableMapping_() { unionMembershipFor_k8s_io_api_resource_v1_NodeAllocatableMapping_ = validate.NewUnionMembership(validate.NewUnionMember("capacityKey"), validate.NewUnionMember("deviceMultiplier")); }

public static field.ErrorList /*errs*/ Validate_NodeAllocatableMapping(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<NodeAllocatableMapping> Ꮡobj, ж<NodeAllocatableMapping> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.DependentRequired(ctx, op, fldPath, Ꮡobj, oldObj, "capacityKey",
            [GoFunc("Validate_NodeAllocatableMapping.func1")] (ж<NodeAllocatableMapping> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.CapacityKey != nil;
            }, "capacityMultiplier",
            [GoFunc("Validate_NodeAllocatableMapping.func2")] (ж<NodeAllocatableMapping> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.CapacityMultiplier != nil;
            }).MarkAlpha(); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }
    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_resource_v1_NodeAllocatableMapping_,
            [GoFunc("Validate_NodeAllocatableMapping.func3")] (ж<NodeAllocatableMapping> objΔ3) => {
                if (objΔ3 == nil) {
                    return false;
                }
                return objΔ3.CapacityKey != nil;
            },
            [GoFunc("Validate_NodeAllocatableMapping.func4")] (ж<NodeAllocatableMapping> objΔ4) => {
                if (objΔ4 == nil) {
                    return false;
                }
                return objΔ4.DeviceMultiplier != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }
    {
        var e = validate.DependentRequired(ctx, op, fldPath, Ꮡobj, oldObj, "capacityMultiplier",
            [GoFunc("Validate_NodeAllocatableMapping.func5")] (ж<NodeAllocatableMapping> objΔ5) => {
                if (objΔ5 == nil) {
                    return false;
                }
                return objΔ5.CapacityMultiplier != nil;
            }, "capacityKey",
            [GoFunc("Validate_NodeAllocatableMapping.func6")] (ж<NodeAllocatableMapping> objΔ6) => {
                if (objΔ6 == nil) {
                    return false;
                }
                return objΔ6.CapacityKey != nil;
            }).MarkAlpha(); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_NodeAllocatableMapping.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<QualifiedName> objΔ7, ж<QualifiedName> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ7 == oldObjΔ1 || (objΔ7 != nil && oldObjΔ1 != nil && objΔ7.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ7, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NodeAllocatableMapping.func8")] ж<QualifiedName> (ж<NodeAllocatableMapping> oldObjΔ2) => oldObjΔ2.CapacityKey);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("capacityKey"), obj.CapacityKey, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_NodeAllocatableMapping.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<resource.Quantity> objΔ8, ж<resource.Quantity> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ8.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ8, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NodeAllocatableMapping.func10")] ж<resource.Quantity> (ж<NodeAllocatableMapping> oldObjΔ4) => oldObjΔ4.CapacityMultiplier);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("capacityMultiplier"), obj.CapacityMultiplier, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_NodeAllocatableMapping.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<resource.Quantity> objΔ9, ж<resource.Quantity> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ9.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ9, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NodeAllocatableMapping.func12")] ж<resource.Quantity> (ж<NodeAllocatableMapping> oldObjΔ6) => oldObjΔ6.DeviceMultiplier);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("deviceMultiplier"), obj.DeviceMultiplier, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_NodeAllocatableOverhead(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<NodeAllocatableOverhead> Ꮡobj, ж<NodeAllocatableOverhead> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_NodeAllocatableOverhead.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<resource.Quantity> objΔ1, ж<resource.Quantity> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NodeAllocatableOverhead.func2")] ж<resource.Quantity> (ж<NodeAllocatableOverhead> oldObjΔ2) => oldObjΔ2.PerPod);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("perPod"), obj.PerPod, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_NodeAllocatableOverhead.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<resource.Quantity> objΔ2, ж<resource.Quantity> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NodeAllocatableOverhead.func4")] ж<resource.Quantity> (ж<NodeAllocatableOverhead> oldObjΔ4) => oldObjΔ4.PerContainer);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("perContainer"), obj.PerContainer, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_NodeAllocatableResource(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<NodeAllocatableResource> Ꮡobj, ж<NodeAllocatableResource> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_NodeAllocatableResource.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<NodeAllocatableMapping> objΔ1, ж<NodeAllocatableMapping> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_NodeAllocatableMapping(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NodeAllocatableResource.func2")] ж<NodeAllocatableMapping> (ж<NodeAllocatableResource> oldObjΔ2) => oldObjΔ2.Mapping);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("mapping"), obj.Mapping, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_NodeAllocatableResource.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<NodeAllocatableOverhead> objΔ2, ж<NodeAllocatableOverhead> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_NodeAllocatableOverhead(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_NodeAllocatableResource.func4")] ж<NodeAllocatableOverhead> (ж<NodeAllocatableResource> oldObjΔ4) => oldObjΔ4.Overhead);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("overhead"), obj.Overhead, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_OpaqueDeviceConfiguration(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<OpaqueDeviceConfiguration> obj, ж<OpaqueDeviceConfiguration> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_OpaqueDeviceConfiguration.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LongNameCaseless(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            {
                var e = validate.MaxLength(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 63).MarkBeta(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_OpaqueDeviceConfiguration.func2")] ж<@string> (ж<OpaqueDeviceConfiguration> oldObjΔ2) => oldObjΔ2.ᏑDriver);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("driver"), obj.ᏑDriver, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_ResourceClaimSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<ResourceClaimSpec> obj, ж<ResourceClaimSpec> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_ResourceClaimSpec.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<DeviceClaim> objΔ1, ж<DeviceClaim> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_DeviceClaim(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceClaimSpec.func2")] ж<DeviceClaim> (ж<ResourceClaimSpec> oldObjΔ2) => oldObjΔ2.ᏑDevices);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("devices"), obj.ᏑDevices, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_ResourceClaimStatus(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<ResourceClaimStatus> Ꮡobj, ж<ResourceClaimStatus> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_ResourceClaimStatus.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<AllocationResult> objΔ1, ж<AllocationResult> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.UpdatePointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, validate.NoModify).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_AllocationResult(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceClaimStatus.func2")] ж<AllocationResult> (ж<ResourceClaimStatus> oldObjΔ2) => oldObjΔ2.Allocation);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("allocation"), obj.Allocation, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_ResourceClaimStatus.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<ResourceClaimConsumerReference> objΔ2, slice<ResourceClaimConsumerReference> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 256).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_ResourceClaimStatus.func3.1")] (ж<ResourceClaimConsumerReference> a, ж<ResourceClaimConsumerReference> b) => a.UID == b.UID).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceClaimStatus.func4")] slice<ResourceClaimConsumerReference> (ж<ResourceClaimStatus> oldObjΔ4) => oldObjΔ4.ReservedFor);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("reservedFor"), obj.ReservedFor, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_ResourceClaimStatus.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, slice<AllocatedDeviceStatus> objΔ3, slice<AllocatedDeviceStatus> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3, oldObjΔ5)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5,
                    [GoFunc("Validate_ResourceClaimStatus.func5.1")] (ж<AllocatedDeviceStatus> a, ж<AllocatedDeviceStatus> b) => a.Driver == b.Driver && a.Device == b.Device && a.Pool == b.Pool && ((a.ShareID == nil && b.ShareID == nil) || (a.ShareID != nil && b.ShareID != nil && a.ShareID.Value == b.ShareID.Value))).MarkBeta(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            {
                var e = validate.EachValSliceVal<AllocatedDeviceStatus>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5,
                    [GoFunc("Validate_ResourceClaimStatus.func5.2")] (ж<AllocatedDeviceStatus> a, ж<AllocatedDeviceStatus> b) => a.Driver == b.Driver && a.Device == b.Device && a.Pool == b.Pool && ((a.ShareID == nil && b.ShareID == nil) || (a.ShareID != nil && b.ShareID != nil && a.ShareID.Value == b.ShareID.Value)), new validate.MatchFunc<ж<AllocatedDeviceStatus>>(validate.SemanticDeepEqual<ж<AllocatedDeviceStatus>>), new validate.ValidateFunc<ж<AllocatedDeviceStatus>>(Validate_AllocatedDeviceStatus)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceClaimStatus.func6")] slice<AllocatedDeviceStatus> (ж<ResourceClaimStatus> oldObjΔ6) => oldObjΔ6.Devices);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("devices"), obj.Devices, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_ResourceClaimTemplateSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<ResourceClaimTemplateSpec> obj, ж<ResourceClaimTemplateSpec> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_ResourceClaimTemplateSpec.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<ResourceClaimSpec> objΔ1, ж<ResourceClaimSpec> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_ResourceClaimSpec(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceClaimTemplateSpec.func2")] ж<ResourceClaimSpec> (ж<ResourceClaimTemplateSpec> oldObjΔ2) => oldObjΔ2.ᏑSpec);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("spec"), obj.ᏑSpec, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_ResourceSliceSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<ResourceSliceSpec> Ꮡobj, ж<ResourceSliceSpec> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_ResourceSliceSpec.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<Device> objΔ1, slice<Device> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.EachValSliceVal<Device>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, default, default, new validate.ValidateFunc<ж<Device>>(Validate_Device)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceSliceSpec.func2")] slice<Device> (ж<ResourceSliceSpec> oldObjΔ2) => oldObjΔ2.Devices);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("devices"), obj.Devices, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_ResourceSliceSpec.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<CounterSet> objΔ2, slice<CounterSet> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 8).MarkBeta().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_ResourceSliceSpec.func3.1")] (ж<CounterSet> a, ж<CounterSet> b) => a.Name == b.Name).MarkBeta(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            {
                var e = validate.EachValSliceVal<CounterSet>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_ResourceSliceSpec.func3.2")] (ж<CounterSet> a, ж<CounterSet> b) => a.Name == b.Name, new validate.MatchFunc<ж<CounterSet>>(validate.SemanticDeepEqual<ж<CounterSet>>), new validate.ValidateFunc<ж<CounterSet>>(Validate_CounterSet)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceSliceSpec.func4")] slice<CounterSet> (ж<ResourceSliceSpec> oldObjΔ4) => oldObjΔ4.SharedCounters);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("sharedCounters"), obj.SharedCounters, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_ResourceSliceSpec.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<FullyQualifiedName> objΔ3, ж<FullyQualifiedName> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<FullyQualifiedName>>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, "DRAPartitionableDevicesType", false, validate.ForbiddenPointer<FullyQualifiedName>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<FullyQualifiedName>>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, "DRAPartitionableDevicesType", false, validate.OptionalPointer<FullyQualifiedName>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<FullyQualifiedName>>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, "DRAPartitionableDevicesType", true, validate.OptionalPointer<FullyQualifiedName>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.IfOption<ж<FullyQualifiedName>>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, "DRAPartitionableDevicesType", true, validate.ResourceFullyQualifiedName<FullyQualifiedName>); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceSliceSpec.func6")] ж<FullyQualifiedName> (ж<ResourceSliceSpec> oldObjΔ6) => oldObjΔ6.PartitionTypeAttribute);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("partitionTypeAttribute"), obj.PartitionTypeAttribute, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_ResourceSliceSpec.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, slice<SkipNodeOperation> objΔ4, slice<SkipNodeOperation> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4, oldObjΔ7)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            {
                var e = validate.ValSliceUnique<SkipNodeOperation>(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, new validate.MatchFunc<ж<SkipNodeOperation>>(validate.DirectEqual<SkipNodeOperation>)); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                }
            }
            {
                var e = validate.EachValSliceVal<SkipNodeOperation>(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, new validate.MatchFunc<ж<SkipNodeOperation>>(validate.DirectEqual<SkipNodeOperation>), default, new validate.ValidateFunc<ж<SkipNodeOperation>>(Validate_SkipNodeOperation)); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                }
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ResourceSliceSpec.func8")] slice<SkipNodeOperation> (ж<ResourceSliceSpec> oldObjΔ8) => oldObjΔ8.SkipNodeOperations);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("skipNodeOperations"), obj.SkipNodeOperations, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<SkipNodeOperation> symbolsForSkipNodeOperation;
internal static void initᴛsymbolsForSkipNodeOperation() { symbolsForSkipNodeOperation = sets.New<SkipNodeOperation>(SkipNodeOperationAll, SkipNodeOperationNodePrepareResources, SkipNodeOperationNodeUnprepareResources); }

public static field.ErrorList /*errs*/ Validate_SkipNodeOperation(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<SkipNodeOperation> obj, ж<SkipNodeOperation> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForSkipNodeOperation, default); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

} // end v1_package
