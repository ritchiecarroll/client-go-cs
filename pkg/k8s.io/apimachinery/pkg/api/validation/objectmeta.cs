/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using fmt = fmt_package;
using strings = strings_package;
using apiequality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using Δvalidate = global::go.k8s.io.apimachinery.pkg.api.validate_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1validation = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.validation_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using validation = global::go.k8s.io.apimachinery.pkg.util.validation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.apimachinery.third_party.forked.golang;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸObjectMetaValidationOption = variadic<validation_package.ObjectMetaValidationOption>;

partial class validation_package {

public static readonly @string FieldImmutableErrorMsg = @"field is immutable"u8;

public const nint TotalAnnotationSizeLimitB = /* 256 * (1 << 10) */ 262144;

public static readonly ж<map<schema.GroupVersionKind, EmptyStruct>> ᏑBannedOwners = new StaticBox<map<schema.GroupVersionKind, EmptyStruct>>(new map<schema.GroupVersionKind, EmptyStruct>{
    [new(Group: "", Version: "v1", Kind: "Event")] = new()
});
public static ref map<schema.GroupVersionKind, EmptyStruct> BannedOwners => ref ((StaticBox<map<schema.GroupVersionKind, EmptyStruct>>)ᏑBannedOwners).ValueSlot;

public static field.ErrorList ValidateAnnotations(map<@string, @string> annotations, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    foreach (var (k, _) in annotations) {
        var evalᴛ1 = strings.ToLower(k);
        foreach (var (_, msg) in range(validation.IsQualifiedName(evalᴛ1))) {
            allErrs = append(allErrs, field.Invalid(fldPath, k, msg).WithOrigin("format=k8s-label-key"));
        }
    }
    var err = ValidateAnnotationsSize(annotations); if (err != nil) {
        allErrs = append(allErrs, field.TooLong(fldPath, "", TotalAnnotationSizeLimitB));
    }
    return allErrs;
}

public static error ValidateAnnotationsSize(map<@string, @string> annotations) {
    int64 totalSize = default;
    foreach (var (k, v) in annotations) {
        totalSize += (int64)len(k) + (int64)len(v);
    }
    if (totalSize > (int64)TotalAnnotationSizeLimitB) {
        return fmt.Errorf("annotations size %d is larger than limit %d"u8, totalSize, (nint)(TotalAnnotationSizeLimitB));
    }
    return default;
}

internal static field.ErrorList validateOwnerReference(metav1.OwnerReference ownerReference, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    var (gv, err) = schema.ParseGroupVersion(ownerReference.APIVersion);
    if (len(ownerReference.APIVersion) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("apiVersion"), "must not be empty").MarkCoveredByDeclarative());
    } else if (err != nil || len(gv.Version) == 0) {
        allErrs = append(allErrs, field.Invalid(fldPath.Child("apiVersion"), ownerReference.APIVersion, "must be <group>/<version> or <version>"));
    }
    if (len(ownerReference.Kind) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("kind"), "must not be empty").MarkCoveredByDeclarative());
    }
    if (len(ownerReference.Name) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("name"), "must not be empty").MarkCoveredByDeclarative());
    }
    if (len(ownerReference.UID) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("uid"), "must not be empty").MarkCoveredByDeclarative());
    }
    var gvk = gv.WithKind(ownerReference.Kind);
    var (_, ok) = BannedOwners[gvk, ꟷ]; if (ok) {
        allErrs = append(allErrs, field.Invalid(fldPath, ownerReference, fmt.Sprintf("%s is disallowed from being an owner"u8, gvk)));
    }
    return allErrs;
}

public static field.ErrorList ValidateOwnerReferences(slice<metav1.OwnerReference> ownerReferences, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    @string firstControllerName = "";
    foreach (var (idx, @ref) in range(ownerReferences)) {
        allErrs = appendꓸꓸꓸ(allErrs, validateOwnerReference(@ref, fldPath.Index(idx)));
        if (@ref.Controller != nil && @ref.Controller.Value) {
            @string curControllerName = @ref.Kind + "/"u8 + @ref.Name;
            if (firstControllerName != ""u8) {
                allErrs = append(allErrs, field.Invalid(fldPath, ownerReferences,
                    fmt.Sprintf("Only one reference can have Controller set to true. Found \"true\" in references for %v and %v"u8, firstControllerName, curControllerName)));
            } else {
                firstControllerName = curControllerName;
            }
        }
    }
    return allErrs;
}

