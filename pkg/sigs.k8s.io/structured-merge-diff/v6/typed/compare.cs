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

using fmt = fmt_package;
using strings = strings_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class typed_package {

partial struct Comparison {
    public ж<fieldpath.Set> Removed;
    public ж<fieldpath.Set> Modified;
    public ж<fieldpath.Set> Added;
}

internal static bool IsSame⁔(/*this*/ ref Comparison c) {
    return c.Removed.Empty() && c.Modified.Empty() && c.Added.Empty();
}

internal static @string String⁔(/*this*/ ref Comparison c) {
    ref var bld = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡbld);
    if (!c.Modified.Empty()) {
        Ꮡbld.WriteString(fmt.Sprintf("- Modified Fields:\n%v\n"u8, c.Modified.OrTypedNil()));
    }
    if (!c.Added.Empty()) {
        Ꮡbld.WriteString(fmt.Sprintf("- Added Fields:\n%v\n"u8, c.Added.OrTypedNil()));
    }
    if (!c.Removed.Empty()) {
        Ꮡbld.WriteString(fmt.Sprintf("- Removed Fields:\n%v\n"u8, c.Removed.OrTypedNil()));
    }
    return bld.String();
}

internal static ж<Comparison> ExcludeFields⁔(/*this*/ ж<Comparison> Ꮡc, ж<fieldpath.Set> Ꮡfields) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var fields = ref Ꮡfields.DerefOrNull();

    if (Ꮡfields == nil || fields.Empty()) {
        return Ꮡc;
    }
    c.Removed = c.Removed.RecursiveDifference(Ꮡfields);
    c.Modified = c.Modified.RecursiveDifference(Ꮡfields);
    c.Added = c.Added.RecursiveDifference(Ꮡfields);
    return Ꮡc;
}

internal static partial ж<Comparison> FilterFields⁔(/*this*/ ж<Comparison> Ꮡc, fieldpath.Filter filter) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (filter == nil) {
        return Ꮡc;
    }
    c.Removed = filter.Filter(c.Removed);
    c.Modified = filter.Filter(c.Modified);
    c.Added = filter.Filter(c.Added);
    return Ꮡc;
}

partial struct compareWalker {
    internal value.Value lhs;
    internal value.Value rhs;
    internal ж<schema.Schema> schema;
    internal schema.TypeRef typeRef;
    internal fieldpath.Path path;
    internal ж<Comparison> comparison;
    internal bool inLeaf;
    internal ж<slice<ж<compareWalker>>> spareWalkers;
    internal value.Allocator allocator;
}

internal static ValidationErrors /*errs*/ compare⁔(/*this*/ ж<compareWalker> Ꮡw, Func<@string> prefixFn) {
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
        errs = appendꓸꓸꓸ(errs, handleAtom(alhs, w.typeRef, new compareWalkerжatomHandler(Ꮡw)));
    } else if (w.lhs == nil || Ꮡalhs.ΔEquals(Ꮡarhs)) {
        errs = appendꓸꓸꓸ(errs, handleAtom(arhs, w.typeRef, new compareWalkerжatomHandler(Ꮡw)));
    } else {
        ref var w2 = ref heap<compareWalker>(w, out var Ꮡw2);
        errs = appendꓸꓸꓸ(errs, handleAtom(alhs, w.typeRef, new compareWalkerжatomHandler(Ꮡw2)));
        errs = appendꓸꓸꓸ(errs, handleAtom(arhs, w.typeRef, new compareWalkerжatomHandler(Ꮡw)));
    }

    if (!w.inLeaf) {
        if (w.lhs == nil) {
            w.comparison.Added.Insert(w.path);
        } else if (w.rhs == nil) {
            w.comparison.Removed.Insert(w.path);
        }
    }
    return errs.WithLazyPrefix(prefixFn);
}

internal static void doLeaf⁔(/*this*/ ref compareWalker w) {
    if (w.inLeaf) {
        return;
    }
    w.inLeaf = true;

    if (w.lhs == nil) {
        w.comparison.Added.Insert(w.path);
    } else if (w.rhs == nil) {
        w.comparison.Removed.Insert(w.path);
    } else if (!value.EqualsUsing(w.allocator, w.rhs, w.lhs)) {
        w.comparison.Modified.Insert(w.path);
    }
}

internal static ValidationErrors doScalar⁔(/*this*/ ref compareWalker w, ж<schema.Scalar> t) {
    var lerrs = validateScalar(ref (t).DerefOrNull(), w.lhs, "lhs: ");
    var rerrs = validateScalar(ref (t).DerefOrNull(), w.rhs, "rhs: ");
    if (len(lerrs) > 0 && len(rerrs) > 0) {
        return appendꓸꓸꓸ(lerrs, rerrs);
    }

    w.doLeaf();

    return default;
}

