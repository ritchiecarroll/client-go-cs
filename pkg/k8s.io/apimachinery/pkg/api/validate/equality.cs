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
using content = global::go.k8s.io.apimachinery.pkg.api.validate.content_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.api.validate;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static field.ErrorList NEQ<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4, T disallowed) {
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    if (AreEqual(value, disallowed)) {
        var evalᴛ1 = content.NEQError(disallowed);
        return new field.ErrorList(new ж<field.Error>[]{
            field.Invalid(fldPath, (value.ΔCopy()).OrTypedNilOf(), evalᴛ1).WithOrigin("neq")
        }.slice());
    }
    return default;
}

} // end validate_package
