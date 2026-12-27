/*
Copyright 2018 The Kubernetes Authors.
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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using fmt = fmt_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using typed = global::go.sigs.k8s.io.structured_merge_diff.v6.typed_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;

partial class merge_package {

partial interface Converter {
    (ж<typed.TypedValue>, error) Convert(ж<typed.TypedValue> @object, fieldpath.APIVersion version);
    bool IsMissingVersionError(error _);
}

partial struct UpdaterBuilder {
    public Converter Converter;
    public map<fieldpath.APIVersion, fieldpath.Filter> IgnoreFilter;
    public map<fieldpath.APIVersion, ж<fieldpath.Set>> IgnoredFields;
    public bool ReturnInputOnNoop;
}

internal static ж<Updater> BuildUpdater⁔(/*this*/ ref UpdaterBuilder u) {
    return Ꮡ(new Updater(
        Converter: u.Converter,
        IgnoreFilter: u.IgnoreFilter,
        IgnoredFields: u.IgnoredFields,
        returnInputOnNoop: u.ReturnInputOnNoop
    ));
}

partial struct Updater {
    public Converter Converter;
    public map<fieldpath.APIVersion, ж<fieldpath.Set>> IgnoredFields;
    public map<fieldpath.APIVersion, fieldpath.Filter> IgnoreFilter;
    internal bool returnInputOnNoop;
}

internal static (fieldpath.ManagedFields, ж<typed.Comparison>, error) update⁔(/*this*/ ref Updater s, ж<typed.TypedValue> oldObject, ж<typed.TypedValue> newObject, fieldpath.APIVersion version, fieldpath.ManagedFields managers, @string workflow, bool force) {
    var conflicts = new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{});
    var removed = new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{});
    var (compare, err) = oldObject.Compare(newObject);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to compare objects: %v"u8, err));
    }

    map<fieldpath.APIVersion, ж<typed.Comparison>> versions = default;

    if (s.IgnoredFields != nil && s.IgnoreFilter != nil) {
        return (default, default, fmt.Errorf("IgnoreFilter and IgnoreFilter may not both be set"u8));
    }
    if (s.IgnoredFields != nil) {
        versions = new map<fieldpath.APIVersion, ж<typed.Comparison>>{
            [version] = compare.ExcludeFields(s.IgnoredFields[version])
        };
    } else {
        versions = new map<fieldpath.APIVersion, ж<typed.Comparison>>{
            [version] = compare.FilterFields(s.IgnoreFilter[version])
        };
    }

    foreach (var (manager, managerSet) in managers) {
        if (manager == workflow) {
            continue;
        }
        var (compareΔ1, ok) = versions[managerSet.APIVersion(), ꟷ];
        if (!ok) {
            error errΔ1 = default;
            var evalᴛ1 = managerSet.APIVersion();
            (var versionedOldObject, errΔ1) = s.Converter.Convert(oldObject, evalᴛ1);
            if (errΔ1 != nil) {
                if (s.Converter.IsMissingVersionError(errΔ1)) {
                    delete(managers, manager);
                    continue;
                }
                return (default, default, fmt.Errorf("failed to convert old object: %v"u8, errΔ1));
            }
            var evalᴛ2 = managerSet.APIVersion();
            (var versionedNewObject, errΔ1) = s.Converter.Convert(newObject, evalᴛ2);
            if (errΔ1 != nil) {
                if (s.Converter.IsMissingVersionError(errΔ1)) {
                    delete(managers, manager);
                    continue;
                }
                return (default, default, fmt.Errorf("failed to convert new object: %v"u8, errΔ1));
            }
            (compareΔ1, errΔ1) = versionedOldObject.Compare(versionedNewObject);
            if (errΔ1 != nil) {
                return (default, default, fmt.Errorf("failed to compare objects: %v"u8, errΔ1));
            }

            if (s.IgnoredFields != nil) {
                var evalᴛ3 = managerSet.APIVersion();
                var evalᴛ4 = managerSet.APIVersion();
                versions[evalᴛ3] = compareΔ1.ExcludeFields(s.IgnoredFields[evalᴛ4]);
            } else {
                var evalᴛ5 = managerSet.APIVersion();
                var evalᴛ6 = managerSet.APIVersion();
                versions[evalᴛ5] = compareΔ1.FilterFields(s.IgnoreFilter[evalᴛ6]);
            }
        }

        var conflictSet = managerSet.Set().Intersection(compareΔ1.Modified.Union(compareΔ1.Added));
        if (!conflictSet.Empty()) {
            conflicts[manager] = fieldpath.NewVersionedSet(conflictSet, managerSet.APIVersion(), false);
        }

        if (!compareΔ1.Removed.Empty()) {
            var evalᴛ7 = managerSet.APIVersion();
            removed[manager] = fieldpath.NewVersionedSet(compareΔ1.Removed, evalᴛ7, false);
        }
    }

    if (!force && len(conflicts) != 0) {
        return (default, default, ConflictsFromManagers(conflicts));
    }

    foreach (var (manager, conflictSet) in conflicts) {
        managers[manager] = fieldpath.NewVersionedSet(managers[manager].Set().Difference(conflictSet.Set()), managers[manager].APIVersion(), managers[manager].Applied());
    }

    foreach (var (manager, removedSet) in removed) {
        managers[manager] = fieldpath.NewVersionedSet(managers[manager].Set().Difference(removedSet.Set()), managers[manager].APIVersion(), managers[manager].Applied());
    }

    foreach (var (manager, _) in managers) {
        if (managers[manager].Set().Empty()) {
            delete(managers, manager);
        }
    }

    return (managers, compare, default);
}

