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

namespace go.k8s.io.kube_openapi.pkg;

using errors = errors_package;
using path = path_package;
using strings = strings_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using schema = sigs.k8s.io.structured_merge_diff.v6.schema_package;
using github.com.go_openapi;
using global::go.k8s.io.kube_openapi.pkg.validation;
using sigs.k8s.io.structured_merge_diff.v6;

partial class schemaconv_package {

public static (ж<schema.Schema>, error) ToSchemaFromOpenAPI(map<@string, ж<spec.Schema>> models, bool preserveUnknownFields) {
    var c = new convert(
        preserveUnknownFields: preserveUnknownFields,
        output: Ꮡ(new schema.Schema())
    );

    foreach (var (name, specΔ1) in models) {
        if (len(specΔ1.of(spec.Schema.ᏑRef).of(spec.Ref.ᏑΔRef).String()) > 0) {
            continue;
        }

        ref var a = ref heap(new schema.Atom(), out var Ꮡa);

        if (name == quantityResource) {
            a = new schema.Atom(
                Scalar: untypedDef.Atom.Scalar
            );
        } else if (name == rawExtensionResource) {
            a = untypedDef.Atom;
        } else {
            var c2 = c.push(name, Ꮡa);
            c2.visitSpec(specΔ1);
            c.pop(c2);
        }

        c.insertTypeDef(name, a);
    }

    if (len(c.errorMessages) > 0) {
        return (default, errors.New(strings.Join(c.errorMessages, "\n")));
    }

    c.addCommonTypes();
    return (c.output, default);
}

internal static void visitSpec⁔(/*this*/ ж<convert> Ꮡc, ж<spec.Schema> Ꮡm) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var m = ref Ꮡm.DerefOrNull();

    var (p, ok) = m.Extensions["x-kubernetes-preserve-unknown-fields", ꟷ]; if (ok && AreEqual(p, true)) {
        c.preserveUnknownFields = true;
    }
    var a = c.top();
    a.Value = Ꮡc.parseSchema(Ꮡm);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly @string untypedˢ = "untyped"u8;

internal static schema.Atom parseSchema⁔(/*this*/ ж<convert> Ꮡc, ж<spec.Schema> Ꮡm) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var m = ref Ꮡm.DerefOrNull();

    @string typ = "";
    if (len(m.Type) > 0) {
        typ = m.Type[0];
    }

    switch (ᐧ) {
    case {} when typ == ""u8: {
        return new schema.Atom(
            Scalar: ptr((schema.Scalar)(@string)untypedˢ),
            List: Ꮡc.parseList(Ꮡm),
            Map: Ꮡc.parseObject(Ꮡm)
        );
    }
    case {} when typ == "object"u8: {
        return new schema.Atom(
            Map: Ꮡc.parseObject(Ꮡm)
        );
    }
    case {} when typ == "array"u8: {
        return new schema.Atom(
            List: Ꮡc.parseList(Ꮡm)
        );
    }
    case {} when typ == "integer"u8 || typ == "boolean"u8 || typ == "number"u8 || typ == "string"u8: {
        return convertPrimitive(typ, m.Format);
    }
    default: {
        c.reportError("unrecognized type: '%v'", typ);
        return new schema.Atom(
            Scalar: ptr((schema.Scalar)(@string)untypedˢ)
        );
    }}

}

internal static schema.TypeRef makeOpenAPIRef⁔(/*this*/ ref convert c, ж<spec.Schema> ᏑspecSchema) {
    ref var specSchema = ref ᏑspecSchema.DerefOrNull();

    @string refString = ᏑspecSchema.of(spec.Schema.ᏑRef).of(spec.Ref.ᏑΔRef).String();

    if (len(refString) == 0 && len(specSchema.AllOf) == 1 && len(specSchema.AllOf[0].Ref.ΔRef.String()) > 0) {
        refString = specSchema.AllOf[0].Ref.ΔRef.String();
    }

    ref var n = ref heap<@string>(out var Ꮡn);
    (_, n) = path.Split(refString); if (len(n) > 0) {
        ref var mapRelationship = ref heap<schema.ElementRelationship>(out var ᏑmapRelationship);
        (mapRelationship, var err) = getMapElementRelationship(specSchema.Extensions);
        if (err != nil) {
            c.reportError("%v", err);
        }

        if (len(mapRelationship) > 0) {
            return new schema.TypeRef(
                NamedType: Ꮡn,
                ElementRelationship: ᏑmapRelationship,
                Nullable: specSchema.Nullable
            );
        }

        return new schema.TypeRef(
            NamedType: Ꮡn,
            Nullable: specSchema.Nullable
        );
    }
    ref var inlined = ref heap(new schema.Atom(), out var Ꮡinlined);

    var c2 = c.push("inlined in "u8 + c.currentName, Ꮡinlined);
    c2.preserveUnknownFields = c.preserveUnknownFields;
    c2.visitSpec(ᏑspecSchema);
    c.pop(c2);

    return new schema.TypeRef(
        Inlined: inlined,
        Nullable: specSchema.Nullable
    );
}

