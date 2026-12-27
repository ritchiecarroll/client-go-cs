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
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg;
using sigs.k8s.io.structured_merge_diff.v6;

partial class internal_package {

partial struct stripMetaManager {
    internal Manager fieldManager;
    internal ж<fieldpath.Set> stripSet;
}

internal static Manager _ᴛ9ʗ = new stripMetaManagerжManager(Ꮡ(new stripMetaManager()));

public static Manager NewStripMetaManager(Manager fieldManager) {
    return new stripMetaManagerжManager(Ꮡ(new stripMetaManager(
        fieldManager: fieldManager,
        stripSet: fieldpath.NewSet(
            fieldpath.MakePathOrDie("apiVersion"),
            fieldpath.MakePathOrDie("kind"),
            fieldpath.MakePathOrDie("metadata"),
            fieldpath.MakePathOrDie("metadata", "name"),
            fieldpath.MakePathOrDie("metadata", "namespace"),
            fieldpath.MakePathOrDie("metadata", "creationTimestamp"),
            fieldpath.MakePathOrDie("metadata", "selfLink"),
            fieldpath.MakePathOrDie("metadata", "uid"),
            fieldpath.MakePathOrDie("metadata", "clusterName"),
            fieldpath.MakePathOrDie("metadata", "generation"),
            fieldpath.MakePathOrDie("metadata", "managedFields"),
            fieldpath.MakePathOrDie("metadata", "resourceVersion"))
    )));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref stripMetaManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    (newObj, managed, var err) = f.fieldManager.Update(liveObj, newObj, managed, manager);
    if (err != nil) {
        return (default, default, err);
    }
    f.stripFields(managed.Fields(), manager);
    return (newObj, managed, default);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref stripMetaManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string manager, bool force) {
    (var newObj, managed, var err) = f.fieldManager.Apply(liveObj, appliedObj, managed, manager, force);
    if (err != nil) {
        return (default, default, err);
    }
    f.stripFields(managed.Fields(), manager);
    return (newObj, managed, default);
}

internal static partial void stripFields⁔(/*this*/ ref stripMetaManager f, fieldpath.ManagedFields managed, @string manager) {
    var (vs, ok) = managed[manager, ꟷ];
    if (ok) {
        if (vs == nil) {
            throw panic(fmt.Sprintf("Found unexpected nil manager which should never happen: %s"u8, manager));
        }
        var newSet = vs.Set().Difference(f.stripSet);
        if (newSet.Empty()) {
            delete(managed, manager);
        } else {
            managed[manager] = fieldpath.NewVersionedSet(newSet, vs.APIVersion(), vs.Applied());
        }
    }
}

} // end internal_package
