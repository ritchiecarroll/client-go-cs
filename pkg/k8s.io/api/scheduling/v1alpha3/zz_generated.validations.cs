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

namespace go.k8s.io.api.scheduling;

using context = context_package;
using equality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using @safe = global::go.k8s.io.apimachinery.pkg.api.safe_package;
using validate = global::go.k8s.io.apimachinery.pkg.api.validate_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using validation = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.validation_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.apimachinery.third_party.forked.golang;

partial class v1alpha3_package {

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositeDisruptionMode_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositeDisruptionMode_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositeDisruptionMode_ = validate.NewUnionMembership(validate.NewUnionMember("single"), validate.NewUnionMember("all")); }

public static field.ErrorList /*errs*/ Validate_CompositeDisruptionMode(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositeDisruptionMode> Ꮡobj, ж<CompositeDisruptionMode> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositeDisruptionMode_,
            [GoFunc("Validate_CompositeDisruptionMode.func1")] (ж<CompositeDisruptionMode> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Single != nil;
            },
            [GoFunc("Validate_CompositeDisruptionMode.func2")] (ж<CompositeDisruptionMode> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.All != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositeDisruptionMode.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<SingleCompositeDisruptionMode> objΔ3, ж<SingleCompositeDisruptionMode> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositeDisruptionMode.func4")] ж<SingleCompositeDisruptionMode> (ж<CompositeDisruptionMode> oldObjΔ2) => oldObjΔ2.Single);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("single"), obj.Single, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_CompositeDisruptionMode.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<AllCompositeDisruptionMode> objΔ4, ж<AllCompositeDisruptionMode> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositeDisruptionMode.func6")] ж<AllCompositeDisruptionMode> (ж<CompositeDisruptionMode> oldObjΔ4) => oldObjΔ4.All);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("all"), obj.All, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_CompositeGangSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositeGangSchedulingPolicy> obj, ж<CompositeGangSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositeGangSchedulingPolicy.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<int32> objΔ1, ж<int32> oldObjΔ1, bool oldValueCorrelated) {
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
                var e = validate.Minimum(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, (int32)1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositeGangSchedulingPolicy.func2")] ж<int32> (ж<CompositeGangSchedulingPolicy> oldObjΔ2) => oldObjΔ2.ᏑMinGroupCount);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("minGroupCount"), obj.ᏑMinGroupCount, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_CompositePodGroup(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositePodGroup> obj, ж<CompositePodGroup> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositePodGroup.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<v1.ObjectMeta> objΔ1, ж<v1.ObjectMeta> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, validation.Validate_ObjectMeta(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroup.func2")] ж<v1.ObjectMeta> (ж<CompositePodGroup> oldObjΔ2) => oldObjΔ2.ᏑObjectMeta);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("metadata"), obj.ᏑObjectMeta, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_CompositePodGroup.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<CompositePodGroupSpec> objΔ2, ж<CompositePodGroupSpec> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_CompositePodGroupSpec(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroup.func4")] ж<CompositePodGroupSpec> (ж<CompositePodGroup> oldObjΔ4) => oldObjΔ4.ᏑSpec);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("spec"), obj.ᏑSpec, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_CompositePodGroup.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<CompositePodGroupStatus> objΔ3, ж<CompositePodGroupStatus> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_CompositePodGroupStatus(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroup.func6")] ж<CompositePodGroupStatus> (ж<CompositePodGroup> oldObjΔ6) => oldObjΔ6.ᏑStatus);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("status"), obj.ᏑStatus, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_CompositePodGroupSchedulingConstraints(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositePodGroupSchedulingConstraints> Ꮡobj, ж<CompositePodGroupSchedulingConstraints> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositePodGroupSchedulingConstraints.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<TopologyConstraint> objΔ1, slice<TopologyConstraint> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.EachValSliceVal<TopologyConstraint>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, default, default, new validate.ValidateFunc<ж<TopologyConstraint>>(Validate_TopologyConstraint)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSchedulingConstraints.func2")] slice<TopologyConstraint> (ж<CompositePodGroupSchedulingConstraints> oldObjΔ2) => oldObjΔ2.Topology);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("topology"), obj.Topology, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositePodGroupSchedulingPolicy_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositePodGroupSchedulingPolicy_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositePodGroupSchedulingPolicy_ = validate.NewUnionMembership(validate.NewUnionMember("basic"), validate.NewUnionMember("gang")); }

public static field.ErrorList /*errs*/ Validate_CompositePodGroupSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositePodGroupSchedulingPolicy> Ꮡobj, ж<CompositePodGroupSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_CompositePodGroupSchedulingPolicy_,
            [GoFunc("Validate_CompositePodGroupSchedulingPolicy.func1")] (ж<CompositePodGroupSchedulingPolicy> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Basic != nil;
            },
            [GoFunc("Validate_CompositePodGroupSchedulingPolicy.func2")] (ж<CompositePodGroupSchedulingPolicy> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.Gang != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositePodGroupSchedulingPolicy.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<CompositeBasicSchedulingPolicy> objΔ3, ж<CompositeBasicSchedulingPolicy> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSchedulingPolicy.func4")] ж<CompositeBasicSchedulingPolicy> (ж<CompositePodGroupSchedulingPolicy> oldObjΔ2) => oldObjΔ2.Basic);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("basic"), obj.Basic, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_CompositePodGroupSchedulingPolicy.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<CompositeGangSchedulingPolicy> objΔ4, ж<CompositeGangSchedulingPolicy> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.UpdatePointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3, validate.NoSet, validate.NoUnset).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_CompositeGangSchedulingPolicy(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSchedulingPolicy.func6")] ж<CompositeGangSchedulingPolicy> (ж<CompositePodGroupSchedulingPolicy> oldObjΔ4) => oldObjΔ4.Gang);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("gang"), obj.Gang, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_CompositePodGroupSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositePodGroupSpec> Ꮡobj, ж<CompositePodGroupSpec> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LongName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func2")] ж<@string> (ж<CompositePodGroupSpec> oldObjΔ2) => oldObjΔ2.ParentCompositePodGroupName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("parentCompositePodGroupName"), obj.ParentCompositePodGroupName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<WorkloadReference> objΔ2, ж<WorkloadReference> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.RequiredPointer(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_WorkloadReference(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func4")] ж<WorkloadReference> (ж<CompositePodGroupSpec> oldObjΔ4) => oldObjΔ4.WorkloadRef);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("workloadRef"), obj.WorkloadRef, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<CompositePodGroupSchedulingPolicy> objΔ3, ж<CompositePodGroupSchedulingPolicy> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.Immutable(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_CompositePodGroupSchedulingPolicy(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func6")] ж<CompositePodGroupSchedulingPolicy> (ж<CompositePodGroupSpec> oldObjΔ6) => oldObjΔ6.ᏑSchedulingPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingPolicy"), Ꮡobj.ᏑSchedulingPolicy, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, ж<CompositePodGroupSchedulingConstraints> objΔ4, ж<CompositePodGroupSchedulingConstraints> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4.OrTypedNil(), oldObjΔ7.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            errsΔ4 = appendꓸꓸꓸ(errsΔ4, Validate_CompositePodGroupSchedulingConstraints(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7));
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func8")] ж<CompositePodGroupSchedulingConstraints> (ж<CompositePodGroupSpec> oldObjΔ8) => oldObjΔ8.SchedulingConstraints);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingConstraints"), obj.SchedulingConstraints, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, ж<CompositeDisruptionMode> objΔ5, ж<CompositeDisruptionMode> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ5.OrTypedNil(), oldObjΔ9.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.RequiredPointer(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            errsΔ5 = appendꓸꓸꓸ(errsΔ5, Validate_CompositeDisruptionMode(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9));
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func10")] ж<CompositeDisruptionMode> (ж<CompositePodGroupSpec> oldObjΔ10) => oldObjΔ10.DisruptionMode);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("disruptionMode"), obj.DisruptionMode, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, ж<@string> objΔ6, ж<@string> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (objΔ6 == oldObjΔ11 || (objΔ6 != nil && oldObjΔ11 != nil && objΔ6.Value == oldObjΔ11.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalValue(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            {
                var e = validate.LongName(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                }
            }
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func12")] ж<@string> (ж<CompositePodGroupSpec> oldObjΔ12) => oldObjΔ12.ᏑPriorityClassName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priorityClassName"), Ꮡobj.ᏑPriorityClassName, oldVal, oldObj != nil));
    }

    {
        var opʗ7 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func13")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ7, ж<int32> objΔ7, ж<int32> oldObjΔ13, bool oldValueCorrelated) {
            field.ErrorList errsΔ7 = default;
            if (oldValueCorrelated && opʗ7.Type == operation.Update) {
                if (objΔ7 == oldObjΔ13 || (objΔ7 != nil && oldObjΔ13 != nil && objΔ7.Value == oldObjΔ13.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ7;
            }
            {
                var e = validate.Maximum(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, (int32)1000000000); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                }
            }
            return errsΔ7;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func14")] ж<int32> (ж<CompositePodGroupSpec> oldObjΔ14) => oldObjΔ14.Priority);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priority"), obj.Priority, oldVal, oldObj != nil));
    }

    {
        var opʗ8 = op;
        [GoFunc("Validate_CompositePodGroupSpec.func15")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ8, ж<PreemptionPolicy> objΔ8, ж<PreemptionPolicy> oldObjΔ15, bool oldValueCorrelated) {
            field.ErrorList errsΔ8 = default;
            if (oldValueCorrelated && opʗ8.Type == operation.Update) {
                if (objΔ8 == oldObjΔ15 || (objΔ8 != nil && oldObjΔ15 != nil && objΔ8.Value == oldObjΔ15.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15, "PodGroupPreemptionPolicy", false, validate.ForbiddenPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15, "PodGroupPreemptionPolicy", false, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15, "PodGroupPreemptionPolicy", true, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ8;
            }
            errsΔ8 = appendꓸꓸꓸ(errsΔ8, Validate_PreemptionPolicy(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15));
            return errsΔ8;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupSpec.func16")] ж<PreemptionPolicy> (ж<CompositePodGroupSpec> oldObjΔ16) => oldObjΔ16.PreemptionPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("preemptionPolicy"), obj.PreemptionPolicy, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_CompositePodGroupStatus(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositePodGroupStatus> Ꮡobj, ж<CompositePodGroupStatus> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositePodGroupStatus.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<v1.Condition> objΔ1, slice<v1.Condition> oldObjΔ1, bool oldValueCorrelated) {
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
                    [GoFunc("Validate_CompositePodGroupStatus.func1.1")] (ж<v1.Condition> a, ж<v1.Condition> b) => a.Type == b.Type).MarkAlpha(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            {
                var e = validate.EachValSliceVal<v1.Condition>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1,
                    [GoFunc("Validate_CompositePodGroupStatus.func1.2")] (ж<v1.Condition> a, ж<v1.Condition> b) => a.Type == b.Type, new validate.MatchFunc<ж<v1.Condition>>(validate.SemanticDeepEqual<ж<v1.Condition>>), new validate.ValidateFunc<ж<v1.Condition>>(validation.Validate_Condition)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupStatus.func2")] slice<v1.Condition> (ж<CompositePodGroupStatus> oldObjΔ2) => oldObjΔ2.Conditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("conditions"), obj.Conditions, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_CompositePodGroupTemplate(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<CompositePodGroupTemplate> Ꮡobj, ж<CompositePodGroupTemplate> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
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
                var e = validate.ShortName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func2")] ж<@string> (ж<CompositePodGroupTemplate> oldObjΔ2) => oldObjΔ2.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), Ꮡobj.ᏑName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<CompositePodGroupSchedulingPolicy> objΔ2, ж<CompositePodGroupSchedulingPolicy> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_CompositePodGroupSchedulingPolicy(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func4")] ж<CompositePodGroupSchedulingPolicy> (ж<CompositePodGroupTemplate> oldObjΔ4) => oldObjΔ4.ᏑSchedulingPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingPolicy"), Ꮡobj.ᏑSchedulingPolicy, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<CompositePodGroupSchedulingConstraints> objΔ3, ж<CompositePodGroupSchedulingConstraints> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_CompositePodGroupSchedulingConstraints(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func6")] ж<CompositePodGroupSchedulingConstraints> (ж<CompositePodGroupTemplate> oldObjΔ6) => oldObjΔ6.SchedulingConstraints);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingConstraints"), obj.SchedulingConstraints, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, ж<CompositeDisruptionMode> objΔ4, ж<CompositeDisruptionMode> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4.OrTypedNil(), oldObjΔ7.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            errsΔ4 = appendꓸꓸꓸ(errsΔ4, Validate_CompositeDisruptionMode(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7));
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func8")] ж<CompositeDisruptionMode> (ж<CompositePodGroupTemplate> oldObjΔ8) => oldObjΔ8.DisruptionMode);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("disruptionMode"), obj.DisruptionMode, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, ж<@string> objΔ5, ж<@string> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (objΔ5 == oldObjΔ9 || (objΔ5 != nil && oldObjΔ9 != nil && objΔ5.Value == oldObjΔ9.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalValue(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            {
                var e = validate.LongName(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                }
            }
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func10")] ж<@string> (ж<CompositePodGroupTemplate> oldObjΔ10) => oldObjΔ10.ᏑPriorityClassName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priorityClassName"), Ꮡobj.ᏑPriorityClassName, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, ж<int32> objΔ6, ж<int32> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (objΔ6 == oldObjΔ11 || (objΔ6 != nil && oldObjΔ11 != nil && objΔ6.Value == oldObjΔ11.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            {
                var e = validate.Maximum(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11, (int32)1000000000); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                }
            }
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func12")] ж<int32> (ж<CompositePodGroupTemplate> oldObjΔ12) => oldObjΔ12.Priority);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priority"), obj.Priority, oldVal, oldObj != nil));
    }

    {
        var opʗ7 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func13")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ7, ж<PreemptionPolicy> objΔ7, ж<PreemptionPolicy> oldObjΔ13, bool oldValueCorrelated) {
            field.ErrorList errsΔ7 = default;
            if (oldValueCorrelated && opʗ7.Type == operation.Update) {
                if (objΔ7 == oldObjΔ13 || (objΔ7 != nil && oldObjΔ13 != nil && objΔ7.Value == oldObjΔ13.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, "PodGroupPreemptionPolicy", false, validate.ForbiddenPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, "PodGroupPreemptionPolicy", false, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, "PodGroupPreemptionPolicy", true, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ7;
            }
            errsΔ7 = appendꓸꓸꓸ(errsΔ7, Validate_PreemptionPolicy(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13));
            return errsΔ7;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func14")] ж<PreemptionPolicy> (ж<CompositePodGroupTemplate> oldObjΔ14) => oldObjΔ14.PreemptionPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("preemptionPolicy"), obj.PreemptionPolicy, oldVal, oldObj != nil));
    }

    {
        var opʗ8 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func15")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ8, slice<PodGroupTemplate> objΔ8, slice<PodGroupTemplate> oldObjΔ15, bool oldValueCorrelated) {
            field.ErrorList errsΔ8 = default;
            if (oldValueCorrelated && opʗ8.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ8, oldObjΔ15)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15, 8).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.ValSliceUpdate(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15,
                    [GoFunc("Validate_CompositePodGroupTemplate.func15.1")] (ж<PodGroupTemplate> a, ж<PodGroupTemplate> b) => a.Name == b.Name, validate.NoAddItem, validate.NoRemoveItem).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ8;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15,
                    [GoFunc("Validate_CompositePodGroupTemplate.func15.2")] (ж<PodGroupTemplate> a, ж<PodGroupTemplate> b) => a.Name == b.Name); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                }
            }
            {
                var e = validate.EachValSliceVal<PodGroupTemplate>(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15,
                    [GoFunc("Validate_CompositePodGroupTemplate.func15.3")] (ж<PodGroupTemplate> a, ж<PodGroupTemplate> b) => a.Name == b.Name, new validate.MatchFunc<ж<PodGroupTemplate>>(validate.SemanticDeepEqual<ж<PodGroupTemplate>>), new validate.ValidateFunc<ж<PodGroupTemplate>>(Validate_PodGroupTemplate)); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                }
            }
            return errsΔ8;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func16")] slice<PodGroupTemplate> (ж<CompositePodGroupTemplate> oldObjΔ16) => oldObjΔ16.PodGroupTemplates);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("podGroupTemplates"), obj.PodGroupTemplates, oldVal, oldObj != nil));
    }

    {
        var opʗ9 = op;
        [GoFunc("Validate_CompositePodGroupTemplate.func17")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ9, slice<CompositePodGroupTemplate> objΔ9, slice<CompositePodGroupTemplate> oldObjΔ17, bool oldValueCorrelated) {
            field.ErrorList errsΔ9 = default;
            if (oldValueCorrelated && opʗ9.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ9, oldObjΔ17)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ9, fldPathΔ9, objΔ9, oldObjΔ17, 8).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ9 = appendꓸꓸꓸ(errsΔ9, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ9, fldPathΔ9, objΔ9, oldObjΔ17).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.ValSliceUpdate(ctx, opʗ9, fldPathΔ9, objΔ9, oldObjΔ17,
                    [GoFunc("Validate_CompositePodGroupTemplate.func17.1")] (ж<CompositePodGroupTemplate> a, ж<CompositePodGroupTemplate> b) => a.Name == b.Name, validate.NoAddItem, validate.NoRemoveItem).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ9 = appendꓸꓸꓸ(errsΔ9, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ9;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ9, fldPathΔ9, objΔ9, oldObjΔ17,
                    [GoFunc("Validate_CompositePodGroupTemplate.func17.2")] (ж<CompositePodGroupTemplate> a, ж<CompositePodGroupTemplate> b) => a.Name == b.Name); if (len(e) != 0) {
                    errsΔ9 = appendꓸꓸꓸ(errsΔ9, e);
                }
            }
            {
                var e = validate.EachValSliceVal<CompositePodGroupTemplate>(ctx, opʗ9, fldPathΔ9, objΔ9, oldObjΔ17,
                    [GoFunc("Validate_CompositePodGroupTemplate.func17.3")] (ж<CompositePodGroupTemplate> a, ж<CompositePodGroupTemplate> b) => a.Name == b.Name, new validate.MatchFunc<ж<CompositePodGroupTemplate>>(validate.SemanticDeepEqual<ж<CompositePodGroupTemplate>>), new validate.ValidateFunc<ж<CompositePodGroupTemplate>>(Validate_CompositePodGroupTemplate)); if (len(e) != 0) {
                    errsΔ9 = appendꓸꓸꓸ(errsΔ9, e);
                }
            }
            return errsΔ9;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_CompositePodGroupTemplate.func18")] slice<CompositePodGroupTemplate> (ж<CompositePodGroupTemplate> oldObjΔ18) => oldObjΔ18.CompositePodGroupTemplates);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("compositePodGroupTemplates"), obj.CompositePodGroupTemplates, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_DisruptionMode_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_DisruptionMode_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_DisruptionMode_ = validate.NewUnionMembership(validate.NewUnionMember("single"), validate.NewUnionMember("all")); }

