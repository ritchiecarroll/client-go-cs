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

namespace go.k8s.io.client_go.util;

using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using io = io_package;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸOption = variadic<csaupgrade_package.Option>;

partial class csaupgrade_package {

public static slice<metav1.ManagedFieldsEntry> FindFieldsOwners(slice<metav1.ManagedFieldsEntry> managedFields, metav1.ManagedFieldsOperationType operation, ж<fieldpath.Set> Ꮡfields) {
    ref var fields = ref Ꮡfields.DerefOrNull();

    slice<metav1.ManagedFieldsEntry> result = default;
    foreach (var (_, entry) in range(managedFields)) {
        if (entry.Operation != operation) {
            continue;
        }

        ref var fieldSet = ref heap<fieldpath.Set>(out var ᏑfieldSet);
        (fieldSet, var err) = decodeManagedFieldsEntrySet(entry);
        if (err != nil) {
            continue;
        }

        if (fields.Difference(ᏑfieldSet).Empty()) {
            result = append(result, entry);
        }
    }
    return result;
}

public static error UpgradeManagedFields(runtime.Object obj, sets.Set<@string> csaManagerNames, @string ssaManagerName, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.sslice();

    ref var o = ref heap<options>(new options(), out var Ꮡo);
    foreach (var (_, opt) in range(opts)) {
        opt(Ꮡo);
    }

    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        return err;
    }

    var filteredManagers = accessor.GetManagedFields();

    foreach (var (csaManagerName, _) in csaManagerNames) {
        (filteredManagers, err) = upgradedManagedFields(
            filteredManagers, csaManagerName, ssaManagerName, o);

        if (err != nil) {
            return err;
        }
    }

    accessor.SetManagedFields(filteredManagers);
    return default;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
private static readonly object replaceˢ = (@string)"replace"u8;
private static readonly object metadataManagedFieldsˢ = (@string)"/metadata/managedFields"u8;
private static readonly object metadataResourceVersionˢ = (@string)"/metadata/resourceVersion"u8;

public static (slice<byte>, error) UpgradeManagedFieldsPatch(runtime.Object obj, sets.Set<@string> csaManagerNames, @string ssaManagerName, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.sslice();

    ref var o = ref heap<options>(new options(), out var Ꮡo);
    foreach (var (_, opt) in range(opts)) {
        opt(Ꮡo);
    }

    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        return (default, err);
    }

    var managedFields = accessor.GetManagedFields();
    var filteredManagers = accessor.GetManagedFields();
    foreach (var (csaManagerName, _) in csaManagerNames) {
        (filteredManagers, err) = upgradedManagedFields(
            filteredManagers, csaManagerName, ssaManagerName, o);
        if (err != nil) {
            return (default, err);
        }
    }

    if (reflect.DeepEqual(managedFields, filteredManagers)) {
        return (default, default);
    }

    var jsonPatch = slice<map<@string, any>>([
        new map<@string, any>{
            ["op"] = replaceˢ,
            ["path"] = metadataManagedFieldsˢ,
            ["value"] = filteredManagers},
        new map<@string, any>{
            ["op"] = replaceˢ,
            ["path"] = metadataResourceVersionˢ,
            ["value"] = accessor.GetResourceVersion()}
    ]);

    return json.Marshal(jsonPatch);
}

