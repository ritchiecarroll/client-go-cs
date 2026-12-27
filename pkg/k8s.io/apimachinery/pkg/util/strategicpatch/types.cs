/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using errors = global::go.errors_package;
using strings = strings_package;
using mergepatch = global::go.k8s.io.apimachinery.pkg.util.mergepatch_package;
using openapi = global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using global::go;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.kube_openapi.pkg.util;
using proto = global::go.k8s.io.kube_openapi.pkg.util.proto_package;

partial class strategicpatch_package {

internal static readonly @string patchStrategyOpenapiextensionKey = "x-kubernetes-patch-strategy"u8;
internal static readonly @string patchMergeKeyOpenapiextensionKey = "x-kubernetes-patch-merge-key"u8;

partial interface LookupPatchItem :
    openapi.SchemaVisitor
{
    error Error();
    ж<openapi.Path> Path();
}

public partial struct kindItem {
    internal @string key;
    internal ж<openapi.Path> path;
    internal error err;
    internal PatchMeta patchmeta;
    internal openapi.Schema subschema;
    internal bool hasVisitKind;
}

public static ж<kindItem> NewKindItem(@string key, ж<openapi.Path> path) {
    return Ꮡ(new kindItem(
        key: key,
        path: path
    ));
}

internal static LookupPatchItem _ᴛ3ʗ = new kindItemжLookupPatchItem(Ꮡ(new kindItem()));

internal static error Error⁔(/*this*/ ref kindItem item) {
    return item.err;
}

internal static ж<openapi.Path> Path⁔(/*this*/ ref kindItem item) {
    return item.path;
}

internal static void VisitPrimitive⁔(/*this*/ ref kindItem item, ж<openapi.Primitive> schema) {
    item.err = errors.New("expected kind, but got primitive");
}

internal static void VisitArray⁔(/*this*/ ref kindItem item, ж<openapi.Array> schema) {
    item.err = errors.New("expected kind, but got slice");
}

internal static void VisitMap⁔(/*this*/ ref kindItem item, ж<openapi.Map> schema) {
    item.err = errors.New("expected kind, but got map");
}

internal static partial void VisitReference⁔(/*this*/ ж<kindItem> Ꮡitem, openapi.Reference schema) {
    ref var item = ref Ꮡitem.DerefOrNull();

    if (!item.hasVisitKind) {
        schema.SubSchema().Accept(new kindItemжSchemaVisitor(Ꮡitem));
    }
}

internal static partial void VisitKind⁔(/*this*/ ref kindItem item, ж<openapi.Kind> Ꮡschema) {
    ref var schema = ref Ꮡschema.DerefOrNull();

    var (subschema, ok) = schema.Fields[item.key, ꟷ];
    if (!ok) {
        item.err = new FieldNotFoundError(Path: Ꮡschema.of(openapi.Kind.ᏑBaseSchema).GetPath().String(), Field: item.key);
        return;
    }

    var (mergeKey, patchStrategies, err) = parsePatchMetadata(subschema.GetExtensions());
    if (err != nil) {
        item.err = err;
        return;
    }
    item.patchmeta = new PatchMeta(
        patchStrategies: patchStrategies,
        patchMergeKey: mergeKey
    );
    item.subschema = subschema;
}

public partial struct sliceItem {
    internal @string key;
    internal ж<openapi.Path> path;
    internal error err;
    internal PatchMeta patchmeta;
    internal openapi.Schema subschema;
    internal bool hasVisitKind;
}

public static ж<sliceItem> NewSliceItem(@string key, ж<openapi.Path> path) {
    return Ꮡ(new sliceItem(
        key: key,
        path: path
    ));
}

internal static LookupPatchItem _ᴛ4ʗ = new sliceItemжLookupPatchItem(Ꮡ(new sliceItem()));

internal static error Error⁔(/*this*/ ref sliceItem item) {
    return item.err;
}

internal static ж<openapi.Path> Path⁔(/*this*/ ref sliceItem item) {
    return item.path;
}

internal static void VisitPrimitive⁔(/*this*/ ref sliceItem item, ж<openapi.Primitive> schema) {
    item.err = errors.New("expected slice, but got primitive");
}

internal static void VisitArray⁔(/*this*/ ref sliceItem item, ж<openapi.Array> Ꮡschema) {
    ref var schema = ref Ꮡschema.DerefOrNull();

    if (!item.hasVisitKind) {
        item.err = errors.New("expected visit kind first, then visit array");
    }
    var subschema = schema.SubType;
    item.subschema = subschema;
}

internal static void VisitMap⁔(/*this*/ ref sliceItem item, ж<openapi.Map> schema) {
    item.err = errors.New("expected slice, but got map");
}

internal static partial void VisitReference⁔(/*this*/ ж<sliceItem> Ꮡitem, openapi.Reference schema) {
    ref var item = ref Ꮡitem.DerefOrNull();

    if (!item.hasVisitKind) {
        schema.SubSchema().Accept(new sliceItemжSchemaVisitor(Ꮡitem));
    } else {
        item.subschema = schema.SubSchema();
    }
}

internal static partial void VisitKind⁔(/*this*/ ж<sliceItem> Ꮡitem, ж<openapi.Kind> Ꮡschema) {
    ref var item = ref Ꮡitem.DerefOrNull();
    ref var schema = ref Ꮡschema.DerefOrNull();

    var (subschema, ok) = schema.Fields[item.key, ꟷ];
    if (!ok) {
        item.err = new FieldNotFoundError(Path: Ꮡschema.of(openapi.Kind.ᏑBaseSchema).GetPath().String(), Field: item.key);
        return;
    }

    var (mergeKey, patchStrategies, err) = parsePatchMetadata(subschema.GetExtensions());
    if (err != nil) {
        item.err = err;
        return;
    }
    item.patchmeta = new PatchMeta(
        patchStrategies: patchStrategies,
        patchMergeKey: mergeKey
    );
    item.hasVisitKind = true;
    subschema.Accept(new sliceItemжSchemaVisitor(Ꮡitem));
}

internal static (@string, slice<@string>, error) parsePatchMetadata(map<@string, any> extensions) {
    var (ps, foundPS) = extensions[patchStrategyOpenapiextensionKey, ꟷ];
    slice<@string> patchStrategies = default;
    @string mergeKey = default, patchStrategy = default;
    bool ok = default;
    if (foundPS) {
        (patchStrategy, ok) = ps._<@string>(ᐧ);
        if (ok) {
            patchStrategies = strings.Split(patchStrategy, ",");
        } else {
            return ("", default, mergepatch.ErrBadArgType(patchStrategy, ps));
        }
    }
    var (mk, foundMK) = extensions[patchMergeKeyOpenapiextensionKey, ꟷ];
    if (foundMK) {
        (mergeKey, ok) = mk._<@string>(ᐧ);
        if (!ok) {
            return ("", default, mergepatch.ErrBadArgType(mergeKey, mk));
        }
    }
    return (mergeKey, patchStrategies, default);
}

} // end strategicpatch_package
