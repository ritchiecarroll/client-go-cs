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
using fmt = fmt_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using constraints = global::go.k8s.io.apimachinery.pkg.api.validate.constraints_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.api.validate;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static field.ErrorList Monotonic<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> ᏑoldValue)
    where T : /* constraints.Integer */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();
    ref var oldValue = ref ᏑoldValue.DerefOrNull();

    if (op.Type != operation.Update) {
        return default;
    }

    if (Ꮡvalue == nil || ᏑoldValue == nil) {
        return default;
    }

    if (value < oldValue) {
        var evalᴛ1 = fmt.Sprintf("may not be decreased from %v"u8, oldValue);
        return new field.ErrorList(new ж<field.Error>[]{field.Invalid(fldPath, value, evalᴛ1).WithOrigin("monotonic")}.slice());
    }

    return default;
}

} // end validate_package
