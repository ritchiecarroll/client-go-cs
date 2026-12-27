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

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1;

using context = context_package;
using equality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using @safe = global::go.k8s.io.apimachinery.pkg.api.safe_package;
using validate = global::go.k8s.io.apimachinery.pkg.api.validate_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.apimachinery.third_party.forked.golang;

partial class validation_package {

public static field.ErrorList /*errs*/ Validate_Condition(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<v1.Condition> obj, ж<v1.Condition> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_Condition.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Condition.func2")] ж<@string> (ж<v1.Condition> oldObjΔ2) => oldObjΔ2.ᏑType);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("type"), obj.ᏑType, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_Condition.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<v1.ConditionStatus> objΔ2, ж<v1.ConditionStatus> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            errsΔ2 = appendꓸꓸꓸ(errsΔ2, Validate_ConditionStatus(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3));
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Condition.func4")] ж<v1.ConditionStatus> (ж<v1.Condition> oldObjΔ4) => oldObjΔ4.ᏑStatus);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("status"), obj.ᏑStatus, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_Condition.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<int64> objΔ3, ж<int64> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalValue(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            {
                var e = validate.Minimum(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5, (int64)0).MarkAlpha(); if (len(e) != 0) {
                    errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                }
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Condition.func6")] ж<int64> (ж<v1.Condition> oldObjΔ6) => oldObjΔ6.ᏑObservedGeneration);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("observedGeneration"), obj.ᏑObservedGeneration, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_Condition.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, ж<v1.Time> objΔ4, ж<v1.Time> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4.OrTypedNil(), oldObjΔ7.OrTypedNil())) {
                    return default;
                }
            }
            var e = ValidateCustom_Condition_LastTransitionTime(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkAlpha(); if (len(e) != 0) {
                errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Condition.func8")] ж<v1.Time> (ж<v1.Condition> oldObjΔ8) => oldObjΔ8.ᏑLastTransitionTime);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("lastTransitionTime"), obj.ᏑLastTransitionTime, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_Condition.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, ж<@string> objΔ5, ж<@string> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (objΔ5 == oldObjΔ9 || (objΔ5 != nil && oldObjΔ9 != nil && objΔ5.Value == oldObjΔ9.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.RequiredValue(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ5;
            }
            {
                var e = validate.MaxBytes(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9, 1024).MarkAlpha(); if (len(e) != 0) {
                    errsΔ5 = appendꓸꓸꓸ(errsΔ5, e);
                }
            }
            return errsΔ5;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_Condition.func10")] ж<@string> (ж<v1.Condition> oldObjΔ10) => oldObjΔ10.ᏑReason);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("reason"), obj.ᏑReason, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<v1.ConditionStatus> symbolsForConditionStatus;
internal static void initᴛsymbolsForConditionStatus() { symbolsForConditionStatus = sets.New<v1.ConditionStatus>(v1.ConditionFalse, v1.ConditionTrue, v1.ConditionUnknown); }

public static field.ErrorList /*errs*/ Validate_ConditionStatus(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<v1.ConditionStatus> obj, ж<v1.ConditionStatus> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForConditionStatus, default).MarkAlpha(); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_ManagedFieldsEntry(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<v1.ManagedFieldsEntry> obj, ж<v1.ManagedFieldsEntry> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_ManagedFieldsEntry.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<v1.ManagedFieldsOperationType> objΔ1, ж<v1.ManagedFieldsOperationType> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            errsΔ1 = appendꓸꓸꓸ(errsΔ1, Validate_ManagedFieldsOperationType(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1));
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ManagedFieldsEntry.func2")] ж<v1.ManagedFieldsOperationType> (ж<v1.ManagedFieldsEntry> oldObjΔ2) => oldObjΔ2.ᏑOperation);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("operation"), obj.ᏑOperation, oldVal, oldObj != nil));
    }

    return errs;
}

internal static sets.Set<v1.ManagedFieldsOperationType> symbolsForManagedFieldsOperationType;
internal static void initᴛsymbolsForManagedFieldsOperationType() { symbolsForManagedFieldsOperationType = sets.New<v1.ManagedFieldsOperationType>(v1.ManagedFieldsOperationApply, v1.ManagedFieldsOperationUpdate); }

