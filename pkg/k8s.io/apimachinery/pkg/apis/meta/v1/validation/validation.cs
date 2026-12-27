/*
Copyright 2015 The Kubernetes Authors.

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
using fmt = fmt_package;
using regexp = regexp_package;
using unicode = unicode_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using validation = global::go.k8s.io.apimachinery.pkg.util.validation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using ptr = global::go.k8s.io.utils.ptr_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.utils;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸManagedFieldsValidationOption = variadic<validation_package.ManagedFieldsValidationOption>;

partial class validation_package {

partial struct LabelSelectorValidationOptions {
    public bool AllowInvalidLabelValueInSelector;
    public bool AllowUnknownOperatorInRequirement;
}

public static bool LabelSelectorHasInvalidLabelValue(ж<metav1.LabelSelector> Ꮡps) {
    ref var ps = ref Ꮡps.DerefOrNull();

    if (Ꮡps == nil) {
        return false;
    }
    foreach (var (_, e) in range(ps.MatchExpressions)) {
        foreach (var (_, v) in range(e.Values)) {
            if (len(validation.IsValidLabelValue(v)) > 0) {
                return true;
            }
        }
    }
    return false;
}

public static field.ErrorList ValidateLabelSelector(ж<metav1.LabelSelector> Ꮡps, LabelSelectorValidationOptions opts, ж<field.Path> fldPath) {
    ref var ps = ref Ꮡps.DerefOrNull();

    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (Ꮡps == nil) {
        return allErrs;
    }
    var evalᴛ1 = fldPath.Child("matchLabels");
    allErrs = appendꓸꓸꓸ(allErrs, ValidateLabels(ps.MatchLabels, evalᴛ1));
    foreach (var (i, expr) in range(ps.MatchExpressions)) {
        allErrs = appendꓸꓸꓸ(allErrs, ValidateLabelSelectorRequirement(expr, opts, fldPath.Child("matchExpressions").Index(i)));
    }
    return allErrs;
}

public static field.ErrorList ValidateLabelSelectorRequirement(metav1.LabelSelectorRequirement sr, LabelSelectorValidationOptions opts, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    var exprᴛ1 = sr.Operator;
    switch (ᐧ) {
    case {} when exprᴛ1 == metav1.LabelSelectorOpIn || exprᴛ1 == metav1.LabelSelectorOpNotIn: {
        if (len(sr.Values) == 0) {
            allErrs = append(allErrs, field.Required(fldPath.Child("values"), "must be specified when `operator` is 'In' or 'NotIn'"));
        }
        break;
    }
    case {} when exprᴛ1 == metav1.LabelSelectorOpExists || exprᴛ1 == metav1.LabelSelectorOpDoesNotExist: {
        if (len(sr.Values) > 0) {
            allErrs = append(allErrs, field.Forbidden(fldPath.Child("values"), "may not be specified when `operator` is 'Exists' or 'DoesNotExist'"));
        }
        break;
    }
    default: {
        if (!opts.AllowUnknownOperatorInRequirement) {
            allErrs = append(allErrs, field.Invalid(fldPath.Child("operator"), sr.Operator, "not a valid selector operator"));
        }
        break;
    }}

    allErrs = appendꓸꓸꓸ(allErrs, ValidateLabelName(sr.Key, fldPath.Child("key")));
    if (!opts.AllowInvalidLabelValueInSelector) {
        foreach (var (valueIndex, value) in range(sr.Values)) {
            foreach (var (_, msg) in range(validation.IsValidLabelValue(value))) {
                allErrs = append(allErrs, field.Invalid(fldPath.Child("values").Index(valueIndex), value, msg));
            }
        }
    }
    return allErrs;
}

public static field.ErrorList ValidateLabelName(@string labelName, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    foreach (var (_, msg) in range(validation.IsQualifiedName(labelName))) {
        allErrs = append(allErrs, field.Invalid(fldPath, labelName, msg).WithOrigin("format=k8s-label-key"));
    }
    return allErrs;
}

public static field.ErrorList ValidateLabels(map<@string, @string> labels, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    foreach (var (k, v) in labels) {
        allErrs = appendꓸꓸꓸ(allErrs, ValidateLabelName(k, fldPath));
        foreach (var (_, msg) in range(validation.IsValidLabelValue(v))) {
            allErrs = append(allErrs, field.Invalid(fldPath, v, msg).WithOrigin("format=k8s-label-value"));
        }
    }
    return allErrs;
}

partial struct FieldSelectorValidationOptions {
    public bool AllowUnknownOperatorInRequirement;
}

public static field.ErrorList ValidateFieldSelectorRequirement(metav1.FieldSelectorRequirement requirement, FieldSelectorValidationOptions opts, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());

    if (len(requirement.Key) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("key"), "must be specified"));
    }

    var exprᴛ1 = requirement.Operator;
    switch (ᐧ) {
    case {} when exprᴛ1 == metav1.FieldSelectorOpIn || exprᴛ1 == metav1.FieldSelectorOpNotIn: {
        if (len(requirement.Values) == 0) {
            allErrs = append(allErrs, field.Required(fldPath.Child("values"), "must be specified when `operator` is 'In' or 'NotIn'"));
        }
        break;
    }
    case {} when exprᴛ1 == metav1.FieldSelectorOpExists || exprᴛ1 == metav1.FieldSelectorOpDoesNotExist: {
        if (len(requirement.Values) > 0) {
            allErrs = append(allErrs, field.Forbidden(fldPath.Child("values"), "may not be specified when `operator` is 'Exists' or 'DoesNotExist'"));
        }
        break;
    }
    default: {
        if (!opts.AllowUnknownOperatorInRequirement) {
            allErrs = append(allErrs, field.Invalid(fldPath.Child("operator"), requirement.Operator, "not a valid selector operator"));
        }
        break;
    }}

    return allErrs;
}

public static field.ErrorList ValidateDeleteOptions(ж<metav1.DeleteOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (options.OrphanDependents != nil && options.PropagationPolicy != nil) {
        allErrs = append(allErrs, field.Invalid(field.NewPath("propagationPolicy"), options.PropagationPolicy.OrTypedNil(), "orphanDependents and deletionPropagation cannot be both set"));
    }
    if (options.PropagationPolicy != nil && options.PropagationPolicy.Value != metav1.DeletePropagationForeground && options.PropagationPolicy.Value != metav1.DeletePropagationBackground && options.PropagationPolicy.Value != metav1.DeletePropagationOrphan) {
        allErrs = append(allErrs, field.NotSupported(field.NewPath("propagationPolicy"), options.PropagationPolicy.OrTypedNil(), slice<@string>([(@string)metav1.DeletePropagationForeground, (@string)metav1.DeletePropagationBackground, (@string)metav1.DeletePropagationOrphan, "nil"])));
    }
    allErrs = appendꓸꓸꓸ(allErrs, ValidateDryRun(field.NewPath("dryRun"), options.DryRun));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateIgnoreStoreReadError(field.NewPath("ignoreStoreReadErrorWithClusterBreakingPotential"), Ꮡoptions));
    return allErrs;
}

public static field.ErrorList ValidateCreateOptions(ж<metav1.CreateOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    var evalᴛ1 = field.NewPath("fieldManager");
    allErrs = appendꓸꓸꓸ(allErrs, ValidateFieldManager(options.FieldManager, evalᴛ1));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateDryRun(field.NewPath("dryRun"), options.DryRun));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateFieldValidation(field.NewPath("fieldValidation"), options.FieldValidation));
    return allErrs;
}

public static field.ErrorList ValidateUpdateOptions(ж<metav1.UpdateOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    var evalᴛ1 = field.NewPath("fieldManager");
    allErrs = appendꓸꓸꓸ(allErrs, ValidateFieldManager(options.FieldManager, evalᴛ1));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateDryRun(field.NewPath("dryRun"), options.DryRun));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateFieldValidation(field.NewPath("fieldValidation"), options.FieldValidation));
    return allErrs;
}

public static field.ErrorList ValidatePatchOptions(ж<metav1.PatchOptions> Ꮡoptions, types.PatchType patchType) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    switch (ᐧ) {
    case {} when patchType == types.ApplyYAMLPatchType || patchType == types.ApplyCBORPatchType: {
        if (options.FieldManager == ""u8) {
            allErrs = append(allErrs, field.Required(field.NewPath("fieldManager"), "is required for apply patch"));
        }
        break;
    }
    default: {
        if (options.Force != nil) {
            allErrs = append(allErrs, field.Forbidden(field.NewPath("force"), "may not be specified for non-apply patch"));
        }
        break;
    }}

    var evalᴛ1 = field.NewPath("fieldManager");
    allErrs = appendꓸꓸꓸ(allErrs, ValidateFieldManager(options.FieldManager, evalᴛ1));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateDryRun(field.NewPath("dryRun"), options.DryRun));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateFieldValidation(field.NewPath("fieldValidation"), options.FieldValidation));
    return allErrs;
}

public static readonly ж<nint> ᏑFieldManagerMaxLength = new StaticBox<nint>(128);
public static ref nint FieldManagerMaxLength => ref ((StaticBox<nint>)ᏑFieldManagerMaxLength).ValueSlot;

public static field.ErrorList ValidateFieldManager(@string fieldManager, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (len(fieldManager) > FieldManagerMaxLength) {
        allErrs = append(allErrs, field.TooLong(fldPath, "", FieldManagerMaxLength));
    }
    foreach (var (i, r) in fieldManager) {
        if (!unicode.IsPrint(r)) {
            allErrs = append(allErrs, field.Invalid(fldPath, fieldManager, fmt.Sprintf("invalid character %#U (at position %d)"u8, r, i)));
        }
    }

    return allErrs;
}

internal static sets.String allowedDryRunValues = sets.NewString(metav1.DryRunAll);

public static field.ErrorList ValidateDryRun(ж<field.Path> fldPath, slice<@string> dryRun) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (!allowedDryRunValues.HasAll(dryRun.ꓸꓸꓸ)) {
        allErrs = append(allErrs, field.NotSupported(fldPath, dryRun, allowedDryRunValues.List()));
    }
    return allErrs;
}

internal static sets.String allowedFieldValidationValues = sets.NewString("", metav1.FieldValidationIgnore, metav1.FieldValidationWarn, metav1.FieldValidationStrict);

public static field.ErrorList ValidateFieldValidation(ж<field.Path> fldPath, @string fieldValidation) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (!allowedFieldValidationValues.Has(fieldValidation)) {
        allErrs = append(allErrs, field.NotSupported(fldPath, fieldValidation, allowedFieldValidationValues.List()));
    }
    return allErrs;
}

public static readonly @string UninitializedStatusUpdateErrorMsg = @"must not update status when the object is uninitialized"u8;

public static field.ErrorList ValidateTableOptions(ж<metav1.TableOptions> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    field.ErrorList allErrs = default;
    var exprᴛ1 = opts.IncludeObject;
    switch (ᐧ) {
    case {} when exprᴛ1 == metav1.IncludeMetadata || exprᴛ1 == metav1.IncludeNone || exprᴛ1 == metav1.IncludeObject || exprᴛ1 == (metav1.IncludeObjectPolicy)(""u8): {
        break;
    }
    default: {
        allErrs = append(allErrs, field.Invalid(field.NewPath("includeObject"), opts.IncludeObject, "must be 'Metadata', 'Object', 'None', or empty"));
        break;
    }}

    return allErrs;
}

public static UntypedInt MaxSubresourceNameLength => 256;

partial struct ManagedFieldsValidationOption /*num:nint*/;