public static field.ErrorList ValidateFinalizerName(@string stringValue, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    foreach (var (_, msg) in range(validation.IsQualifiedName(stringValue))) {
        allErrs = append(allErrs, field.Invalid(fldPath, stringValue, msg));
    }

    return allErrs;
}

public static field.ErrorList ValidateNoNewFinalizers(slice<@string> newFinalizers, slice<@string> oldFinalizers, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    var extra = sets.NewString(newFinalizers.ꓸꓸꓸ).Difference(sets.NewString(oldFinalizers.ꓸꓸꓸ));
    if (len(extra) != 0) {
        allErrs = append(allErrs, field.Forbidden(fldPath, fmt.Sprintf("no new finalizers can be added if the object is being deleted, found new finalizers %#v"u8, extra.List())));
    }
    return allErrs;
}

public static field.ErrorList ValidateImmutableField(any newVal, any oldVal, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (!apiequality.Semantic.ΔEqualities.DeepEqual(oldVal, newVal)) {
        allErrs = append(allErrs, field.Invalid(fldPath, newVal, FieldImmutableErrorMsg));
    }
    return allErrs;
}

public static field.ErrorList ValidateObjectMetaDeclaratively(context.Context ctx, operation.Type op, ж<metav1.ObjectMeta> obj, ж<metav1.ObjectMeta> oldObj, bool requiresNamespace, ValidateNameFunc nameFn, ж<field.Path> fldPath, bool betaEnabled) {
    field.ErrorList errs = default;
    switch (op) {
    case var ᴛ when ᴛ == operation.Create: {
        errs = ValidateObjectMeta(obj, requiresNamespace, nameFn, fldPath);
        break;
    }
    case var ᴛ when ᴛ == operation.Update: {
        errs = ValidateObjectMetaUpdate(obj, oldObj, fldPath);
        break;
    }}

    var dvErrs = v1validation.Validate_ObjectMeta(ctx, new operation.Operation(Type: op), fldPath, obj, oldObj);
    var enforcedDVErrs = Δvalidate.FilterEnforcedDeclarativeErrors(ctx, dvErrs, betaEnabled);
    errs = errs.MarkFromImperative();
    errs = Δvalidate.FilterCoveredHandwrittenErrors(ctx, errs, enforcedDVErrs, betaEnabled);
    return appendꓸꓸꓸ(errs, enforcedDVErrs);
}

public static partial field.ErrorList ValidateObjectMeta(ж<metav1.ObjectMeta> objMeta, bool requiresNamespace, ValidateNameFunc nameFn, ж<field.Path> fldPath) {
    var (metadata, err) = meta.Accessor(objMeta.OrTypedNil());
    if (err != nil) {
        field.ErrorList allErrs = default;
        allErrs = append(allErrs, field.Invalid(fldPath, objMeta.OrTypedNil(), err.Error()));
        return allErrs;
    }
    return ValidateObjectMetaAccessor(metadata, requiresNamespace, nameFn, fldPath);
}

public partial struct objectMetaValidationOptions {
}

public delegate void ObjectMetaValidationOption(ж<objectMetaValidationOptions> opts);

public static field.ErrorList ValidateObjectMetaWithOpts(ж<metav1.ObjectMeta> objMeta, bool isNamespaced, ValidateNameFuncWithErrors nameFn, ж<field.Path> fldPath, params ꓸꓸꓸObjectMetaValidationOption optionsʗp) {
    var options = optionsʗp;

    var (metadata, err) = meta.Accessor(objMeta.OrTypedNil());
    if (err != nil) {
        field.ErrorList allErrs = default;
        allErrs = append(allErrs, field.InternalError(fldPath, err));
        return allErrs;
    }
    return ValidateObjectMetaAccessorWithOpts(metadata, isNamespaced, nameFn, fldPath, options.ꓸꓸꓸ);
}

