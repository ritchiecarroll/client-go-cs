/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using fmt = fmt_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using schemaconv = global::go.k8s.io.kube_openapi.pkg.schemaconv_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using smdschema = sigs.k8s.io.structured_merge_diff.v6.schema_package;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using value = sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.kube_openapi.pkg;
using global::go.k8s.io.kube_openapi.pkg.validation;
using sigs.k8s.io.structured_merge_diff.v6;
using ꓸꓸꓸtypedꓸValidationOptions = variadic<sigs.k8s.io.structured_merge_diff.v6.typed_package.ValidationOptions>;

partial class internal_package {

partial interface TypeConverter {
    (ж<typed.TypedValue>, error) ObjectToTyped(runtime.Object _Δp0, params ꓸꓸꓸtypedꓸValidationOptions ʗp);
    (runtime.Object, error) TypedToObject(ж<typed.TypedValue> _);
}

partial struct typeConverter {
    internal map<schema.GroupVersionKind, ж<typed.ParseableType>> parser;
}

internal static TypeConverter _ᴛ11ʗ = new typeConverterжTypeConverter(Ꮡ(new typeConverter()));

public static (TypeConverter, error) NewTypeConverter(map<@string, ж<spec.Schema>> openapiSpec, bool preserveUnknownFields) {
    var (typeSchema, err) = schemaconv.ToSchemaFromOpenAPI(openapiSpec, preserveUnknownFields);
    if (err != nil) {
        return (default, fmt.Errorf("failed to convert models to schema: %v"u8, err));
    }

    ref var typeParser = ref heap<typed.Parser>(new typed.Parser(Schema: new smdschema.Schema(Types: typeSchema.Types)), out var ᏑtypeParser);
    var tr = indexModels(ᏑtypeParser, openapiSpec);

    return (new typeConverterжTypeConverter(Ꮡ(new typeConverter(parser: tr))), default);
}

internal static (ж<typed.TypedValue>, error) ObjectToTyped⁔(/*this*/ ref typeConverter c, runtime.Object obj, params ꓸꓸꓸtypedꓸValidationOptions optsʗp) {
    var opts = optsʗp.slice();

    var gvk = obj.GetObjectKind().GroupVersionKind();
    var t = c.parser[gvk];
    if (t == nil) {
        return (default, NewNoCorrespondingTypeError(gvk));
    }
    switch (obj.type()) {
    case ж<unstructured.Unstructured> o: {
        return t.FromUnstructured(o.UnstructuredContent(), opts.ꓸꓸꓸ);
    }
    default: {
        var o = obj;
        return t.FromStructured(obj, opts.ꓸꓸꓸ);
    }}
}

internal static (runtime.Object, error) TypedToObject⁔(/*this*/ ref typeConverter c, ж<typed.TypedValue> value) {
    return valueToObject(value.AsValue());
}

partial struct deducedTypeConverter {
}

public static TypeConverter NewDeducedTypeConverter() {
    return new deducedTypeConverter();
}

internal static (ж<typed.TypedValue>, error) ObjectToTyped⁔(/*this*/ deducedTypeConverter _, runtime.Object obj, params ꓸꓸꓸtypedꓸValidationOptions optsʗp) {
    var opts = optsʗp.slice();

    switch (obj.type()) {
    case ж<unstructured.Unstructured> o: {
        var evalᴛ1 = o.UnstructuredContent();
        return typed.DeducedParseableType.FromUnstructured(evalᴛ1, opts.ꓸꓸꓸ);
    }
    default: {
        var o = obj;
        return typed.DeducedParseableType.FromStructured(obj, opts.ꓸꓸꓸ);
    }}
}

internal static (runtime.Object, error) TypedToObject⁔(/*this*/ deducedTypeConverter _, ж<typed.TypedValue> value) {
    return valueToObject(value.AsValue());
}

internal static (runtime.Object, error) valueToObject(value.Value val) {
    var vu = val.Unstructured();
    switch (vu.type()) {
    case map<@string, any> o: {
        return (new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured(Object: o))), default);
    }
    default: {
        var o = vu;
        return (default, fmt.Errorf("failed to convert value to unstructured for type %T"u8, vu));
    }}
}

public static partial (schema.GroupVersion, bool) GroupVersionOfTypedValue(ж<typed.TypedValue> @object) {
    var val = @object.AsValue();
    if (val == nil || !val.IsMap()) {
        return (new schema.GroupVersion(), false);
    }
    var (apiVersion, ok) = val.AsMap().Get("apiVersion");
    if (!ok || !apiVersion.IsString()) {
        return (new schema.GroupVersion(), false);
    }
    var (groupVersion, err) = schema.ParseGroupVersion(apiVersion.AsString());
    if (err != nil) {
        return (new schema.GroupVersion(), false);
    }
    return (groupVersion, true);
}

internal static map<schema.GroupVersionKind, ж<typed.ParseableType>> indexModels(ж<typed.Parser> typeParser, map<@string, ж<spec.Schema>> openAPISchemas) {
    var tr = new map<schema.GroupVersionKind, ж<typed.ParseableType>>{};
    foreach (var (modelName, model) in openAPISchemas) {
        var gvkList = parseGroupVersionKind(model.Extensions);
        if (len(gvkList) == 0) {
            continue;
        }

        ref var parsedType = ref heap<typed.ParseableType>(typeParser.Type(modelName), out var ᏑparsedType);
        foreach (var (_, gvk) in range(gvkList)) {
            if (len(gvk.Kind) > 0) {
                tr[((schema.GroupVersionKind)gvk)] = ᏑparsedType;
            }
        }
    }
    return tr;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object groupˢ = (@string)"group"u8;
internal static readonly object versionˢ = (@string)"version"u8;
internal static readonly object kindˢ = (@string)"kind"u8;

internal static slice<schema.GroupVersionKind> parseGroupVersionKind(map<@string, any> extensions) {
    var gvkListResult = slice<schema.GroupVersionKind>([]);

    var (gvkExtension, ok) = extensions["x-kubernetes-group-version-kind", ꟷ];
    if (!ok) {
        return [];
    }

    (var gvkList, ok) = gvkExtension._<slice<any>>(ᐧ);
    if (!ok) {
        return [];
    }

    foreach (var (_, gvk) in range(gvkList)) {
        @string group = default, version = default, kind = default;

        var (gvkMap, okΔ1) = gvk._<map<any, any>>(ᐧ); if (okΔ1) {
            (group, okΔ1) = gvkMap[groupˢ]._<@string>(ᐧ);
            if (!okΔ1) {
                continue;
            }
            (version, okΔ1) = gvkMap[versionˢ]._<@string>(ᐧ);
            if (!okΔ1) {
                continue;
            }
            (kind, okΔ1) = gvkMap[kindˢ]._<@string>(ᐧ);
            if (!okΔ1) {
                continue;
            }
        } else if ((gvk._<map<@string, any>>(ᐧ)) is var (gvkMapΔ1, okΔ2) && okΔ2) {
            (group, okΔ2) = gvkMapΔ1["group"]._<@string>(ᐧ);
            if (!okΔ2) {
                continue;
            }
            (version, okΔ2) = gvkMapΔ1["version"]._<@string>(ᐧ);
            if (!okΔ2) {
                continue;
            }
            (kind, okΔ2) = gvkMapΔ1["kind"]._<@string>(ᐧ);
            if (!okΔ2) {
                continue;
            }
        } else {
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

} // end internal_package