internal static partial (ж<typed.TypedValue>, fieldpath.ManagedFields, error) Update⁔(/*this*/ ref Updater s, ж<typed.TypedValue> liveObject, ж<typed.TypedValue> newObject, fieldpath.APIVersion version, fieldpath.ManagedFields managers, @string manager) {
    error err = default;
    (managers, err) = s.reconcileManagedFieldsWithSchemaChanges(liveObject, managers);
    if (err != nil) {
        return (default, new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), err);
    }
    (managers, var compare, err) = s.update(liveObject, newObject, version, managers, manager, true);
    if (err != nil) {
        return (default, new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), err);
    }
    var (_, ok) = managers[manager, ꟷ]; if (!ok) {
        managers[manager] = fieldpath.NewVersionedSet(fieldpath.NewSet(), version, false);
    }
    var set = managers[manager].Set().Difference(compare.Removed).Union(compare.Modified).Union(compare.Added);

    if (s.IgnoredFields != nil && s.IgnoreFilter != nil) {
        return (default, default, fmt.Errorf("IgnoreFilter and IgnoreFilter may not both be set"u8));
    }
    fieldpath.Filter ignoreFilter = default;
    if (s.IgnoredFields != nil) {
        ignoreFilter = fieldpath.NewExcludeSetFilter(s.IgnoredFields[version]);
    } else {
        ignoreFilter = s.IgnoreFilter[version];
    }
    if (ignoreFilter != nil) {
        set = ignoreFilter.Filter(set);
    }

    managers[manager] = fieldpath.NewVersionedSet(
        set,
        version,
        false);
    if (managers[manager].Set().Empty()) {
        delete(managers, manager);
    }
    return (newObject, managers, default);
}

internal static partial (ж<typed.TypedValue>, fieldpath.ManagedFields, error) Apply⁔(/*this*/ ref Updater s, ж<typed.TypedValue> liveObject, ж<typed.TypedValue> configObject, fieldpath.APIVersion version, fieldpath.ManagedFields managers, @string manager, bool force) {
    error err = default;
    (managers, err) = s.reconcileManagedFieldsWithSchemaChanges(liveObject, managers);
    if (err != nil) {
        return (default, new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), err);
    }
    (var newObject, err) = liveObject.Merge(configObject);
    if (err != nil) {
        return (default, new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), fmt.Errorf("failed to merge config: %v"u8, err));
    }
    var lastSet = managers[manager];
    (var set, err) = configObject.ToFieldSet();
    if (err != nil) {
        return (default, new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), fmt.Errorf("failed to get field set: %v"u8, err));
    }

    if (s.IgnoredFields != nil && s.IgnoreFilter != nil) {
        return (default, default, fmt.Errorf("IgnoreFilter and IgnoreFilter may not both be set"u8));
    }
    fieldpath.Filter ignoreFilter = default;
    if (s.IgnoredFields != nil) {
        ignoreFilter = fieldpath.NewExcludeSetFilter(s.IgnoredFields[version]);
    } else {
        ignoreFilter = s.IgnoreFilter[version];
    }
    if (ignoreFilter != nil) {
        set = ignoreFilter.Filter(set);
    }
    managers[manager] = fieldpath.NewVersionedSet(set, version, true);
    (newObject, err) = s.prune(newObject, managers, manager, lastSet);
    if (err != nil) {
        return (default, new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), fmt.Errorf("failed to prune fields: %v"u8, err));
    }
    (managers, _, err) = s.update(liveObject, newObject, version, managers, manager, force);
    if (err != nil) {
        return (default, new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{}), err);
    }
    if (!s.returnInputOnNoop && value.EqualsUsing(value.NewFreelistAllocator(), liveObject.AsValue(), newObject.AsValue())) {
        newObject = default;
    }
    return (newObject, managers, default);
}