public static ManagedFieldsValidationOption CoveredByDeclarative => /* iota + 1 */ 1;

public static field.ErrorList ValidateManagedFields(slice<metav1.ManagedFieldsEntry> fieldsList, ж<field.Path> fldPath, params ꓸꓸꓸManagedFieldsValidationOption optsʗp) {
    var opts = optsʗp.sslice();

    var coveredByDeclarative = false;
    foreach (var (_, opt) in range(opts)) {
        if (opt == CoveredByDeclarative) {
            coveredByDeclarative = true;
        }
    }
    field.ErrorList allErrs = default;
    foreach (var (i, fields) in range(fieldsList)) {
        var fldPathΔ1 = fldPath.Index(i);
        var exprᴛ1 = fields.Operation;
        switch (ᐧ) {
        case {} when exprᴛ1 == (metav1.ManagedFieldsOperationType)(""u8): {
            var err = field.Required(fldPathΔ1.Child("operation"), "must not be empty");
            if (coveredByDeclarative) {
                err = err.MarkCoveredByDeclarative();
            }
            allErrs = append(allErrs, err);
            break;
        }
        case {} when exprᴛ1 == metav1.ManagedFieldsOperationApply || exprᴛ1 == metav1.ManagedFieldsOperationUpdate: {
            break;
        }
        default: {
            var err = field.NotSupported(fldPathΔ1.Child("operation"), fields.Operation, slice<metav1.ManagedFieldsOperationType>([metav1.ManagedFieldsOperationApply, metav1.ManagedFieldsOperationUpdate]));
            if (coveredByDeclarative) {
                err = err.MarkCoveredByDeclarative();
            }
            allErrs = append(allErrs, err);
            break;
        }}

        if (len(fields.FieldsType) > 0 && fields.FieldsType != "FieldsV1"u8) {
            allErrs = append(allErrs, field.Invalid(fldPathΔ1.Child("fieldsType"), fields.FieldsType, "must be `FieldsV1`"));
        }
        allErrs = appendꓸꓸꓸ(allErrs, ValidateFieldManager(fields.Manager, fldPathΔ1.Child("manager")));

        if (len(fields.Subresource) > MaxSubresourceNameLength) {
            allErrs = append(allErrs, field.TooLong(fldPathΔ1.Child("subresource"), "", MaxSubresourceNameLength));
        }
    }
    return allErrs;
}

