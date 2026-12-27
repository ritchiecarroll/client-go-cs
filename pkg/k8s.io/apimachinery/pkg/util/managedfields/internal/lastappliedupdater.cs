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

using fmt = fmt_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial struct lastAppliedUpdater {
    internal Manager fieldManager;
}

internal static Manager _ᴛ4ʗ = new lastAppliedUpdaterжManager(Ꮡ(new lastAppliedUpdater()));

public static Manager NewLastAppliedUpdater(Manager fieldManager) {
    return new lastAppliedUpdaterжManager(Ꮡ(new lastAppliedUpdater(
        fieldManager: fieldManager
    )));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref lastAppliedUpdater f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    return f.fieldManager.Update(liveObj, newObj, managed, manager);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref lastAppliedUpdater f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager, bool force) {
    (liveObj, managed, var err) = f.fieldManager.Apply(liveObj, newObj, managed, manager, force);
    if (err != nil) {
        return (liveObj, managed, err);
    }

    if (manager == "kubectl"u8 && hasLastApplied(liveObj)) {
        var (lastAppliedValue, errΔ1) = buildLastApplied(newObj);
        if (errΔ1 != nil) {
            return (default, default, fmt.Errorf("failed to build last-applied annotation: %v"u8, errΔ1));
        }
        errΔ1 = SetLastApplied(liveObj, lastAppliedValue);
        if (errΔ1 != nil) {
            return (default, default, fmt.Errorf("failed to set last-applied annotation: %v"u8, errΔ1));
        }
    }
    return (liveObj, managed, err);
}

internal static partial bool hasLastApplied(runtime.Object obj) {

    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't get accessor: %v"u8, err));
    }
    map<@string, @string> annotations = accessor.GetAnnotations();
    if (annotations == nil) {
        return false;
    }
    var (lastApplied, ok) = annotations[LastAppliedConfigAnnotation, ꟷ];
    return ok && len(lastApplied) > 0;
}

internal static partial (@string, error) buildLastApplied(runtime.Object obj) {
    obj = obj.DeepCopyObject();

    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't get accessor: %v"u8, err));
    }

    map<@string, @string> annotations = accessor.GetAnnotations();
    delete(annotations, LastAppliedConfigAnnotation);
    accessor.SetAnnotations(annotations);

    (var lastApplied, err) = runtime.Encode(unstructured.UnstructuredJSONScheme, obj);
    if (err != nil) {
        return ("", fmt.Errorf("couldn't encode object into last applied annotation: %v"u8, err));
    }
    return ((@string)lastApplied, default);
}

} // end internal_package
