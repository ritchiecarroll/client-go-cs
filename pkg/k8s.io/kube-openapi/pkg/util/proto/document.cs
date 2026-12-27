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

namespace go.k8s.io.kube_openapi.pkg.util;

using fmt = fmt_package;
using sort = sort_package;
using strings = strings_package;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using yaml = global::go.go.yaml.@in.yaml.v2.yaml_package;
using github.com.google.gnostic_models.openapiv2;
using ꓸꓸꓸany = variadic<any>;

partial class proto_package {

internal static error newSchemaError(ж<Path> path, @string format, params ꓸꓸꓸany aʗp) {
    var a = aʗp;

    @string err = fmt.Sprintf(format, a.ꓸꓸꓸ);
    if (path.Len() == 0) {
        return fmt.Errorf("SchemaError: %v"u8, err);
    }
    return fmt.Errorf("SchemaError(%v): %v"u8, path.OrTypedNil(), err);
}

public static map<@string, any> VendorExtensionToMap(slice<ж<openapi_v2.NamedAny>> e) {
    var values = new map<@string, any>{};

    foreach (var (_, na) in range(e)) {
        if (na.GetName() == ""u8 || na.GetValue() == nil) {
            continue;
        }
        if (na.GetValue().GetYaml() == ""u8) {
            continue;
        }
        ref var value = ref heap<any>(out var Ꮡvalue);
        var err = yaml.Unmarshal(slice<byte>(na.GetValue().GetYaml()), Ꮡvalue);
        if (err != nil) {
            continue;
        }

        values[na.GetName()] = value;
    }

    return values;
}

partial struct Definitions {
    internal map<@string, Schema> models;
}

internal static Models _ᴛ1ʗ = new DefinitionsжModels(Ꮡ(new Definitions()));

public static (Models, error) NewOpenAPIData(ж<openapi_v2.Document> doc) {
    ref var definitions = ref heap<Definitions>(new Definitions(
        models: new map<@string, Schema>{}
    ), out var Ꮡdefinitions);

    foreach (var (_, namedSchema) in range(doc.GetDefinitions().GetAdditionalProperties())) {
        var evalᴛ1 = namedSchema.GetName();
        definitions.models[evalᴛ1] = default;
    }

    foreach (var (_, namedSchema) in range(doc.GetDefinitions().GetAdditionalProperties())) {
        ref var path = ref heap<Path>(NewPath(namedSchema.GetName()), out var Ꮡpath);
        var (schema, err) = Ꮡdefinitions.ParseSchema(namedSchema.GetValue(), Ꮡpath);
        if (err != nil) {
            return (default, err);
        }
        var evalᴛ2 = namedSchema.GetName();
        definitions.models[evalᴛ2] = schema;
    }

    return (new DefinitionsжModels(Ꮡdefinitions), default);
}

internal static (Schema, error) parseReference⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v2.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (len(s.GetProperties().GetAdditionalProperties()) > 0) {
        return (default, newSchemaError(path, "unallowed embedded type definition"));
    }
    if (len(s.ΔGetType().GetValue()) > 0) {
        return (default, newSchemaError(path, "definition reference can't have a type"));
    }

    if (!strings.HasPrefix(s.GetXRef(), "#/definitions/")) {
        return (default, newSchemaError(path, "unallowed reference to non-definition %q", s.GetXRef()));
    }
    ref var reference = ref heap<@string>(strings.TrimPrefix(s.GetXRef(), "#/definitions/"), out var Ꮡreference);
    var (_, ok) = d.models[reference, ꟷ]; if (!ok) {
        return (default, newSchemaError(path, "unknown model in reference: %q", reference));
    }
    ref var @base = ref heap<BaseSchema>(out var Ꮡbase);
    (@base, var err) = d.parseBaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new RefжSchema(Ꮡ(new Ref(
        BaseSchema: @base,
        reference: reference,
        definitions: Ꮡd
    ))), default);
}

