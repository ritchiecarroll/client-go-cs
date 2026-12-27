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
using rand = math.rand_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using math;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial struct skipNonAppliedManager {
    internal Manager fieldManager;
    internal runtime.ObjectCreater objectCreater;
    internal @string beforeApplyManagerName;
    internal float32 probability;
}

internal static Manager _ᴛ8ʗ = new skipNonAppliedManagerжManager(Ꮡ(new skipNonAppliedManager()));

public static Manager NewSkipNonAppliedManager(Manager fieldManager, runtime.ObjectCreater objectCreater) {
    return NewProbabilisticSkipNonAppliedManager(fieldManager, objectCreater, 0.0F);
}

public static Manager NewProbabilisticSkipNonAppliedManager(Manager fieldManager, runtime.ObjectCreater objectCreater, float32 p) {
    return new skipNonAppliedManagerжManager(Ꮡ(new skipNonAppliedManager(
        fieldManager: fieldManager,
        objectCreater: objectCreater,
        beforeApplyManagerName: "before-first-apply",
        probability: p
    )));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref skipNonAppliedManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    var (accessor, err) = meta.Accessor(liveObj);
    if (err != nil) {
        return (newObj, managed, default);
    }

    if (len(managed.Fields()) == 0) {
        if (len(accessor.GetUID()) == 0) {
            var evalᴛ1 = rand.Float32();
            if (f.probability <= evalᴛ1) {
                return (newObj, managed, default);
            }
        } else {
            return (newObj, managed, default);
        }
    }
    return f.fieldManager.Update(liveObj, newObj, managed, manager);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref skipNonAppliedManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) {
    if (len(managed.Fields()) == 0) {
        var gvk = appliedObj.GetObjectKind().GroupVersionKind();
        var (emptyObj, err) = f.objectCreater.New(gvk);
        if (err != nil) {
            return (default, default, fmt.Errorf("failed to create empty object of type %v: %v"u8, gvk, err));
        }
        var (unstructured, isUnstructured) = emptyObj._<runtime.Unstructured>(ᐧ); if (isUnstructured) {
            unstructured.GetObjectKind().SetGroupVersionKind(gvk);
        }
        (liveObj, managed, err) = f.fieldManager.Update(emptyObj, liveObj, managed, f.beforeApplyManagerName);
        if (err != nil) {
            return (default, default, fmt.Errorf("failed to create manager for existing fields: %v"u8, err));
        }
    }
    return f.fieldManager.Apply(liveObj, appliedObj, managed, fieldManager, force);
}

} // end internal_package