public static field.ErrorList ValidateObjectMetaAccessor(metav1.Object meta, bool requiresNamespace, ValidateNameFunc nameFn, ж<field.Path> fldPath) {
    field.ErrorList allErrs = default;

    if (len(meta.GetGenerateName()) != 0) {
        foreach (var (_, msg) in range(nameFn(meta.GetGenerateName(), true))) {
            allErrs = append(allErrs, field.Invalid(fldPath.Child("generateName"), meta.GetGenerateName(), msg));
        }
    }
    if (len(meta.GetName()) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("name"), "name or generateName is required"));
    } else {
        foreach (var (_, msg) in range(nameFn(meta.GetName(), false))) {
            allErrs = append(allErrs, field.Invalid(fldPath.Child("name"), meta.GetName(), msg));
        }
    }

    return appendꓸꓸꓸ(allErrs, validateObjectMetaAccessorWithOptsCommon(meta, requiresNamespace, fldPath, nil));
}

public static field.ErrorList ValidateObjectMetaAccessorWithOpts(metav1.Object meta, bool isNamespaced, ValidateNameFuncWithErrors nameFn, ж<field.Path> fldPath, params ꓸꓸꓸObjectMetaValidationOption optionsʗp) {
    var options = optionsʗp.sslice();

    ref var opts = ref heap<objectMetaValidationOptions>(new objectMetaValidationOptions(), out var Ꮡopts);
    foreach (var (_, opt) in range(options)) {
        opt(Ꮡopts);
    }

    field.ErrorList allErrs = default;

    if (len(meta.GetGenerateName()) != 0 && len(meta.GetName()) == 0) {
        allErrs = append(allErrs,
            field.InternalError(fldPath.Child("name"), fmt.Errorf("generateName was specified (%q), but no name was generated"u8, meta.GetGenerateName())));
    }
    if (len(meta.GetName()) == 0) {
        allErrs = append(allErrs, field.Required(fldPath.Child("name"), "name or generateName is required"));
    } else {
        allErrs = appendꓸꓸꓸ(allErrs, nameFn(fldPath.Child("name"), meta.GetName()));
    }

    return appendꓸꓸꓸ(allErrs, validateObjectMetaAccessorWithOptsCommon(meta, isNamespaced, fldPath, Ꮡopts));
}

internal static field.ErrorList validateObjectMetaAccessorWithOptsCommon(metav1.Object meta, bool isNamespaced, ж<field.Path> fldPath, ж<objectMetaValidationOptions> _) {
    field.ErrorList allErrs = default;

    if (isNamespaced) {
        if (len(meta.GetNamespace()) == 0) {
            allErrs = append(allErrs, field.Required(fldPath.Child("namespace"), ""));
        } else {
            foreach (var (_, msg) in range(ValidateNamespaceName(meta.GetNamespace(), false))) {
                allErrs = append(allErrs, field.Invalid(fldPath.Child("namespace"), meta.GetNamespace(), msg));
            }
        }
    } else {
        if (len(meta.GetNamespace()) != 0) {
            allErrs = append(allErrs, field.Forbidden(fldPath.Child("namespace"), "not allowed on this type"));
        }
    }

    allErrs = appendꓸꓸꓸ(allErrs, ValidateNonnegativeField(meta.GetGeneration(), fldPath.Child("generation")).MarkCoveredByDeclarative());
    allErrs = appendꓸꓸꓸ(allErrs, v1validation.ValidateLabels(meta.GetLabels(), fldPath.Child("labels")));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateAnnotations(meta.GetAnnotations(), fldPath.Child("annotations")));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateOwnerReferences(meta.GetOwnerReferences(), fldPath.Child("ownerReferences")));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateFinalizers(meta.GetFinalizers(), fldPath.Child("finalizers")));
    allErrs = appendꓸꓸꓸ(allErrs, v1validation.ValidateManagedFields(meta.GetManagedFields(), fldPath.Child("managedFields"), v1validation.CoveredByDeclarative));
    return allErrs;
}

public static field.ErrorList ValidateFinalizers(slice<@string> finalizers, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    var hasFinalizerOrphanDependents = false;
    var hasFinalizerDeleteDependents = false;
    foreach (var (_, finalizer) in range(finalizers)) {
        allErrs = appendꓸꓸꓸ(allErrs, ValidateFinalizerName(finalizer, fldPath));
        if (finalizer == metav1.FinalizerOrphanDependents) {
            hasFinalizerOrphanDependents = true;
        }
        if (finalizer == metav1.FinalizerDeleteDependents) {
            hasFinalizerDeleteDependents = true;
        }
    }
    if (hasFinalizerDeleteDependents && hasFinalizerOrphanDependents) {
        allErrs = append(allErrs, field.Invalid(fldPath, finalizers, fmt.Sprintf("finalizer %s and %s cannot be both set"u8, metav1.FinalizerOrphanDependents, metav1.FinalizerDeleteDependents)));
    }
    return allErrs;
}

