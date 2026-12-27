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
using sync = sync_package;
using fieldpath = global::go.sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class typed_package {

internal static readonly ж<sync.Pool> ᏑfmPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func2")] () => Ꮡ(new reconcileWithSchemaWalker())
));
internal static ref sync.Pool fmPool => ref ((StaticBox<sync.Pool>)ᏑfmPool).ValueSlot;

internal static void finished⁔(/*this*/ ж<reconcileWithSchemaWalker> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    v.fieldSet = default;
    v.schema = default;
    v.value = default;
    v.typeRef = new schema.TypeRef();
    v.path = default;
    v.toRemove = default;
    v.toAdd = default;
    ᏑfmPool.Put(Ꮡv.OrTypedNil());
}

partial struct reconcileWithSchemaWalker {
    internal ж<TypedValue> value;
    internal ж<schema.Schema> schema;
    internal ж<fieldpath.Set> fieldSet;
    internal schema.TypeRef typeRef;
    internal fieldpath.Path path;
    internal bool isAtomic;
    internal ж<fieldpath.Set> toRemove;
    internal ж<fieldpath.Set> toAdd;
    internal ж<slice<ж<reconcileWithSchemaWalker>>> spareWalkers;
}

internal static ж<reconcileWithSchemaWalker> prepareDescent⁔(/*this*/ ref reconcileWithSchemaWalker v, fieldpath.PathElement pe, schema.TypeRef tr) {
    if (v.spareWalkers == nil) {
        v.spareWalkers = Ꮡ(slice<ж<reconcileWithSchemaWalker>>([]));
    }
    ж<reconcileWithSchemaWalker> v2 = default;
    nint n = len(v.spareWalkers.ValueSlot); if (n > 0) {
        (v2, v.spareWalkers.ValueSlot) = ((v.spareWalkers.ValueSlot)[n - 1], (v.spareWalkers.ValueSlot).slice(0, n - 1));
    } else {
        v2 = Ꮡ(new reconcileWithSchemaWalker());
    }
    v2.Value = v;
    v2.typeRef = tr;
    v2.path = append(v.path, pe);
    v2.value = v.value;
    return v2;
}

internal static void finishDescent⁔(/*this*/ ref reconcileWithSchemaWalker v, ж<reconcileWithSchemaWalker> Ꮡv2) {
    ref var v2 = ref Ꮡv2.DerefOrNull();

    v2.fieldSet = default;
    v2.schema = default;
    v2.value = default;
    v2.typeRef = new schema.TypeRef();
    if (cap(v2.path) < 20) {
        v2.path = v2.path[..0];
    } else {
        v2.path = default;
    }

    if (v2.toRemove != nil) {
        if (v.toRemove == nil) {
            v.toRemove = v2.toRemove;
        } else {
            v.toRemove = v.toRemove.Union(v2.toRemove);
        }
    }
    if (v2.toAdd != nil) {
        if (v.toAdd == nil) {
            v.toAdd = v2.toAdd;
        } else {
            v.toAdd = v.toAdd.Union(v2.toAdd);
        }
    }
    v2.toRemove = default;
    v2.toAdd = default;

    v.spareWalkers.ValueSlot = append(v.spareWalkers.ValueSlot, Ꮡv2);
}

