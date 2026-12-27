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
using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using mergepatch = global::go.k8s.io.apimachinery.pkg.util.mergepatch_package;
using forkedjson = global::go.k8s.io.apimachinery.third_party.forked.golang.json_package;
using openapi = global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using github.com.go_openapi;
using global::go;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.kube_openapi.pkg.util;
using global::go.k8s.io.kube_openapi.pkg.validation;
using proto = global::go.k8s.io.kube_openapi.pkg.util.proto_package;

partial class strategicpatch_package {

internal static readonly @string patchMergeKey = "x-kubernetes-patch-merge-key"u8;
internal static readonly @string patchStrategy = "x-kubernetes-patch-strategy"u8;

partial struct PatchMeta {
    internal slice<@string> patchStrategies;
    internal @string patchMergeKey;
}

internal static slice<@string> GetPatchStrategies⁔(/*this*/ ref PatchMeta pm) {
    if (pm.patchStrategies == nil) {
        return [];
    }
    return pm.patchStrategies;
}

internal static void SetPatchStrategies⁔(/*this*/ ref PatchMeta pm, slice<@string> ps) {
    pm.patchStrategies = ps;
}

internal static @string GetPatchMergeKey⁔(/*this*/ ref PatchMeta pm) {
    return pm.patchMergeKey;
}

internal static void SetPatchMergeKey⁔(/*this*/ ref PatchMeta pm, @string pmk) {
    pm.patchMergeKey = pmk;
}

partial interface LookupPatchMeta {
    (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForStruct(@string key);
    (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForSlice(@string key);
    @string Name();
}

partial struct PatchMetaFromStruct {
    public reflect.Type T;
}

public static (PatchMetaFromStruct, error) NewPatchMetaFromStruct(any dataStruct) {
    var (t, err) = getTagStructType(dataStruct);
    return (new PatchMetaFromStruct(T: t), err);
}

internal static LookupPatchMeta _ᴛ1ʗ = new PatchMetaFromStruct();

internal static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForStruct⁔(/*this*/ PatchMetaFromStruct s, @string key) {
    var (fieldType, fieldPatchStrategies, fieldPatchMergeKey, err) = forkedjson.LookupPatchMetadataForStruct(s.T, key);
    if (err != nil) {
        return (default, new PatchMeta(), err);
    }

    return (new PatchMetaFromStruct(T: fieldType), new PatchMeta(
        patchStrategies: fieldPatchStrategies,
        patchMergeKey: fieldPatchMergeKey
    ), default);
}

internal static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForSlice⁔(/*this*/ PatchMetaFromStruct s, @string key) {
    var (subschema, patchMeta, err) = s.LookupPatchMetadataForStruct(key);
    if (err != nil) {
        return (default, new PatchMeta(), err);
    }
    var elemPatchMetaFromStruct = subschema._<PatchMetaFromStruct>();
    var t = elemPatchMetaFromStruct.T;

    reflect.Type elemType = default;
    switch (t.Kind()) {
    case var ᴛ when ᴛ == reflect.Array || ᴛ == reflect.Slice: {
        elemType = t.Elem();
        if (elemType.Kind() == reflect.Array || elemType.Kind() == reflect.Slice) {
            return (default, new PatchMeta(), errors.New("unexpected slice of slice"));
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        t = t.Elem();
        if (t.Kind() == reflect.Array || t.Kind() == reflect.Slice) {
            t = t.Elem();
        }
        elemType = t;
        break;
    }
    default: {
        return (default, new PatchMeta(), fmt.Errorf("expected slice or array type, but got: %s"u8, s.T.Kind().String()));
    }}

    return (new PatchMetaFromStruct(T: elemType), patchMeta, default);
}

internal static partial @string Name⁔(/*this*/ PatchMetaFromStruct s) {
    return s.T.Kind().String();
}

internal static partial (reflect.Type, error) getTagStructType(any dataStruct) {
    if (dataStruct == nil) {
        return (default, mergepatch.ErrBadArgKind(new EmptyStruct(), default));
    }

    var t = reflect.TypeOf(dataStruct);
    if (t.Kind() == reflect.Pointer) {
        t = t.Elem();
    }

    if (t.Kind() != reflect.Struct) {
        return (default, mergepatch.ErrBadArgKind(new EmptyStruct(), dataStruct));
    }

    return (t, default);
}

public static reflect.Type GetTagStructTypeOrDie(any dataStruct) {
    var (t, err) = getTagStructType(dataStruct);
    if (err != nil) {
        throw panic(err);
    }
    return t;
}

partial struct PatchMetaFromOpenAPIV3 {
    public map<@string, ж<spec.Schema>> SchemaList;
    public ж<spec.Schema> Schema;
}

internal static (PatchMetaFromOpenAPIV3, error) traverse⁔(/*this*/ PatchMetaFromOpenAPIV3 s, @string key) {
    if (s.Schema == nil) {
        return (new PatchMetaFromOpenAPIV3(), default);
    }
    if (len(s.Schema.Properties) == 0) {
        return (new PatchMetaFromOpenAPIV3(), fmt.Errorf("unable to find api field \"%s\""u8, key));
    }
    ref var subschema = ref heap<spec.Schema>(out var Ꮡsubschema);
    (subschema, var ok) = s.Schema.Properties[key, ꟷ];
    if (!ok) {
        return (new PatchMetaFromOpenAPIV3(), fmt.Errorf("unable to find api field \"%s\""u8, key));
    }
    return (new PatchMetaFromOpenAPIV3(SchemaList: s.SchemaList, Schema: Ꮡsubschema), default);
}

internal static error resolve(ж<PatchMetaFromOpenAPIV3> Ꮡl) {
    ref var l = ref Ꮡl.DerefOrNull();

    if (len(l.Schema.AllOf) > 0) {
        l.Schema = Ꮡ(l.Schema.AllOf, 0);
    }
    @string refString = l.Schema.of(spec.Schema.ᏑRef).of(spec.Ref.ᏑΔRef).String(); if (refString != ""u8) {
        @string str = strings.TrimPrefix(refString, "#/components/schemas/");
        var (sch, ok) = l.SchemaList[str, ꟷ];
        if (ok) {
            l.Schema = sch;
        } else {
            return fmt.Errorf("unable to resolve %s in OpenAPI V3"u8, refString);
        }
    }
    return default;
}

internal static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForStruct⁔(/*this*/ PatchMetaFromOpenAPIV3 s, @string key) {
    ref var l = ref heap<PatchMetaFromOpenAPIV3>(out var Ꮡl);
    (l, var err) = s.traverse(key);
    if (err != nil) {
        return (l, new PatchMeta(), err);
    }
    var p = new PatchMeta();
    var (f, ok) = l.Schema.Extensions[patchMergeKey, ꟷ];
    if (ok) {
        p.SetPatchMergeKey(f._<@string>());
    }
    (var g, ok) = l.Schema.Extensions[patchStrategy, ꟷ];
    if (ok) {
        p.SetPatchStrategies(strings.Split(g._<@string>(), ","));
    }

    err = resolve(Ꮡl);
    return (l, p, err);
}

internal static (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForSlice⁔(/*this*/ PatchMetaFromOpenAPIV3 s, @string key) {
    ref var l = ref heap<PatchMetaFromOpenAPIV3>(out var Ꮡl);
    (l, var err) = s.traverse(key);
    if (err != nil) {
        return (l, new PatchMeta(), err);
    }
    var p = new PatchMeta();
    var (f, ok) = l.Schema.Extensions[patchMergeKey, ꟷ];
    if (ok) {
        p.SetPatchMergeKey(f._<@string>());
    }
    (var g, ok) = l.Schema.Extensions[patchStrategy, ꟷ];
    if (ok) {
        p.SetPatchStrategies(strings.Split(g._<@string>(), ","));
    }
    if (l.Schema.Items != nil) {
        l.Schema = l.Schema.Items.Schema;
    }
    err = resolve(Ꮡl);
    return (l, p, err);
}

internal static @string Name⁔(/*this*/ PatchMetaFromOpenAPIV3 s) {
    var schema = s.Schema;
    if (len(schema.Type) > 0) {
        return strings.Join(schema.Type, "");
    }
    return "Struct";
}

partial struct PatchMetaFromOpenAPI {
    public openapi.Schema Schema;
}

public static PatchMetaFromOpenAPI NewPatchMetaFromOpenAPI(openapi.Schema s) {
    return new PatchMetaFromOpenAPI(Schema: s);
}

internal static LookupPatchMeta _ᴛ2ʗ = new PatchMetaFromOpenAPI();

internal static partial (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForStruct⁔(/*this*/ PatchMetaFromOpenAPI s, @string key) {
    if (s.Schema == nil) {
        return (new PatchMetaFromOpenAPIжLookupPatchMeta(Ꮡ(new PatchMetaFromOpenAPI())), new PatchMeta(), default);
    }
    var kindItem = NewKindItem(key, s.Schema.GetPath());
    s.Schema.Accept(new kindItemжSchemaVisitor(kindItem));

    var err = kindItem.Error();
    if (err != nil) {
        return (default, new PatchMeta(), err);
    }
    return (new PatchMetaFromOpenAPI(Schema: kindItem.subschema), kindItem.patchmeta, default);
}

internal static partial (LookupPatchMeta, PatchMeta, error) LookupPatchMetadataForSlice⁔(/*this*/ PatchMetaFromOpenAPI s, @string key) {
    if (s.Schema == nil) {
        return (default, new PatchMeta(), default);
    }
    var sliceItem = NewSliceItem(key, s.Schema.GetPath());
    s.Schema.Accept(new sliceItemжSchemaVisitor(sliceItem));

    var err = sliceItem.Error();
    if (err != nil) {
        return (default, new PatchMeta(), err);
    }
    return (new PatchMetaFromOpenAPI(Schema: sliceItem.subschema), sliceItem.patchmeta, default);
}

internal static partial @string Name⁔(/*this*/ PatchMetaFromOpenAPI s) {
    var schema = s.Schema;
    return schema.GetName();
}

} // end strategicpatch_package
