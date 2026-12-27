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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

partial struct buildManagerInfoManager {
    internal Manager fieldManager;
    internal schema.GroupVersion groupVersion;
    internal @string subresource;
}

internal static Manager _ᴛ1ʗ = new buildManagerInfoManagerжManager(Ꮡ(new buildManagerInfoManager()));

public static Manager NewBuildManagerInfoManager(Manager f, schema.GroupVersion gv, @string subresource) {
    return new buildManagerInfoManagerжManager(Ꮡ(new buildManagerInfoManager(
        fieldManager: f,
        groupVersion: gv,
        subresource: subresource
    )));
}

internal static partial (runtime.Object, Managed, error) Update⁔(/*this*/ ref buildManagerInfoManager f, runtime.Object liveObj, runtime.Object newObj, Managed managed, @string manager) {
    (manager, var err) = f.buildManagerInfo(manager, metav1.ManagedFieldsOperationUpdate);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to build manager identifier: %v"u8, err));
    }
    return f.fieldManager.Update(liveObj, newObj, managed, manager);
}

internal static partial (runtime.Object, Managed, error) Apply⁔(/*this*/ ref buildManagerInfoManager f, runtime.Object liveObj, runtime.Object appliedObj, Managed managed, @string manager, bool force) {
    (manager, var err) = f.buildManagerInfo(manager, metav1.ManagedFieldsOperationApply);
    if (err != nil) {
        return (default, default, fmt.Errorf("failed to build manager identifier: %v"u8, err));
    }
    return f.fieldManager.Apply(liveObj, appliedObj, managed, manager, force);
}

internal static (@string, error) buildManagerInfo⁔(/*this*/ ref buildManagerInfoManager f, @string prefix, metav1.ManagedFieldsOperationType operation) {
    ref var managerInfo = ref heap<metav1.ManagedFieldsEntry>(new metav1.ManagedFieldsEntry(
        Manager: prefix,
        Operation: operation,
        APIVersion: f.groupVersion.String(),
        Subresource: f.subresource
    ), out var ᏑmanagerInfo);
    if (managerInfo.Manager == ""u8) {
        managerInfo.Manager = "unknown";
    }
    return BuildManagerIdentifier(ᏑmanagerInfo);
}

} // end internal_package
