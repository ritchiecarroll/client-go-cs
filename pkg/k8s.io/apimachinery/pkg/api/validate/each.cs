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
using slices = slices_package;
using sort = sort_package;
using equality = global::go.k8s.io.apimachinery.pkg.api.equality_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using global::go.k8s.io.apimachinery.third_party.forked.golang;

partial class validate_package {

public delegate bool MatchFunc<T>(T _Δp0, T _Δp1);

public static field.ErrorList EachValSliceVal<T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, slice<T> newSlice, slice<T> oldSlice, MatchFunc<ж<T>> match, MatchFunc<ж<T>> equiv, ValidateFunc<ж<T>> validator) {
    field.ErrorList errs = default;
    foreach (var i in range(len(newSlice))) {
        var val = Ꮡ(newSlice, i);

        ж<T> old = default;
        if (match != nil && len(oldSlice) > 0) {
            old = lookup(oldSlice, val, match);
        }
        if (op.Type == operation.Update && old != nil && (equiv == nil || equiv(val, old))) {
            continue;
        }
        errs = appendꓸꓸꓸ(errs, validator(ctx, op, fldPath.Index(i), val, old));
    }
    return errs;
}

public static field.ErrorList EachPtrSliceVal<T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, slice<ж<T>> newSlice, slice<ж<T>> oldSlice, MatchFunc<ж<T>> match, MatchFunc<ж<T>> equiv, ValidateFunc<ж<T>> validator) {
    field.ErrorList errs = default;
    foreach (var i in range(len(newSlice))) {
        var val = newSlice[i];
        if (val == nil) {
            continue;
        }

        ж<T> old = default;
        if (match != nil && len(oldSlice) > 0) {
            old = lookupPointer(oldSlice, val, match);
        }
        if (op.Type == operation.Update && old != nil && (equiv == nil || equiv(val, old))) {
            continue;
        }
        errs = appendꓸꓸꓸ(errs, validator(ctx, op, fldPath.Index(i), val, old));
    }
    return errs;
}

internal static ж<T> lookup<T>(slice<T> list, ж<T> target, MatchFunc<ж<T>> match) {
    foreach (var i in range(len(list))) {
        if (match(Ꮡ(list, i), target)) {
            return Ꮡ(list, i);
        }
    }
    return default;
}

internal static ж<T> lookupPointer<T>(slice<ж<T>> list, ж<T> target, MatchFunc<ж<T>> match) {
    foreach (var i in range(len(list))) {
        if (list[i] == nil) {
            continue;
        }
        if (match(list[i], target)) {
            return list[i];
        }
    }
    return default;
}

public static field.ErrorList EachMapVal<K, V>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, map<K, V> newMap, map<K, V> oldMap, MatchFunc<ж<V>> equiv, ValidateFunc<ж<V>> validator)
    where K : /* ~string */ IByteSeq<K, byte>, IAdditionOperators<K, K, K>, IEqualityOperators<K, K, bool>, IComparisonOperators<K, K, bool>, new()
{
    field.ErrorList errs = default;
    foreach (var (key, vᴛ1) in newMap) {
        ref var val = ref heap(vᴛ1.ΔCopy(), out var Ꮡval);

        ж<V> old = default;
        ref var o = ref heap<V>(out var Ꮡo);
        (o, var found) = oldMap[key, ꟷ].ΔCopy(); if (found) {
            old = Ꮡo;
        }
        if (op.Type == operation.Update && old != nil && equiv != nil && equiv(Ꮡval, old)) {
            continue;
        }
        errs = appendꓸꓸꓸ(errs, validator(ctx, op, fldPath.Key(key.ToGoString()), Ꮡval, old));
    }
    return errs;
}

public static field.ErrorList EachMapKey<K, T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, map<K, T> newMap, map<K, T> oldMap, ValidateFunc<ж<K>> validator)
    where K : /* ~string */ IByteSeq<K, byte>, IAdditionOperators<K, K, K>, IEqualityOperators<K, K, bool>, IComparisonOperators<K, K, bool>, new()
{
    field.ErrorList errs = default;
    foreach (var (kᴛ1, _) in newMap) {
        ref var key = ref heap(kᴛ1, out var Ꮡkey);

        ж<K> old = default;
        var (_, found) = oldMap[key, ꟷ]; if (found) {
            old = Ꮡkey;
        }
        if (op.Type == operation.Update && old != nil) {
            continue;
        }
        errs = appendꓸꓸꓸ(errs, validator(ctx, op, fldPath, Ꮡkey, nil));
    }
    return errs;
}

public static field.ErrorList ValSliceUnique<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<T> newSlice, slice<T> _Δp4, MatchFunc<ж<T>> match) {
    slice<nint> dups = default;
    foreach (var i in range(len(newSlice))) {
        for (nint j = i + 1; j < len(newSlice); j++) {
            if (match(Ꮡ(newSlice, i), Ꮡ(newSlice, j))) {
                if (dups == nil) {
                    dups = new slice<nint>(0, len(newSlice));
                }
                if (!slices.Contains(dups, j)) {
                    dups = append(dups, j);
                }
            }
        }
    }

    field.ErrorList errs = default;
    sort.Ints(dups);
    foreach (var (_, i) in range(dups)) {
        any val = (newSlice[i].ΔCopy()).OrTypedNilOf();
        errs = append(errs, field.Duplicate(fldPath.Index(i), val));
    }
    return errs;
}

public static field.ErrorList PtrSliceUnique<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<ж<T>> newSlice, slice<ж<T>> _Δp4, MatchFunc<ж<T>> match) {
    field.ErrorList errs = default;
    slice<nint> dups = default;
    foreach (var i in range(len(newSlice))) {
        if (newSlice[i] == nil) {
            continue;
        }
        for (nint j = i + 1; j < len(newSlice); j++) {
            if (newSlice[j] == nil) {
                continue;
            }
            if (match(newSlice[i], newSlice[j])) {
                if (dups == nil) {
                    dups = new slice<nint>(0, len(newSlice));
                }
                if (!slices.Contains(dups, j)) {
                    dups = append(dups, j);
                }
            }
        }
    }

    sort.Ints(dups);
    foreach (var (_, i) in range(dups)) {
        any val = newSlice[i].OrTypedNil();
        errs = append(errs, field.Duplicate(fldPath.Index(i), val));
    }
    return errs;
}

public static bool SemanticDeepEqual<T>(T a, T b) {
    a = a.ΔCopy();
    b = b.ΔCopy();

    return equality.Semantic.ΔEqualities.DeepEqual((a).OrTypedNilOf(), (b).OrTypedNilOf());
}

public static bool DirectEqual<T>(ж<T> Ꮡa, ж<T> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡa == Ꮡb) {
        return true;
    }
    if (Ꮡa == nil || Ꮡb == nil) {
        return false;
    }
    return AreEqual(a, b);
}

public static field.ErrorList /*errs*/ PtrSliceNoNils<T>(context.Context _Δp0, operation.Operation _Δp1, ж<field.Path> fldPath, slice<ж<T>> newSlice, slice<ж<T>> _Δp4) {
    field.ErrorList errs = default;

    foreach (var i in range(len(newSlice))) {
        if (newSlice[i] == nil) {
            errs = append(errs, field.Required(fldPath.Index(i), ""));
        }
    }
    return errs;
}

} // end validate_package
