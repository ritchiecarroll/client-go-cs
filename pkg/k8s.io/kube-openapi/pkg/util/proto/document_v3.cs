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

namespace go.k8s.io.kube_openapi.pkg.util;

using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;
using openapi_v3 = github.com.google.gnostic_models.openapiv3.openapi_v3_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using github.com.google.gnostic_models.openapiv3;
using global::go.go.yaml.@in.yaml.v3;

partial class proto_package {

public static (Models, error) NewOpenAPIV3Data(ж<openapi_v3.Document> doc) {
    ref var definitions = ref heap<Definitions>(new Definitions(
        models: new map<@string, Schema>{}
    ), out var Ꮡdefinitions);

    var schemas = doc.GetComponents().GetSchemas();
    if (schemas == nil) {
        return (new DefinitionsжModels(Ꮡdefinitions), default);
    }

    foreach (var (_, namedSchema) in range(schemas.GetAdditionalProperties())) {
        var evalᴛ1 = namedSchema.GetName();
        definitions.models[evalᴛ1] = default;
    }

    foreach (var (_, namedSchema) in range(schemas.GetAdditionalProperties())) {
        ref var path = ref heap<Path>(NewPath(namedSchema.GetName()), out var Ꮡpath);
        var val = namedSchema.GetValue();

        if (val == nil) {
            continue;
        }

        var (schema, err) = Ꮡdefinitions.ParseV3SchemaOrReference(namedSchema.GetValue(), Ꮡpath); if (err != nil) {
            return (default, err);
        } else if (schema != nil) {
            var evalᴛ2 = namedSchema.GetName();
            definitions.models[evalᴛ2] = schema;
        }
    }

    return (new DefinitionsжModels(Ꮡdefinitions), default);
}

internal static (Schema, error) ParseV3SchemaReference⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v3.Reference> Ꮡs, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();
    ref var s = ref Ꮡs.DerefOrNull();

    var @base = Ꮡ(new BaseSchema(
        Description: s.Description
    ));

    if (!strings.HasPrefix(Ꮡs.GetXRef(), "#/components/schemas")) {
        return (new ArbitraryжSchema(Ꮡ(new Arbitrary(
            BaseSchema: @base.Value
        ))), default);
    }

    ref var reference = ref heap<@string>(strings.TrimPrefix(Ꮡs.GetXRef(), "#/components/schemas/"), out var Ꮡreference);
    var (_, ok) = d.models[reference, ꟷ]; if (!ok) {
        return (default, newSchemaError(path, "unknown model in reference: %q", reference));
    }

    return (new RefжSchema(Ꮡ(new Ref(
        BaseSchema: new BaseSchema(
            Description: s.Description
        ),
        reference: reference,
        definitions: Ꮡd
    ))), default);
}

internal static (Schema, error) ParseV3SchemaOrReference⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v3.SchemaOrReference> s, ж<Path> path) {
    Schema schema = default;
    error err = default;

    var switchᴛ1 = s.GetOneof();
    switch (switchᴛ1.type()) {
    case ж<openapi_v3.SchemaOrReference_Reference> v: {
        (schema, err) = Ꮡd.ParseV3SchemaReference(v.Reference, path);
        break;
    }
    case ж<openapi_v3.SchemaOrReference_Schema> v: {
        (schema, err) = Ꮡd.ParseSchemaV3(v.Schema, path);
        break;
    }
    default: {
        var v = switchᴛ1;
        throw panic("unexpected type");
        break;
    }}

    return (schema, err);
}

internal static (Schema, error) ParseSchemaV3⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v3.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    var exprᴛ1 = s.ΔGetType();
    switch (ᐧ) {
    case {} when exprᴛ1 == @object: {
        foreach (var (_, extension) in range(s.GetSpecificationExtension())) {
            if (extension.Name == "x-kubernetes-group-version-kind"u8) {
                return Ꮡd.parseV3Kind(s, path);
            }
        }

        if (len(s.GetProperties().GetAdditionalProperties()) > 0) {
            return Ꮡd.parseV3Kind(s, path);
        }
        return Ꮡd.parseV3Map(s, path);
    }
    case {} when exprᴛ1 == Δarray: {
        return Ꮡd.parseV3Array(s, path);
    }
    case {} when exprᴛ1 == String || exprᴛ1 == Number || exprᴛ1 == Integer || exprᴛ1 == Boolean: {
        return d.parseV3Primitive(s, path);
    }
    default: {
        return d.parseV3Arbitrary(s, path);
    }}

}

internal static (Schema, error) parseV3Kind⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v3.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (s.ΔGetType() != @object) {
        return (default, newSchemaError(path, "invalid object type"));
    } else if (s.GetProperties() == nil) {
        return (default, newSchemaError(path, "object doesn't have properties"));
    }

    var fields = new map<@string, Schema>{};
    var fieldOrder = slice<@string>([]);

    foreach (var (_, namedSchema) in range(s.GetProperties().GetAdditionalProperties())) {
        error errΔ1 = default;
        @string name = namedSchema.GetName();
        ref var pathΔ1 = ref heap<Path>(path.FieldPath(name), out var ᏑpathΔ1);
        (fields[name], errΔ1) = Ꮡd.ParseV3SchemaOrReference(namedSchema.GetValue(), ᏑpathΔ1);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        fieldOrder = append(fieldOrder, name);
    }

    var (@base, err) = d.parseV3BaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }

    var evalᴛ1 = s.GetRequired();
    return (new KindжSchema(Ꮡ(new Kind(
        BaseSchema: @base.Value,
        RequiredFields: evalᴛ1,
        Fields: fields,
        FieldOrder: fieldOrder
    ))), default);
}

