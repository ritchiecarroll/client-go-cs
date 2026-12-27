/*
Copyright 2022 The Kubernetes Authors.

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
using apimachineryvalidation = global::go.k8s.io.apimachinery.pkg.api.validation_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internal_package {

public static readonly @string LastAppliedConfigAnnotation = "kubectl.kubernetes.io/last-applied-configuration"u8;

public static partial error SetLastApplied(runtime.Object obj, @string value) {
    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't get accessor: %v"u8, err));
    }
    map<@string, @string> annotations = accessor.GetAnnotations();
    if (annotations == nil) {
        annotations = new map<@string, @string>{};
    }
    annotations[LastAppliedConfigAnnotation] = value;
    var errΔ1 = apimachineryvalidation.ValidateAnnotationsSize(annotations); if (errΔ1 != nil) {
        delete(annotations, LastAppliedConfigAnnotation);
    }
    accessor.SetAnnotations(annotations);
    return default;
}

} // end internal_package