public static field.ErrorList /*errs*/ Validate_DisruptionMode(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<DisruptionMode> Ꮡobj, ж<DisruptionMode> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_DisruptionMode_,
            [GoFunc("Validate_DisruptionMode.func1")] (ж<DisruptionMode> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Single != nil;
            },
            [GoFunc("Validate_DisruptionMode.func2")] (ж<DisruptionMode> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.All != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_DisruptionMode.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<SingleDisruptionMode> objΔ3, ж<SingleDisruptionMode> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DisruptionMode.func4")] ж<SingleDisruptionMode> (ж<DisruptionMode> oldObjΔ2) => oldObjΔ2.Single);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("single"), obj.Single, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_DisruptionMode.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<AllDisruptionMode> objΔ4, ж<AllDisruptionMode> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_DisruptionMode.func6")] ж<AllDisruptionMode> (ж<DisruptionMode> oldObjΔ4) => oldObjΔ4.All);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("all"), obj.All, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_GangSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<GangSchedulingPolicy> obj, ж<GangSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_GangSchedulingPolicy.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<int32> objΔ1, ж<int32> oldObjΔ1, bool oldValueCorrelated) {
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
                var e = validate.Minimum(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, (int32)1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_GangSchedulingPolicy.func2")] ж<int32> (ж<GangSchedulingPolicy> oldObjΔ2) => oldObjΔ2.ᏑMinCount);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("minCount"), obj.ᏑMinCount, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_PodGroup(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroup> obj, ж<PodGroup> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroup.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<v1.ObjectMeta> objΔ1, ж<v1.ObjectMeta> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, validation.Validate_ObjectMeta(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroup.func2")] ж<v1.ObjectMeta> (ж<PodGroup> oldObjΔ2) => oldObjΔ2.ᏑObjectMeta);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("metadata"), obj.ᏑObjectMeta, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_PodGroup.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<PodGroupSpec> objΔ2, ж<PodGroupSpec> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_PodGroupSpec(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroup.func4")] ж<PodGroupSpec> (ж<PodGroup> oldObjΔ4) => oldObjΔ4.ᏑSpec);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("spec"), obj.ᏑSpec, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_PodGroup.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<PodGroupStatus> objΔ3, ж<PodGroupStatus> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_PodGroupStatus(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroup.func6")] ж<PodGroupStatus> (ж<PodGroup> oldObjΔ6) => oldObjΔ6.ᏑStatus);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("status"), obj.ᏑStatus, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupResourceClaim_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupResourceClaim_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupResourceClaim_ = validate.NewUnionMembership(validate.NewUnionMember("resourceClaimName"), validate.NewUnionMember("resourceClaimTemplateName")); }

