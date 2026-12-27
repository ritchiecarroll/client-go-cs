/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static field.ErrorList Immutable<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, T _Δp3, T _Δp4) {
    if (op.Type != operation.Update) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{
        field.Invalid(fldPath, default, "field is immutable").WithOrigin("immutable")
    }.slice());
}

} // end validate_package
