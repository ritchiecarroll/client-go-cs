/*
Copyright 2020 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using json = encoding.json_package;
using fmt = fmt_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using merge = sigs.k8s.io.structured_merge_diff.v6.merge_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial struct lastAppliedManager {
    internal Manager fieldManager;
    internal TypeConverter typeConverter;
    internal runtime.ObjectConvertor objectConverter;
    internal schema.GroupVersion groupVersion;
}

internal static Manager _ᴛ3ʗ = new lastAppliedManagerжManager(Ꮡ(new lastAppliedManager()));

public static Manager NewLastAppliedManager(Manager fieldManager, TypeConverter typeConverter, runtime.ObjectConvertor objectConverter, schema.GroupVersion groupVersion) {
    return new lastAppliedManagerжManager(Ꮡ(new lastAppliedManager(
        fieldManager: fieldManager,
        typeConverter: typeConverter,
        objectConverter: objectConverter,
        groupVersion: groupVersion
    )));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref lastAppliedManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    return f.fieldManager.Update(liveObj, newObj, managed, manager);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref lastAppliedManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager, bool force) {
    var (newLiveObj, newManaged, newErr) = f.fieldManager.Apply(liveObj, newObj, managed, manager, force);
    if (manager != "kubectl"u8) {
        return (newLiveObj, newManaged, newErr);
    }

    if (newErr == nil) {
        return (newLiveObj, newManaged, newErr);
    }
    var (conflicts, ok) = newErr._<merge.Conflicts>(ᐧ);
    if (!ok) {
        return (newLiveObj, newManaged, newErr);
    }
    var conflictSet = conflictsToSet(conflicts);

    var (allowedConflictSet, err) = f.allowedConflictsFromLastApplied(liveObj);
    if (err != nil) {
        return (newLiveObj, newManaged, newErr);
    }
    if (!conflictSet.Difference(allowedConflictSet).Empty()) {
        var newConflicts = conflictsDifference(conflicts, allowedConflictSet);
        return (newLiveObj, newManaged, newConflicts);
    }

    return f.fieldManager.Apply(liveObj, newObj, managed, manager, true);
}

internal static partial (ж<fieldpath.Set>, error) allowedConflictsFromLastApplied⁔(/*this*/ ref lastAppliedManager f, runtime.Object liveObj) {

    var (accessor, err) = meta.Accessor(liveObj);
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't get accessor: %v"u8, err));
    }

    map<@string, @string> annotations = accessor.GetAnnotations();
    if (annotations == nil) {
        return (default, fmt.Errorf("no last applied annotation"u8));
    }

    var (lastApplied, ok) = annotations[LastAppliedConfigAnnotation, ꟷ];
    if (!ok || lastApplied == ""u8) {
        return (default, fmt.Errorf("no last applied annotation"u8));
    }

    (var liveObjVersioned, err) = f.objectConverter.ConvertToVersion(liveObj, new schema_GroupVersionᴠGroupVersioner(f.groupVersion));
    if (err != nil) {
        return (default, fmt.Errorf("failed to convert live obj to versioned: %v"u8, err));
    }

    (var liveObjTyped, err) = f.typeConverter.ObjectToTyped(liveObjVersioned);
    if (err != nil) {
        return (default, fmt.Errorf("failed to convert live obj to typed: %v"u8, err));
    }

    ж<unstructured.Unstructured> lastAppliedObj = Ꮡ(new unstructured.Unstructured(Object: new map<@string, any>{}));
    err = json.Unmarshal(slice<byte>(lastApplied), lastAppliedObj.OrTypedNil());
    if (err != nil) {
        return (default, fmt.Errorf("failed to decode last applied obj: %v in '%s'"u8, err, lastApplied));
    }

    if (lastAppliedObj.GetAPIVersion() != f.groupVersion.String()) {
        return (default, fmt.Errorf("expected version of last applied to match live object '%s', but got '%s': %v"u8, f.groupVersion.String(), lastAppliedObj.GetAPIVersion(), err));
    }

    (var lastAppliedObjTyped, err) = f.typeConverter.ObjectToTyped(new unstructured.Unstructuredжruntime_Object(lastAppliedObj));
    if (err != nil) {
        return (default, fmt.Errorf("failed to convert last applied to typed: %v"u8, err));
    }

    (var lastAppliedObjFieldSet, err) = lastAppliedObjTyped.ToFieldSet();
    if (err != nil) {
        return (default, fmt.Errorf("failed to create fieldset for last applied object: %v"u8, err));
    }

    (var comparison, err) = lastAppliedObjTyped.Compare(liveObjTyped);
    if (err != nil) {
        return (default, fmt.Errorf("failed to compare last applied object and live object: %v"u8, err));
    }

    lastAppliedObjFieldSet = lastAppliedObjFieldSet.Difference(comparison.Modified).Difference(comparison.Added).Difference(comparison.Removed);

    return (lastAppliedObjFieldSet, default);
}

internal static ж<fieldpath.Set> conflictsToSet(merge.Conflicts conflicts) {
    var conflictSet = fieldpath.NewSet();
    foreach (var (_, conflict) in range(((slice<merge.Conflict>)conflicts))) {
        conflictSet.Insert(conflict.Path);
    }
    return conflictSet;
}

internal static merge.Conflicts conflictsDifference(merge.Conflicts conflicts, ж<fieldpath.Set> s) {
    var newConflicts = slice<merge.Conflict>([]);
    foreach (var (_, conflict) in range(((slice<merge.Conflict>)conflicts))) {
        if (!s.Has(conflict.Path)) {
            newConflicts = append(newConflicts, conflict);
        }
    }
    return newConflicts;
}

} // end internal_package
