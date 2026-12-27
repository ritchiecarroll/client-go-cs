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

namespace go.k8s.io.api.core;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1_package {

internal static void SetGroupVersionKind⁔(/*this*/ ref ObjectReference obj, schema.GroupVersionKind gvk) {
    (obj.APIVersion, obj.Kind) = gvk.ToAPIVersionAndKind();
}

internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref ObjectReference obj) {
    return schema.FromAPIVersionAndKind(obj.APIVersion, obj.Kind);
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<ObjectReference> Ꮡobj) { return new ObjectReferenceжObjectKind(Ꮡobj); }

} // end v1_package
