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

namespace go.k8s.io.kube_openapi.pkg;

using fmt = fmt_package;
using sort = sort_package;
using schema = sigs.k8s.io.structured_merge_diff.v6.schema_package;
using sigs.k8s.io.structured_merge_diff.v6;
using ꓸꓸꓸany = variadic<any>;

partial class schemaconv_package {

internal static readonly @string quantityResource = "io.k8s.apimachinery.pkg.api.resource.Quantity"u8;
internal static readonly @string rawExtensionResource = "io.k8s.apimachinery.pkg.runtime.RawExtension"u8;

partial struct convert {
    internal bool preserveUnknownFields;
    internal ж<schema.Schema> output;
    internal @string currentName;
    internal ж<schema.Atom> current;
    internal slice<@string> errorMessages;
}

internal static ж<convert> push⁔(/*this*/ ref convert c, @string name, ж<schema.Atom> a) {
    return Ꮡ(new convert(
        preserveUnknownFields: c.preserveUnknownFields,
        output: c.output,
        currentName: name,
        current: a
    ));
}

internal static ж<schema.Atom> top⁔(/*this*/ ref convert c) { return c.current; }

internal static void pop⁔(/*this*/ ref convert c, ж<convert> Ꮡc2) {
    ref var c2 = ref Ꮡc2.DerefOrNull();

    c.errorMessages = appendꓸꓸꓸ(c.errorMessages, c2.errorMessages);
}

internal static void reportError⁔(/*this*/ ref convert c, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    var evalᴛ1 = fmt.Sprintf(format, args.ꓸꓸꓸ);
    c.errorMessages = append(c.errorMessages,
        c.currentName + ": "u8 + evalᴛ1);
}

internal static void insertTypeDef⁔(/*this*/ ref convert c, @string name, schema.Atom atom) {
    var def = new schema.TypeDef(
        Name: name,
        Atom: atom
    );
    if (def.Atom == (new schema.Atom())) {
        return;
    }
    c.output.Types = append(c.output.Types, def);
}

internal static void addCommonTypes⁔(/*this*/ ref convert c) {
    c.output.Types = append(c.output.Types, untypedDef);
    c.output.Types = append(c.output.Types, deducedDef);
}

internal static readonly ж<@string> ᏑuntypedName = new StaticBox<@string>("__untyped_atomic_");
internal static ref @string untypedName => ref ((StaticBox<@string>)ᏑuntypedName).ValueSlot;

internal static schema.TypeDef untypedDef = new schema.TypeDef(
    Name: untypedName,
    Atom: new schema.Atom(
        Scalar: ptr((schema.Scalar)(@string)"untyped"),
        List: Ꮡ(new schema.List(
            ElementType: new schema.TypeRef(
                NamedType: ᏑuntypedName
            ),
            ElementRelationship: schema.Atomic
        )),
        Map: Ꮡ(new schema.Map(
            ElementType: new schema.TypeRef(
                NamedType: ᏑuntypedName
            ),
            ElementRelationship: schema.Atomic
        ))
    )
);

internal static readonly ж<@string> ᏑdeducedName = new StaticBox<@string>("__untyped_deduced_");
internal static ref @string deducedName => ref ((StaticBox<@string>)ᏑdeducedName).ValueSlot;

internal static schema.TypeDef deducedDef = new schema.TypeDef(
    Name: deducedName,
    Atom: new schema.Atom(
        Scalar: ptr((schema.Scalar)(@string)"untyped"),
        List: Ꮡ(new schema.List(
            ElementType: new schema.TypeRef(
                NamedType: ᏑuntypedName
            ),
            ElementRelationship: schema.Atomic
        )),
        Map: Ꮡ(new schema.Map(
            ElementType: new schema.TypeRef(
                NamedType: ᏑdeducedName
            ),
            ElementRelationship: schema.Separable
        ))
    )
);

internal static (slice<schema.Union>, error) makeUnions(map<@string, any> extensions) {
    var schemaUnions = slice<schema.Union>([]);
    if (extensions["x-kubernetes-unions", ꟷ] is (var iunions, true)) {
        var (unions, okΔ1) = iunions._<slice<any>>(ᐧ);
        if (!okΔ1) {
            return (default, fmt.Errorf(@"""x-kubernetes-unions"" should be a list, got %#v"u8, (any)(unions)));
        }
        foreach (var (_, iunion) in range(unions)) {
            var (union, okΔ2) = iunion._<map<any, any>>(ᐧ);
            if (!okΔ2) {
                return (default, fmt.Errorf(@"""x-kubernetes-unions"" items should be a map of string to unions, got %#v"u8, iunion));
            }
            var unionMap = new map<@string, any>{};
            foreach (var (k, v) in union) {
                var (key, okΔ3) = k._<@string>(ᐧ);
                if (!okΔ3) {
                    return (default, fmt.Errorf(@"""x-kubernetes-unions"" has non-string key: %#v"u8, k));
                }
                unionMap[key] = v;
            }
            var (schemaUnion, err) = makeUnion(unionMap);
            if (err != nil) {
                return (default, err);
            }
            schemaUnions = append(schemaUnions, schemaUnion);
        }
    }

    var fs = new map<@string, EmptyStruct>{};
    foreach (var (_, u) in range(schemaUnions)) {
        if (u.Discriminator != nil) {
            var (_, ok) = fs[u.Discriminator.Value, ꟷ]; if (ok) {
                return (default, fmt.Errorf("%v field appears multiple times in unions"u8, u.Discriminator.Value));
            }
            fs[u.Discriminator.Value] = new EmptyStruct();
        }
        foreach (var (_, f) in range(u.Fields)) {
            var (_, ok) = fs[f.FieldName, ꟷ]; if (ok) {
                return (default, fmt.Errorf("%v field appears multiple times in unions"u8, f.FieldName));
            }
            fs[f.FieldName] = new EmptyStruct();
        }
    }

    return (schemaUnions, default);
}

internal static (schema.Union, error) makeUnion(map<@string, any> extensions) {
    var union = new schema.Union(
        Fields: []
    );

    if (extensions["discriminator", ꟷ] is (var idiscriminator, true)) {
        ref var discriminator = ref heap<@string>(out var Ꮡdiscriminator);
        (discriminator, var okΔ1) = idiscriminator._<@string>(ᐧ);
        if (!okΔ1) {
            return (new schema.Union(), fmt.Errorf(@"""discriminator"" must be a string, got: %#v"u8, idiscriminator));
        }
        union.Discriminator = Ꮡdiscriminator;
    }

    if (extensions["fields-to-discriminateBy", ꟷ] is (var ifields, true)) {
        var (fields, okΔ1) = ifields._<map<any, any>>(ᐧ);
        if (!okΔ1) {
            return (new schema.Union(), fmt.Errorf(@"""fields-to-discriminateBy"" must be a map[string]string, got: %#v"u8, ifields));
        }
        var keys = slice<@string>([]);
        foreach (var (ifield, _) in fields) {
            var (field, okΔ2) = ifield._<@string>(ᐧ);
            if (!okΔ2) {
                return (new schema.Union(), fmt.Errorf(@"""fields-to-discriminateBy"": field must be a string, got: %#v"u8, ifield));
            }
            keys = append(keys, field);
        }
        sort.Strings(keys);
        var reverseMap = new map<@string, EmptyStruct>{};
        foreach (var (_, field) in range(keys)) {
            var value = fields[field];
            var (discriminated, okΔ3) = value._<@string>(ᐧ);
            if (!okΔ3) {
                return (new schema.Union(), fmt.Errorf(@"""fields-to-discriminateBy""/%v: value must be a string, got: %#v"u8, field, value));
            }
            union.Fields = append(union.Fields, new schema.UnionField(
                FieldName: field,
                DiscriminatorValue: discriminated
            ));

            var (_, okΔ4) = reverseMap[discriminated, ꟷ]; if (okΔ4) {
                return (new schema.Union(), fmt.Errorf("Multiple fields have the same discriminated name: %v"u8, discriminated));
            }
            reverseMap[discriminated] = new EmptyStruct();
        }
    }

    return (union, default);
}

internal static (slice<@string> @out, bool ok) toStringSlice(any o) {
    slice<@string> @out = default;

    switch (o.type()) {
    case slice<any> t: {
        foreach (var (_, v) in range(t)) {
            switch (v.type()) {
            case @string vt: {
                @out = append(@out, vt);
                break;
            }}
        }
        return (@out, true);
    }
    case slice<@string> t: {
        return (t, true);
    }}
    return (default, false);
}

internal static ж<schema.Scalar> ptr(schema.Scalar sʗp) {
    ref var s = ref heap(sʗp, out var Ꮡs);

    return Ꮡs;
}

internal static schema.Atom /*a*/ convertPrimitive(@string typ, @string format) {
    schema.Atom a = new(nil);

    switch (ᐧ) {
    case {} when typ == "integer"u8: {
        a.Scalar = ptr(schema.Numeric);
        break;
    }
    case {} when typ == "number"u8: {
        a.Scalar = ptr(schema.Numeric);
        break;
    }
    case {} when typ == "string"u8: {
        switch (ᐧ) {
        case {} when format == ""u8: {
            a.Scalar = ptr(schema.String);
            break;
        }
        case {} when format == "byte"u8: {
            a.Scalar = ptr(schema.String);
            break;
        }
        case {} when format == "int-or-string"u8: {
            a.Scalar = ptr((schema.Scalar)(@string)untypedˢ);
            break;
        }
        case {} when format == "date-time"u8: {
            a.Scalar = ptr((schema.Scalar)(@string)untypedˢ);
            break;
        }
        default: {
            a.Scalar = ptr((schema.Scalar)(@string)untypedˢ);
            break;
        }}

        break;
    }
    case {} when typ == "boolean"u8: {
        a.Scalar = ptr(schema.Boolean);
        break;
    }
    default: {
        a.Scalar = ptr((schema.Scalar)(@string)untypedˢ);
        break;
    }}

    return a;
}

internal static (schema.ElementRelationship, slice<@string>, error) getListElementRelationship(map<@string, any> ext) {
    var (val, ok) = ext["x-kubernetes-list-type", ꟷ]; if (ok) {
        switch (val) {
        case var ᴛ when AreEqual(ᴛ, (@string)("atomic"u8)): {
            return (schema.Atomic, default, default);
        }
        case var ᴛ when AreEqual(ᴛ, (@string)("set"u8)): {
            return (schema.Associative, default, default);
        }
        case var ᴛ when AreEqual(ᴛ, (@string)("map"u8)): {
            var (keys, okΔ2) = ext["x-kubernetes-list-map-keys", ꟷ];

            if (!okΔ2) {
                return (schema.Associative, default, fmt.Errorf("missing map keys"u8));
            }

            (var keyNames, okΔ2) = toStringSlice(keys);
            if (!okΔ2) {
                return (schema.Associative, default, fmt.Errorf("uninterpreted map keys: %#v"u8, keys));
            }

            return (schema.Associative, keyNames, default);
        }
        default: {
            return (schema.Atomic, default, fmt.Errorf("unknown list type %v"u8, val));
        }}

    } else if (ext["x-kubernetes-patch-strategy", ꟷ] is (var valΔ1, true)) {
        switch (valΔ1) {
        case var ᴛ when AreEqual(ᴛ, (@string)("merge"u8)) || AreEqual(ᴛ, (@string)("merge,retainKeys"u8)): {
            var (key, okΔ6) = ext["x-kubernetes-patch-merge-key", ꟷ]; if (okΔ6) {
                var (keyName, okΔ7) = key._<@string>(ᐧ);

                if (!okΔ7) {
                    return (schema.Associative, default, fmt.Errorf("uninterpreted merge key: %#v"u8, key));
                }

                return (schema.Associative, slice<@string>([keyName]), default);
            }
            return (schema.Associative, default, default);
        }
        case var ᴛ when AreEqual(ᴛ, (@string)("retainKeys"u8)): {
            return (schema.Atomic, default, default);
        }
        default: {
            return (schema.Atomic, default, fmt.Errorf("unknown patch strategy %v"u8, valΔ1));
        }}

    }

    return (schema.Atomic, default, default);
}

internal static (schema.ElementRelationship, error) getMapElementRelationship(map<@string, any> ext) {
    var (val, ok) = ext["x-kubernetes-map-type", ꟷ];
    if (!ok) {
        return ((@string)"", default);
    }

    switch (val) {
    case var ᴛ when AreEqual(ᴛ, (@string)("atomic"u8)): {
        return (schema.Atomic, default);
    }
    case var ᴛ when AreEqual(ᴛ, (@string)("granular"u8)): {
        return (schema.Separable, default);
    }
    default: {
        return ((@string)"", fmt.Errorf("unknown map type %v"u8, val));
    }}

}

} // end schemaconv_package
