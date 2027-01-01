/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using sync = sync_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class typed_package {

internal static readonly ж<sync.Pool> ᏑvPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func6")] () => Ꮡ(new validatingObjectWalker())
));
internal static ref sync.Pool vPool => ref ((StaticBox<sync.Pool>)ᏑvPool).ValueSlot;

internal static ж<validatingObjectWalker> walker⁔(/*this*/ TypedValue tv) {
    var v = ᏑvPool.Get()._<ж<validatingObjectWalker>>();
    v.value = tv.value;
    v.schema = tv.schema;
    v.typeRef = tv.typeRef;
    v.allowDuplicates = false;
    if (v.allocator == nil) {
        v.allocator = value.NewFreelistAllocator();
    }
    return v;
}

internal static void finished⁔(/*this*/ ж<validatingObjectWalker> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    v.schema = default;
    v.typeRef = new schema.TypeRef();
    ᏑvPool.Put(Ꮡv.OrTypedNil());
}

partial struct validatingObjectWalker {
    internal value.Value value;
    internal ж<schema.Schema> schema;
    internal schema.TypeRef typeRef;
    internal bool allowDuplicates;
    internal ж<slice<ж<validatingObjectWalker>>> spareWalkers;
    internal value.Allocator allocator;
}

internal static ж<validatingObjectWalker> prepareDescent⁔(/*this*/ ref validatingObjectWalker v, schema.TypeRef tr) {
    if (v.spareWalkers == nil) {
        v.spareWalkers = Ꮡ(slice<ж<validatingObjectWalker>>([]));
    }
    ж<validatingObjectWalker> v2 = default;
    nint n = len(v.spareWalkers.ValueSlot); if (n > 0) {
        (v2, v.spareWalkers.ValueSlot) = ((v.spareWalkers.ValueSlot)[n - 1], (v.spareWalkers.ValueSlot).slice(0, n - 1));
    } else {
        v2 = Ꮡ(new validatingObjectWalker());
    }
    v2.Value = v;
    v2.typeRef = tr;
    return v2;
}

internal static void finishDescent⁔(/*this*/ ref validatingObjectWalker v, ж<validatingObjectWalker> v2) {
    v.spareWalkers.ValueSlot = append(v.spareWalkers.ValueSlot, v2);
}

internal static ValidationErrors validate⁔(/*this*/ ж<validatingObjectWalker> Ꮡv, Func<@string> prefixFn) {
    ref var v = ref Ꮡv.DerefOrNull();

    return resolveSchema(v.schema, v.typeRef, v.value, new validatingObjectWalkerжatomHandler(Ꮡv)).WithLazyPrefix(prefixFn);
}

internal static ValidationErrors /*errs*/ validateScalar(ref schema.Scalar t, value.Value v, @string prefix) {
    if (v == nil) {
        return default;
    }
    if (v.IsNull()) {
        return default;
    }
    var exprᴛ1 = t;
    switch (ᐧ) {
    case {} when exprᴛ1 == schema.Numeric: {
        if (!v.IsFloat() && !v.IsInt()) {
            return errorf("%vexpected numeric (int or float), got %T", prefix, v.Unstructured());
        }
        break;
    }
    case {} when exprᴛ1 == schema.String: {
        if (!v.IsString()) {
            return errorf("%vexpected string, got %#v", prefix, v);
        }
        break;
    }
    case {} when exprᴛ1 == schema.Boolean: {
        if (!v.IsBool()) {
            return errorf("%vexpected boolean, got %v", prefix, v);
        }
        break;
    }
    case {} when exprᴛ1 == schema.Untyped: {
        if (!v.IsFloat() && !v.IsInt() && !v.IsString() && !v.IsBool()) {
            return errorf("%vexpected any scalar, got %v", prefix, v);
        }
        break;
    }
    default: {
        return errorf("%vunexpected scalar type in schema: %v", prefix, t);
    }}

    return default;
}

internal static ValidationErrors doScalar⁔(/*this*/ ref validatingObjectWalker v, ж<schema.Scalar> t) {
    var errs = validateScalar(ref (t).DerefOrNull(), v.value, ""); if (len(errs) > 0) {
        return errs;
    }
    return default;
}

