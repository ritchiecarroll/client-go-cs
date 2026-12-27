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
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static field.ErrorList RequiredValue<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4) {
    ref var value = ref Ꮡvalue.DerefOrNull();

    T zero = builtin.GoZero<T>();
    if (!AreEqual(value, zero)) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "")}.slice());
}

public static field.ErrorList RequiredPointer<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> value, ж<T> _Δp4) {
    if (value != nil) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "")}.slice());
}

public static field.ErrorList RequiredSlice<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<T> value, slice<T> _Δp4) {
    if (len(value) > 0) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "")}.slice());
}

public static field.ErrorList RequiredMap<K, T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, map<K, T> value, map<K, T> _Δp4) {
    if (len(value) > 0) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "")}.slice());
}

public static field.ErrorList ForbiddenValue<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4) {
    ref var value = ref Ꮡvalue.DerefOrNull();

    T zero = builtin.GoZero<T>();
    if (AreEqual(value, zero)) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Forbidden(fldPath, "")}.slice());
}

public static field.ErrorList ForbiddenPointer<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> value, ж<T> _Δp4) {
    if (value == nil) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Forbidden(fldPath, "")}.slice());
}

public static field.ErrorList ForbiddenSlice<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<T> value, slice<T> _Δp4) {
    if (len(value) == 0) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Forbidden(fldPath, "")}.slice());
}

public static field.ErrorList ForbiddenMap<K, T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, map<K, T> value, map<K, T> _Δp4) {
    if (len(value) == 0) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Forbidden(fldPath, "")}.slice());
}

public static field.ErrorList OptionalValue<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4) {
    ref var value = ref Ꮡvalue.DerefOrNull();

    T zero = builtin.GoZero<T>();
    if (!AreEqual(value, zero)) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "optional value was not specified")}.slice());
}

public static field.ErrorList OptionalPointer<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, ж<T> value, ж<T> _Δp4) {
    if (value != nil) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "optional value was not specified")}.slice());
}

public static field.ErrorList OptionalSlice<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<T> value, slice<T> _Δp4) {
    if (len(value) > 0) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "optional value was not specified")}.slice());
}

public static field.ErrorList OptionalMap<K, T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, map<K, T> value, map<K, T> _Δp4) {
    if (len(value) > 0) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{field.Required(fldPath, "optional value was not specified")}.slice());
}

} // end validate_package