public static field.ErrorList /*errs*/ Validate_PodGroupResourceClaim(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroupResourceClaim> Ꮡobj, ж<PodGroupResourceClaim> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupResourceClaim_,
            [GoFunc("Validate_PodGroupResourceClaim.func1")] (ж<PodGroupResourceClaim> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.ResourceClaimName != nil;
            },
            [GoFunc("Validate_PodGroupResourceClaim.func2")] (ж<PodGroupResourceClaim> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.ResourceClaimTemplateName != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroupResourceClaim.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ3, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ShortName(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupResourceClaim.func4")] ж<@string> (ж<PodGroupResourceClaim> oldObjΔ2) => oldObjΔ2.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), Ꮡobj.ᏑName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_PodGroupResourceClaim.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<@string> objΔ4, ж<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.LongName(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupResourceClaim.func6")] ж<@string> (ж<PodGroupResourceClaim> oldObjΔ4) => oldObjΔ4.ResourceClaimName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaimName"), obj.ResourceClaimName, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_PodGroupResourceClaim.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<@string> objΔ5, ж<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ5 == oldObjΔ5 || (objΔ5 != nil && oldObjΔ5 != nil && objΔ5.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.LongName(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupResourceClaim.func8")] ж<@string> (ж<PodGroupResourceClaim> oldObjΔ6) => oldObjΔ6.ResourceClaimTemplateName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaimTemplateName"), obj.ResourceClaimTemplateName, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_PodGroupResourceClaimStatus(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroupResourceClaimStatus> Ꮡobj, ж<PodGroupResourceClaimStatus> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroupResourceClaimStatus.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LongName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupResourceClaimStatus.func2")] ж<@string> (ж<PodGroupResourceClaimStatus> oldObjΔ2) => oldObjΔ2.ResourceClaimName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaimName"), obj.ResourceClaimName, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_PodGroupSchedulingConstraints(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroupSchedulingConstraints> Ꮡobj, ж<PodGroupSchedulingConstraints> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroupSchedulingConstraints.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<TopologyConstraint> objΔ1, slice<TopologyConstraint> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.EachValSliceVal<TopologyConstraint>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, default, default, new validate.ValidateFunc<ж<TopologyConstraint>>(Validate_TopologyConstraint)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSchedulingConstraints.func2")] slice<TopologyConstraint> (ж<PodGroupSchedulingConstraints> oldObjΔ2) => oldObjΔ2.Topology);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("topology"), obj.Topology, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupSchedulingPolicy_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupSchedulingPolicy_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupSchedulingPolicy_ = validate.NewUnionMembership(validate.NewUnionMember("basic"), validate.NewUnionMember("gang")); }