internal static ValidationErrors /*errs*/ visitListItems⁔(/*this*/ ж<validatingObjectWalker> Ꮡv, ж<schema.List> Ꮡt, value.List list) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var v = ref Ꮡv.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    var observedKeys = fieldpath.MakePathElementSet(list.Length());
    for (nint iᴛ1 = 0; ; iᴛ1++) {
        var evalᴛ1 = list.Length();
        if (!(iᴛ1 < evalᴛ1)) break;
        ref var i = ref heap<nint>(out var Ꮡi);
        i = iᴛ1;
        var child = list.AtUsing(v.allocator, i);
        defer(Ꮡv.Value.allocator.Free, child, ref ᒐ);
        fieldpath.PathElement pe = default;
        if (t.ElementRelationship != schema.Associative) {
            pe.Index = Ꮡi;
        } else {
            error err = default;
            (pe, err) = listItemToPathElement(v.allocator, v.schema, ref (Ꮡt).DerefOrNull(), child);
            if (err != nil) {
                var evalᴛ2 = err.Error();
                errs = appendꓸꓸꓸ(errs, errorf("element %v: %v", i, evalᴛ2));
                goto ᒐdone;
            }
            if (observedKeys.Has(pe) && !v.allowDuplicates) {
                errs = appendꓸꓸꓸ(errs, errorf("duplicate entries for key %v", pe.String()));
            }
            observedKeys.Insert(pe);
        }
        var v2 = v.prepareDescent(t.ElementType);
        v2.value = child;
        var peʗ1 = pe;
        errs = appendꓸꓸꓸ(errs, v2.validate([GoWrapper("PathElement.String-fm", "sigs.k8s.io/structured-merge-diff/v6/fieldpath")] () => peʗ1.String()));
        v.finishDescent(v2);
        iᴛ1 = i;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

internal static ValidationErrors /*errs*/ doList⁔(/*this*/ ж<validatingObjectWalker> Ꮡv, ж<schema.List> t) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var v = ref Ꮡv.DerefOrNull();

    var (list, err) = listValue(v.allocator, v.value);
    if (err != nil) {
        errs = errorf("%v", err); goto ᒐdone;
    }

    if (list == nil) {
        errs = default; goto ᒐdone;
    }

    defer(Ꮡv.Value.allocator.Free, list, ref ᒐ);
    errs = Ꮡv.visitListItems(t, list);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

internal static ValidationErrors /*errs*/ visitMapItems⁔(/*this*/ ж<validatingObjectWalker> Ꮡv, ж<schema.Map> t, value.Map m) {
    ValidationErrors errs = default;
    ref var v = ref Ꮡv.DerefOrNull();

    m.IterateUsing(v.allocator, [GoFunc("(*validatingObjectWalker).visitMapItems.func1")] (@string keyʗp, value.Value val) => {
        ref var key = ref heap(keyʗp, out var Ꮡkey);
        ref var pe = ref heap<fieldpath.PathElement>(new fieldpath.PathElement(FieldName: Ꮡkey), out var Ꮡpe);
        var tr = t.Value.ElementType;
        var (sf, ok) = t.FindField(key); if (ok) {
            tr = sf.Type;
        } else if ((t.Value.ElementType == new schema.TypeRef())) {
            var evalᴛ1 = errorf("field not declared in schema");
            var evalᴛ2 = pe.String();
            var evalᴛ3 = evalᴛ1.WithPrefix(evalᴛ2);
            errs = appendꓸꓸꓸ(errs, evalᴛ3);
            return false;
        }
        var v2 = Ꮡv.prepareDescent(tr);
        v2.value = val;
        var peʗ1 = pe;
        var evalᴛ4 = v2.validate([GoFunc("(*validatingObjectWalker).visitMapItems.func1.1")] () => peʗ1.String());
        errs = appendꓸꓸꓸ(errs, evalᴛ4);
        Ꮡv.finishDescent(v2);
        return true;
    });
    return errs;
}

internal static ValidationErrors /*errs*/ doMap⁔(/*this*/ ж<validatingObjectWalker> Ꮡv, ж<schema.Map> t) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var v = ref Ꮡv.DerefOrNull();

    var (m, err) = mapValue(v.allocator, v.value);
    if (err != nil) {
        errs = errorf("%v", err); goto ᒐdone;
    }
    if (m == nil) {
        errs = default; goto ᒐdone;
    }
    defer(Ꮡv.Value.allocator.Free, m, ref ᒐ);
    errs = Ꮡv.visitMapItems(t, m);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

} // end typed_package
