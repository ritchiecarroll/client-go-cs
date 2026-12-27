/*
Copyright 2014 The Kubernetes Authors.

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

public static field.ErrorList FixedResult<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, T value, T _Δp4, bool result, @string arg) {
    value = value.ΔCopy();

    if (result) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{
        field.Invalid(fldPath, (value).OrTypedNilOf(), "forced failure: "u8 + arg).WithOrigin("validateFalse")
    }.slice());
}

} // end validate_package