internal static (any, error) parseDefault(ж<openapi_v2.Any> Ꮡdef) {
    ref var def = ref Ꮡdef.DerefOrNull();

    if (Ꮡdef == nil) {
        return (default, default);
    }
    ref var i = ref heap<any>(out var Ꮡi);
    var err = yaml.Unmarshal(slice<byte>(def.Yaml), Ꮡi); if (err != nil) {
        return (default, err);
    }
    return (i, default);
}

internal static (BaseSchema, error) parseBaseSchema⁔(/*this*/ ref Definitions d, ж<openapi_v2.Schema> s, ж<Path> Ꮡpath) {
    ref var path = ref Ꮡpath.DerefOrNull();

    var (def, err) = parseDefault(s.GetDefault());
    if (err != nil) {
        return (new BaseSchema(), err);
    }
    return (new BaseSchema(
        Description: s.GetDescription(),
        Default: def,
        Extensions: VendorExtensionToMap(s.GetVendorExtension()),
        Path: path
    ), default);
}

internal static (Schema, error) parseMap⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v2.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (len(s.ΔGetType().GetValue()) != 0 && s.ΔGetType().GetValue()[0] != @object) {
        return (default, newSchemaError(path, "invalid object type"));
    }
    Schema sub = default;
    if (s.GetAdditionalProperties().GetSchema() == nil) {
        ref var baseΔ1 = ref heap<BaseSchema>(out var ᏑbaseΔ1);
        (baseΔ1, var errΔ1) = d.parseBaseSchema(s, path);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        sub = new ArbitraryжSchema(Ꮡ(new Arbitrary(
            BaseSchema: baseΔ1
        )));
    } else {
        error errΔ2 = default;
        (sub, errΔ2) = Ꮡd.ParseSchema(s.GetAdditionalProperties().GetSchema(), path);
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
    }
    ref var @base = ref heap<BaseSchema>(out var Ꮡbase);
    (@base, var err) = d.parseBaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new MapжSchema(Ꮡ(new Map(
        BaseSchema: @base,
        SubType: sub
    ))), default);
}

internal static (Schema, error) parsePrimitive⁔(/*this*/ ref Definitions d, ж<openapi_v2.Schema> s, ж<Path> path) {
    ref var t = ref heap(new @string(), out var Ꮡt);
    if (len(s.ΔGetType().GetValue()) > 1) {
        return (default, newSchemaError(path, "primitive can't have more than 1 type"));
    }
    if (len(s.ΔGetType().GetValue()) == 1) {
        t = s.ΔGetType().GetValue()[0];
    }
    switch (ᐧ) {
    case {} when t == String: {
        break;
    }
    case {} when t == Number: {
        break;
    }
    case {} when t == Integer: {
        break;
    }
    case {} when t == Boolean: {
        break;
    }
    default: {
        return (default, newSchemaError(path, "Unknown primitive type: %q", t));
    }}

    ref var @base = ref heap<BaseSchema>(out var Ꮡbase);
    (@base, var err) = d.parseBaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new PrimitiveжSchema(Ꮡ(new Primitive(
        BaseSchema: @base,
        Type: t,
        Format: s.GetFormat()
    ))), default);
}

internal static (Schema, error) parseArray⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v2.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (len(s.ΔGetType().GetValue()) != 1) {
        return (default, newSchemaError(path, "array should have exactly one type"));
    }
    if (s.ΔGetType().GetValue()[0] != Δarray) {
        return (default, newSchemaError(path, @"array should have type ""array"""));
    }
    if (len(s.GetItems().GetSchema()) != 1) {
        return (default, newSchemaError(path, "array should have exactly one sub-item"));
    }
    var (sub, err) = Ꮡd.ParseSchema(s.GetItems().GetSchema()[0], path);
    if (err != nil) {
        return (default, err);
    }
    ref var @base = ref heap<BaseSchema>(out var Ꮡbase);
    (@base, err) = d.parseBaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new ArrayжSchema(Ꮡ(new Array(
        BaseSchema: @base,
        SubType: sub
    ))), default);
}

