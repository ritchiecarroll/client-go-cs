/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using ptr = global::go.k8s.io.utils.ptr_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.utils;
using types = global::go.k8s.io.apimachinery.pkg.types_package;

partial class v1_package {

public static partial bool IsControlledBy(Object obj, Object owner) {
    var @ref = GetControllerOfNoCopy(obj);
    if (@ref == nil) {
        return false;
    }
    var evalᴛ1 = owner.GetUID();
    return @ref.UID == evalᴛ1;
}

public static ж<OwnerReference> GetControllerOf(Object controllee) {
    var @ref = GetControllerOfNoCopy(controllee);
    if (@ref == nil) {
        return default;
    }
    ref var cp = ref heap<OwnerReference>(@ref.Value, out var Ꮡcp);
    cp.Controller = ptr.To(@ref.Controller.Value);
    if (@ref.BlockOwnerDeletion != nil) {
        cp.BlockOwnerDeletion = ptr.To(@ref.BlockOwnerDeletion.Value);
    }
    return Ꮡcp;
}

public static ж<OwnerReference> GetControllerOfNoCopy(Object controllee) {
    var refs = controllee.GetOwnerReferences();
    foreach (var i in range(len(refs))) {
        if (refs[i].Controller != nil && refs[i].Controller.Value) {
            return Ꮡ(refs, i);
        }
    }
    return default;
}

public static partial ж<OwnerReference> NewControllerRef(Object owner, schema.GroupVersionKind gvk) {
    return Ꮡ(new OwnerReference(
        APIVersion: gvk.GroupVersion().String(),
        Kind: gvk.Kind,
        Name: owner.GetName(),
        UID: owner.GetUID(),
        BlockOwnerDeletion: ptr.To(true),
        Controller: ptr.To(true)
    ));
}

} // end v1_package
