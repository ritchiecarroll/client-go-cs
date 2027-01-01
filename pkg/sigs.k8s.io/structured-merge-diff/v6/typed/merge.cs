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

using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class typed_package {

partial struct mergingWalker {
    internal value.Value lhs;
    internal value.Value rhs;
    internal ж<schema.Schema> schema;
    internal schema.TypeRef typeRef;
    internal fieldpath.Path path;
    internal mergeRule rule;
    internal mergeRule postItemHook;
    internal ж<any> @out;
    internal bool inLeaf;
    internal ж<slice<ж<mergingWalker>>> spareWalkers;
    internal value.Allocator allocator;
}

internal delegate void mergeRule(ж<mergingWalker> w);

[GoLazy] partial class lazyᴛruleKeepRHS { internal static mergeRule ruleKeepRHS = new mergeRule([GoFunc("init.func1")] (ж<mergingWalker> w) => {
    if (w.rhs != nil) {
        ref var v = ref heap<any>(w.rhs.Unstructured(), out var Ꮡv);
        w.@out = Ꮡv;
    } else if (w.lhs != nil) {
        ref var v = ref heap<any>(w.lhs.Unstructured(), out var Ꮡv);
        w.@out = Ꮡv;
    }
}); }

internal static partial ValidationErrors /*errs*/ merge⁔(/*this*/ ж<mergingWalker> Ꮡw, Func<@string> prefixFn) {
    ValidationErrors errs = default;
    ref var w = ref Ꮡw.DerefOrNull();

    if (w.lhs == nil && w.rhs == nil) {
        return errorf("at least one of lhs and rhs must be provided");
    }
    var (a, ok) = w.schema.Resolve(w.typeRef);
    if (!ok) {
        return errorf("schema error: no type found matching: %v", w.typeRef.NamedType.Value);
    }

    ref var alhs = ref heap<schema.Atom>(deduceAtom(a, w.lhs), out var Ꮡalhs);
    ref var arhs = ref heap<schema.Atom>(deduceAtom(a, w.rhs), out var Ꮡarhs);

    if (w.rhs == nil) {
        errs = appendꓸꓸꓸ(errs, handleAtom(alhs, w.typeRef, new mergingWalkerжatomHandler(Ꮡw)));
    } else if (w.lhs == nil || Ꮡalhs.ΔEquals(Ꮡarhs)) {
        errs = appendꓸꓸꓸ(errs, handleAtom(arhs, w.typeRef, new mergingWalkerжatomHandler(Ꮡw)));
    } else {
        ref var w2 = ref heap<mergingWalker>(w, out var Ꮡw2);
        errs = appendꓸꓸꓸ(errs, handleAtom(alhs, w.typeRef, new mergingWalkerжatomHandler(Ꮡw2)));
        errs = appendꓸꓸꓸ(errs, handleAtom(arhs, w.typeRef, new mergingWalkerжatomHandler(Ꮡw)));
    }

    if (!w.inLeaf && w.postItemHook != nil) {
        w.postItemHook(Ꮡw);
    }
    return errs.WithLazyPrefix(prefixFn);
}

internal static partial void doLeaf⁔(/*this*/ ж<mergingWalker> Ꮡw) {
    ref var w = ref Ꮡw.DerefOrNull();

    if (w.inLeaf) {
        return;
    }
    w.inLeaf = true;

    w.rule(Ꮡw);
}

internal static ValidationErrors doScalar⁔(/*this*/ ж<mergingWalker> Ꮡw, ж<schema.Scalar> t) {
    ref var w = ref Ꮡw.DerefOrNull();

    var lerrs = validateScalar(ref (t).DerefOrNull(), w.lhs, "lhs: ");
    var rerrs = validateScalar(ref (t).DerefOrNull(), w.rhs, "rhs: ");
    if (len(lerrs) > 0 && len(rerrs) > 0) {
        return appendꓸꓸꓸ(lerrs, rerrs);
    }

    Ꮡw.doLeaf();

    return default;
}

internal static ж<mergingWalker> prepareDescent⁔(/*this*/ ref mergingWalker w, fieldpath.PathElement pe, schema.TypeRef tr) {
    if (w.spareWalkers == nil) {
        w.spareWalkers = Ꮡ(slice<ж<mergingWalker>>([]));
    }
    ж<mergingWalker> w2 = default;
    nint n = len(w.spareWalkers.ValueSlot); if (n > 0) {
        (w2, w.spareWalkers.ValueSlot) = ((w.spareWalkers.ValueSlot)[n - 1], (w.spareWalkers.ValueSlot).slice(0, n - 1));
    } else {
        w2 = Ꮡ(new mergingWalker());
    }
    w2.Value = w;
    w2.typeRef = tr;
    w2.path = append(w2.path, pe);
    w2.lhs = default;
    w2.rhs = default;
    w2.@out = default;
    return w2;
}

internal static void finishDescent⁔(/*this*/ ref mergingWalker w, ж<mergingWalker> Ꮡw2) {
    ref var w2 = ref Ꮡw2.DerefOrNull();

    w.path = w2.path.slice(0, len(w2.path) - 1);
    w.spareWalkers.ValueSlot = append(w.spareWalkers.ValueSlot, Ꮡw2);
}

internal static (value.Map, ValidationErrors) derefMap⁔(/*this*/ ref mergingWalker w, @string prefix, value.Value v) {
    if (v == nil) {
        return (default, default);
    }
    var (m, err) = mapValue(w.allocator, v);
    if (err != nil) {
        return (default, errorf("%v: %v", prefix, err));
    }
    return (m, default);
}

internal static ValidationErrors /*errs*/ visitListItems⁔(/*this*/ ref mergingWalker w, ж<schema.List> t, value.List lhs, value.List rhs) {
    ValidationErrors errs = default;

    nint rLen = 0;
    if (rhs != nil) {
        rLen = rhs.Length();
    }
    nint lLen = 0;
    if (lhs != nil) {
        lLen = lhs.Length();
    }
    nint outLen = lLen;
    if (outLen < rLen) {
        outLen = rLen;
    }
    var @out = new slice<any>(0, outLen);

    var (rhsPEs, observedRHS, rhsErrs) = w.indexListPathElements(t, rhs, false);
    errs = appendꓸꓸꓸ(errs, rhsErrs);
    var (lhsPEs, observedLHS, lhsErrs) = w.indexListPathElements(t, lhs, true);
    errs = appendꓸꓸꓸ(errs, lhsErrs);

    if (len(errs) != 0) {
        return errs;
    }

    var sharedOrder = new slice<ж<fieldpath.PathElement>>(0, rLen);
    foreach (var i in range(len(rhsPEs))) {
        var pe = Ꮡ(rhsPEs, i);
        var (_, ok) = observedLHS.Get(pe.Value); if (ok) {
            sharedOrder = append(sharedOrder, pe);
        }
    }

    ж<fieldpath.PathElement> nextShared = default;
    if (len(sharedOrder) > 0) {
        nextShared = sharedOrder[0];
        sharedOrder = sharedOrder[1..];
    }

    var mergedRHS = fieldpath.MakePathElementMap(len(rhsPEs));
    (lLen, rLen) = (len(lhsPEs), len(rhsPEs));
    for ((nint lI, nint rI) = (0, 0); lI < lLen || rI < rLen; ) {
        if (lI < lLen && rI < rLen) {
            var pe = lhsPEs[lI];
            if (pe.ΔEquals(rhsPEs[rI])) {
                mergedRHS.Insert(pe, new EmptyStruct());
                var (lChild, _) = observedLHS.Get(pe);
                var (rChild, _) = observedRHS.Get(pe);
                var (mergeOut, errsΔ1) = w.mergeListItem(t, pe, lChild, rChild);
                errsΔ1 = appendꓸꓸꓸ(errsΔ1, errsΔ1);
                if (mergeOut != nil) {
                    @out = append(@out, mergeOut.ValueSlot);
                }
                lI++;
                rI++;

                nextShared = default;
                if (len(sharedOrder) > 0) {
                    nextShared = sharedOrder[0];
                    sharedOrder = sharedOrder[1..];
                }
                continue;
            }
            var (_, ok) = observedRHS.Get(pe); if (ok && nextShared != nil && !nextShared.ΔEquals(lhsPEs[lI])) {
                lI++;
                continue;
            }
        }
        if (lI < lLen) {
            var pe = lhsPEs[lI];
            var (_, ok) = observedRHS.Get(pe); if (!ok) {
                var lChild = lhs.AtUsing(w.allocator, lI);
                var (mergeOut, errsΔ2) = w.mergeListItem(t, pe, lChild, default);
                errsΔ2 = appendꓸꓸꓸ(errsΔ2, errsΔ2);
                if (mergeOut != nil) {
                    @out = append(@out, mergeOut.ValueSlot);
                }
                lI++;
                continue;
            } else if (mergedRHS.Get(pe) is var (_, okΔ1) && okΔ1) {
                lI++;
            }
        }
        if (rI < rLen) {
            var pe = rhsPEs[rI];
            mergedRHS.Insert(pe, new EmptyStruct());
            var (lChild, _) = observedLHS.Get(pe);
            var (rChild, _) = observedRHS.Get(pe);
            var (mergeOut, errsΔ3) = w.mergeListItem(t, pe, lChild, rChild);
            errsΔ3 = appendꓸꓸꓸ(errsΔ3, errsΔ3);
            if (mergeOut != nil) {
                @out = append(@out, mergeOut.ValueSlot);
            }
            rI++;
            if (nextShared != nil && nextShared.ΔEquals(pe)) {
                nextShared = default;
                if (len(sharedOrder) > 0) {
                    nextShared = sharedOrder[0];
                    sharedOrder = sharedOrder[1..];
                }
            }
        }
    }

    if (len(@out) > 0) {
        ref var i = ref heap<any>((any)(@out), out var Ꮡi);
        w.@out = Ꮡi;
    }

    return errs;
}

internal static (slice<fieldpath.PathElement>, fieldpath.PathElementValueMap, ValidationErrors) indexListPathElements⁔(/*this*/ ref mergingWalker w, ж<schema.List> t, value.List list, bool allowDuplicates) {
    ValidationErrors errs = default;
    nint length = 0;
    if (list != nil) {
        length = list.Length();
    }
    var observed = fieldpath.MakePathElementValueMap(length);
    var pes = new slice<fieldpath.PathElement>(0, length);
    for (nint i = 0; i < length; i++) {
        var child = list.At(i);
        var (pe, err) = listItemToPathElement(w.allocator, w.schema, ref (t).DerefOrNull(), child);
        if (err != nil) {
            errs = appendꓸꓸꓸ(errs, errorf("element %v: %v", i, err.Error()));
            continue;
        }
        var (_, found) = observed.Get(pe); if (found && !allowDuplicates) {
            errs = appendꓸꓸꓸ(errs, errorf("duplicate entries for key %v", pe.String()));
            continue;
        } else if (!found) {
            observed.Insert(pe, child);
        } else {
            observed.Insert(pe, value.NewValueInterface(default));
        }
        pes = append(pes, pe);
    }
    return (pes, observed, errs);
}

internal static (ж<any> @out, ValidationErrors errs) mergeListItem⁔(/*this*/ ref mergingWalker w, ж<schema.List> Ꮡt, fieldpath.PathElement pe, value.Value lChild, value.Value rChild) {
    ж<any> @out = default;
    ValidationErrors errs = default;
    ref var t = ref Ꮡt.DerefOrNull();

    var w2 = w.prepareDescent(pe, t.ElementType);
    w2.lhs = lChild;
    w2.rhs = rChild;
    var peʗ1 = pe;
    errs = appendꓸꓸꓸ(errs, w2.merge([GoWrapper("PathElement.String-fm", "sigs.k8s.io/structured-merge-diff/v6/fieldpath")] () => peʗ1.String()));
    if (w2.@out != nil) {
        @out = w2.@out;
    }
    w.finishDescent(w2);
    return (@out, errs);
}

internal static (value.List, ValidationErrors) derefList⁔(/*this*/ ref mergingWalker w, @string prefix, value.Value v) {
    if (v == nil) {
        return (default, default);
    }
    var (l, err) = listValue(w.allocator, v);
    if (err != nil) {
        return (default, errorf("%v: %v", prefix, err));
    }
    return (l, default);
}

internal static ValidationErrors /*errs*/ doList⁔(/*this*/ ж<mergingWalker> Ꮡw, ж<schema.List> Ꮡt) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    var (lhs, _) = w.derefList("lhs: ", w.lhs);
    if (lhs != nil) {
        defer(Ꮡw.Value.allocator.Free, lhs, ref ᒐ);
    }
    var (rhs, _) = w.derefList("rhs: ", w.rhs);
    if (rhs != nil) {
        defer(Ꮡw.Value.allocator.Free, rhs, ref ᒐ);
    }

    var emptyPromoteToLeaf = (lhs == nil || lhs.Length() == 0) && (rhs == nil || rhs.Length() == 0);

    if (t.ElementRelationship == schema.Atomic || emptyPromoteToLeaf) {
        Ꮡw.doLeaf();
        errs = default; goto ᒐdone;
    }

    if (lhs == nil && rhs == nil) {
        errs = default; goto ᒐdone;
    }

    errs = w.visitListItems(Ꮡt, lhs, rhs);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

internal static ValidationErrors /*errs*/ visitMapItem⁔(/*this*/ ref mergingWalker w, ж<schema.Map> Ꮡt, map<@string, any> @out, @string keyʗp, value.Value lhs, value.Value rhs) {
    ValidationErrors errs = default;
    ref var t = ref Ꮡt.DerefOrNull();
    ref var key = ref heap(keyʗp, out var Ꮡkey);

    var fieldType = t.ElementType;
    var (sf, ok) = Ꮡt.FindField(key); if (ok) {
        fieldType = sf.Type;
    }
    var pe = new fieldpath.PathElement(FieldName: Ꮡkey);
    var w2 = w.prepareDescent(pe, fieldType);
    w2.lhs = lhs;
    w2.rhs = rhs;
    var peʗ1 = pe;
    errs = appendꓸꓸꓸ(errs, w2.merge([GoWrapper("PathElement.String-fm", "sigs.k8s.io/structured-merge-diff/v6/fieldpath")] () => peʗ1.String()));
    if (w2.@out != nil) {
        @out[key] = w2.@out.ValueSlot;
    }
    w.finishDescent(w2);
    return errs;
}

internal static ValidationErrors /*errs*/ visitMapItems⁔(/*this*/ ж<mergingWalker> Ꮡw, ж<schema.Map> t, value.Map lhs, value.Map rhs) {
    ValidationErrors errs = default;
    ref var w = ref Ꮡw.DerefOrNull();

    var @out = new map<@string, any>{};

    var outʗ1 = @out;
    value.MapZipUsing(w.allocator, lhs, rhs, value.Unordered, [GoFunc("(*mergingWalker).visitMapItems.func1")] (@string key, value.Value lhsValue, value.Value rhsValue) => {
        var evalᴛ1 = Ꮡw.visitMapItem(t, outʗ1, key, lhsValue, rhsValue);
        errs = appendꓸꓸꓸ(errs, evalᴛ1);
        return true;
    });
    if (len(@out) > 0) {
        ref var i = ref heap<any>((any)(@out), out var Ꮡi);
        w.@out = Ꮡi;
    }

    return errs;
}

internal static ValidationErrors /*errs*/ doMap⁔(/*this*/ ж<mergingWalker> Ꮡw, ж<schema.Map> Ꮡt) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    var (lhs, _) = w.derefMap("lhs: ", w.lhs);
    if (lhs != nil) {
        defer(Ꮡw.Value.allocator.Free, lhs, ref ᒐ);
    }
    var (rhs, _) = w.derefMap("rhs: ", w.rhs);
    if (rhs != nil) {
        defer(Ꮡw.Value.allocator.Free, rhs, ref ᒐ);
    }
    var emptyPromoteToLeaf = (lhs == nil || lhs.Empty()) && (rhs == nil || rhs.Empty());

    if (t.ElementRelationship == schema.Atomic || emptyPromoteToLeaf) {
        Ꮡw.doLeaf();
        errs = default; goto ᒐdone;
    }

    if (lhs == nil && rhs == nil) {
        errs = default; goto ᒐdone;
    }

    errs = appendꓸꓸꓸ(errs, Ꮡw.visitMapItems(Ꮡt, lhs, rhs));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

} // end typed_package