internal static (Schema, error) parseKind⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v2.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (len(s.ΔGetType().GetValue()) != 0 && s.ΔGetType().GetValue()[0] != @object) {
        return (default, newSchemaError(path, "invalid object type"));
    }
    if (s.GetProperties() == nil) {
        return (default, newSchemaError(path, "object doesn't have properties"));
    }

    var fields = new map<@string, Schema>{};
    var fieldOrder = slice<@string>([]);

    foreach (var (_, namedSchema) in range(s.GetProperties().GetAdditionalProperties())) {
        error errΔ1 = default;
        @string name = namedSchema.GetName();
        ref var pathΔ1 = ref heap<Path>(path.FieldPath(name), out var ᏑpathΔ1);
        (fields[name], errΔ1) = Ꮡd.ParseSchema(namedSchema.GetValue(), ᏑpathΔ1);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        fieldOrder = append(fieldOrder, name);
    }

    ref var @base = ref heap<BaseSchema>(out var Ꮡbase);
    (@base, var err) = d.parseBaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new KindжSchema(Ꮡ(new Kind(
        BaseSchema: @base,
        RequiredFields: s.GetRequired(),
        Fields: fields,
        FieldOrder: fieldOrder
    ))), default);
}

internal static (Schema, error) parseArbitrary⁔(/*this*/ ref Definitions d, ж<openapi_v2.Schema> s, ж<Path> path) {
    ref var @base = ref heap<BaseSchema>(out var Ꮡbase);
    (@base, var err) = d.parseBaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new ArbitraryжSchema(Ꮡ(new Arbitrary(
        BaseSchema: @base
    ))), default);
}

internal static (Schema, error) ParseSchema⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v2.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (s.GetXRef() != ""u8) {
        return Ꮡd.parseReference(s, path);
    }
    var objectTypes = s.ΔGetType().GetValue();
    switch (len(objectTypes)) {
    case 0: {
        if (s.GetProperties() != nil) {
            return Ꮡd.parseKind(s, path);
        } else {
            return d.parseArbitrary(s, path);
        }
        break;
    }
    case 1: {
        @string t = objectTypes[0];
        switch (ᐧ) {
        case {} when t == @object: {
            if (s.GetProperties() != nil) {
                return Ꮡd.parseKind(s, path);
            } else {
                return Ꮡd.parseMap(s, path);
            }
            break;
        }
        case {} when t == Δarray: {
            return Ꮡd.parseArray(s, path);
        }}

        return d.parsePrimitive(s, path);
    }
    default: {
        return (default, newSchemaError(path, "definitions with multiple types aren't supported"));
    }}

}

internal static Schema LookupModel⁔(/*this*/ ref Definitions d, @string model) {
    return d.models[model];
}

internal static slice<@string> ListModels⁔(/*this*/ ref Definitions d) {
    var models = slice<@string>([]);

    foreach (var (model, _) in d.models) {
        models = append(models, model);
    }

    sort.Strings(models);
    return models;
}

partial struct Ref {
    /*embed*/ public BaseSchema BaseSchema;
    internal @string reference;
    internal ж<Definitions> definitions;
}

internal static Reference _ᴛ2ʗ = new RefжReference(Ꮡ(new Ref()));

internal static @string Reference⁔(/*this*/ ref Ref r) {
    return r.reference;
}

internal static Schema SubSchema⁔(/*this*/ ref Ref r) {
    return r.definitions.models[r.reference];
}

internal static partial void Accept⁔(/*this*/ ж<Ref> Ꮡr, SchemaVisitor v) {
    v.VisitReference(new RefжReference(Ꮡr));
}

internal static @string GetName⁔(/*this*/ ref Ref r) {
    return fmt.Sprintf("Reference to %q"u8, r.reference);
}

} // end proto_package