public static field.ErrorList ValidateConditions(slice<metav1.Condition> conditions, ж<field.Path> fldPath) {
    field.ErrorList allErrs = default;

    var conditionTypeToFirstIndex = new map<@string, nint>{};
    foreach (var (i, condition) in range(conditions)) {
        var (_, ok) = conditionTypeToFirstIndex[condition.Type, ꟷ]; if (ok) {
            allErrs = append(allErrs, field.Duplicate(fldPath.Index(i), condition.Type).MarkCoveredByDeclarative());
        } else {
            conditionTypeToFirstIndex[condition.Type] = i;
        }

        allErrs = appendꓸꓸꓸ(allErrs, ValidateCondition(condition, fldPath.Index(i)));
    }

    return allErrs;
}

internal static sets.String validConditionStatuses = sets.NewString((@string)metav1.ConditionTrue, (@string)metav1.ConditionFalse, (@string)metav1.ConditionUnknown);

internal static UntypedInt maxReasonLen => /* 1 * 1024 */ 1024;
internal static UntypedInt maxMessageLen => /* 32 * 1024 */ 32768;

public static field.ErrorList ValidateCondition(metav1.Condition conditionʗp, ж<field.Path> fldPath) {
    ref var condition = ref heap(conditionʗp, out var Ꮡcondition);

    field.ErrorList allErrs = default;

    if (len(condition.Type) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("type"), "is required").MarkCoveredByDeclarative());
    } else {
        var evalᴛ1 = fldPath.Child("type");
        allErrs = appendꓸꓸꓸ(allErrs, ValidateLabelName(condition.Type, evalᴛ1));
    }

    if (len(condition.Status) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("status"), "").MarkCoveredByDeclarative());
    } else if (!validConditionStatuses.Has((@string)condition.Status)) {
        var evalᴛ2 = fldPath.Child("status");
        var evalᴛ3 = validConditionStatuses.List();
        allErrs = append(allErrs, field.NotSupported(evalᴛ2, condition.Status, evalᴛ3).MarkCoveredByDeclarative());
    }

    if (condition.ObservedGeneration < 0) {
        allErrs = append(allErrs, field.Invalid(fldPath.Child("observedGeneration"), condition.ObservedGeneration, "must be greater than or equal to zero").WithOrigin("minimum").MarkCoveredByDeclarative());
    }

    if (Ꮡcondition.ᏑLastTransitionTime.IsZero()) {
        allErrs = append(allErrs, field.Required(fldPath.Child("lastTransitionTime"), "").MarkCoveredByDeclarative());
    }

    if (len(condition.Reason) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("reason"), "").MarkCoveredByDeclarative());
    } else {
        foreach (var (_, currErr) in range(IsValidConditionReason(condition.Reason))) {
            allErrs = append(allErrs, field.Invalid(fldPath.Child("reason"), condition.Reason, currErr));
        }
        if (len(condition.Reason) > maxReasonLen) {
            allErrs = append(allErrs, field.TooLong(fldPath.Child("reason"), "", maxReasonLen).WithOrigin("maxBytes").MarkCoveredByDeclarative());
        }
    }

    if (len(condition.Message) > maxMessageLen) {
        allErrs = append(allErrs, field.TooLong(fldPath.Child("message"), "", maxMessageLen));
    }

    return allErrs;
}