internal static partial (ж<typed.TypedValue>, error) prune⁔(/*this*/ ref Updater s, ж<typed.TypedValue> merged, fieldpath.ManagedFields managers, @string applyingManager, fieldpath.VersionedSet lastSet) {
    if (lastSet == nil || lastSet.Set().Empty()) {
        return (merged, default);
    }
    fieldpath.APIVersion version = lastSet.APIVersion();
    var (convertedMerged, err) = s.Converter.Convert(merged, version);
    if (err != nil) {
        if (s.Converter.IsMissingVersionError(err)) {
            return (merged, default);
        }
        return (default, fmt.Errorf("failed to convert merged object to last applied version: %v"u8, err));
    }

    var (sc, tr) = (convertedMerged.Schema(), convertedMerged.TypeRef());
    var pruned = convertedMerged.RemoveItems(lastSet.Set().EnsureNamedFieldsAreMembers(sc, tr));
    (pruned, err) = s.addBackOwnedItems(convertedMerged, pruned, version, managers, applyingManager);
    if (err != nil) {
        return (default, fmt.Errorf("failed add back owned items: %v"u8, err));
    }
    (pruned, err) = s.addBackDanglingItems(convertedMerged, pruned, lastSet);
    if (err != nil) {
        return (default, fmt.Errorf("failed add back dangling items: %v"u8, err));
    }
    var evalᴛ1 = managers[applyingManager].APIVersion();
    return s.Converter.Convert(pruned, evalᴛ1);
}

internal static (ж<typed.TypedValue>, error) addBackOwnedItems⁔(/*this*/ ref Updater s, ж<typed.TypedValue> Ꮡmerged, ж<typed.TypedValue> Ꮡpruned, fieldpath.APIVersion prunedVersion, fieldpath.ManagedFields managedFields, @string applyingManager) {
    ref var merged = ref Ꮡmerged.DerefOrNull();
    ref var pruned = ref Ꮡpruned.DerefOrNull();

    error err = default;
    var managedAtVersion = new map<fieldpath.APIVersion, ж<fieldpath.Set>>{};
    foreach (var (_, managerSet) in managedFields) {
        var (_, ok) = managedAtVersion[managerSet.APIVersion(), ꟷ]; if (!ok) {
            managedAtVersion[managerSet.APIVersion()] = fieldpath.NewSet();
        }
        var evalᴛ1 = managerSet.APIVersion();
        var evalᴛ2 = managerSet.APIVersion();
        var evalᴛ3 = managerSet.Set();
        managedAtVersion[evalᴛ1] = managedAtVersion[evalᴛ2].Union(evalᴛ3);
    }
    {
        var (managed, ok) = managedAtVersion[prunedVersion, ꟷ]; if (ok) {
            (Ꮡmerged, Ꮡpruned, err) = s.addBackOwnedItemsForVersion(Ꮡmerged, Ꮡpruned, prunedVersion, managed); merged = ref Ꮡmerged.DerefOrNull(); pruned = ref Ꮡpruned.DerefOrNull();
            if (err != nil) {
                return (default, err);
            }
            delete(managedAtVersion, prunedVersion);
        }
    }
    foreach (var (version, managed) in managedAtVersion) {
        (Ꮡmerged, Ꮡpruned, err) = s.addBackOwnedItemsForVersion(Ꮡmerged, Ꮡpruned, version, managed); merged = ref Ꮡmerged.DerefOrNull(); pruned = ref Ꮡpruned.DerefOrNull();
        if (err != nil) {
            return (default, err);
        }
    }
    return (Ꮡpruned, default);
}

