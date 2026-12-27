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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using schemaconv = global::go.k8s.io.kube_openapi.pkg.schemaconv_package;
using proto = global::go.k8s.io.kube_openapi.pkg.util.proto_package;
using smdschema = sigs.k8s.io.structured_merge_diff.v6.schema_package;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.util;
using sigs.k8s.io.structured_merge_diff.v6;

partial class managedfields_package {

internal static readonly @string groupVersionKindExtensionKey = "x-kubernetes-group-version-kind"u8;

partial struct GvkParser {
    internal map<schema.GroupVersionKind, @string> gvks;
    internal typed.Parser parser;
}

internal static ж<typed.ParseableType> Type⁔(/*this*/ ж<GvkParser> Ꮡp, schema.GroupVersionKind gvk) {
    ref var p = ref Ꮡp.DerefOrNull();

    var (typeName, ok) = p.gvks[gvk, ꟷ];
    if (!ok) {
        return default;
    }
    ref var t = ref heap<typed.ParseableType>(Ꮡp.Ꮡparser.Type(typeName), out var Ꮡt);
    return Ꮡt;
}

public static (ж<GvkParser>, error) NewGVKParser(proto.Models models, bool preserveUnknownFields) {
    var (typeSchema, err) = schemaconv.ToSchemaWithPreserveUnknownFields(models, preserveUnknownFields);
    if (err != nil) {
        return (default, fmt.Errorf("failed to convert models to schema: %v"u8, err));
    }
    ref var parser = ref heap<GvkParser>(new GvkParser(
        gvks: new map<schema.GroupVersionKind, @string>{}
    ), out var Ꮡparser);
    parser.parser = new typed.Parser(Schema: new smdschema.Schema(Types: typeSchema.Types));
    foreach (var (_, modelName) in range(models.ListModels())) {
        var model = models.LookupModel(modelName);
        if (model == nil) {
            throw panic(fmt.Sprintf("ListModels returns a model that can't be looked-up for: %v"u8, modelName));
        }
        var gvkList = parseGroupVersionKind(model);
        foreach (var (_, gvk) in range(gvkList)) {
            if (len(gvk.Kind) > 0) {
                var (_, ok) = parser.gvks[gvk, ꟷ];
                if (ok) {
                    return (default, fmt.Errorf("duplicate entry for %v"u8, gvk));
                }
                parser.gvks[gvk] = modelName;
            }
        }
    }
    return (Ꮡparser, default);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object groupˢ = (@string)"group"u8;
internal static readonly object versionˢ = (@string)"version"u8;
internal static readonly object kindˢ = (@string)"kind"u8;

internal static slice<schema.GroupVersionKind> parseGroupVersionKind(proto.Schema s) {
    var extensions = s.GetExtensions();

    var gvkListResult = slice<schema.GroupVersionKind>([]);

    var (gvkExtension, ok) = extensions[groupVersionKindExtensionKey, ꟷ];
    if (!ok) {
        return [];
    }

    (var gvkList, ok) = gvkExtension._<slice<any>>(ᐧ);
    if (!ok) {
        return [];
    }

    foreach (var (_, gvk) in range(gvkList)) {
        var (gvkMap, okΔ1) = gvk._<map<any, any>>(ᐧ);
        if (!okΔ1) {
            continue;
        }
        (var group, okΔ1) = gvkMap[groupˢ]._<@string>(ᐧ);
        if (!okΔ1) {
            continue;
        }
        (var version, okΔ1) = gvkMap[versionˢ]._<@string>(ᐧ);
        if (!okΔ1) {
            continue;
        }
        (var kind, okΔ1) = gvkMap[kindˢ]._<@string>(ᐧ);
        if (!okΔ1) {
            continue;
        }

        gvkListResult = append(gvkListResult, new schema.GroupVersionKind(
            Group: group,
            Version: version,
            Kind: kind
        ));
    }

    return gvkListResult;
}

} // end managedfields_package