public static partial field.ErrorList ValidateObjectMetaUpdate(ж<metav1.ObjectMeta> newMeta, ж<metav1.ObjectMeta> oldMeta, ж<field.Path> fldPath) {
    var (newMetadata, err) = meta.Accessor(newMeta.OrTypedNil());
    if (err != nil) {
        var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
        allErrs = append(allErrs, field.Invalid(fldPath, newMeta.OrTypedNil(), err.Error()));
        return allErrs;
    }
    (var oldMetadata, err) = meta.Accessor(oldMeta.OrTypedNil());
    if (err != nil) {
        var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
        allErrs = append(allErrs, field.Invalid(fldPath, oldMeta.OrTypedNil(), err.Error()));
        return allErrs;
    }
    return ValidateObjectMetaAccessorUpdate(newMetadata, oldMetadata, fldPath);
}

public static partial field.ErrorList ValidateObjectMetaAccessorUpdate(metav1.Object newMeta, metav1.Object oldMeta, ж<field.Path> fldPath) {
    field.ErrorList allErrs = default;

    if (oldMeta.GetDeletionTimestamp() != nil) {
        allErrs = appendꓸꓸꓸ(allErrs, ValidateNoNewFinalizers(newMeta.GetFinalizers(), oldMeta.GetFinalizers(), fldPath.Child("finalizers")));
    }

    if (len(newMeta.GetResourceVersion()) == 0) {
        allErrs = append(allErrs, field.Invalid(fldPath.Child("resourceVersion"), newMeta.GetResourceVersion(), "must be specified for an update"));
    }

    allErrs = appendꓸꓸꓸ(allErrs, ValidateNonnegativeField(newMeta.GetGeneration(), fldPath.Child("generation")).MarkCoveredByDeclarative());
    if (newMeta.GetGeneration() < oldMeta.GetGeneration()) {
        allErrs = append(allErrs, field.Invalid(fldPath.Child("generation"), newMeta.GetGeneration(), "must not be decremented"));
    }

    allErrs = appendꓸꓸꓸ(allErrs, ValidateImmutableField(newMeta.GetName(), oldMeta.GetName(), fldPath.Child("name")));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateImmutableField(newMeta.GetNamespace(), oldMeta.GetNamespace(), fldPath.Child("namespace")));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateImmutableField(newMeta.GetUID(), oldMeta.GetUID(), fldPath.Child("uid")).WithOrigin("immutable").MarkCoveredByDeclarative());
    allErrs = appendꓸꓸꓸ(allErrs, ValidateImmutableField(newMeta.GetCreationTimestamp(), oldMeta.GetCreationTimestamp(), fldPath.Child("creationTimestamp")).WithOrigin("immutable").MarkCoveredByDeclarative());
    allErrs = appendꓸꓸꓸ(allErrs, ValidateImmutableField(newMeta.GetDeletionTimestamp().OrTypedNil(), oldMeta.GetDeletionTimestamp().OrTypedNil(), fldPath.Child("deletionTimestamp")).WithOrigin("immutable").MarkCoveredByDeclarative());
    allErrs = appendꓸꓸꓸ(allErrs, ValidateImmutableField(newMeta.GetDeletionGracePeriodSeconds().OrTypedNil(), oldMeta.GetDeletionGracePeriodSeconds().OrTypedNil(), fldPath.Child("deletionGracePeriodSeconds")).WithOrigin("immutable").MarkCoveredByDeclarative());

    allErrs = appendꓸꓸꓸ(allErrs, v1validation.ValidateLabels(newMeta.GetLabels(), fldPath.Child("labels")));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateAnnotations(newMeta.GetAnnotations(), fldPath.Child("annotations")));
    allErrs = appendꓸꓸꓸ(allErrs, ValidateOwnerReferences(newMeta.GetOwnerReferences(), fldPath.Child("ownerReferences")));
    allErrs = appendꓸꓸꓸ(allErrs, v1validation.ValidateManagedFields(newMeta.GetManagedFields(), fldPath.Child("managedFields"), v1validation.CoveredByDeclarative));

    return allErrs;
}

} // end validation_package