internal static ж<compareWalker> prepareDescent⁔(/*this*/ ref compareWalker w, fieldpath.PathElement pe, schema.TypeRef tr, ж<Comparison> cmp) {
    if (w.spareWalkers == nil) {
        w.spareWalkers = Ꮡ(slice<ж<compareWalker>>([]));
    }
    ж<compareWalker> w2 = default;
    nint n = len(w.spareWalkers.ValueSlot); if (n > 0) {
        (w2, w.spareWalkers.ValueSlot) = ((w.spareWalkers.ValueSlot)[n - 1], (w.spareWalkers.ValueSlot).slice(0, n - 1));
    } else {
        w2 = Ꮡ(new compareWalker());
    }
    w2.Value = w;
    w2.typeRef = tr;
    w2.path = append(w2.path, pe);
    w2.lhs = default;
    w2.rhs = default;
    w2.comparison = cmp;
    return w2;
}

internal static void finishDescent⁔(/*this*/ ref compareWalker w, ж<compareWalker> Ꮡw2) {
    ref var w2 = ref Ꮡw2.DerefOrNull();

    w.path = w2.path.slice(0, len(w2.path) - 1);
    w.spareWalkers.ValueSlot = append(w.spareWalkers.ValueSlot, Ꮡw2);
}

internal static (value.Map, ValidationErrors) derefMap⁔(/*this*/ ref compareWalker w, @string prefix, value.Value v) {
    if (v == nil) {
        return (default, default);
    }
    var (m, err) = mapValue(w.allocator, v);
    if (err != nil) {
        return (default, errorf("%v: %v", prefix, err));
    }
    return (m, default);
}

internal static ValidationErrors /*errs*/ visitListItems⁔(/*this*/ ref compareWalker w, ж<schema.List> t, value.List lhs, value.List rhs) {
    ValidationErrors errs = default;

    nint rLen = 0;
    if (rhs != nil) {
        rLen = rhs.Length();
    }
    nint lLen = 0;
    if (lhs != nil) {
        lLen = lhs.Length();
    }

    nint maxLength = rLen;
    if (lLen > maxLength) {
        maxLength = lLen;
    }
    var allPEs = new slice<fieldpath.PathElement>(0, maxLength);

    var lValues = fieldpath.MakePathElementMap(lLen);
    for (nint i = 0; i < lLen; i++) {
        var child = lhs.At(i);
        var (pe, err) = listItemToPathElement(w.allocator, w.schema, ref (t).DerefOrNull(), child);
        if (err != nil) {
            errs = appendꓸꓸꓸ(errs, errorf("element %v: %v", i, err.Error()));
            continue;
        }

        var (v, found) = lValues.Get(pe); if (found) {
            var list = v._<slice<value.Value>>();
            lValues.Insert(pe, append(list, child));
        } else {
            lValues.Insert(pe, slice<value.Value>([child]));
            allPEs = append(allPEs, pe);
        }
    }

    var rValues = fieldpath.MakePathElementMap(rLen);
    for (nint i = 0; i < rLen; i++) {
        var rValue = rhs.At(i);
        var (pe, err) = listItemToPathElement(w.allocator, w.schema, ref (t).DerefOrNull(), rValue);
        if (err != nil) {
            errs = appendꓸꓸꓸ(errs, errorf("element %v: %v", i, err.Error()));
            continue;
        }
        var (v, found) = rValues.Get(pe); if (found) {
            var list = v._<slice<value.Value>>();
            rValues.Insert(pe, append(list, rValue));
        } else {
            rValues.Insert(pe, slice<value.Value>([rValue]));
            var (_, foundΔ1) = lValues.Get(pe); if (!foundΔ1) {
                allPEs = append(allPEs, pe);
            }
        }
    }

    foreach (var (_, pe) in range(allPEs)) {
        var lList = slice<value.Value>(default);
        {
            var (l, ok) = lValues.Get(pe); if (ok) {
                lList = l._<slice<value.Value>>();
            }
        }
        var rList = slice<value.Value>(default);
        {
            var (l, ok) = rValues.Get(pe); if (ok) {
                rList = l._<slice<value.Value>>();
            }
        }

        switch (ᐧ) {
        case {} when len(lList) == 0 && len(rList) == 0: {
            return errs;
        }
        case {} when len(lList) <= 1 && len(rList) <= 1: {
            var lValue = ((value.Value)default);
            if (len(lList) != 0) {
                lValue = lList[0];
            }
            var rValue = ((value.Value)default);
            if (len(rList) != 0) {
                rValue = rList[0];
            }
            errs = appendꓸꓸꓸ(errs, w.compareListItem(t, pe, lValue, rValue));
            break;
        }
        case {} when len(lList) >= 2 && len(rList) >= 2: {
            [GoFunc("(*compareWalker).visitListItems.func1")] bool listEqual(slice<value.Value> lListΔ2, slice<value.Value> rListΔ2) {
                if (len(lListΔ2) != len(rListΔ2)) {
                    return false;
                }
                foreach (var i in range(len(lListΔ2))) {
                    if (!value.ΔEquals(lListΔ2[i], rListΔ2[i])) {
                        return false;
                    }
                }
                return true;
            }
            if (!listEqual(lList, rList)) {
                w.comparison.Modified.Insert(append(w.path, pe));
            }
            break;
        }
        case {} when len(lList) is >= 2: {
            if (len(rList) != 0) {
                errs = appendꓸꓸꓸ(errs, w.compareListItem(t, pe, default, rList[0]));
            }
            w.comparison.Removed.Insert(append(w.path, pe));
            break;
        }
        case {} when len(rList) is >= 2: {
            if (len(lList) != 0) {
                errs = appendꓸꓸꓸ(errs, w.compareListItem(t, pe, lList[0], default));
            }
            w.comparison.Added.Insert(append(w.path, pe));
            break;
        }}

    }

    return errs;
}

