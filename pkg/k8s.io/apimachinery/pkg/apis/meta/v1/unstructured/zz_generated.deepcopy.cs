/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class unstructured_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Unstructured> Ꮡin, ж<Unstructured> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    var clone = Ꮡin.DeepCopy();
    @out = clone.Value;
    return;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Unstructured> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new Unstructuredжruntime_Object(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<UnstructuredList> Ꮡin, ж<UnstructuredList> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    var clone = Ꮡin.DeepCopy();
    @out = clone.Value;
    return;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<UnstructuredList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new UnstructuredListжObject(c);
    }
    return default;
}

} // end unstructured_package