internal static partial (ж<typed.TypedValue>, ж<typed.TypedValue>, error) addBackOwnedItemsForVersion⁔(/*this*/ ref Updater s, ж<typed.TypedValue> Ꮡmerged, ж<typed.TypedValue> Ꮡpruned, fieldpath.APIVersion version, ж<fieldpath.Set> Ꮡmanaged) {
    ref var merged = ref Ꮡmerged.DerefOrNull();
    ref var pruned = ref Ꮡpruned.DerefOrNull();
    ref var managed = ref Ꮡmanaged.DerefOrNull();

    error err = default;
    (Ꮡmerged, err) = s.Converter.Convert(Ꮡmerged, version); merged = ref Ꮡmerged.DerefOrNull();
    if (err != nil) {
        if (s.Converter.IsMissingVersionError(err)) {
            return (Ꮡmerged, Ꮡpruned, default);
        }
        return (default, default, fmt.Errorf("failed to convert merged object at version %v: %v"u8, version, err));
    }
    (Ꮡpruned, err) = s.Converter.Convert(Ꮡpruned, version); pruned = ref Ꮡpruned.DerefOrNull();
    if (err != nil) {
        if (s.Converter.IsMissingVersionError(err)) {
            return (Ꮡmerged, Ꮡpruned, default);
        }
        return (default, default, fmt.Errorf("failed to convert pruned object at version %v: %v"u8, version, err));
    }
    (var mergedSet, err) = Ꮡmerged.ToFieldSet();
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to create field set from merged object at version %v: %v"u8, version, err));
    }
    (var prunedSet, err) = Ꮡpruned.ToFieldSet();
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to create field set from pruned object at version %v: %v"u8, version, err));
    }
    var (sc, tr) = (Ꮡmerged.Schema(), Ꮡmerged.TypeRef());
    Ꮡpruned = Ꮡmerged.RemoveItems(mergedSet.EnsureNamedFieldsAreMembers(sc, tr).Difference(prunedSet.EnsureNamedFieldsAreMembers(sc, tr).Union(managed.EnsureNamedFieldsAreMembers(sc, tr)))); pruned = ref Ꮡpruned.DerefOrNull();
    return (Ꮡmerged, Ꮡpruned, default);
}

internal static partial (ж<typed.TypedValue>, error) addBackDanglingItems⁔(/*this*/ ref Updater s, ж<typed.TypedValue> merged, ж<typed.TypedValue> pruned, fieldpath.VersionedSet lastSet) {
    var evalᴛ1 = lastSet.APIVersion();
    var (convertedPruned, err) = s.Converter.Convert(pruned, evalᴛ1);
    if (err != nil) {
        if (s.Converter.IsMissingVersionError(err)) {
            return (merged, default);
        }
        return (default, fmt.Errorf("failed to convert pruned object to last applied version: %v"u8, err));
    }
    (var prunedSet, err) = convertedPruned.ToFieldSet();
    if (err != nil) {
        return (default, fmt.Errorf("failed to create field set from pruned object in last applied version: %v"u8, err));
    }
    (var mergedSet, err) = merged.ToFieldSet();
    if (err != nil) {
        return (default, fmt.Errorf("failed to create field set from merged object in last applied version: %v"u8, err));
    }
    var (sc, tr) = (merged.Schema(), merged.TypeRef());
    prunedSet = prunedSet.EnsureNamedFieldsAreMembers(sc, tr);
    mergedSet = mergedSet.EnsureNamedFieldsAreMembers(sc, tr);
    var last = lastSet.Set().EnsureNamedFieldsAreMembers(sc, tr);
    return (merged.RemoveItems(mergedSet.Difference(prunedSet).Intersection(last)), default);
}

internal static (fieldpath.ManagedFields, error) reconcileManagedFieldsWithSchemaChanges⁔(/*this*/ ref Updater s, ж<typed.TypedValue> liveObject, fieldpath.ManagedFields managers) {
    var result = new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{});
    foreach (var (manager, versionedSet) in managers) {
        var evalᴛ1 = versionedSet.APIVersion();
        var (tv, err) = s.Converter.Convert(liveObject, evalᴛ1);
        if (s.Converter.IsMissingVersionError(err)) {
            continue;
        }
        if (err != nil) {
            return (default, err);
        }
        (var reconciled, err) = typed.ReconcileFieldSetWithSchema(versionedSet.Set(), tv);
        if (err != nil) {
            return (default, err);
        }
        if (reconciled != nil) {
            result[manager] = fieldpath.NewVersionedSet(reconciled, versionedSet.APIVersion(), versionedSet.Applied());
        } else {
            result[manager] = versionedSet;
        }
    }
    return (result, default);
}

} // end merge_package
