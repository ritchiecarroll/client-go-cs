/*
Copyright 2019 The Kubernetes Authors.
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

using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class typed_package {

partial struct removingWalker {
    internal value.Value value;
    internal any @out;
    internal ж<schema.Schema> schema;
    internal ж<fieldpath.Set> toRemove;
    internal value.Allocator allocator;
    internal bool shouldExtract;
}

internal static value.Value removeItemsWithSchema(value.Value val, ж<fieldpath.Set> toRemove, ж<schema.Schema> schemaΔ1, schema.TypeRef typeRef, bool shouldExtract) {
    var w = Ꮡ(new removingWalker(
        value: val,
        schema: schemaΔ1,
        toRemove: toRemove,
        allocator: value.NewFreelistAllocator(),
        shouldExtract: shouldExtract
    ));
    resolveSchema(schemaΔ1, typeRef, val, new removingWalkerжatomHandler(w));
    return value.NewValueInterface(w.@out);
}

internal static partial ValidationErrors doScalar⁔(/*this*/ ref removingWalker w, ж<schema.Scalar> t) {
    w.@out = w.value.Unstructured();
    return default;
}

internal static ValidationErrors /*errs*/ doList⁔(/*this*/ ж<removingWalker> Ꮡw, ж<schema.List> Ꮡt) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    if (!w.value.IsList()) {
        errs = default; goto ᒐdone;
    }
    var l = w.value.AsListUsing(w.allocator);
    defer(Ꮡw.Value.allocator.Free, l, ref ᒐ);
    if (l == nil || l.Length() == 0) {
        if (w.shouldExtract) {
            w.@out = w.value.Unstructured();
        }
        errs = default; goto ᒐdone;
    }

    if (t.ElementRelationship == schema.Atomic) {
        if (w.shouldExtract) {
            w.@out = w.value.Unstructured();
        }
        errs = default; goto ᒐdone;
    }

    slice<any> newItems = default;
    var iter = l.RangeUsing(w.allocator);
    defer(Ꮡw.Value.allocator.Free, iter, ref ᒐ);
    while (iter.Next()) {
        var (_, item) = iter.Item();
        var (pe, _) = listItemToPathElement(w.allocator, w.schema, ref (Ꮡt).DerefOrNull(), item);
        var (path, _) = fieldpath.MakePath(pe);
        var isExactPathMatch = w.toRemove.Has(path);
        var isPrefixMatch = !w.toRemove.WithPrefix(pe).Empty();
        if (w.shouldExtract) {
            if (isPrefixMatch) {
                item = removeItemsWithSchema(item, w.toRemove.WithPrefix(pe), w.schema, t.ElementType, w.shouldExtract);
            }
            if (isExactPathMatch || isPrefixMatch) {
                newItems = append(newItems, item.Unstructured());
            }
        } else {
            if (isExactPathMatch) {
                continue;
            }
            if (isPrefixMatch) {
                item = removeItemsWithSchema(item, w.toRemove.WithPrefix(pe), w.schema, t.ElementType, w.shouldExtract);
            }
            newItems = append(newItems, item.Unstructured());
        }
    }
    if (len(newItems) > 0) {
        w.@out = newItems;
    }
    errs = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

internal static ValidationErrors doMap⁔(/*this*/ ж<removingWalker> Ꮡw, ж<schema.Map> Ꮡt) { GoFrame ᒐ = default; try {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    if (!w.value.IsMap()) {
        return default;
    }
    var m = w.value.AsMapUsing(w.allocator);
    if (m != nil) {
        defer(Ꮡw.Value.allocator.Free, m, ref ᒐ);
    }
    if (m == nil || m.Empty()) {
        if (w.shouldExtract) {
            w.@out = w.value.Unstructured();
        }
        return default;
    }

    if (t.ElementRelationship == schema.Atomic) {
        if (w.shouldExtract) {
            w.@out = w.value.Unstructured();
        }
        return default;
    }

    var fieldTypes = new map<@string, schema.TypeRef>{};
    foreach (var (_, structField) in range(t.Fields)) {
        fieldTypes[structField.Name] = structField.Type;
    }

    var newMap = new map<@string, any>{};
    var fieldTypesʗ1 = fieldTypes;
    var newMapʗ1 = newMap;
    m.Iterate([GoFunc("(*removingWalker).doMap.func1")] (@string kʗp, value.Value val) => {
        ref var k = ref heap(kʗp, out var Ꮡk);
        var pe = new fieldpath.PathElement(FieldName: Ꮡk);
        var (path, _) = fieldpath.MakePath(pe);
        var fieldType = Ꮡt.Value.ElementType;
        var (ft, ok) = fieldTypesʗ1[k, ꟷ]; if (ok) {
            fieldType = ft;
        }
        if (Ꮡw.Value.toRemove.Has(path)) {
            if (Ꮡw.Value.shouldExtract) {
                var evalᴛ1 = removeItemsWithSchema(val, Ꮡw.Value.toRemove, Ꮡw.Value.schema, fieldType, Ꮡw.Value.shouldExtract);
                var evalᴛ2 = evalᴛ1.Unstructured();
                newMapʗ1[k] = evalᴛ2;
            }
            return true;
        }
        var subset = Ꮡw.Value.toRemove.WithPrefix(pe); if (!subset.Empty()) {
            val = removeItemsWithSchema(val, subset, Ꮡw.Value.schema, fieldType, Ꮡw.Value.shouldExtract);
        } else {
            if (Ꮡw.Value.shouldExtract) {
                return true;
            }
        }
        var evalᴛ3 = val.Unstructured();
        newMapʗ1[k] = evalᴛ3;
        return true;
    });
    if (len(newMap) > 0) {
        w.@out = newMap;
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end typed_package
