/*
Copyright 2023 The Kubernetes Authors.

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
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class internal_package {

partial struct versionCheckManager {
    internal Manager fieldManager;
    internal schema.GroupVersionKind gvk;
}

internal static Manager _ᴛ12ʗ = new versionCheckManagerжManager(Ꮡ(new versionCheckManager()));

public static Manager NewVersionCheckManager(Manager fieldManager, schema.GroupVersionKind gvk) {
    return new versionCheckManagerжManager(Ꮡ(new versionCheckManager(fieldManager: fieldManager, gvk: gvk)));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref versionCheckManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    return f.fieldManager.Update(liveObj, newObj, managed, manager);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref versionCheckManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string fieldManager, bool force) {
    var gvk = appliedObj.GetObjectKind().GroupVersionKind(); if (gvk != f.gvk) {
        return (default, default, new errors.StatusErrorжerror(errors.NewBadRequest(fmt.Sprintf("invalid object type: %v"u8, gvk))));
    }
    return f.fieldManager.Apply(liveObj, appliedObj, managed, fieldManager, force);
}

} // end internal_package