public static (ж<fieldpath.Set>, error) ReconcileFieldSetWithSchema(ж<fieldpath.Set> fieldset, ж<TypedValue> Ꮡtv) { GoFrame ᒐ = default; try {
    ref var tv = ref Ꮡtv.DerefOrNull();

    var v = ᏑfmPool.Get()._<ж<reconcileWithSchemaWalker>>();
    v.fieldSet = fieldset;
    v.value = Ꮡtv;

    v.schema = tv.schema;
    v.typeRef = tv.typeRef;

    var vʗ1 = v;
    defer(vʗ1.finished, ref ᒐ);
    var errs = v.reconcile();

    if (len(errs) > 0) {
        return (default, fmt.Errorf("errors reconciling field set with schema: %s"u8, errs.Error()));
    }

    if (v.toAdd != nil || v.toRemove != nil) {
        var @out = v.fieldSet;
        if (v.toRemove != nil) {
            @out = @out.RecursiveDifference(v.toRemove);
        }
        if (v.toAdd != nil) {
            @out = @out.Union(v.toAdd);
        }
        return (@out, default);
    }
    return (default, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ValidationErrors /*errs*/ reconcile⁔(/*this*/ ж<reconcileWithSchemaWalker> Ꮡv) {
    ValidationErrors errs = default;
    ref var v = ref Ꮡv.DerefOrNull();

    var (a, ok) = v.schema.Resolve(v.typeRef);
    if (!ok) {
        errs = appendꓸꓸꓸ(errs, errorf("could not resolve %v", v.typeRef));
        return errs;
    }
    return handleAtom(a, v.typeRef, new reconcileWithSchemaWalkerжatomHandler(Ꮡv));
}

internal static ValidationErrors /*errs*/ doScalar⁔(/*this*/ ref reconcileWithSchemaWalker v, ж<schema.Scalar> _) {
    ValidationErrors errs = default;

    return errs;
}

internal static ValidationErrors /*errs*/ visitListItems⁔(/*this*/ ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.List> t, ж<fieldpath.Set> Ꮡelement) {
    ValidationErrors errs = default;
    ref var element = ref Ꮡelement.DerefOrNull();

    [GoFunc("(*reconcileWithSchemaWalker).visitListItems.func1")] void handleElement(fieldpath.PathElement pe, bool isMember) {
        bool hasChildren = default;
        var v2 = Ꮡv.Value.prepareDescent(pe, t.Value.ElementType);
        (v2.fieldSet, hasChildren) = Ꮡelement.Value.Children.Get(pe);
        v2.isAtomic = isMember && !hasChildren;
        var evalᴛ1 = v2.reconcile();
        errs = appendꓸꓸꓸ(errs, evalᴛ1);
        Ꮡv.Value.finishDescent(v2);
    }
    var handleElementʗ1 = handleElement;
    element.Children.Iterate([GoFunc("(*reconcileWithSchemaWalker).visitListItems.func2")] (fieldpath.PathElement pe) => {
        if (Ꮡelement.Value.Members.Has(pe)) {
            return;
        }
        handleElementʗ1(pe, false);
    });
    var handleElementʗ2 = handleElement;
    element.Members.Iterate([GoFunc("(*reconcileWithSchemaWalker).visitListItems.func3")] (fieldpath.PathElement pe) => {
        handleElementʗ2(pe, true);
    });
    return errs;
}

internal static ValidationErrors /*errs*/ doList⁔(/*this*/ ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.List> Ꮡt) {
    ValidationErrors errs = default;
    ref var v = ref Ꮡv.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    if (!v.isAtomic && t.ElementRelationship == schema.Atomic) {
        v.toRemove = fieldpath.NewSet(v.path);
        v.toAdd = fieldpath.NewSet(v.path);
        return errs;
    }
    if (v.fieldSet != nil) {
        errs = Ꮡv.visitListItems(Ꮡt, v.fieldSet);
    }
    return errs;
}

internal static ValidationErrors /*errs*/ visitMapItems⁔(/*this*/ ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.Map> t, ж<fieldpath.Set> Ꮡelement) {
    ValidationErrors errs = default;
    ref var element = ref Ꮡelement.DerefOrNull();

    [GoFunc("(*reconcileWithSchemaWalker).visitMapItems.func1")] void handleElement(fieldpath.PathElement pe, bool isMember) {
        bool hasChildren = default;
        var (tr, ok) = typeRefAtPath(t, pe); if (ok) {
            var v2 = Ꮡv.Value.prepareDescent(pe, tr);
            (v2.fieldSet, hasChildren) = Ꮡelement.Value.Children.Get(pe);
            v2.isAtomic = isMember && !hasChildren;
            var evalᴛ1 = v2.reconcile();
            errs = appendꓸꓸꓸ(errs, evalᴛ1);
            Ꮡv.Value.finishDescent(v2);
        }
    }
    var handleElementʗ1 = handleElement;
    element.Children.Iterate([GoFunc("(*reconcileWithSchemaWalker).visitMapItems.func2")] (fieldpath.PathElement pe) => {
        if (Ꮡelement.Value.Members.Has(pe)) {
            return;
        }
        handleElementʗ1(pe, false);
    });
    var handleElementʗ2 = handleElement;
    element.Members.Iterate([GoFunc("(*reconcileWithSchemaWalker).visitMapItems.func3")] (fieldpath.PathElement pe) => {
        handleElementʗ2(pe, true);
    });

    return errs;
}

internal static ValidationErrors /*errs*/ doMap⁔(/*this*/ ж<reconcileWithSchemaWalker> Ꮡv, ж<schema.Map> Ꮡt) {
    ValidationErrors errs = default;
    ref var v = ref Ꮡv.DerefOrNull();
    ref var t = ref Ꮡt.DerefOrNull();

    if (isUntypedDeducedMap(ref (Ꮡt).DerefOrNull())) {
        return errs;
    }

    if (!v.isAtomic && t.ElementRelationship == schema.Atomic) {
        if (v.fieldSet != nil && v.fieldSet.Size() > 0) {
            v.toRemove = fieldpath.NewSet(v.path);
            v.toAdd = fieldpath.NewSet(v.path);
        }
        return errs;
    }
    if (v.fieldSet != nil) {
        errs = Ꮡv.visitMapItems(Ꮡt, v.fieldSet);
    }
    return errs;
}

internal static (ж<fieldpath.Set>, bool) fieldSetAtPath(ж<fieldpath.Set> Ꮡnode, fieldpath.Path path) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var ok = true;
    foreach (var (_, pe) in range<fieldpath.PathElement>(path)) {
        (Ꮡnode, ok) = node.Children.Get(pe); node = ref Ꮡnode.DerefOrNull(); if (!ok) {
            break;
        }
    }
    return (Ꮡnode, ok);
}

internal static ж<fieldpath.Set> descendToPath(ж<fieldpath.Set> Ꮡnode, fieldpath.Path path) {
    ref var node = ref Ꮡnode.DerefOrNull();

    foreach (var (_, pe) in range<fieldpath.PathElement>(path)) {
        Ꮡnode = node.Children.Descend(pe); node = ref Ꮡnode.DerefOrNull();
    }
    return Ꮡnode;
}

internal static (schema.TypeRef, bool) typeRefAtPath(ж<schema.Map> Ꮡt, fieldpath.PathElement pe) {
    ref var t = ref Ꮡt.DerefOrNull();

    var tr = t.ElementType;
    if (pe.FieldName != nil) {
        var (sf, ok) = Ꮡt.FindField(pe.FieldName.Value); if (ok) {
            tr = sf.Type;
        }
    }
    return (tr, tr != new schema.TypeRef());
}

internal static bool isUntypedDeducedMap(ref schema.Map m) {
    return isUntypedDeducedRef(m.ElementType) && m.Fields == nil;
}

internal static bool isUntypedDeducedRef(schema.TypeRef t) {
    if (t.NamedType != nil) {
        return t.NamedType.Value == "__untyped_deduced_"u8;
    }
    var atom = t.Inlined;
    return atom.Scalar != nil && atom.Scalar.Value == "untyped"u8;
}

} // end typed_package