public static field.ErrorList /*errs*/ Validate_PodGroupSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroupSchedulingPolicy> Ꮡobj, ж<PodGroupSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_PodGroupSchedulingPolicy_,
            [GoFunc("Validate_PodGroupSchedulingPolicy.func1")] (ж<PodGroupSchedulingPolicy> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Basic != nil;
            },
            [GoFunc("Validate_PodGroupSchedulingPolicy.func2")] (ж<PodGroupSchedulingPolicy> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.Gang != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroupSchedulingPolicy.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<BasicSchedulingPolicy> objΔ3, ж<BasicSchedulingPolicy> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSchedulingPolicy.func4")] ж<BasicSchedulingPolicy> (ж<PodGroupSchedulingPolicy> oldObjΔ2) => oldObjΔ2.Basic);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("basic"), obj.Basic, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_PodGroupSchedulingPolicy.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<GangSchedulingPolicy> objΔ4, ж<GangSchedulingPolicy> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.UpdatePointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3, validate.NoSet, validate.NoUnset).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_GangSchedulingPolicy(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSchedulingPolicy.func6")] ж<GangSchedulingPolicy> (ж<PodGroupSchedulingPolicy> oldObjΔ4) => oldObjΔ4.Gang);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("gang"), obj.Gang, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_PodGroupSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroupSpec> Ꮡobj, ж<PodGroupSpec> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.DependentRequired(ctx, op, fldPath, Ꮡobj, oldObj, "parentCompositePodGroupName",
            [GoFunc("Validate_PodGroupSpec.func1")] (ж<PodGroupSpec> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.ParentCompositePodGroupName != nil;
            }, "workloadRef",
            [GoFunc("Validate_PodGroupSpec.func2")] (ж<PodGroupSpec> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.WorkloadRef != nil;
            }).MarkAlpha(); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroupSpec.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ3, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<@string>>(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1, "CompositePodGroup", false, validate.ForbiddenPointer<@string>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<@string>>(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1, "CompositePodGroup", false, validate.OptionalPointer<@string>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<@string>>(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1, "CompositePodGroup", true, validate.OptionalPointer<@string>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LongName(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func4")] ж<@string> (ж<PodGroupSpec> oldObjΔ2) => oldObjΔ2.ParentCompositePodGroupName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("parentCompositePodGroupName"), obj.ParentCompositePodGroupName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_PodGroupSpec.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<WorkloadReference> objΔ4, ж<WorkloadReference> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_WorkloadReference(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func6")] ж<WorkloadReference> (ж<PodGroupSpec> oldObjΔ4) => oldObjΔ4.WorkloadRef);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("workloadRef"), obj.WorkloadRef, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_PodGroupSpec.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<PodGroupSchedulingPolicy> objΔ5, ж<PodGroupSchedulingPolicy> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ5.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_PodGroupSchedulingPolicy(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func8")] ж<PodGroupSchedulingPolicy> (ж<PodGroupSpec> oldObjΔ6) => oldObjΔ6.ᏑSchedulingPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingPolicy"), Ꮡobj.ᏑSchedulingPolicy, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_PodGroupSpec.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, ж<PodGroupSchedulingConstraints> objΔ6, ж<PodGroupSchedulingConstraints> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ6.OrTypedNil(), oldObjΔ7.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<PodGroupSchedulingConstraints>>(ctx, opʗ4, fldPathΔ4, objΔ6, oldObjΔ7, "TopologyAwareWorkloadScheduling", false, validate.ForbiddenPointer<PodGroupSchedulingConstraints>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PodGroupSchedulingConstraints>>(ctx, opʗ4, fldPathΔ4, objΔ6, oldObjΔ7, "TopologyAwareWorkloadScheduling", false, validate.OptionalPointer<PodGroupSchedulingConstraints>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PodGroupSchedulingConstraints>>(ctx, opʗ4, fldPathΔ4, objΔ6, oldObjΔ7, "TopologyAwareWorkloadScheduling", true, validate.OptionalPointer<PodGroupSchedulingConstraints>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PodGroupSchedulingConstraints>>(ctx, opʗ4, fldPathΔ4, objΔ6, oldObjΔ7, "TopologyAwareWorkloadScheduling", true, validate.Immutable<ж<PodGroupSchedulingConstraints>>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            errsΔ4 = appendꓸꓸꓸ(errsΔ4, Validate_PodGroupSchedulingConstraints(ctx, opʗ4, fldPathΔ4, objΔ6, oldObjΔ7));
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func10")] ж<PodGroupSchedulingConstraints> (ж<PodGroupSpec> oldObjΔ8) => oldObjΔ8.SchedulingConstraints);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingConstraints"), obj.SchedulingConstraints, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_PodGroupSpec.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, slice<PodGroupResourceClaim> objΔ7, slice<PodGroupResourceClaim> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ7, oldObjΔ9)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ5, fldPathΔ5, objΔ7, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ5, fldPathΔ5, objΔ7, oldObjΔ9, 4).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ5, fldPathΔ5, objΔ7, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ5, fldPathΔ5, objΔ7, oldObjΔ9,
                    [GoFunc("Validate_PodGroupSpec.func11.1")] (ж<PodGroupResourceClaim> a, ж<PodGroupResourceClaim> b) => a.Name == b.Name); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                }
            }
            {
                var e = validate.EachValSliceVal<PodGroupResourceClaim>(ctx, opʗ5, fldPathΔ5, objΔ7, oldObjΔ9,
                    [GoFunc("Validate_PodGroupSpec.func11.2")] (ж<PodGroupResourceClaim> a, ж<PodGroupResourceClaim> b) => a.Name == b.Name, new validate.MatchFunc<ж<PodGroupResourceClaim>>(validate.SemanticDeepEqual<ж<PodGroupResourceClaim>>), new validate.ValidateFunc<ж<PodGroupResourceClaim>>(Validate_PodGroupResourceClaim)); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                }
            }
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func12")] slice<PodGroupResourceClaim> (ж<PodGroupSpec> oldObjΔ10) => oldObjΔ10.ResourceClaims);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaims"), obj.ResourceClaims, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_PodGroupSpec.func13")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, ж<DisruptionMode> objΔ8, ж<DisruptionMode> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ8.OrTypedNil(), oldObjΔ11.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ6, fldPathΔ6, objΔ8, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.RequiredPointer(ctx, opʗ6, fldPathΔ6, objΔ8, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            errsΔ6 = appendꓸꓸꓸ(errsΔ6, Validate_DisruptionMode(ctx, opʗ6, fldPathΔ6, objΔ8, oldObjΔ11));
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func14")] ж<DisruptionMode> (ж<PodGroupSpec> oldObjΔ12) => oldObjΔ12.DisruptionMode);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("disruptionMode"), obj.DisruptionMode, oldVal, oldObj != nil));
    }

    {
        var opʗ7 = op;
        [GoFunc("Validate_PodGroupSpec.func15")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ7, ж<@string> objΔ9, ж<@string> oldObjΔ13, bool oldValueCorrelated) {
            field.ErrorList errsΔ7 = default;
            if (oldValueCorrelated && opʗ7.Type == operation.Update) {
                if (objΔ9 == oldObjΔ13 || (objΔ9 != nil && oldObjΔ13 != nil && objΔ9.Value == oldObjΔ13.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ7, fldPathΔ7, objΔ9, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalValue(ctx, opʗ7, fldPathΔ7, objΔ9, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ7;
            }
            {
                var e = validate.LongName(ctx, opʗ7, fldPathΔ7, objΔ9, oldObjΔ13); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                }
            }
            return errsΔ7;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func16")] ж<@string> (ж<PodGroupSpec> oldObjΔ14) => oldObjΔ14.ᏑPriorityClassName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priorityClassName"), Ꮡobj.ᏑPriorityClassName, oldVal, oldObj != nil));
    }

    {
        var opʗ8 = op;
        [GoFunc("Validate_PodGroupSpec.func17")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ8, ж<int32> objΔ10, ж<int32> oldObjΔ15, bool oldValueCorrelated) {
            field.ErrorList errsΔ8 = default;
            if (oldValueCorrelated && opʗ8.Type == operation.Update) {
                if (objΔ10 == oldObjΔ15 || (objΔ10 != nil && oldObjΔ15 != nil && objΔ10.Value == oldObjΔ15.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ8, fldPathΔ8, objΔ10, oldObjΔ15).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ8, fldPathΔ8, objΔ10, oldObjΔ15).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ8;
            }
            {
                var e = validate.Maximum(ctx, opʗ8, fldPathΔ8, objΔ10, oldObjΔ15, (int32)1000000000); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                }
            }
            return errsΔ8;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func18")] ж<int32> (ж<PodGroupSpec> oldObjΔ16) => oldObjΔ16.Priority);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priority"), obj.Priority, oldVal, oldObj != nil));
    }

    {
        var opʗ9 = op;
        [GoFunc("Validate_PodGroupSpec.func19")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ9, ж<PreemptionPolicy> objΔ11, ж<PreemptionPolicy> oldObjΔ17, bool oldValueCorrelated) {
            field.ErrorList errsΔ9 = default;
            if (oldValueCorrelated && opʗ9.Type == operation.Update) {
                if (objΔ11 == oldObjΔ17 || (objΔ11 != nil && oldObjΔ17 != nil && objΔ11.Value == oldObjΔ17.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ9, fldPathΔ9, objΔ11, oldObjΔ17, "PodGroupPreemptionPolicy", false, validate.ForbiddenPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ9 = appendꓸꓸꓸ(errsΔ9, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ9, fldPathΔ9, objΔ11, oldObjΔ17, "PodGroupPreemptionPolicy", false, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ9, fldPathΔ9, objΔ11, oldObjΔ17, "PodGroupPreemptionPolicy", true, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ9, fldPathΔ9, objΔ11, oldObjΔ17).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ9 = appendꓸꓸꓸ(errsΔ9, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ9;
            }
            errsΔ9 = appendꓸꓸꓸ(errsΔ9, Validate_PreemptionPolicy(ctx, opʗ9, fldPathΔ9, objΔ11, oldObjΔ17));
            return errsΔ9;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupSpec.func20")] ж<PreemptionPolicy> (ж<PodGroupSpec> oldObjΔ18) => oldObjΔ18.PreemptionPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("preemptionPolicy"), obj.PreemptionPolicy, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_PodGroupStatus(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroupStatus> Ꮡobj, ж<PodGroupStatus> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroupStatus.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<v1.Condition> objΔ1, slice<v1.Condition> oldObjΔ1, bool oldValueCorrelated) {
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
                    [GoFunc("Validate_PodGroupStatus.func1.1")] (ж<v1.Condition> a, ж<v1.Condition> b) => a.Type == b.Type).MarkAlpha(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            {
                var e = validate.EachValSliceVal<v1.Condition>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1,
                    [GoFunc("Validate_PodGroupStatus.func1.2")] (ж<v1.Condition> a, ж<v1.Condition> b) => a.Type == b.Type, new validate.MatchFunc<ж<v1.Condition>>(validate.SemanticDeepEqual<ж<v1.Condition>>), new validate.ValidateFunc<ж<v1.Condition>>(validation.Validate_Condition)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupStatus.func2")] slice<v1.Condition> (ж<PodGroupStatus> oldObjΔ2) => oldObjΔ2.Conditions);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("conditions"), obj.Conditions, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_PodGroupStatus.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<PodGroupResourceClaimStatus> objΔ2, slice<PodGroupResourceClaimStatus> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, 4).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_PodGroupStatus.func3.1")] (ж<PodGroupResourceClaimStatus> a, ж<PodGroupResourceClaimStatus> b) => a.Name == b.Name); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            {
                var e = validate.EachValSliceVal<PodGroupResourceClaimStatus>(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3,
                    [GoFunc("Validate_PodGroupStatus.func3.2")] (ж<PodGroupResourceClaimStatus> a, ж<PodGroupResourceClaimStatus> b) => a.Name == b.Name, new validate.MatchFunc<ж<PodGroupResourceClaimStatus>>(validate.SemanticDeepEqual<ж<PodGroupResourceClaimStatus>>), new validate.ValidateFunc<ж<PodGroupResourceClaimStatus>>(Validate_PodGroupResourceClaimStatus)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupStatus.func4")] slice<PodGroupResourceClaimStatus> (ж<PodGroupStatus> oldObjΔ4) => oldObjΔ4.ResourceClaimStatuses);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaimStatuses"), obj.ResourceClaimStatuses, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_PodGroupTemplate(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PodGroupTemplate> Ꮡobj, ж<PodGroupTemplate> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_PodGroupTemplate.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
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
                var e = validate.ShortName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func2")] ж<@string> (ж<PodGroupTemplate> oldObjΔ2) => oldObjΔ2.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), Ꮡobj.ᏑName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_PodGroupTemplate.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<PodGroupSchedulingPolicy> objΔ2, ж<PodGroupSchedulingPolicy> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_PodGroupSchedulingPolicy(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func4")] ж<PodGroupSchedulingPolicy> (ж<PodGroupTemplate> oldObjΔ4) => oldObjΔ4.ᏑSchedulingPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingPolicy"), Ꮡobj.ᏑSchedulingPolicy, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_PodGroupTemplate.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<PodGroupSchedulingConstraints> objΔ3, ж<PodGroupSchedulingConstraints> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<PodGroupSchedulingConstraints>>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, "TopologyAwareWorkloadScheduling", false, validate.ForbiddenPointer<PodGroupSchedulingConstraints>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PodGroupSchedulingConstraints>>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, "TopologyAwareWorkloadScheduling", false, validate.OptionalPointer<PodGroupSchedulingConstraints>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PodGroupSchedulingConstraints>>(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, "TopologyAwareWorkloadScheduling", true, validate.OptionalPointer<PodGroupSchedulingConstraints>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, Validate_PodGroupSchedulingConstraints(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5));
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func6")] ж<PodGroupSchedulingConstraints> (ж<PodGroupTemplate> oldObjΔ6) => oldObjΔ6.SchedulingConstraints);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("schedulingConstraints"), obj.SchedulingConstraints, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_PodGroupTemplate.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, slice<PodGroupResourceClaim> objΔ4, slice<PodGroupResourceClaim> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4, oldObjΔ7)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7, 4).MarkShortCircuit(); if (len(e) != 0) {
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
                var e = validate.ValSliceUnique(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7,
                    [GoFunc("Validate_PodGroupTemplate.func7.1")] (ж<PodGroupResourceClaim> a, ж<PodGroupResourceClaim> b) => a.Name == b.Name); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                }
            }
            {
                var e = validate.EachValSliceVal<PodGroupResourceClaim>(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7,
                    [GoFunc("Validate_PodGroupTemplate.func7.2")] (ж<PodGroupResourceClaim> a, ж<PodGroupResourceClaim> b) => a.Name == b.Name, new validate.MatchFunc<ж<PodGroupResourceClaim>>(validate.SemanticDeepEqual<ж<PodGroupResourceClaim>>), new validate.ValidateFunc<ж<PodGroupResourceClaim>>(Validate_PodGroupResourceClaim)); if (len(e) != 0) {
                    errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                }
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func8")] slice<PodGroupResourceClaim> (ж<PodGroupTemplate> oldObjΔ8) => oldObjΔ8.ResourceClaims);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaims"), obj.ResourceClaims, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_PodGroupTemplate.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, ж<DisruptionMode> objΔ5, ж<DisruptionMode> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ5.OrTypedNil(), oldObjΔ9.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            errsΔ5 = appendꓸꓸꓸ(errsΔ5, Validate_DisruptionMode(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9));
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func10")] ж<DisruptionMode> (ж<PodGroupTemplate> oldObjΔ10) => oldObjΔ10.DisruptionMode);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("disruptionMode"), obj.DisruptionMode, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_PodGroupTemplate.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, ж<@string> objΔ6, ж<@string> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (objΔ6 == oldObjΔ11 || (objΔ6 != nil && oldObjΔ11 != nil && objΔ6.Value == oldObjΔ11.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalValue(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            {
                var e = validate.LongName(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                }
            }
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func12")] ж<@string> (ж<PodGroupTemplate> oldObjΔ12) => oldObjΔ12.ᏑPriorityClassName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priorityClassName"), Ꮡobj.ᏑPriorityClassName, oldVal, oldObj != nil));
    }

    {
        var opʗ7 = op;
        [GoFunc("Validate_PodGroupTemplate.func13")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ7, ж<int32> objΔ7, ж<int32> oldObjΔ13, bool oldValueCorrelated) {
            field.ErrorList errsΔ7 = default;
            if (oldValueCorrelated && opʗ7.Type == operation.Update) {
                if (objΔ7 == oldObjΔ13 || (objΔ7 != nil && oldObjΔ13 != nil && objΔ7.Value == oldObjΔ13.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ7;
            }
            {
                var e = validate.Maximum(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, (int32)1000000000); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                }
            }
            return errsΔ7;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func14")] ж<int32> (ж<PodGroupTemplate> oldObjΔ14) => oldObjΔ14.Priority);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("priority"), obj.Priority, oldVal, oldObj != nil));
    }

    {
        var opʗ8 = op;
        [GoFunc("Validate_PodGroupTemplate.func15")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ8, ж<PreemptionPolicy> objΔ8, ж<PreemptionPolicy> oldObjΔ15, bool oldValueCorrelated) {
            field.ErrorList errsΔ8 = default;
            if (oldValueCorrelated && opʗ8.Type == operation.Update) {
                if (objΔ8 == oldObjΔ15 || (objΔ8 != nil && oldObjΔ15 != nil && objΔ8.Value == oldObjΔ15.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15, "PodGroupPreemptionPolicy", false, validate.ForbiddenPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15, "PodGroupPreemptionPolicy", false, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<ж<PreemptionPolicy>>(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15, "PodGroupPreemptionPolicy", true, validate.OptionalPointer<PreemptionPolicy>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ8 = appendꓸꓸꓸ(errsΔ8, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ8;
            }
            errsΔ8 = appendꓸꓸꓸ(errsΔ8, Validate_PreemptionPolicy(ctx, opʗ8, fldPathΔ8, objΔ8, oldObjΔ15));
            return errsΔ8;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_PodGroupTemplate.func16")] ж<PreemptionPolicy> (ж<PodGroupTemplate> oldObjΔ16) => oldObjΔ16.PreemptionPolicy);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("preemptionPolicy"), obj.PreemptionPolicy, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<PreemptionPolicy> symbolsForPreemptionPolicy;
internal static void initᴛsymbolsForPreemptionPolicy() { symbolsForPreemptionPolicy = sets.New<PreemptionPolicy>(PreemptLowerPriority, PreemptNever); }

public static field.ErrorList /*errs*/ Validate_PreemptionPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<PreemptionPolicy> obj, ж<PreemptionPolicy> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForPreemptionPolicy, default); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_TopologyConstraint(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<TopologyConstraint> obj, ж<TopologyConstraint> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_TopologyConstraint.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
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
                var e = validate.LabelKey(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_TopologyConstraint.func2")] ж<@string> (ж<TopologyConstraint> oldObjΔ2) => oldObjΔ2.ᏑKey);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("key"), obj.ᏑKey, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_TypedLocalObjectReference(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<TypedLocalObjectReference> obj, ж<TypedLocalObjectReference> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_TypedLocalObjectReference.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.LongName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_TypedLocalObjectReference.func2")] ж<@string> (ж<TypedLocalObjectReference> oldObjΔ2) => oldObjΔ2.ᏑAPIGroup);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("apiGroup"), obj.ᏑAPIGroup, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_TypedLocalObjectReference.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<@string> objΔ2, ж<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.PathSegmentName(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_TypedLocalObjectReference.func4")] ж<@string> (ж<TypedLocalObjectReference> oldObjΔ4) => oldObjΔ4.ᏑKind);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("kind"), obj.ᏑKind, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_TypedLocalObjectReference.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<@string> objΔ3, ж<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.PathSegmentName(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_TypedLocalObjectReference.func6")] ж<@string> (ж<TypedLocalObjectReference> oldObjΔ6) => oldObjΔ6.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), obj.ᏑName, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_Workload(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<Workload> obj, ж<Workload> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_Workload.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<v1.ObjectMeta> objΔ1, ж<v1.ObjectMeta> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1.OrTypedNil(), oldObjΔ1.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, validation.Validate_ObjectMeta(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Workload.func2")] ж<v1.ObjectMeta> (ж<Workload> oldObjΔ2) => oldObjΔ2.ᏑObjectMeta);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("metadata"), obj.ᏑObjectMeta, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_Workload.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<WorkloadSpec> objΔ2, ж<WorkloadSpec> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ2.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_WorkloadSpec(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Workload.func4")] ж<WorkloadSpec> (ж<Workload> oldObjΔ4) => oldObjΔ4.ᏑSpec);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("spec"), obj.ᏑSpec, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupDisruptionMode_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupDisruptionMode_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupDisruptionMode_ = validate.NewUnionMembership(validate.NewUnionMember("single"), validate.NewUnionMember("all")); }

public static field.ErrorList /*errs*/ Validate_WorkloadCompositePodGroupDisruptionMode(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadCompositePodGroupDisruptionMode> Ꮡobj, ж<WorkloadCompositePodGroupDisruptionMode> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupDisruptionMode_,
            [GoFunc("Validate_WorkloadCompositePodGroupDisruptionMode.func1")] (ж<WorkloadCompositePodGroupDisruptionMode> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Single != nil;
            },
            [GoFunc("Validate_WorkloadCompositePodGroupDisruptionMode.func2")] (ж<WorkloadCompositePodGroupDisruptionMode> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.All != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadCompositePodGroupDisruptionMode.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<WorkloadCompositePodGroupSingleDisruptionMode> objΔ3, ж<WorkloadCompositePodGroupSingleDisruptionMode> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadCompositePodGroupDisruptionMode.func4")] ж<WorkloadCompositePodGroupSingleDisruptionMode> (ж<WorkloadCompositePodGroupDisruptionMode> oldObjΔ2) => oldObjΔ2.Single);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("single"), obj.Single, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_WorkloadCompositePodGroupDisruptionMode.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<WorkloadCompositePodGroupAllDisruptionMode> objΔ4, ж<WorkloadCompositePodGroupAllDisruptionMode> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadCompositePodGroupDisruptionMode.func6")] ж<WorkloadCompositePodGroupAllDisruptionMode> (ж<WorkloadCompositePodGroupDisruptionMode> oldObjΔ4) => oldObjΔ4.All);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("all"), obj.All, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_WorkloadCompositePodGroupGangSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡobj, ж<WorkloadCompositePodGroupGangSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadCompositePodGroupGangSchedulingPolicy.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<int32> objΔ1, ж<int32> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.Minimum(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, (int32)1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadCompositePodGroupGangSchedulingPolicy.func2")] ж<int32> (ж<WorkloadCompositePodGroupGangSchedulingPolicy> oldObjΔ2) => oldObjΔ2.MinGroupCount);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("minGroupCount"), obj.MinGroupCount, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_WorkloadCompositePodGroupSchedulingConstraints(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡobj, ж<WorkloadCompositePodGroupSchedulingConstraints> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadCompositePodGroupSchedulingConstraints.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<TopologyConstraint> objΔ1, slice<TopologyConstraint> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.EachValSliceVal<TopologyConstraint>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, default, default, new validate.ValidateFunc<ж<TopologyConstraint>>(Validate_TopologyConstraint)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadCompositePodGroupSchedulingConstraints.func2")] slice<TopologyConstraint> (ж<WorkloadCompositePodGroupSchedulingConstraints> oldObjΔ2) => oldObjΔ2.Topology);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("topology"), obj.Topology, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupSchedulingPolicy_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupSchedulingPolicy_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupSchedulingPolicy_ = validate.NewUnionMembership(validate.NewUnionMember("basic"), validate.NewUnionMember("gang")); }