internal static (Schema, error) parseV3Arbitrary⁔(/*this*/ ref Definitions d, ж<openapi_v3.Schema> s, ж<Path> path) {
    var (@base, err) = d.parseV3BaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new ArbitraryжSchema(Ꮡ(new Arbitrary(
        BaseSchema: @base.Value
    ))), default);
}

internal static (Schema, error) parseV3Primitive⁔(/*this*/ ref Definitions d, ж<openapi_v3.Schema> s, ж<Path> path) {
    var exprᴛ1 = s.ΔGetType();
    switch (ᐧ) {
    case {} when exprᴛ1 == String: {
        break;
    }
    case {} when exprᴛ1 == Number: {
        break;
    }
    case {} when exprᴛ1 == Integer: {
        break;
    }
    case {} when exprᴛ1 == Boolean: {
        break;
    }
    default: {
        return d.parseV3Arbitrary(s, path);
    }}

    var (@base, err) = d.parseV3BaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }

    var evalᴛ1 = s.ΔGetType();
    var evalᴛ2 = s.GetFormat();
    return (new PrimitiveжSchema(Ꮡ(new Primitive(
        BaseSchema: @base.Value,
        Type: evalᴛ1,
        Format: evalᴛ2
    ))), default);
}

internal static (Schema, error) parseV3Array⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v3.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (s.ΔGetType() != Δarray) {
        return (default, newSchemaError(path, @"array should have type ""array"""));
    } else if (len(s.GetItems().GetSchemaOrReference()) != 1) {
        return d.parseV3Arbitrary(s, path);
    }

    var (sub, err) = Ꮡd.ParseV3SchemaOrReference(s.GetItems().GetSchemaOrReference()[0], path);
    if (err != nil) {
        return (default, err);
    }

    (var @base, err) = d.parseV3BaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new ArrayжSchema(Ꮡ(new Array(
        BaseSchema: @base.Value,
        SubType: sub
    ))), default);
}

internal static (Schema, error) parseV3Map⁔(/*this*/ ж<Definitions> Ꮡd, ж<openapi_v3.Schema> s, ж<Path> path) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (s.ΔGetType() != @object) {
        return (default, newSchemaError(path, "invalid object type"));
    }
    Schema sub = default;

    var switchᴛ2 = s.GetAdditionalProperties().GetOneof();
    switch (switchᴛ2.type()) {
    case ж<openapi_v3.AdditionalPropertiesItem_Boolean> p: {
        var (baseΔ1, errΔ1) = d.parseV3BaseSchema(s, path);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        sub = new ArbitraryжSchema(Ꮡ(new Arbitrary(
            BaseSchema: baseΔ1.Value
        )));
        break;
    }
    case ж<openapi_v3.AdditionalPropertiesItem_SchemaOrReference> p: {
        var (schema, errΔ2) = Ꮡd.ParseV3SchemaOrReference(p.SchemaOrReference, path); if (errΔ2 != nil) {
            return (default, errΔ2);
        } else {
            sub = schema;
        }
        break;
    }
    case null: {
        sub = new ArbitraryжSchema(Ꮡ(new Arbitrary()));
        break;
    }
    default: {
        var p = switchᴛ2;
        throw panic("unrecognized type " + reflect.TypeOf(p).Name());
        break;
    }}

    var (@base, err) = d.parseV3BaseSchema(s, path);
    if (err != nil) {
        return (default, err);
    }
    return (new MapжSchema(Ꮡ(new Map(
        BaseSchema: @base.Value,
        SubType: sub
    ))), default);
}

internal static (any, error) parseV3Interface(ж<yaml.Node> def) {
    if (def == nil) {
        return (default, default);
    }
    ref var i = ref heap<any>(out var Ꮡi);
    var err = def.Decode(Ꮡi); if (err != nil) {
        return (default, err);
    }
    return (i, default);
}

internal static (ж<BaseSchema>, error) parseV3BaseSchema⁔(/*this*/ ref Definitions d, ж<openapi_v3.Schema> s, ж<Path> Ꮡpath) {
    ref var path = ref Ꮡpath.DerefOrNull();

    if (s == nil) {
        return (default, fmt.Errorf("cannot initialize BaseSchema from nil"u8));
    }

    var (def, err) = parseV3Interface(s.GetDefault().ToRawInfo());
    if (err != nil) {
        return (default, err);
    }

    return (Ꮡ(new BaseSchema(
        Description: s.GetDescription(),
        Default: def,
        Extensions: SpecificationExtensionToMap(s.GetSpecificationExtension()),
        Path: path
    )), default);
}

public static map<@string, any> SpecificationExtensionToMap(slice<ж<openapi_v3.NamedAny>> e) {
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

} // end proto_package
