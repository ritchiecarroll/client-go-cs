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
using slices = slices_package;
using equality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.apimachinery.third_party.forked.golang;
using ꓸꓸꓸUpdateConstraint = variadic<validate_package.UpdateConstraint>;

partial class validate_package {

partial struct UpdateConstraint /*num:nint*/;

public static UpdateConstraint NoSet => /* iota */ 0;
public static UpdateConstraint NoUnset => 1;
public static UpdateConstraint NoModify => 2;
public static UpdateConstraint NoAddItem => 3;
public static UpdateConstraint NoRemoveItem => 4;

public static field.ErrorList UpdateValueByCompare<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> ᏑoldValue, params ꓸꓸꓸUpdateConstraint constraintsʗp) {
    var constraints = constraintsʗp.sslice();
    ref var value = ref Ꮡvalue.DerefOrNull();
    ref var oldValue = ref ᏑoldValue.DerefOrNull();

    if (op.Type != operation.Update || ᏑoldValue == nil) {
        return default;
    }

    field.ErrorList errs = default;
    T zero = builtin.GoZero<T>();

    foreach (var (_, constraint) in range(constraints)) {
        switch (constraint) {
        case var ᴛ when ᴛ == NoSet: {
            if (AreEqual(oldValue, zero) && !AreEqual(value, zero)) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be set once created").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoUnset: {
            if (!AreEqual(oldValue, zero) && AreEqual(value, zero)) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be cleared once set").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoModify: {
            if (!AreEqual(oldValue, zero) && !AreEqual(value, zero)) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be modified once set").WithOrigin("update"));
            }
            break;
        }}

    }

    return errs;
}

public static field.ErrorList UpdatePointer<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, ж<T> value, ж<T> oldValue, params ꓸꓸꓸUpdateConstraint constraintsʗp) {
    var constraints = constraintsʗp.sslice();

    if (op.Type != operation.Update) {
        return default;
    }

    field.ErrorList errs = default;

    foreach (var (_, constraint) in range(constraints)) {
        switch (constraint) {
        case var ᴛ when ᴛ == NoSet: {
            if (oldValue == nil && value != nil) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be set once created").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoUnset: {
            if (oldValue != nil && value == nil) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be cleared once set").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoModify: {
            if (oldValue != nil && value != nil) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be modified once set").WithOrigin("update"));
            }
            break;
        }}

    }

    return errs;
}

public static field.ErrorList UpdateValueByReflect<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> ᏑoldValue, params ꓸꓸꓸUpdateConstraint constraintsʗp) {
    var constraints = constraintsʗp.sslice();
    ref var value = ref Ꮡvalue.DerefOrNull();
    ref var oldValue = ref ᏑoldValue.DerefOrNull();

    if (op.Type != operation.Update || ᏑoldValue == nil) {
        return default;
    }

    field.ErrorList errs = default;
    T zero = builtin.GoZero<T>();
    var valueIsZero = equality.Semantic.ΔEqualities.DeepEqual((value.ΔCopy()).OrTypedNilOf(), (zero.ΔCopy()).OrTypedNilOf());
    var oldValueIsZero = equality.Semantic.ΔEqualities.DeepEqual((oldValue.ΔCopy()).OrTypedNilOf(), (zero).OrTypedNilOf());

    foreach (var (_, constraint) in range(constraints)) {
        switch (constraint) {
        case var ᴛ when ᴛ == NoSet: {
            if (oldValueIsZero && !valueIsZero) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be set once created").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoUnset: {
            if (!oldValueIsZero && valueIsZero) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be cleared once set").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoModify: {
            if (!oldValueIsZero && !valueIsZero) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be modified once set").WithOrigin("update"));
            }
            break;
        }}

    }

    return errs;
}

public static field.ErrorList UpdateStruct<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, ж<T> value, ж<T> oldValue, params ꓸꓸꓸUpdateConstraint constraintsʗp) {
    var constraints = constraintsʗp.sslice();

    if (op.Type != operation.Update || oldValue == nil) {
        return default;
    }

    field.ErrorList errs = default;

    foreach (var (_, constraint) in range(constraints)) {
        switch (constraint) {
        case var ᴛ when ᴛ == NoSet || ᴛ == NoUnset: {
            continue;
            break;
        }
        case var ᴛ when ᴛ == NoModify: {
            errs = append(errs, field.Invalid(fldPath, default, "field cannot be modified once set").WithOrigin("update"));
            break;
        }}

    }

    return errs;
}