public static field.ErrorList /*errs*/ Validate_WorkloadCompositePodGroupSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡobj, ж<WorkloadCompositePodGroupSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadCompositePodGroupSchedulingPolicy_,
            [GoFunc("Validate_WorkloadCompositePodGroupSchedulingPolicy.func1")] (ж<WorkloadCompositePodGroupSchedulingPolicy> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Basic != nil;
            },
            [GoFunc("Validate_WorkloadCompositePodGroupSchedulingPolicy.func2")] (ж<WorkloadCompositePodGroupSchedulingPolicy> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.Gang != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadCompositePodGroupSchedulingPolicy.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<WorkloadCompositePodGroupBasicSchedulingPolicy> objΔ3, ж<WorkloadCompositePodGroupBasicSchedulingPolicy> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadCompositePodGroupSchedulingPolicy.func4")] ж<WorkloadCompositePodGroupBasicSchedulingPolicy> (ж<WorkloadCompositePodGroupSchedulingPolicy> oldObjΔ2) => oldObjΔ2.Basic);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("basic"), obj.Basic, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_WorkloadCompositePodGroupSchedulingPolicy.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<WorkloadCompositePodGroupGangSchedulingPolicy> objΔ4, ж<WorkloadCompositePodGroupGangSchedulingPolicy> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_WorkloadCompositePodGroupGangSchedulingPolicy(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadCompositePodGroupSchedulingPolicy.func6")] ж<WorkloadCompositePodGroupGangSchedulingPolicy> (ж<WorkloadCompositePodGroupSchedulingPolicy> oldObjΔ4) => oldObjΔ4.Gang);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("gang"), obj.Gang, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupDisruptionMode_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupDisruptionMode_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupDisruptionMode_ = validate.NewUnionMembership(validate.NewUnionMember("single"), validate.NewUnionMember("all")); }