public static field.ErrorList /*errs*/ Validate_ManagedFieldsOperationType(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<v1.ManagedFieldsOperationType> obj, ж<v1.ManagedFieldsOperationType> oldObj) {
    field.ErrorList errs = default;

    var e = validate.Enum(ctx, op, fldPath, obj, oldObj, symbolsForManagedFieldsOperationType, default).MarkAlpha(); if (len(e) != 0) {
        errs = appendꓸꓸꓸ(errs, e);
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_ObjectMeta(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<v1.ObjectMeta> Ꮡobj, ж<v1.ObjectMeta> oldObj) {
    field.ErrorList errs = default;
    ref var obj = ref Ꮡobj.DerefOrNull();

    {
        var opʗ1 = op;
        [GoFunc("Validate_ObjectMeta.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<types.UID> objΔ1, ж<types.UID> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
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
            [GoFunc("Validate_ObjectMeta.func2")] ж<types.UID> (ж<v1.ObjectMeta> oldObjΔ2) => oldObjΔ2.ᏑUID);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("uid"), Ꮡobj.ᏑUID, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_ObjectMeta.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<int64> objΔ2, ж<int64> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            {
                var e = validate.Minimum(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3, (int64)0).MarkAlpha(); if (len(e) != 0) {
                    errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                }
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ObjectMeta.func4")] ж<int64> (ж<v1.ObjectMeta> oldObjΔ4) => oldObjΔ4.ᏑGeneration);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("generation"), Ꮡobj.ᏑGeneration, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_ObjectMeta.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<v1.Time> objΔ3, ж<v1.Time> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ3.OrTypedNil(), oldObjΔ5.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.Immutable(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ObjectMeta.func6")] ж<v1.Time> (ж<v1.ObjectMeta> oldObjΔ6) => oldObjΔ6.ᏑCreationTimestamp);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("creationTimestamp"), Ꮡobj.ᏑCreationTimestamp, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_ObjectMeta.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, ж<v1.Time> objΔ4, ж<v1.Time> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ4.OrTypedNil(), oldObjΔ7.OrTypedNil())) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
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
            [GoFunc("Validate_ObjectMeta.func8")] ж<v1.Time> (ж<v1.ObjectMeta> oldObjΔ8) => oldObjΔ8.DeletionTimestamp);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("deletionTimestamp"), obj.DeletionTimestamp, oldVal, oldObj != nil));
    }

    {
        var opʗ5 = op;
        [GoFunc("Validate_ObjectMeta.func9")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ5, ж<int64> objΔ5, ж<int64> oldObjΔ9, bool oldValueCorrelated) {
            field.ErrorList errsΔ5 = default;
            if (oldValueCorrelated && opʗ5.Type == operation.Update) {
                if (objΔ5 == oldObjΔ9 || (objΔ5 != nil && oldObjΔ9 != nil && objΔ5.Value == oldObjΔ9.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalPointer(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            {
                var e = validate.Immutable(ctx, opʗ5, fldPathΔ5, objΔ5, oldObjΔ9).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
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
            [GoFunc("Validate_ObjectMeta.func10")] ж<int64> (ж<v1.ObjectMeta> oldObjΔ10) => oldObjΔ10.DeletionGracePeriodSeconds);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("deletionGracePeriodSeconds"), obj.DeletionGracePeriodSeconds, oldVal, oldObj != nil));
    }

    {
        var opʗ6 = op;
        [GoFunc("Validate_ObjectMeta.func11")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ6, slice<v1.OwnerReference> objΔ6, slice<v1.OwnerReference> oldObjΔ11, bool oldValueCorrelated) {
            field.ErrorList errsΔ6 = default;
            if (oldValueCorrelated && opʗ6.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ6, oldObjΔ11)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ6;
            }
            {
                var e = validate.EachValSliceVal<v1.OwnerReference>(ctx, opʗ6, fldPathΔ6, objΔ6, oldObjΔ11, default, default, new validate.ValidateFunc<ж<v1.OwnerReference>>(Validate_OwnerReference)); if (len(e) != 0) {
                    errsΔ6 = appendꓸꓸꓸ(errsΔ6, e);
                }
            }
            return errsΔ6;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ObjectMeta.func12")] slice<v1.OwnerReference> (ж<v1.ObjectMeta> oldObjΔ12) => oldObjΔ12.OwnerReferences);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("ownerReferences"), obj.OwnerReferences, oldVal, oldObj != nil));
    }

    {
        var opʗ7 = op;
        [GoFunc("Validate_ObjectMeta.func13")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ7, slice<v1.ManagedFieldsEntry> objΔ7, slice<v1.ManagedFieldsEntry> oldObjΔ13, bool oldValueCorrelated) {
            field.ErrorList errsΔ7 = default;
            if (oldValueCorrelated && opʗ7.Type == operation.Update) {
                if (equality.Semantic.ΔEqualities.DeepEqual(objΔ7, oldObjΔ13)) {
                    return default;
                }
            }
            var earlyReturn = false;
            {
                var e = validate.OptionalSlice(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                    earlyReturn = true;
                }
            }
            if (earlyReturn) {
                return errsΔ7;
            }
            {
                var e = validate.EachValSliceVal<v1.ManagedFieldsEntry>(ctx, opʗ7, fldPathΔ7, objΔ7, oldObjΔ13, default, default, new validate.ValidateFunc<ж<v1.ManagedFieldsEntry>>(Validate_ManagedFieldsEntry)); if (len(e) != 0) {
                    errsΔ7 = appendꓸꓸꓸ(errsΔ7, e);
                }
            }
            return errsΔ7;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_ObjectMeta.func14")] slice<v1.ManagedFieldsEntry> (ж<v1.ObjectMeta> oldObjΔ14) => oldObjΔ14.ManagedFields);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("managedFields"), obj.ManagedFields, oldVal, oldObj != nil));
    }

    return errs;
}

public static field.ErrorList /*errs*/ Validate_OwnerReference(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<v1.OwnerReference> obj, ж<v1.OwnerReference> oldObj) {
    field.ErrorList errs = default;

    {
        var opʗ1 = op;
        [GoFunc("Validate_OwnerReference.func1")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ1, ж<@string> objΔ1, ж<@string> oldObjΔ1, bool oldValueCorrelated) {
            field.ErrorList errsΔ1 = default;
            if (oldValueCorrelated && opʗ1.Type == operation.Update) {
                if (objΔ1 == oldObjΔ1 || (objΔ1 != nil && oldObjΔ1 != nil && objΔ1.Value == oldObjΔ1.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ1, fldPathΔ1, objΔ1, oldObjΔ1).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ1 = appendꓸꓸꓸ(errsΔ1, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ1;
            }
            return errsΔ1;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_OwnerReference.func2")] ж<@string> (ж<v1.OwnerReference> oldObjΔ2) => oldObjΔ2.ᏑAPIVersion);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("apiVersion"), obj.ᏑAPIVersion, oldVal, oldObj != nil));
    }

    {
        var opʗ2 = op;
        [GoFunc("Validate_OwnerReference.func3")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ2, ж<@string> objΔ2, ж<@string> oldObjΔ3, bool oldValueCorrelated) {
            field.ErrorList errsΔ2 = default;
            if (oldValueCorrelated && opʗ2.Type == operation.Update) {
                if (objΔ2 == oldObjΔ3 || (objΔ2 != nil && oldObjΔ3 != nil && objΔ2.Value == oldObjΔ3.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ2, fldPathΔ2, objΔ2, oldObjΔ3).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ2 = appendꓸꓸꓸ(errsΔ2, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ2;
            }
            return errsΔ2;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_OwnerReference.func4")] ж<@string> (ж<v1.OwnerReference> oldObjΔ4) => oldObjΔ4.ᏑKind);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("kind"), obj.ᏑKind, oldVal, oldObj != nil));
    }

    {
        var opʗ3 = op;
        [GoFunc("Validate_OwnerReference.func5")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ3, ж<@string> objΔ3, ж<@string> oldObjΔ5, bool oldValueCorrelated) {
            field.ErrorList errsΔ3 = default;
            if (oldValueCorrelated && opʗ3.Type == operation.Update) {
                if (objΔ3 == oldObjΔ5 || (objΔ3 != nil && oldObjΔ5 != nil && objΔ3.Value == oldObjΔ5.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ3, fldPathΔ3, objΔ3, oldObjΔ5).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ3 = appendꓸꓸꓸ(errsΔ3, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ3;
            }
            return errsΔ3;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_OwnerReference.func6")] ж<@string> (ж<v1.OwnerReference> oldObjΔ6) => oldObjΔ6.ᏑName);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("name"), obj.ᏑName, oldVal, oldObj != nil));
    }

    {
        var opʗ4 = op;
        [GoFunc("Validate_OwnerReference.func7")] field.ErrorList /*errs*/ fn(ж<field.Path> fldPathΔ4, ж<types.UID> objΔ4, ж<types.UID> oldObjΔ7, bool oldValueCorrelated) {
            field.ErrorList errsΔ4 = default;
            if (oldValueCorrelated && opʗ4.Type == operation.Update) {
                if (objΔ4 == oldObjΔ7 || (objΔ4 != nil && oldObjΔ7 != nil && objΔ4.Value == oldObjΔ7.Value)) {
                    return default;
                }
            }
            var earlyReturn = false;
            var e = validate.RequiredValue(ctx, opʗ4, fldPathΔ4, objΔ4, oldObjΔ7).MarkAlpha().MarkShortCircuit(); if (len(e) != 0) {
                errsΔ4 = appendꓸꓸꓸ(errsΔ4, e);
                earlyReturn = true;
            }
            if (earlyReturn) {
                return errsΔ4;
            }
            return errsΔ4;
        }
        var oldVal = @safe.Field(oldObj,
            [GoFunc("Validate_OwnerReference.func8")] ж<types.UID> (ж<v1.OwnerReference> oldObjΔ8) => oldObjΔ8.ᏑUID);
        errs = appendꓸꓸꓸ(errs, fn(fldPath.Child("uid"), obj.ᏑUID, oldVal, oldObj != nil));
    }

    return errs;
}

} // end validation_package