internal static ж<schema.Map> parseObject⁔(/*this*/ ж<convert> Ꮡc, ж<spec.Schema> Ꮡs) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var s = ref Ꮡs.DerefOrNull();

    slice<schema.StructField> fields = default;
    foreach (var (name, vᴛ1) in s.Properties) {
        ref var member = ref heap(new spec.Schema(), out var Ꮡmember);
        member = vᴛ1;

        fields = append(fields, new schema.StructField(
            Name: name,
            Type: c.makeOpenAPIRef(Ꮡmember),
            Default: member.Default
        ));
    }

    ref var elementType = ref heap<schema.TypeRef>(func([GoFunc("(*convert).parseObject.func1")] schema.TypeRef () => {
        if (Ꮡs.Value.AdditionalProperties == nil) {
            if (Ꮡc.Value.preserveUnknownFields || len(Ꮡs.Value.Properties) == 0) {
                return new schema.TypeRef(
                    NamedType: ᏑdeducedName
                );
            }

            return new schema.TypeRef();
        } else if (Ꮡs.Value.AdditionalProperties.Schema != nil) {
            return Ꮡc.Value.makeOpenAPIRef(Ꮡs.Value.AdditionalProperties.Schema);
        } else if (Ꮡs.Value.AdditionalProperties.Allows) {
            return new schema.TypeRef(
                NamedType: ᏑdeducedName
            );
        } else {
            return new schema.TypeRef();
        }
    })(), out var ᏑelementType);

    ref var relationship = ref heap<schema.ElementRelationship>(out var Ꮡrelationship);
    (relationship, var err) = getMapElementRelationship(s.Extensions);
    if (err != nil) {
        c.reportError("%v", err);
    }

    return Ꮡ(new schema.Map(
        Fields: fields,
        ElementRelationship: relationship,
        ElementType: elementType
    ));
}

internal static ж<schema.List> parseList⁔(/*this*/ ж<convert> Ꮡc, ж<spec.Schema> Ꮡs) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var s = ref Ꮡs.DerefOrNull();

    ref var relationship = ref heap<schema.ElementRelationship>(out var Ꮡrelationship);
    (relationship, var mapKeys, var err) = getListElementRelationship(s.Extensions);
    if (err != nil) {
        c.reportError("%v", err);
    }
    ref var elementType = ref heap<schema.TypeRef>(func([GoFunc("(*convert).parseList.func1")] schema.TypeRef () => {
        if (Ꮡs.Value.Items != nil) {
            if (Ꮡs.Value.Items.Schema == nil || Ꮡs.Value.Items.Len() != 1) {
                Ꮡc.Value.reportError("structural schema arrays must have exactly one member subtype");
                return new schema.TypeRef(
                    NamedType: ᏑdeducedName
                );
            }

            var subSchema = Ꮡs.Value.Items.Schema;
            if (subSchema == nil) {
                subSchema = Ꮡ(Ꮡs.Value.Items.Schemas, 0);
            }
            return Ꮡc.Value.makeOpenAPIRef(subSchema);
        } else if (len(Ꮡs.Value.Type) > 0 && len(Ꮡs.Value.Type[0]) > 0) {
            Ꮡc.Value.reportError("`items` must be specified on arrays");
        }

        return new schema.TypeRef(
            NamedType: ᏑuntypedName
        );
    })(), out var ᏑelementType);

    return Ꮡ(new schema.List(
        ElementRelationship: relationship,
        Keys: mapKeys,
        ElementType: elementType
    ));
}

} // end schemaconv_package