public static field.ErrorList /*errs*/ Validate_WorkloadPodGroupDisruptionMode(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadPodGroupDisruptionMode> Ꮡobj, ж<WorkloadPodGroupDisruptionMode> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupDisruptionMode_,
            [GoFunc("Validate_WorkloadPodGroupDisruptionMode.func1")] (ж<WorkloadPodGroupDisruptionMode> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Single != nil;
            },
            [GoFunc("Validate_WorkloadPodGroupDisruptionMode.func2")] (ж<WorkloadPodGroupDisruptionMode> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.All != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadPodGroupDisruptionMode.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<WorkloadPodGroupSingleDisruptionMode> objΔ3, ж<WorkloadPodGroupSingleDisruptionMode> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupDisruptionMode.func4")] ж<WorkloadPodGroupSingleDisruptionMode> (ж<WorkloadPodGroupDisruptionMode> oldObjΔ2) => oldObjΔ2.Single);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("single"), obj.Single, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_WorkloadPodGroupDisruptionMode.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<WorkloadPodGroupAllDisruptionMode> objΔ4, ж<WorkloadPodGroupAllDisruptionMode> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupDisruptionMode.func6")] ж<WorkloadPodGroupAllDisruptionMode> (ж<WorkloadPodGroupDisruptionMode> oldObjΔ4) => oldObjΔ4.All);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("all"), obj.All, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_WorkloadPodGroupGangSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡobj, ж<WorkloadPodGroupGangSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadPodGroupGangSchedulingPolicy.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<int32> objΔ1, ж<int32> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.Minimum(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, (int32)1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupGangSchedulingPolicy.func2")] ж<int32> (ж<WorkloadPodGroupGangSchedulingPolicy> oldObjΔ2) => oldObjΔ2.MinCount);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("minCount"), obj.MinCount, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupResourceClaim_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupResourceClaim_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupResourceClaim_ = validate.NewUnionMembership(validate.NewUnionMember("resourceClaimName"), validate.NewUnionMember("resourceClaimTemplateName")); }

public static field.ErrorList /*errs*/ Validate_WorkloadPodGroupResourceClaim(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadPodGroupResourceClaim> Ꮡobj, ж<WorkloadPodGroupResourceClaim> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupResourceClaim_,
            [GoFunc("Validate_WorkloadPodGroupResourceClaim.func1")] (ж<WorkloadPodGroupResourceClaim> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.ResourceClaimName != nil;
            },
            [GoFunc("Validate_WorkloadPodGroupResourceClaim.func2")] (ж<WorkloadPodGroupResourceClaim> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.ResourceClaimTemplateName != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadPodGroupResourceClaim.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ3, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.ShortName(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupResourceClaim.func4")] ж<@string> (ж<WorkloadPodGroupResourceClaim> oldObjΔ2) => oldObjΔ2.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), Ꮡobj.ᏑName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_WorkloadPodGroupResourceClaim.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<@string> objΔ4, ж<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ4 == oldObjΔ3 || (objΔ4 != nil && oldObjΔ3 != nil && objΔ4.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.LongName(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupResourceClaim.func6")] ж<@string> (ж<WorkloadPodGroupResourceClaim> oldObjΔ4) => oldObjΔ4.ResourceClaimName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaimName"), obj.ResourceClaimName, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_WorkloadPodGroupResourceClaim.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<@string> objΔ5, ж<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ5 == oldObjΔ5 || (objΔ5 != nil && oldObjΔ5 != nil && objΔ5.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.LongName(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupResourceClaim.func8")] ж<@string> (ж<WorkloadPodGroupResourceClaim> oldObjΔ6) => oldObjΔ6.ResourceClaimTemplateName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("resourceClaimTemplateName"), obj.ResourceClaimTemplateName, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_WorkloadPodGroupSchedulingConstraints(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadPodGroupSchedulingConstraints> Ꮡobj, ж<WorkloadPodGroupSchedulingConstraints> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadPodGroupSchedulingConstraints.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, slice<TopologyConstraint> objΔ1, slice<TopologyConstraint> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ1, oldObjΔ1)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, 1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            {
                var e = validate.EachValSliceVal<TopologyConstraint>(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1, default, default, new validate.ValidateFunc<ж<TopologyConstraint>>(Validate_TopologyConstraint)); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupSchedulingConstraints.func2")] slice<TopologyConstraint> (ж<WorkloadPodGroupSchedulingConstraints> oldObjΔ2) => oldObjΔ2.Topology);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("topology"), obj.Topology, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupSchedulingPolicy_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupSchedulingPolicy_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupSchedulingPolicy_ = validate.NewUnionMembership(validate.NewUnionMember("basic"), validate.NewUnionMember("gang")); }

public static field.ErrorList /*errs*/ Validate_WorkloadPodGroupSchedulingPolicy(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadPodGroupSchedulingPolicy> Ꮡobj, ж<WorkloadPodGroupSchedulingPolicy> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadPodGroupSchedulingPolicy_,
            [GoFunc("Validate_WorkloadPodGroupSchedulingPolicy.func1")] (ж<WorkloadPodGroupSchedulingPolicy> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return objΔ1.Basic != nil;
            },
            [GoFunc("Validate_WorkloadPodGroupSchedulingPolicy.func2")] (ж<WorkloadPodGroupSchedulingPolicy> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return objΔ2.Gang != nil;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadPodGroupSchedulingPolicy.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<WorkloadPodGroupBasicSchedulingPolicy> objΔ3, ж<WorkloadPodGroupBasicSchedulingPolicy> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupSchedulingPolicy.func4")] ж<WorkloadPodGroupBasicSchedulingPolicy> (ж<WorkloadPodGroupSchedulingPolicy> oldObjΔ2) => oldObjΔ2.Basic);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("basic"), obj.Basic, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_WorkloadPodGroupSchedulingPolicy.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<WorkloadPodGroupGangSchedulingPolicy> objΔ4, ж<WorkloadPodGroupGangSchedulingPolicy> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4.OrTypedNil(), oldObjΔ3.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.OptionalPointer(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_WorkloadPodGroupGangSchedulingPolicy(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadPodGroupSchedulingPolicy.func6")] ж<WorkloadPodGroupGangSchedulingPolicy> (ж<WorkloadPodGroupSchedulingPolicy> oldObjΔ4) => oldObjΔ4.Gang);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("gang"), obj.Gang, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_WorkloadReference(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadReference> obj, ж<WorkloadReference> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadReference.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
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
                var e = validate.LongName(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                }
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadReference.func2")] ж<@string> (ж<WorkloadReference> oldObjΔ2) => oldObjΔ2.ᏑWorkloadName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("workloadName"), obj.ᏑWorkloadName, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_WorkloadReference.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<@string> objΔ2, ж<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ShortName(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadReference.func4")] ж<@string> (ж<WorkloadReference> oldObjΔ4) => oldObjΔ4.ᏑTemplateName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("templateName"), obj.ᏑTemplateName, oldVal, oldObj != nil));
    }

    return errs;
}

