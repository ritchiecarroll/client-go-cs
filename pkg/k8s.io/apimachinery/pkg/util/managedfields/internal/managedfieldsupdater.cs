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

using time = time_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial struct managedFieldsUpdater {
    internal Manager fieldManager;
}

internal static Manager _ᴛ6ʗ = new managedFieldsUpdaterжManager(Ꮡ(new managedFieldsUpdater()));

public static Manager NewManagedFieldsUpdater(Manager fieldManager) {
    return new managedFieldsUpdaterжManager(Ꮡ(new managedFieldsUpdater(
        fieldManager: fieldManager
    )));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref managedFieldsUpdater f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    @string self = "current-operation";
    (var @object, managed, var err) = f.fieldManager.Update(liveObj, newObj, managed, self);
    if (err != nil) {
        return (@object, managed, err);
    }

    var (vs, ok) = managed.Fields()[self, ꟷ]; if (ok) {
        delete(managed.Fields(), self);

        var (previous, okΔ1) = managed.Fields()[manager, ꟷ]; if (okΔ1) {
            managed.Fields()[manager] = fieldpath.NewVersionedSet(vs.Set().Union(previous.Set()), vs.APIVersion(), vs.Applied());
        } else {
            managed.Fields()[manager] = vs;
        }

        managed.Times()[manager] = Ꮡ(new metav1.Time(ΔTime: time.Now().UTC()));
    }

    return (@object, managed, default);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref managedFieldsUpdater f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) {
    (var @object, managed, var err) = f.fieldManager.Apply(liveObj, appliedObj, managed, fieldManager, force);
    if (err != nil) {
        return (@object, managed, err);
    }
    if (@object != nil) {
        managed.Times()[fieldManager] = Ꮡ(new metav1.Time(ΔTime: time.Now().UTC()));
    } else {
        @object = liveObj.DeepCopyObject();
        RemoveObjectManagedFields(@object);
    }
    return (@object, managed, default);
}

} // end internal_package
