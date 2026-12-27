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

public delegate Tfield GetFieldFunc<Tstruct, Tfield>(ж<Tstruct> _);

public static partial field.ErrorList Subfield<Tstruct, Tfield>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<Tstruct> newStruct, ж<Tstruct> oldStruct, @string fldName, GetFieldFunc<Tstruct, Tfield> getField, MatchFunc<Tfield> equiv, ValidateFunc<Tfield> validator) {
    field.ErrorList errs = default;
    var newVal = getField(newStruct);
    Tfield oldVal = builtin.GoZero<Tfield>();
    if (oldStruct != nil) {
        oldVal = getField(oldStruct);
    }
    if (op.Type == operation.Update && oldStruct != nil && equiv(newVal, oldVal)) {
        return default;
    }
    errs = appendꓸꓸꓸ(errs, validator(ctx, op, fldPath.Child(fldName), newVal, oldVal));
    return errs;
}

} // end validate_package