internal static ж<validate.UnionMembership> unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadSpec_;
internal static void initᴛunionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadSpec_() { unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadSpec_ = validate.NewUnionMembership(validate.NewUnionMember("podGroupTemplates"), validate.NewUnionMember("compositePodGroupTemplates")); }

public static field.ErrorList /*errs*/ Validate_WorkloadSpec(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<WorkloadSpec> Ꮡobj, ж<WorkloadSpec> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var e = validate.Union(ctx, op, fldPath, Ꮡobj, oldObj, unionMembershipFor_k8s_io_api_scheduling_v1alpha3_WorkloadSpec_,
            [GoFunc("Validate_WorkloadSpec.func1")] (ж<WorkloadSpec> objΔ1) => {
                if (objΔ1 == nil) {
                    return false;
                }
                return len(objΔ1.PodGroupTemplates) != 0;
            },
            [GoFunc("Validate_WorkloadSpec.func2")] (ж<WorkloadSpec> objΔ2) => {
                if (objΔ2 == nil) {
                    return false;
                }
                return len(objΔ2.CompositePodGroupTemplates) != 0;
            }); if (len(e) != 0) {
            errs = appendꓸꓸꓸ(errs, e);
        }
    }

    {
        var opʗ1 = op;
        [GoFunc("Validate_WorkloadSpec.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<TypedLocalObjectReference> objΔ3, ж<TypedLocalObjectReference> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ3 == oldObjΔ1 || (objΔ3 != nil && oldObjΔ1 != nil && objΔ3.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.Immutable(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalPointer(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_TypedLocalObjectReference(ctx, opʗ1, fldPathΔ1, objΔ3, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadSpec.func4")] ж<TypedLocalObjectReference> (ж<WorkloadSpec> oldObjΔ2) => oldObjΔ2.ControllerRef);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("controllerRef"), obj.ControllerRef, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_WorkloadSpec.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, slice<PodGroupTemplate> objΔ4, slice<PodGroupTemplate> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4, oldObjΔ3)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.MaxItems(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3, 8).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.OptionalSlice(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.ValSliceUpdate(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3,
                    [GoFunc("Validate_WorkloadSpec.func5.1")] (ж<PodGroupTemplate> a, ж<PodGroupTemplate> b) => a.Name == b.Name, validate.NoAddItem, validate.NoRemoveItem).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3,
                    [GoFunc("Validate_WorkloadSpec.func5.2")] (ж<PodGroupTemplate> a, ж<PodGroupTemplate> b) => a.Name == b.Name); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            {
                var e = validate.EachValSliceVal<PodGroupTemplate>(ctx, opʗ2, fldPathΔ2, objΔ4, oldObjΔ3,
                    [GoFunc("Validate_WorkloadSpec.func5.3")] (ж<PodGroupTemplate> a, ж<PodGroupTemplate> b) => a.Name == b.Name, new validate.MatchFunc<ж<PodGroupTemplate>>(validate.SemanticDeepEqual<ж<PodGroupTemplate>>), new validate.ValidateFunc<ж<PodGroupTemplate>>(Validate_PodGroupTemplate)); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadSpec.func6")] slice<PodGroupTemplate> (ж<WorkloadSpec> oldObjΔ4) => oldObjΔ4.PodGroupTemplates);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("podGroupTemplates"), obj.PodGroupTemplates, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_WorkloadSpec.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, slice<CompositePodGroupTemplate> objΔ5, slice<CompositePodGroupTemplate> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ5, oldObjΔ5)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.IfOption<slice<CompositePodGroupTemplate>>(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5, "CompositePodGroup", false, validate.ForbiddenSlice<CompositePodGroupTemplate>).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<slice<CompositePodGroupTemplate>>(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5, "CompositePodGroup", false, validate.OptionalSlice<CompositePodGroupTemplate>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.IfOption<slice<CompositePodGroupTemplate>>(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5, "CompositePodGroup", true, validate.OptionalSlice<CompositePodGroupTemplate>).MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.MaxItems(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5, 8).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            {
                var e = validate.ValSliceUpdate(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5,
                    [GoFunc("Validate_WorkloadSpec.func7.1")] (ж<CompositePodGroupTemplate> a, ж<CompositePodGroupTemplate> b) => a.Name == b.Name, validate.NoAddItem, validate.NoRemoveItem).MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.ValSliceUnique(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5,
                    [GoFunc("Validate_WorkloadSpec.func7.2")] (ж<CompositePodGroupTemplate> a, ж<CompositePodGroupTemplate> b) => a.Name == b.Name); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            {
                var e = validate.EachValSliceVal<CompositePodGroupTemplate>(ctx, opʗ3, fldPathΔ3, objΔ5, oldObjΔ5,
                    [GoFunc("Validate_WorkloadSpec.func7.3")] (ж<CompositePodGroupTemplate> a, ж<CompositePodGroupTemplate> b) => a.Name == b.Name, new validate.MatchFunc<ж<CompositePodGroupTemplate>>(validate.SemanticDeepEqual<ж<CompositePodGroupTemplate>>), new validate.ValidateFunc<ж<CompositePodGroupTemplate>>(Validate_CompositePodGroupTemplate)); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_WorkloadSpec.func8")] slice<CompositePodGroupTemplate> (ж<WorkloadSpec> oldObjΔ6) => oldObjΔ6.CompositePodGroupTemplates);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("compositePodGroupTemplates"), obj.CompositePodGroupTemplates, oldVal, oldObj != nil));
    }

    return errs;
}

} // end v1alpha3_package