internal static (slice<metav1.ManagedFieldsEntry>, error) upgradedManagedFields(slice<metav1.ManagedFieldsEntry> managedFields, @string csaManagerName, @string ssaManagerName, options opts) {
    if (managedFields == nil) {
        return (default, default);
    }

    var managedFieldsCopy = new slice<metav1.ManagedFieldsEntry>(len(managedFields));
    if (copy(managedFieldsCopy, managedFields) != len(managedFields)) {
        return (default, errors.New("failed to copy managed fields"));
    }
    managedFields = managedFieldsCopy;

        var optsʗ1 = opts;
    var (replaceIndex, managerExists) = findFirstIndex(managedFields,
        [GoFunc("upgradedManagedFields.func1")] (metav1.ManagedFieldsEntry entry) => entry.Manager == ssaManagerName && entry.Operation == metav1.ManagedFieldsOperationApply && entry.Subresource == optsʗ1.subresource);

    if (!managerExists) {
            var optsʗ2 = opts;
        (replaceIndex, managerExists) = findFirstIndex(managedFields,
            [GoFunc("upgradedManagedFields.func2")] (metav1.ManagedFieldsEntry entry) => entry.Manager == csaManagerName && entry.Operation == metav1.ManagedFieldsOperationUpdate && entry.Subresource == optsʗ2.subresource);

        if (!managerExists) {
            return (managedFields, default);
        }

        managedFields[replaceIndex].Operation = metav1.ManagedFieldsOperationApply;
        managedFields[replaceIndex].Manager = ssaManagerName;
    }
    var err = unionManagerIntoIndex(managedFields, replaceIndex, csaManagerName, opts);
    if (err != nil) {
        return (default, err);
    }

    var optsʗ3 = opts;
    var filteredManagers = filter(managedFields, [GoFunc("upgradedManagedFields.func3")] (metav1.ManagedFieldsEntry entry) => !(entry.Manager == csaManagerName && entry.Operation == metav1.ManagedFieldsOperationUpdate && entry.Subresource == optsʗ3.subresource));

    return (filteredManagers, default);
}

internal static error unionManagerIntoIndex(slice<metav1.ManagedFieldsEntry> entries, nint targetIndex, @string csaManagerName, options opts) {
    ref var ssaManager = ref heap<metav1.ManagedFieldsEntry>(entries[targetIndex], out var ᏑssaManager);

        var optsʗ1 = opts;
        var ssaManagerʗ1 = ssaManager;
    var (csaManagerIndex, csaManagerExists) = findFirstIndex(entries,
        [GoFunc("unionManagerIntoIndex.func1")] (metav1.ManagedFieldsEntry entry) => entry.Manager == csaManagerName && entry.Operation == metav1.ManagedFieldsOperationUpdate && entry.Subresource == optsʗ1.subresource && entry.APIVersion == ssaManagerʗ1.APIVersion);

    ref var targetFieldSet = ref heap<fieldpath.Set>(out var ᏑtargetFieldSet);
    (targetFieldSet, var err) = decodeManagedFieldsEntrySet(ssaManager);
    if (err != nil) {
        return fmt.Errorf("failed to convert fields to set: %w"u8, err);
    }

    var combinedFieldSet = ᏑtargetFieldSet;

    if (csaManagerExists) {
        var csaManager = entries[csaManagerIndex];

        ref var csaFieldSet = ref heap<fieldpath.Set>(out var ᏑcsaFieldSet);
        (csaFieldSet, var errΔ1) = decodeManagedFieldsEntrySet(csaManager);
        if (errΔ1 != nil) {
            return fmt.Errorf("failed to convert fields to set: %w"u8, errΔ1);
        }

        combinedFieldSet = combinedFieldSet.Union(ᏑcsaFieldSet);
    }

    err = encodeManagedFieldsEntrySet(ref entries[targetIndex], combinedFieldSet.Value);
    if (err != nil) {
        return fmt.Errorf("failed to encode field set: %w"u8, err);
    }

    return default;
}

internal static (nint, bool) findFirstIndex<T>(slice<T> collection, Func<T, bool> predicate) {
    foreach (var (idx, entry) in range(collection)) {
        if (predicate(entry)) {
            return (idx, true);
        }
    }

    return (-1, false);
}

internal static slice<T> filter<T>(slice<T> collection, Func<T, bool> predicate) {
    var result = new slice<T>(0, len(collection));

    foreach (var (_, vᴛ1) in range(collection)) {
        var value = vᴛ1.ΔCopy();

        if (predicate(value)) {
            result = append(result, value.ΔCopy());
        }
    }

    if (len(result) == 0) {
        return default;
    }

    return result;
}

internal static (fieldpath.Set s, error err) decodeManagedFieldsEntrySet(metav1.ManagedFieldsEntry f) {
    fieldpath.Set s = default;
    error err = default;

    err = s.FromJSON(f.FieldsV1.GetRawReader());
    return (s, err);
}

internal static error /*err*/ encodeManagedFieldsEntrySet(ref metav1.ManagedFieldsEntry f, fieldpath.Set sʗp) {
    error err = default;
    ref var s = ref heap(sʗp, out var Ꮡs);

    (var raw, err) = Ꮡs.ToJSON();
    f.FieldsV1.SetRawBytes(raw);
    return err;
}

} // end csaupgrade_package