internal static readonly @string conditionReasonFmt = "[A-Za-z]([A-Za-z0-9_,:]*[A-Za-z0-9_])?"u8;
internal static readonly @string conditionReasonErrMsg = "a condition reason must start with alphabetic character, optionally followed by a string of alphanumeric characters or '_,:', and must end with an alphanumeric character or '_'"u8;

internal static ж<regexp.Regexp> conditionReasonRegexp = regexp.MustCompile("^"u8 + conditionReasonFmt + "$"u8);

public static slice<@string> IsValidConditionReason(@string value) {
    if (!conditionReasonRegexp.MatchString(value)) {
        return slice<@string>([validation.RegexError(conditionReasonErrMsg, conditionReasonFmt, "my_name", "MY_NAME", "MyName", "ReasonA,ReasonB", "ReasonA:ReasonB")]);
    }
    return default;
}

public static field.ErrorList ValidateIgnoreStoreReadError(ж<field.Path> fldPath, ж<metav1.DeleteOptions> Ꮡoptions) {
    ref var options = ref Ꮡoptions.DerefOrNull();

    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    var enabled = ptr.Deref<bool>(options.IgnoreStoreReadErrorWithClusterBreakingPotential, false); if (!enabled) {
        return allErrs;
    }

    if (options.PropagationPolicy != nil) {
        allErrs = append(allErrs, field.Invalid(fldPath, true, "cannot be set together with .propagationPolicy"));
    }
    if (options.OrphanDependents != nil) {
        allErrs = append(allErrs, field.Invalid(fldPath, true, "cannot be set together with .orphanDependents"));
    }
    if (options.GracePeriodSeconds != nil) {
        allErrs = append(allErrs, field.Invalid(fldPath, true, "cannot be set together with .gracePeriodSeconds"));
    }
    if (options.Preconditions != nil) {
        allErrs = append(allErrs, field.Invalid(fldPath, true, "cannot be set together with .preconditions"));
    }

    return allErrs;
}

public static field.ErrorList ValidateCustom_Condition_LastTransitionTime(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<metav1.Time> value, ж<metav1.Time> oldValue) {
    if (value.IsZero()) {
        return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "")}.slice());
    }
    return default;
}

} // end validation_package