internal static (slice<fieldpath.PathElement>, fieldpath.PathElementValueMap, ValidationErrors) indexListPathElements⁔(/*this*/ ref compareWalker w, ж<schema.List> t, value.List list) {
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
        var (_, found) = observed.Get(pe); if (found) {
            continue;
        }
        observed.Insert(pe, child);
        pes = append(pes, pe);
    }
    return (pes, observed, errs);
}

internal static ValidationErrors compareListItem⁔(/*this*/ ref compareWalker w, ж<schema.List> Ꮡt, fieldpath.PathElement pe, value.Value lChild, value.Value rChild) {
    ref var t = ref Ꮡt.DerefOrNull();

    var w2 = w.prepareDescent(pe, t.ElementType, w.comparison);
    w2.lhs = lChild;
    w2.rhs = rChild;
    var peʗ1 = pe;
    var errs = w2.compare([GoWrapper("PathElement.String-fm", "sigs.k8s.io/structured-merge-diff/v6/fieldpath")] () => peʗ1.String());
    w.finishDescent(w2);
    return errs;
}

internal static (value.List, ValidationErrors) derefList⁔(/*this*/ ref compareWalker w, @string prefix, value.Value v) {
    if (v == nil) {
        return (default, default);
    }
    var (l, err) = listValue(w.allocator, v);
    if (err != nil) {
        return (default, errorf("%v: %v", prefix, err));
    }
    return (l, default);
}

internal static ValidationErrors /*errs*/ doList⁔(/*this*/ ж<compareWalker> Ꮡw, ж<schema.List> Ꮡt) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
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
        w.doLeaf();
        errs = default; goto ᒐdone;
    }

    if (lhs == nil && rhs == nil) {
        errs = default; goto ᒐdone;
    }

    errs = w.visitListItems(Ꮡt, lhs, rhs);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

internal static ValidationErrors /*errs*/ visitMapItem⁔(/*this*/ ref compareWalker w, ж<schema.Map> Ꮡt, map<@string, any> @out, @string keyʗp, value.Value lhs, value.Value rhs) {
    ValidationErrors errs = default;
    ref var t = ref Ꮡt.DerefOrNull();
    ref var key = ref heap(keyʗp, out var Ꮡkey);

    var fieldType = t.ElementType;
    var (sf, ok) = Ꮡt.FindField(key); if (ok) {
        fieldType = sf.Type;
    }
    var pe = new fieldpath.PathElement(FieldName: Ꮡkey);
    var w2 = w.prepareDescent(pe, fieldType, w.comparison);
    w2.lhs = lhs;
    w2.rhs = rhs;
    var peʗ1 = pe;
    errs = appendꓸꓸꓸ(errs, w2.compare([GoWrapper("PathElement.String-fm", "sigs.k8s.io/structured-merge-diff/v6/fieldpath")] () => peʗ1.String()));
    w.finishDescent(w2);
    return errs;
}

internal static ValidationErrors /*errs*/ visitMapItems⁔(/*this*/ ж<compareWalker> Ꮡw, ж<schema.Map> t, value.Map lhs, value.Map rhs) {
    ValidationErrors errs = default;
    ref var w = ref Ꮡw.DerefOrNull();

    var @out = new map<@string, any>{};

    var outʗ1 = @out;
    value.MapZipUsing(w.allocator, lhs, rhs, value.Unordered, [GoFunc("(*compareWalker).visitMapItems.func1")] (@string key, value.Value lhsValue, value.Value rhsValue) => {
        var evalᴛ1 = Ꮡw.visitMapItem(t, outʗ1, key, lhsValue, rhsValue);
        errs = appendꓸꓸꓸ(errs, evalᴛ1);
        return true;
    });

    return errs;
}

internal static ValidationErrors /*errs*/ doMap⁔(/*this*/ ж<compareWalker> Ꮡw, ж<schema.Map> Ꮡt) { ValidationErrors errs = default; GoFrame ᒐ = default; try {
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
        w.doLeaf();
        errs = default; goto ᒐdone;
    }

    if (lhs == nil && rhs == nil) {
        errs = default; goto ᒐdone;
    }

    errs = appendꓸꓸꓸ(errs, Ꮡw.visitMapItems(Ꮡt, lhs, rhs));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return errs; }

} // end typed_package
