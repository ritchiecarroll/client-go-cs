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

internal static readonly ж<sync.Pool> ᏑtPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func3")] () => Ꮡ(new toFieldSetWalker())
));
internal static ref sync.Pool tPool => ref ((StaticBox<sync.Pool>)ᏑtPool).ValueSlot;

internal static ж<toFieldSetWalker> toFieldSetWalker⁔(/*this*/ TypedValue tv) {
    var v = ᏑtPool.Get()._<ж<toFieldSetWalker>>();
    v.value = tv.value;
    v.schema = tv.schema;
    v.typeRef = tv.typeRef;
    v.set = Ꮡ(new fieldpath.Set());
    v.allocator = value.NewFreelistAllocator();
    return v;
}

internal static void finished⁔(/*this*/ ж<toFieldSetWalker> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    v.schema = default;
    v.typeRef = new schema.TypeRef();
    v.path = default;
    v.set = default;
    ᏑtPool.Put(Ꮡv.OrTypedNil());
}

partial struct toFieldSetWalker {
    internal value.Value value;
    internal ж<schema.Schema> schema;
    internal schema.TypeRef typeRef;
    internal ж<fieldpath.Set> set;
    internal fieldpath.Path path;
    internal ж<slice<ж<toFieldSetWalker>>> spareWalkers;
    internal value.Allocator allocator;
}

internal static ж<toFieldSetWalker> prepareDescent⁔(/*this*/ ref toFieldSetWalker v, fieldpath.PathElement pe, schema.TypeRef tr) {
    if (v.spareWalkers == nil) {
        v.spareWalkers = Ꮡ(slice<ж<toFieldSetWalker>>([]));
    }
    ж<toFieldSetWalker> v2 = default;
    nint n = len(v.spareWalkers.ValueSlot); if (n > 0) {
        (v2, v.spareWalkers.ValueSlot) = ((v.spareWalkers.ValueSlot)[n - 1], (v.spareWalkers.ValueSlot).slice(0, n - 1));
    } else {
        v2 = Ꮡ(new toFieldSetWalker());
    }
    v2.Value = v;
    v2.typeRef = tr;
    v2.path = append(v2.path, pe);
    return v2;
}

internal static void finishDescent⁔(/*this*/ ref toFieldSetWalker v, ж<toFieldSetWalker> Ꮡv2) {
    ref var v2 = ref Ꮡv2.DerefOrNull();

    v.path = v2.path.slice(0, len(v2.path) - 1);
    v.spareWalkers.ValueSlot = append(v.spareWalkers.ValueSlot, Ꮡv2);
}

internal static ValidationErrors toFieldSet⁔(/*this*/ ж<toFieldSetWalker> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    return resolveSchema(v.schema, v.typeRef, v.value, new toFieldSetWalkerжatomHandler(Ꮡv));
}

internal static ValidationErrors doScalar⁔(/*this*/ ref toFieldSetWalker v, ж<schema.Scalar> t) {
    v.set.Insert(v.path);

    return default;
}

internal static ValidationErrors /*errs*/ visitListItems⁔(/*this*/ ref toFieldSetWalker v, ж<schema.List> Ꮡt, value.List list) {
    ValidationErrors errs = default;
    ref var t = ref Ꮡt.DerefOrNull();

    var seen = fieldpath.MakePathElementSet(list.Length());
    var duplicates = fieldpath.MakePathElementSet(list.Length());
    for (nint i = 0; i < list.Length(); i++) {
        var child = list.At(i);
        var (pe, _) = listItemToPathElement(v.allocator, v.schema, ref (Ꮡt).DerefOrNull(), child);
        if (seen.Has(pe)) {
            if (duplicates.Has(pe)) {
            } else {
                v.set.Insert(append(v.path, pe));
                duplicates.Insert(pe);
            }
        } else {
            seen.Insert(pe);
        }
    }

    for (nint i = 0; i < list.Length(); i++) {
        var child = list.At(i);
        var (pe, _) = listItemToPathElement(v.allocator, v.schema, ref (Ꮡt).DerefOrNull(), child);
        if (duplicates.Has(pe)) {
            continue;
        }
        var v2 = v.prepareDescent(pe, t.ElementType);
        v2.value = child;
        errs = appendꓸꓸꓸ(errs, v2.toFieldSet());

        v2.set.Insert(v2.path);
        v.finishDescent(v2);
    }
    return errs;
}

internal static ValidationErrors /*errs*/ doList⁔(/*this*/ ж<toFieldSetWalker> Ꮡv, ж<schema.List> Ꮡt) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var v = ref Ꮡv.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    var (list, _) = listValue(v.allocator, v.value);
    if (list != nil) {
        defer(Ꮡv.Value.allocator.Free, list, ref ᒐ);
    }
    if (t.ElementRelationship == schema.Atomic) {
        v.set.Insert(v.path);
        errs = default; goto ᒐdone;
    }

    if (list == nil) {
        errs = default; goto ᒐdone;
    }

    errs = v.visitListItems(Ꮡt, list);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

internal static ValidationErrors /*errs*/ visitMapItems⁔(/*this*/ ж<toFieldSetWalker> Ꮡv, ж<schema.Map> t, value.Map m) {
    ValidationErrors errs = default;

    m.Iterate([GoFunc("(*toFieldSetWalker).visitMapItems.func1")] (@string keyʗp, value.Value val) => {
        ref var key = ref heap(keyʗp, out var Ꮡkey);
        var pe = new fieldpath.PathElement(FieldName: Ꮡkey);

        var tr = t.Value.ElementType;
        {
            var (sf, ok) = t.FindField(key); if (ok) {
                tr = sf.Type;
            }
        }
        var v2 = Ꮡv.Value.prepareDescent(pe, tr);
        v2.value = val;
        var evalᴛ1 = v2.toFieldSet();
        errs = appendꓸꓸꓸ(errs, evalᴛ1);
        if (val.IsNull() || (val.IsMap() && val.AsMap().Length() == 0)) {
            v2.set.Insert(v2.path);
        } else if (t.FindField(key) is var (_, ok) && !ok) {
            v2.set.Insert(v2.path);
        }
        Ꮡv.Value.finishDescent(v2);
        return true;
    });
    return errs;
}

internal static ValidationErrors /*errs*/ doMap⁔(/*this*/ ж<toFieldSetWalker> Ꮡv, ж<schema.Map> Ꮡt) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var v = ref Ꮡv.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    var (m, _) = mapValue(v.allocator, v.value);
    if (m != nil) {
        defer(Ꮡv.Value.allocator.Free, m, ref ᒐ);
    }
    if (t.ElementRelationship == schema.Atomic) {
        v.set.Insert(v.path);
        errs = default; goto ᒐdone;
    }

    if (m == nil) {
        errs = default; goto ᒐdone;
    }

    errs = Ꮡv.visitMapItems(Ꮡt, m);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

} // end typed_package