public static field.ErrorList ValSliceUpdate<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, slice<T> value, slice<T> oldValue, MatchFunc<ж<T>> match, params ꓸꓸꓸUpdateConstraint constraintsʗp) {
    var constraints = constraintsʗp.slice();

    if (op.Type != operation.Update) {
        return default;
    }

    if (match == nil && (slices.Contains(constraints, NoAddItem) || slices.Contains(constraints, NoRemoveItem))) {
        return new field.ErrorList(new ж<field.Error>[]{field.InternalError(fldPath, fmt.Errorf("ValSliceUpdate: NoAddItem/NoRemoveItem require a non-nil match function"u8))}.slice());
    }

    field.ErrorList errs = default;

    foreach (var (_, constraint) in range(constraints)) {
        switch (constraint) {
        case var ᴛ when ᴛ == NoSet: {
            if (len(oldValue) == 0 && len(value) > 0) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be set once created").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoUnset: {
            if (len(oldValue) > 0 && len(value) == 0) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be cleared once set").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoAddItem: {
            foreach (var i in range(len(value))) {
                var newItem = Ꮡ(value, i);
                if (lookup(oldValue, newItem, match) == nil) {
                    errs = append(errs, field.Forbidden(fldPath.Index(i), "item may not be added").WithOrigin("update"));
                }
            }
            break;
        }
        case var ᴛ when ᴛ == NoRemoveItem: {
            foreach (var i in range(len(oldValue))) {
                var oldItem = Ꮡ(oldValue, i);
                if (lookup(value, oldItem, match) == nil) {
                    errs = append(errs, field.Forbidden(fldPath, "item may not be removed").WithOrigin("update"));
                }
            }
            break;
        }}

    }

    return errs;
}

public static field.ErrorList PtrSliceUpdate<T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, slice<ж<T>> value, slice<ж<T>> oldValue, MatchFunc<ж<T>> match, params ꓸꓸꓸUpdateConstraint constraintsʗp) {
    var constraints = constraintsʗp.slice();

    if (op.Type != operation.Update) {
        return default;
    }

    if (match == nil && (slices.Contains(constraints, NoAddItem) || slices.Contains(constraints, NoRemoveItem))) {
        return new field.ErrorList(new ж<field.Error>[]{field.InternalError(fldPath, fmt.Errorf("PtrSliceUpdate: NoAddItem/NoRemoveItem require a non-nil match function"u8))}.slice());
    }

    field.ErrorList errs = default;

    foreach (var (_, constraint) in range(constraints)) {
        switch (constraint) {
        case var ᴛ when ᴛ == NoSet: {
            if (len(oldValue) == 0 && len(value) > 0) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be set once created").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoUnset: {
            if (len(oldValue) > 0 && len(value) == 0) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be cleared once set").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoAddItem: {
            foreach (var i in range(len(value))) {
                var newItem = value[i];
                if (newItem == nil) {
                    continue;
                }
                if (lookupPointer(oldValue, newItem, match) == nil) {
                    errs = append(errs, field.Forbidden(fldPath.Index(i), "item may not be added").WithOrigin("update"));
                }
            }
            break;
        }
        case var ᴛ when ᴛ == NoRemoveItem: {
            foreach (var i in range(len(oldValue))) {
                var oldItem = oldValue[i];
                if (oldItem == nil) {
                    continue;
                }
                if (lookupPointer(value, oldItem, match) == nil) {
                    errs = append(errs, field.Forbidden(fldPath, "item may not be removed").WithOrigin("update"));
                }
            }
            break;
        }}

    }

    return errs;
}

public static field.ErrorList UpdateMap<K, V>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, map<K, V> value, map<K, V> oldValue, params ꓸꓸꓸUpdateConstraint constraintsʗp) {
    var constraints = constraintsʗp.sslice();

    if (op.Type != operation.Update) {
        return default;
    }

    field.ErrorList errs = default;

    foreach (var (_, constraint) in range(constraints)) {
        switch (constraint) {
        case var ᴛ when ᴛ == NoSet: {
            if (len(oldValue) == 0 && len(value) > 0) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be set once created").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoUnset: {
            if (len(oldValue) > 0 && len(value) == 0) {
                errs = append(errs, field.Invalid(fldPath, default, "field cannot be cleared once set").WithOrigin("update"));
            }
            break;
        }
        case var ᴛ when ᴛ == NoAddItem: {
            foreach (var (kᴛ1, _) in value) {
                var k = kᴛ1.ΔCopy();

                var (_, ok) = oldValue[k, ꟷ]; if (!ok) {
                    errs = append(errs, field.Forbidden(fldPath.Key(fmt.Sprintf("%v"u8, (k).OrTypedNilOf())), "item may not be added").WithOrigin("update"));
                }
            }
            break;
        }
        case var ᴛ when ᴛ == NoRemoveItem: {
            foreach (var (kᴛ2, _) in oldValue) {
                var k = kᴛ2.ΔCopy();

                var (_, ok) = value[k, ꟷ]; if (!ok) {
                    errs = append(errs, field.Forbidden(fldPath.Key(fmt.Sprintf("%v"u8, (k).OrTypedNilOf())), "item may not be removed").WithOrigin("update"));
                }
            }
            break;
        }}

    }

    return errs;
}

} // end validate_package
