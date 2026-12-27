/*
Copyright 2019 The Kubernetes Authors.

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

using fmt = fmt_package;
using sort = sort_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial struct capManagersManager {
    internal Manager fieldManager;
    internal nint maxUpdateManagers;
    internal @string oldUpdatesManagerName;
}

internal static Manager _ᴛ2ʗ = new capManagersManagerжManager(Ꮡ(new capManagersManager()));

public static Manager NewCapManagersManager(Manager fieldManager, nint maxUpdateManagers) {
    return new capManagersManagerжManager(Ꮡ(new capManagersManager(
        fieldManager: fieldManager,
        maxUpdateManagers: maxUpdateManagers,
        oldUpdatesManagerName: "ancient-changes"
    )));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref capManagersManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    (var @object, managed, var err) = f.fieldManager.Update(liveObj, newObj, managed, manager);
    if (err != nil) {
        return (@object, managed, err);
    }
    (managed, err) = f.capUpdateManagers(managed); if (err != nil) {
        return (default, default, fmt.Errorf("failed to cap update managers: %v"u8, err));
    }
    return (@object, managed, default);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref capManagersManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) {
    return f.fieldManager.Apply(liveObj, appliedObj, managed, fieldManager, force);
}

internal static (Managed newManaged, error err) capUpdateManagers⁔(/*this*/ ref capManagersManager f, Managed managed) {
    var updaters = slice<@string>([]);
    foreach (var (manager, fields) in managed.Fields()) {
        if (!fields.Applied()) {
            updaters = append(updaters, manager);
        }
    }
    if (len(updaters) <= f.maxUpdateManagers) {
        return (managed, default);
    }

    var updatersʗ1 = updaters;
    sort.Slice(updaters, [GoFunc("(*capManagersManager).capUpdateManagers.func1")] (nint i, nint j) => {
        var evalᴛ1 = managed.Times();
        var evalᴛ2 = managed.Times();
        var (iTime, jTime, iSeconds, jSeconds) = (evalᴛ1[updatersʗ1[i]], evalᴛ2[updatersʗ1[j]], (int64)0, (int64)0);
        if (iTime != nil) {
            iSeconds = iTime.Value.ΔTime.Unix();
        }
        if (jTime != nil) {
            jSeconds = jTime.Value.ΔTime.Unix();
        }
        if (iSeconds != jSeconds) {
            return iSeconds < jSeconds;
        }
        return updatersʗ1[i] < updatersʗ1[j];
    });

    var versionToFirstManager = new map<@string, @string>{};
    for ((nint i, nint length) = (0, len(updaters)); i < len(updaters) && length > f.maxUpdateManagers; i++) {
        @string manager = updaters[i];
        var vs = managed.Fields()[manager];
        var time = managed.Times()[manager];
        ref var version = ref heap<@string>((@string)vs.APIVersion(), out var Ꮡversion);

        var (bucket, errΔ1) = BuildManagerIdentifier(Ꮡ(new metav1.ManagedFieldsEntry(
            Manager: f.oldUpdatesManagerName,
            Operation: metav1.ManagedFieldsOperationUpdate,
            APIVersion: version
        )));
        if (errΔ1 != nil) {
            return (managed, fmt.Errorf("failed to create bucket manager for version %v: %v"u8, version, errΔ1));
        }

        var (first, ok) = versionToFirstManager[version, ꟷ]; if (ok) {
            var (_, okΔ1) = managed.Fields()[bucket, ꟷ]; if (!okΔ1) {
                var s = managed.Fields()[first];
                delete(managed.Fields(), first);
                managed.Fields()[bucket] = s;
            }

            managed.Fields()[bucket] = fieldpath.NewVersionedSet(vs.Set().Union(managed.Fields()[bucket].Set()), vs.APIVersion(), vs.Applied());
            delete(managed.Fields(), manager);
            length--;

            managed.Times()[bucket] = time;
        } else {
            versionToFirstManager[version] = manager;
        }
    }

    return (managed, default);
}

} // end internal_package
