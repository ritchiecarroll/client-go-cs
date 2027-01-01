// Copyright 2017 Google LLC. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.github.com.google.gnostic_models;

using fmt = fmt_package;
using ioutil = io.ioutil_package;
using strconv = strconv_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using io;

partial class jsonschema_package {

internal static map<@string, ж<Schema>> schemas;

public static (ж<Schema> schema, error err) NewBaseSchema() {
    error err = default;

    (var b, err) = baseSchemaBytes();
    if (err != nil) {
        return (default, err);
    }
    ref var node = ref heap(new yaml.Node(), out var Ꮡnode);
    err = yaml.Unmarshal(b, Ꮡnode);
    if (err != nil) {
        return (default, err);
    }
    return (NewSchemaFromObject(Ꮡnode), default);
}

public static (ж<Schema> schema, error err) NewSchemaFromFile(@string filename) {
    error err = default;

    (var @file, err) = ioutil.ReadFile(filename);
    if (err != nil) {
        return (default, err);
    }
    ref var node = ref heap(new yaml.Node(), out var Ꮡnode);
    err = yaml.Unmarshal(@file, Ꮡnode);
    if (err != nil) {
        return (default, err);
    }
    return (NewSchemaFromObject(Ꮡnode), default);
}

public static ж<Schema> NewSchemaFromObject(ж<yaml.Node> ᏑjsonData) {
    ref var jsonData = ref ᏑjsonData.DerefOrNull();

    switch (jsonData.Kind) {
    case var ᴛ when ᴛ == yaml.DocumentNode: {
        return NewSchemaFromObject(jsonData.Content[0]);
    }
    case var ᴛ when ᴛ == yaml.MappingNode: {
        var schema = Ꮡ(new Schema());

        for (nint i = 0; i < len(jsonData.Content); i += 2) {
            @string k = jsonData.Content[i].Value.Value;
            var v = jsonData.Content[i + 1];

            switch (ᐧ) {
            case {} when k == "$schema"u8: {
                schema.ΔSchema = schema.stringValue(v);
                break;
            }
            case {} when k == "id"u8: {
                schema.ID = schema.stringValue(v);
                break;
            }
            case {} when k == "multipleOf"u8: {
                schema.MultipleOf = schema.numberValue(v);
                break;
            }
            case {} when k == "maximum"u8: {
                schema.Maximum = schema.numberValue(v);
                break;
            }
            case {} when k == "exclusiveMaximum"u8: {
                schema.ExclusiveMaximum = schema.boolValue(v);
                break;
            }
            case {} when k == "minimum"u8: {
                schema.Minimum = schema.numberValue(v);
                break;
            }
            case {} when k == "exclusiveMinimum"u8: {
                schema.ExclusiveMinimum = schema.boolValue(v);
                break;
            }
            case {} when k == "maxLength"u8: {
                schema.MaxLength = schema.intValue(v);
                break;
            }
            case {} when k == "minLength"u8: {
                schema.MinLength = schema.intValue(v);
                break;
            }
            case {} when k == "pattern"u8: {
                schema.Pattern = schema.stringValue(v);
                break;
            }
            case {} when k == "additionalItems"u8: {
                schema.AdditionalItems = schema.schemaOrBooleanValue(v);
                break;
            }
            case {} when k == "items"u8: {
                schema.Items = schema.schemaOrSchemaArrayValue(v);
                break;
            }
            case {} when k == "maxItems"u8: {
                schema.MaxItems = schema.intValue(v);
                break;
            }
            case {} when k == "minItems"u8: {
                schema.MinItems = schema.intValue(v);
                break;
            }
            case {} when k == "uniqueItems"u8: {
                schema.UniqueItems = schema.boolValue(v);
                break;
            }
            case {} when k == "maxProperties"u8: {
                schema.MaxProperties = schema.intValue(v);
                break;
            }
            case {} when k == "minProperties"u8: {
                schema.MinProperties = schema.intValue(v);
                break;
            }
            case {} when k == "required"u8: {
                schema.Required = schema.arrayOfStringsValue(v);
                break;
            }
            case {} when k == "additionalProperties"u8: {
                schema.AdditionalProperties = schema.schemaOrBooleanValue(v);
                break;
            }
            case {} when k == "properties"u8: {
                schema.Properties = schema.mapOfSchemasValue(v);
                break;
            }
            case {} when k == "patternProperties"u8: {
                schema.PatternProperties = schema.mapOfSchemasValue(v);
                break;
            }
            case {} when k == "dependencies"u8: {
                schema.Dependencies = schema.mapOfSchemasOrStringArraysValue(v);
                break;
            }
            case {} when k == "enum"u8: {
                schema.Enumeration = schema.arrayOfEnumValuesValue(v);
                break;
            }
            case {} when k == "type"u8: {
                schema.Type = schema.stringOrStringArrayValue(v);
                break;
            }
            case {} when k == "allOf"u8: {
                schema.AllOf = schema.arrayOfSchemasValue(v);
                break;
            }
            case {} when k == "anyOf"u8: {
                schema.AnyOf = schema.arrayOfSchemasValue(v);
                break;
            }
            case {} when k == "oneOf"u8: {
                schema.OneOf = schema.arrayOfSchemasValue(v);
                break;
            }
            case {} when k == "not"u8: {
                schema.Not = NewSchemaFromObject(v);
                break;
            }
            case {} when k == "definitions"u8: {
                schema.Definitions = schema.mapOfSchemasValue(v);
                break;
            }
            case {} when k == "title"u8: {
                schema.Title = schema.stringValue(v);
                break;
            }
            case {} when k == "description"u8: {
                schema.Description = schema.stringValue(v);
                break;
            }
            case {} when k == "default"u8: {
                schema.Default = v;
                break;
            }
            case {} when k == "format"u8: {
                schema.Format = schema.stringValue(v);
                break;
            }
            case {} when k == "$ref"u8: {
                schema.Ref = schema.stringValue(v);
                break;
            }
            default: {
                fmt.Printf("UNSUPPORTED (%s)\n"u8, k);
                break;
            }}

        }

        if (schema.ID != nil) {
            if (schemas == nil) {
                schemas = new map<@string, ж<Schema>>(0);
            }
            schemas[(schema.ID).Value] = schema;
        }
        return schema;
    }
    default: {
        fmt.Printf("schemaValue: unexpected node %+v\n"u8, ᏑjsonData.OrTypedNil());
        return default;
    }}

    return default;
}

internal static ж<@string> stringValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        return Ꮡv.of(yaml.Node.ᏑValue);
    }
    default: {
        fmt.Printf("stringValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<SchemaNumber> numberValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    var number = Ꮡ(new SchemaNumber());
    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        var exprᴛ2 = v.Tag;
        switch (ᐧ) {
        case {} when exprᴛ2 == "!!float"u8: {
            ref var v2 = ref heap<float64>(out var Ꮡv2);
            (v2, _) = strconv.ParseFloat(v.Value, 64);
            number.Float = Ꮡv2;
            return number;
        }
        case {} when exprᴛ2 == "!!int"u8: {
            ref var v2 = ref heap<int64>(out var Ꮡv2);
            (v2, _) = strconv.ParseInt(v.Value, 10, 64);
            number.Integer = Ꮡv2;
            return number;
        }
        default: {
            fmt.Printf("stringValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
            break;
        }}

        break;
    }
    default: {
        fmt.Printf("stringValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<int64> intValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        var exprᴛ2 = v.Tag;
        switch (ᐧ) {
        case {} when exprᴛ2 == "!!float"u8: {
            var (v2, _) = strconv.ParseFloat(v.Value, 64);
            ref var v3 = ref heap<int64>(trunc<int64>(v2), out var Ꮡv3);
            return Ꮡv3;
        }
        case {} when exprᴛ2 == "!!int"u8: {
            ref var v2 = ref heap<int64>(out var Ꮡv2);
            (v2, _) = strconv.ParseInt(v.Value, 10, 64);
            return Ꮡv2;
        }
        default: {
            fmt.Printf("intValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
            break;
        }}

        break;
    }
    default: {
        fmt.Printf("intValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<bool> boolValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        var exprᴛ2 = v.Tag;
        switch (ᐧ) {
        case {} when exprᴛ2 == "!!bool"u8: {
            ref var v2 = ref heap<bool>(out var Ꮡv2);
            (v2, _) = strconv.ParseBool(v.Value);
            return Ꮡv2;
        }
        default: {
            fmt.Printf("boolValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
            break;
        }}

        break;
    }
    default: {
        fmt.Printf("boolValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<slice<ж<NamedSchema>>> mapOfSchemasValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.MappingNode: {
        ref var m = ref heap<slice<ж<NamedSchema>>>(new slice<ж<NamedSchema>>(0), out var Ꮡm);
        for (nint i = 0; i < len(v.Content); i += 2) {
            ref var k2 = ref heap<@string>(v.Content[i].Value.Value, out var Ꮡk2);
            var v2 = v.Content[i + 1];
            var pair = Ꮡ(new NamedSchema(Name: k2, Value: NewSchemaFromObject(v2)));
            m = append(m, pair);
        }
        return Ꮡm;
    }
    default: {
        fmt.Printf("mapOfSchemasValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<slice<ж<Schema>>> arrayOfSchemasValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.SequenceNode: {
        ref var m = ref heap<slice<ж<Schema>>>(new slice<ж<Schema>>(0), out var Ꮡm);
        foreach (var (_, v2) in range(v.Content)) {
            switch (v2.Kind) {
            case var ᴛ2 when ᴛ2 == yaml.MappingNode: {
                var s = NewSchemaFromObject(v2);
                m = append(m, s);
                break;
            }
            default: {
                fmt.Printf("arrayOfSchemasValue: unexpected node %+v\n"u8, v2.OrTypedNil());
                break;
            }}

        }
        return Ꮡm;
    }
    case var ᴛ when ᴛ == yaml.MappingNode: {
        ref var m = ref heap<slice<ж<Schema>>>(new slice<ж<Schema>>(0), out var Ꮡm);
        var s = NewSchemaFromObject(Ꮡv);
        m = append(m, s);
        return Ꮡm;
    }
    default: {
        fmt.Printf("arrayOfSchemasValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<SchemaOrSchemaArray> schemaOrSchemaArrayValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.SequenceNode: {
        ref var m = ref heap<slice<ж<Schema>>>(new slice<ж<Schema>>(0), out var Ꮡm);
        foreach (var (_, v2) in range(v.Content)) {
            switch (v2.Kind) {
            case var ᴛ2 when ᴛ2 == yaml.MappingNode: {
                var s = NewSchemaFromObject(v2);
                m = append(m, s);
                break;
            }
            default: {
                fmt.Printf("schemaOrSchemaArrayValue: unexpected node %+v\n"u8, v2.OrTypedNil());
                break;
            }}

        }
        return Ꮡ(new SchemaOrSchemaArray(SchemaArray: Ꮡm));
    }
    case var ᴛ when ᴛ == yaml.MappingNode: {
        var s = NewSchemaFromObject(Ꮡv);
        return Ꮡ(new SchemaOrSchemaArray(Schema: s));
    }
    default: {
        fmt.Printf("schemaOrSchemaArrayValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<slice<@string>> arrayOfStringsValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        ref var a = ref heap<slice<@string>>(slice<@string>([v.Value]), out var Ꮡa);
        return Ꮡa;
    }
    case var ᴛ when ᴛ == yaml.SequenceNode: {
        ref var a = ref heap<slice<@string>>(new slice<@string>(0), out var Ꮡa);
        foreach (var (_, v2) in range(v.Content)) {
            switch (v2.Kind) {
            case var ᴛ2 when ᴛ2 == yaml.ScalarNode: {
                a = append(a, (~v2).Value);
                break;
            }
            default: {
                fmt.Printf("arrayOfStringsValue: unexpected node %+v\n"u8, v2.OrTypedNil());
                break;
            }}

        }
        return Ꮡa;
    }
    default: {
        fmt.Printf("arrayOfStringsValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<StringOrStringArray> stringOrStringArrayValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        var s = Ꮡ(new StringOrStringArray());
        s.String = Ꮡv.of(yaml.Node.ᏑValue);
        return s;
    }
    case var ᴛ when ᴛ == yaml.SequenceNode: {
        ref var a = ref heap<slice<@string>>(new slice<@string>(0), out var Ꮡa);
        foreach (var (_, v2) in range(v.Content)) {
            switch (v2.Kind) {
            case var ᴛ2 when ᴛ2 == yaml.ScalarNode: {
                a = append(a, (~v2).Value);
                break;
            }
            default: {
                fmt.Printf("arrayOfStringsValue: unexpected node %+v\n"u8, v2.OrTypedNil());
                break;
            }}

        }
        var s = Ꮡ(new StringOrStringArray());
        s.StringArray = Ꮡa;
        return s;
    }
    default: {
        fmt.Printf("arrayOfStringsValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return default;
}

internal static ж<slice<SchemaEnumValue>> arrayOfEnumValuesValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    ref var a = ref heap<slice<SchemaEnumValue>>(new slice<SchemaEnumValue>(0), out var Ꮡa);
    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.SequenceNode: {
        foreach (var (_, v2) in range(v.Content)) {
            switch (v2.Kind) {
            case var ᴛ2 when ᴛ2 == yaml.ScalarNode: {
                var exprᴛ3 = v2.Tag;
                switch (ᐧ) {
                case {} when exprᴛ3 == "!!str"u8: {
                    a = append(a, new SchemaEnumValue(String: v2.of(yaml.Node.ᏑValue)));
                    break;
                }
                case {} when exprᴛ3 == "!!bool"u8: {
                    ref var v3 = ref heap<bool>(out var Ꮡv3);
                    (v3, _) = strconv.ParseBool((~v2).Value);
                    a = append(a, new SchemaEnumValue(Bool: Ꮡv3));
                    break;
                }
                default: {
                    fmt.Printf("arrayOfEnumValuesValue: unexpected type %s\n"u8, v2.Tag);
                    break;
                }}

                break;
            }
            default: {
                fmt.Printf("arrayOfEnumValuesValue: unexpected node %+v\n"u8, v2.OrTypedNil());
                break;
            }}

        }
        break;
    }
    default: {
        fmt.Printf("arrayOfEnumValuesValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return Ꮡa;
}

internal static ж<slice<ж<NamedSchemaOrStringArray>>> mapOfSchemasOrStringArraysValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    ref var m = ref heap<slice<ж<NamedSchemaOrStringArray>>>(new slice<ж<NamedSchemaOrStringArray>>(0), out var Ꮡm);
    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.MappingNode: {
        for (nint i = 0; i < len(v.Content); i += 2) {
            ref var k2 = ref heap<@string>(v.Content[i].Value.Value, out var Ꮡk2);
            var v2 = v.Content[i + 1];
            switch (v2.Kind) {
            case var ᴛ2 when ᴛ2 == yaml.SequenceNode: {
                ref var a = ref heap<slice<@string>>(new slice<@string>(0), out var Ꮡa);
                foreach (var (_, v3) in range(v2.Content)) {
                    switch (v3.Kind) {
                    case var ᴛ3 when ᴛ3 == yaml.ScalarNode: {
                        a = append(a, (~v3).Value);
                        break;
                    }
                    default: {
                        fmt.Printf("mapOfSchemasOrStringArraysValue: unexpected node %+v\n"u8, v3.OrTypedNil());
                        break;
                    }}

                }
                var s = Ꮡ(new SchemaOrStringArray());
                s.StringArray = Ꮡa;
                var pair = Ꮡ(new NamedSchemaOrStringArray(Name: k2, Value: s));
                m = append(m, pair);
                break;
            }
            default: {
                fmt.Printf("mapOfSchemasOrStringArraysValue: unexpected node %+v\n"u8, v2.OrTypedNil());
                break;
            }}

        }
        break;
    }
    default: {
        fmt.Printf("mapOfSchemasOrStringArraysValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return Ꮡm;
}

internal static ж<SchemaOrBoolean> schemaOrBooleanValue⁔(/*this*/ ref Schema schema, ж<yaml.Node> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    var schemaOrBoolean = Ꮡ(new SchemaOrBoolean());
    switch (v.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        ref var v2 = ref heap<bool>(out var Ꮡv2);
        (v2, _) = strconv.ParseBool(v.Value);
        schemaOrBoolean.Boolean = Ꮡv2;
        break;
    }
    case var ᴛ when ᴛ == yaml.MappingNode: {
        schemaOrBoolean.Schema = NewSchemaFromObject(Ꮡv);
        break;
    }
    default: {
        fmt.Printf("schemaOrBooleanValue: unexpected node %+v\n"u8, Ꮡv.OrTypedNil());
        break;
    }}

    return schemaOrBoolean;
}

} // end jsonschema_package
