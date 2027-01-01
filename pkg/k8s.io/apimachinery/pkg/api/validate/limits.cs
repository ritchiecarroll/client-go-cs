/*
Copyright 2024 The Kubernetes Authors.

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
using math = math_package;
using utf8 = unicode.utf8_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using constraints = global::go.k8s.io.apimachinery.pkg.api.validate.constraints_package;
using content = global::go.k8s.io.apimachinery.pkg.api.validate.content_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.api.validate;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using unicode;

partial class validate_package {

public static field.ErrorList MaxLength<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4, nint max)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }

    nint byteLength = len(value);
    if (byteLength <= max) {
        return default;
    }

    nint minimum = trunc<nint>(math.Ceil((float64)byteLength / 4.0D));
    if (minimum > max || utf8.RuneCountInString(value.ToGoString()) > max) {
        return new field.ErrorList(new ж<field.Error>[]{field.TooLongCharacters(fldPath, value, max).WithOrigin("maxLength")}.slice());
    }
    return default;
}

public static field.ErrorList MaxBytes<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4, nint max)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }

    if (len(value) > max) {
        return new field.ErrorList(new ж<field.Error>[]{field.TooLong(fldPath, value, max).WithOrigin("maxBytes")}.slice());
    }

    return default;
}

public static field.ErrorList MaxItems<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<T> value, slice<T> _Δp4, nint max) {
    if (len(value) > max) {
        return new field.ErrorList(new ж<field.Error>[]{field.TooMany(fldPath, len(value), max).WithOrigin("maxItems")}.slice());
    }
    return default;
}

public static field.ErrorList MaxProperties<K, V>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, map<K, V> value, map<K, V> _Δp4, nint max) {
    if (value == nil) {
        return default;
    }

    if (len(value) > max) {
        return new field.ErrorList(new ж<field.Error>[]{field.TooMany(fldPath, len(value), max).WithOrigin("maxProperties")}.slice());
    }
    return default;
}

public static field.ErrorList MinItems<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<T> value, slice<T> _Δp4, nint min) {
    if (len(value) < min) {
        return new field.ErrorList(new ж<field.Error>[]{field.TooFew(fldPath, len(value), min).WithOrigin("minItems")}.slice());
    }
    return default;
}

public static field.ErrorList MinProperties<K, V>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, map<K, V> value, map<K, V> _Δp4, nint min) {
    if (len(value) < min) {
        return new field.ErrorList(new ж<field.Error>[]{field.TooFew(fldPath, len(value), min).WithOrigin("minProperties")}.slice());
    }
    return default;
}

public static field.ErrorList Minimum<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4, T min)
    where T : /* constraints.Integer */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    if (value < min) {
        var evalᴛ1 = content.MinError(min);
        return new field.ErrorList(new ж<field.Error>[]{field.Invalid(fldPath, value, evalᴛ1).WithOrigin("minimum")}.slice());
    }
    return default;
}

public static field.ErrorList Maximum<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4, T max)
    where T : /* constraints.Integer */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    if (value > max) {
        var evalᴛ1 = content.MaxError(max);
        return new field.ErrorList(new ж<field.Error>[]{field.Invalid(fldPath, value, evalᴛ1).WithOrigin("maximum")}.slice());
    }
    return default;
}

public static field.ErrorList MinLength<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4, nint min)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }

    nint byteLength = len(value);

    if (trunc<nint>(math.Ceil((float64)byteLength / 4.0D)) >= min) {
        return default;
    }

    if (byteLength < min || utf8.RuneCountInString(value.ToGoString()) < min) {
        return new field.ErrorList(new ж<field.Error>[]{field.TooShort(fldPath, value, min).WithOrigin("minLength")}.slice());
    }
    return default;
}

} // end validate_package
