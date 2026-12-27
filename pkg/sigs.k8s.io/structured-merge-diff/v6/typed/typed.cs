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
using ꓸꓸꓸExtractItemsOption = variadic<typed_package.ExtractItemsOption>;
using ꓸꓸꓸValidationOptions = variadic<typed_package.ValidationOptions>;

partial class typed_package {

partial struct ValidationOptions /*num:nint*/;

public static ValidationOptions AllowDuplicates => /* iota */ 0;

public partial struct extractItemsOptions {
    internal bool appendKeyFields;
}

public delegate void ExtractItemsOption(ж<extractItemsOptions> _);

public static ExtractItemsOption WithAppendKeyFields() {
    return [GoFunc("WithAppendKeyFields.func1")] (ж<extractItemsOptions> opts) => {
        opts.appendKeyFields = true;
    };
}

public static (ж<TypedValue>, error) AsTyped(value.Value v, ж<schema.Schema> s, schema.TypeRef typeRef, params ꓸꓸꓸValidationOptions optsʗp) {
    var opts = optsʗp;

    var tv = Ꮡ(new TypedValue(
        value: v,
        typeRef: typeRef,
        schema: s
    ));
    var err = tv.Validate(opts.ꓸꓸꓸ); if (err != nil) {
        return (default, err);
    }
    return (tv, default);
}

public static ж<TypedValue> AsTypedUnvalidated(value.Value v, ж<schema.Schema> s, schema.TypeRef typeRef) {
    var tv = Ꮡ(new TypedValue(
        value: v,
        typeRef: typeRef,
        schema: s
    ));
    return tv;
}

partial struct TypedValue {
    internal value.Value value;
    internal schema.TypeRef typeRef;
    internal ж<schema.Schema> schema;
}

internal static schema.TypeRef TypeRef⁔(/*this*/ TypedValue tv) {
    return tv.typeRef;
}

internal static value.Value AsValue⁔(/*this*/ TypedValue tv) {
    return tv.value;
}

internal static ж<schema.Schema> Schema⁔(/*this*/ TypedValue tv) {
    return tv.schema;
}

internal static error Validate⁔(/*this*/ TypedValue tv, params ꓸꓸꓸValidationOptions optsʗp) { GoFrame ᒐ = default; try {
    var opts = optsʗp.sslice();

    var w = tv.walker();
    foreach (var (_, opt) in range(opts)) {
        switch (opt) {
        case var ᴛ when ᴛ == AllowDuplicates: {
            w.allowDuplicates = true;
            break;
        }}

    }
    var wʗ1 = w;
    defer(wʗ1.finished, ref ᒐ);
    var errs = w.validate(default); if (len(errs) != 0) {
        return errs;
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (ж<fieldpath.Set>, error) ToFieldSet⁔(/*this*/ TypedValue tv) { GoFrame ᒐ = default; try {
    var w = tv.toFieldSetWalker();
    var wʗ1 = w;
    defer(wʗ1.finished, ref ᒐ);
    var errs = w.toFieldSet(); if (len(errs) != 0) {
        return (default, errs);
    }
    return (w.set, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (ж<TypedValue>, error) Merge⁔(/*this*/ TypedValue tvʗp, ж<TypedValue> pso) {
    ref var tv = ref heap(tvʗp, out var Ꮡtv);

    return merge(Ꮡtv, pso, ruleKeepRHS, default);
}

internal static readonly ж<sync.Pool> ᏑcmpwPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func4")] () => Ꮡ(new compareWalker())
));
internal static ref sync.Pool cmpwPool => ref ((StaticBox<sync.Pool>)ᏑcmpwPool).ValueSlot;

internal static (ж<Comparison> c, error err) Compare⁔(/*this*/ TypedValue tv, ж<TypedValue> Ꮡrhs) { ж<Comparison> c = default; error err = default; GoFrame ᒐ = default; try {
    ref var rhs = ref Ꮡrhs.DerefOrNull();

    ref var lhs = ref heap<TypedValue>(tv, out var Ꮡlhs);
    if (lhs.schema != rhs.schema) {
        (c, err) = (default, errorf("expected objects with types from the same schema")); goto ᒐdone;
    }
    if (!Ꮡlhs.ᏑtypeRef.ΔEquals(Ꮡrhs.ᏑtypeRef)) {
        (c, err) = (default, errorf("expected objects of the same type, but got %v and %v", lhs.typeRef, rhs.typeRef)); goto ᒐdone;
    }

    var cmpw = ᏑcmpwPool.Get()._<ж<compareWalker>>();
    var cmpwʗ1 = cmpw;
    defer([GoFunc("TypedValue.Compare.func1")] () => {
        cmpwʗ1.lhs = default;
        cmpwʗ1.rhs = default;
        cmpwʗ1.schema = default;
        cmpwʗ1.typeRef = new schema.TypeRef();
        cmpwʗ1.comparison = default;
        cmpwʗ1.inLeaf = false;

        ᏑcmpwPool.Put(cmpwʗ1.OrTypedNil());
    }, ref ᒐ);

    cmpw.lhs = lhs.value;
    cmpw.rhs = rhs.value;
    cmpw.schema = lhs.schema;
    cmpw.typeRef = lhs.typeRef;
    cmpw.comparison = Ꮡ(new Comparison(
        Removed: fieldpath.NewSet(),
        Modified: fieldpath.NewSet(),
        Added: fieldpath.NewSet()
    ));
    if (cmpw.allocator == nil) {
        cmpw.allocator = value.NewFreelistAllocator();
    }

    var errs = cmpw.compare(default);
    if (len(errs) > 0) {
        (c, err) = (default, errs); goto ᒐdone;
    }
    (c, err) = (cmpw.comparison, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (c, err); }

internal static ж<TypedValue> RemoveItems⁔(/*this*/ TypedValue tvʗp, ж<fieldpath.Set> items) {
    ref var tv = ref heap(tvʗp, out var Ꮡtv);

    tv.value = removeItemsWithSchema(tv.value, items, tv.schema, tv.typeRef, false);
    return Ꮡtv;
}

internal static ж<TypedValue> ExtractItems⁔(/*this*/ TypedValue tvʗp, ж<fieldpath.Set> Ꮡitems, params ꓸꓸꓸExtractItemsOption optsʗp) {
    var opts = optsʗp.sslice();
    ref var items = ref Ꮡitems.DerefOrNull();
    ref var tv = ref heap(tvʗp, out var Ꮡtv);

    var options = Ꮡ(new extractItemsOptions());
    foreach (var (_, opt) in range(opts)) {
        opt(options);
    }
    if (options.appendKeyFields) {
        var (tvPathSet, err) = tv.ToFieldSet();
        if (err == nil) {
            var keyFieldPathSet = fieldpath.NewSet();
            var keyFieldPathSetʗ1 = keyFieldPathSet;
            var tvPathSetʗ1 = tvPathSet;
            items.Iterate([GoFunc("TypedValue.ExtractItems.func1")] (fieldpath.Path path) => {
                if (!tvPathSetʗ1.Has(path)) {
                    return;
                }
                foreach (var (i, pe) in range<fieldpath.PathElement>(path)) {
                    if (pe.Key == nil) {
                        continue;
                    }
                    foreach (var (_, keyField) in range<value.Field>(pe.Key.ValueSlot)) {
                        ref var keyName = ref heap<@string>(keyField.Name, out var ᏑkeyName);
                        var keyFieldPath = append(path.slice(0, i + 1, i + 1), new fieldpath.PathElement(FieldName: ᏑkeyName));
                        keyFieldPathSetʗ1.Insert(keyFieldPath);
                    }
                }
            });
            Ꮡitems = items.Union(keyFieldPathSet); items = ref Ꮡitems.DerefOrNull();
        }
    }

    tv.value = removeItemsWithSchema(tv.value, Ꮡitems, tv.schema, tv.typeRef, true);
    return Ꮡtv;
}

internal static ж<TypedValue> Empty⁔(/*this*/ TypedValue tvʗp) {
    ref var tv = ref heap(tvʗp, out var Ꮡtv);

    tv.value = value.NewValueInterface(default);
    return Ꮡtv;
}

internal static readonly ж<sync.Pool> ᏑmwPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func5")] () => Ꮡ(new mergingWalker())
));
internal static ref sync.Pool mwPool => ref ((StaticBox<sync.Pool>)ᏑmwPool).ValueSlot;

internal static (ж<TypedValue>, error) merge(ж<TypedValue> Ꮡlhs, ж<TypedValue> Ꮡrhs, mergeRule rule, mergeRule postRule) { GoFrame ᒐ = default; try {
    ref var lhs = ref Ꮡlhs.DerefOrNull();
    ref var rhs = ref Ꮡrhs.DerefOrNull();

    if (lhs.schema != rhs.schema) {
        return (default, errorf("expected objects with types from the same schema"));
    }
    if (!Ꮡlhs.ᏑtypeRef.ΔEquals(Ꮡrhs.ᏑtypeRef)) {
        return (default, errorf("expected objects of the same type, but got %v and %v", lhs.typeRef, rhs.typeRef));
    }

    var mw = ᏑmwPool.Get()._<ж<mergingWalker>>();
    var mwʗ1 = mw;
    defer([GoFunc("merge.func1")] () => {
        mwʗ1.lhs = default;
        mwʗ1.rhs = default;
        mwʗ1.schema = default;
        mwʗ1.typeRef = new schema.TypeRef();
        mwʗ1.rule = default;
        mwʗ1.postItemHook = default;
        mwʗ1.@out = default;
        mwʗ1.inLeaf = false;

        ᏑmwPool.Put(mwʗ1.OrTypedNil());
    }, ref ᒐ);

    mw.lhs = lhs.value;
    mw.rhs = rhs.value;
    mw.schema = lhs.schema;
    mw.typeRef = lhs.typeRef;
    mw.rule = rule;
    mw.postItemHook = postRule;
    if (mw.allocator == nil) {
        mw.allocator = value.NewFreelistAllocator();
    }

    var errs = mw.merge(default);
    if (len(errs) > 0) {
        return (default, errs);
    }

    var @out = Ꮡ(new TypedValue(
        schema: lhs.schema,
        typeRef: lhs.typeRef
    ));
    if (mw.@out != nil) {
        @out.value = value.NewValueInterface(mw.@out.ValueSlot);
    }
    return (@out, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end typed_package
