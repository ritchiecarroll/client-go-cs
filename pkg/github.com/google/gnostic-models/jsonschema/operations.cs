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
using log = log_package;
using strings = strings_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;

partial class jsonschema_package {

internal static bool IsEmpty⁔(/*this*/ ref Schema schema) {
    return (schema.ΔSchema == nil) && (schema.ID == nil) && (schema.MultipleOf == nil) && (schema.Maximum == nil) && (schema.ExclusiveMaximum == nil) && (schema.Minimum == nil) && (schema.ExclusiveMinimum == nil) && (schema.MaxLength == nil) && (schema.MinLength == nil) && (schema.Pattern == nil) && (schema.AdditionalItems == nil) && (schema.Items == nil) && (schema.MaxItems == nil) && (schema.MinItems == nil) && (schema.UniqueItems == nil) && (schema.MaxProperties == nil) && (schema.MinProperties == nil) && (schema.Required == nil) && (schema.AdditionalProperties == nil) && (schema.Properties == nil) && (schema.PatternProperties == nil) && (schema.Dependencies == nil) && (schema.Enumeration == nil) && (schema.Type == nil) && (schema.AllOf == nil) && (schema.AnyOf == nil) && (schema.OneOf == nil) && (schema.Not == nil) && (schema.Definitions == nil) && (schema.Title == nil) && (schema.Description == nil) && (schema.Default == nil) && (schema.Format == nil) && (schema.Ref == nil);
}

internal static bool IsEqual⁔(/*this*/ ref Schema schema, ж<Schema> Ꮡschema2) {
    ref var schema2 = ref Ꮡschema2.DerefOrNull();

    return schema.String() == schema2.String();
}

public delegate void SchemaOperation(ж<Schema> schema, @string context);

internal static void applyToSchemas⁔(/*this*/ ж<Schema> Ꮡschema, SchemaOperation operation, @string context) {
    ref var schema = ref Ꮡschema.DerefOrNull();

    if (schema.AdditionalItems != nil) {
        var s = schema.AdditionalItems.Schema;
        if (s != nil) {
            s.applyToSchemas(operation, "AdditionalItems");
        }
    }

    if (schema.Items != nil) {
        if (schema.Items.SchemaArray != nil) {
            foreach (var (_, s) in range((schema.Items.SchemaArray).ValueSlot)) {
                s.applyToSchemas(operation, "Items.SchemaArray");
            }
        } else if (schema.Items.Schema != nil) {
            schema.Items.Schema.applyToSchemas(operation, "Items.Schema");
        }
    }

    if (schema.AdditionalProperties != nil) {
        var s = schema.AdditionalProperties.Schema;
        if (s != nil) {
            s.applyToSchemas(operation, "AdditionalProperties");
        }
    }

    if (schema.Properties != nil) {
        foreach (var (_, pair) in range((schema.Properties).ValueSlot)) {
            var s = pair.Value.Value;
            s.applyToSchemas(operation, "Properties");
        }
    }
    if (schema.PatternProperties != nil) {
        foreach (var (_, pair) in range((schema.PatternProperties).ValueSlot)) {
            var s = pair.Value.Value;
            s.applyToSchemas(operation, "PatternProperties");
        }
    }

    if (schema.Dependencies != nil) {
        foreach (var (_, pair) in range((schema.Dependencies).ValueSlot)) {
            var schemaOrStringArray = pair.Value.Value;
            var s = schemaOrStringArray.Schema;
            if (s != nil) {
                s.applyToSchemas(operation, "Dependencies");
            }
        }
    }

    if (schema.AllOf != nil) {
        foreach (var (_, s) in range((schema.AllOf).ValueSlot)) {
            s.applyToSchemas(operation, "AllOf");
        }
    }
    if (schema.AnyOf != nil) {
        foreach (var (_, s) in range((schema.AnyOf).ValueSlot)) {
            s.applyToSchemas(operation, "AnyOf");
        }
    }
    if (schema.OneOf != nil) {
        foreach (var (_, s) in range((schema.OneOf).ValueSlot)) {
            s.applyToSchemas(operation, "OneOf");
        }
    }
    if (schema.Not != nil) {
        schema.Not.applyToSchemas(operation, "Not");
    }

    if (schema.Definitions != nil) {
        foreach (var (_, pair) in range((schema.Definitions).ValueSlot)) {
            var s = pair.Value.Value;
            s.applyToSchemas(operation, "Definitions");
        }
    }

    operation(Ꮡschema, context);
}

internal static void CopyProperties⁔(/*this*/ ref Schema schema, ж<Schema> Ꮡsource) {
    ref var source = ref Ꮡsource.DerefOrNull();

    if (source.ΔSchema != nil) {
        schema.ΔSchema = source.ΔSchema;
    }
    if (source.ID != nil) {
        schema.ID = source.ID;
    }
    if (source.MultipleOf != nil) {
        schema.MultipleOf = source.MultipleOf;
    }
    if (source.Maximum != nil) {
        schema.Maximum = source.Maximum;
    }
    if (source.ExclusiveMaximum != nil) {
        schema.ExclusiveMaximum = source.ExclusiveMaximum;
    }
    if (source.Minimum != nil) {
        schema.Minimum = source.Minimum;
    }
    if (source.ExclusiveMinimum != nil) {
        schema.ExclusiveMinimum = source.ExclusiveMinimum;
    }
    if (source.MaxLength != nil) {
        schema.MaxLength = source.MaxLength;
    }
    if (source.MinLength != nil) {
        schema.MinLength = source.MinLength;
    }
    if (source.Pattern != nil) {
        schema.Pattern = source.Pattern;
    }
    if (source.AdditionalItems != nil) {
        schema.AdditionalItems = source.AdditionalItems;
    }
    if (source.Items != nil) {
        schema.Items = source.Items;
    }
    if (source.MaxItems != nil) {
        schema.MaxItems = source.MaxItems;
    }
    if (source.MinItems != nil) {
        schema.MinItems = source.MinItems;
    }
    if (source.UniqueItems != nil) {
        schema.UniqueItems = source.UniqueItems;
    }
    if (source.MaxProperties != nil) {
        schema.MaxProperties = source.MaxProperties;
    }
    if (source.MinProperties != nil) {
        schema.MinProperties = source.MinProperties;
    }
    if (source.Required != nil) {
        schema.Required = source.Required;
    }
    if (source.AdditionalProperties != nil) {
        schema.AdditionalProperties = source.AdditionalProperties;
    }
    if (source.Properties != nil) {
        schema.Properties = source.Properties;
    }
    if (source.PatternProperties != nil) {
        schema.PatternProperties = source.PatternProperties;
    }
    if (source.Dependencies != nil) {
        schema.Dependencies = source.Dependencies;
    }
    if (source.Enumeration != nil) {
        schema.Enumeration = source.Enumeration;
    }
    if (source.Type != nil) {
        schema.Type = source.Type;
    }
    if (source.AllOf != nil) {
        schema.AllOf = source.AllOf;
    }
    if (source.AnyOf != nil) {
        schema.AnyOf = source.AnyOf;
    }
    if (source.OneOf != nil) {
        schema.OneOf = source.OneOf;
    }
    if (source.Not != nil) {
        schema.Not = source.Not;
    }
    if (source.Definitions != nil) {
        schema.Definitions = source.Definitions;
    }
    if (source.Title != nil) {
        schema.Title = source.Title;
    }
    if (source.Description != nil) {
        schema.Description = source.Description;
    }
    if (source.Default != nil) {
        schema.Default = source.Default;
    }
    if (source.Format != nil) {
        schema.Format = source.Format;
    }
    if (source.Ref != nil) {
        schema.Ref = source.Ref;
    }
}

internal static bool TypeIs⁔(/*this*/ ref Schema schema, @string typeName) {
    if (schema.Type != nil) {
        if (schema.Type.String != nil) {
            return ((schema.Type.String).Value == typeName);
        } else if (schema.Type.StringArray != nil) {
            foreach (var (_, n) in range((schema.Type.StringArray).ValueSlot)) {
                if (n == typeName) {
                    return true;
                }
            }
        }
    }
    return false;
}

internal static void ResolveRefs⁔(/*this*/ ж<Schema> Ꮡschema) {
    var rootSchema = Ꮡschema;
    nint count = 1;
    while (count > 0) {
        count = 0;
            var rootSchemaʗ1 = rootSchema;
        Ꮡschema.applyToSchemas(
            [GoFunc("(*Schema).ResolveRefs.func1")] (ж<Schema> schemaΔ1, @string context) => {
                if (schemaΔ1.Ref != nil) {
                    var (resolvedRef, err) = rootSchemaʗ1.resolveJSONPointer((schemaΔ1.Ref).Value);
                    if (err != nil) {
                        log.Printf("%+v", err);
                    } else if (resolvedRef.TypeIs("object")) {
                    } else if (context == "OneOf"u8) {
                    } else if (resolvedRef.OneOf != nil) {
                    } else if (resolvedRef.AdditionalProperties != nil) {
                    } else {
                        schemaΔ1.Ref = default;
                        schemaΔ1.CopyProperties(resolvedRef);
                        count++;
                    }
                }
            }, "");
    }
}

internal static (ж<Schema> result, error err) resolveJSONPointer⁔(/*this*/ ref Schema schema, @string @ref) {
    ж<Schema> result = default;

    var parts = strings.Split(@ref, "#");
    if (len(parts) == 2) {
        @string documentName = parts[0] + "#";
        if (documentName == "#"u8 && schema.ID != nil) {
            documentName = (schema.ID).Value;
        }
        @string path = parts[1];
        var document = schemas[documentName];
        var pathParts = strings.Split(path, "/");

        if (len(pathParts) == 1) {
            return (document, default);
        } else if (len(pathParts) == 3) {
            var exprᴛ1 = pathParts[1];
            switch (ᐧ) {
            case {} when exprᴛ1 == "definitions"u8: {
                var dictionary = document.Definitions;
                foreach (var (_, pair) in range(dictionary.ValueSlot)) {
                    if (pair.Name == pathParts[2]) {
                        result = pair.Value.Value;
                    }
                }
                break;
            }
            case {} when exprᴛ1 == "properties"u8: {
                var dictionary = document.Properties;
                foreach (var (_, pair) in range(dictionary.ValueSlot)) {
                    if (pair.Name == pathParts[2]) {
                        result = pair.Value.Value;
                    }
                }
                break;
            }
            default: {
                break;
                break;
            }}

        }
    }
    if (result == nil) {
        return (default, fmt.Errorf("unresolved pointer: %+v"u8, @ref));
    }
    return (result, default);
}

internal static void ResolveAllOfs⁔(/*this*/ ж<Schema> Ꮡschema) {
    Ꮡschema.applyToSchemas(
        [GoFunc("(*Schema).ResolveAllOfs.func1")] (ж<Schema> schemaΔ1, @string context) => {
            if (schemaΔ1.AllOf != nil) {
                foreach (var (_, allOf) in range((schemaΔ1.AllOf).ValueSlot)) {
                    schemaΔ1.CopyProperties(allOf);
                }
                schemaΔ1.AllOf = default;
            }
        }, "resolveAllOfs");
}

internal static void ResolveAnyOfs⁔(/*this*/ ж<Schema> Ꮡschema) {
    Ꮡschema.applyToSchemas(
        [GoFunc("(*Schema).ResolveAnyOfs.func1")] (ж<Schema> schemaΔ1, @string context) => {
            if (schemaΔ1.AnyOf != nil) {
                schemaΔ1.OneOf = schemaΔ1.AnyOf;
                schemaΔ1.AnyOf = default;
            }
        }, "resolveAnyOfs");
}

internal static ж<@string> /*output*/ stringptr(@string inputʗp) {
    ref var input = ref heap(inputʗp, out var Ꮡinput);

    return Ꮡinput;
}

internal static void CopyOfficialSchemaProperty⁔(/*this*/ ref Schema schema, @string name) {
    var evalᴛ1 = stringptr("http://json-schema.org/draft-04/schema#/properties/"u8 + name);
    var evalᴛ2 = NewNamedSchema(name,
        Ꮡ(new Schema(Ref: evalᴛ1)));
    schema.Properties.ValueSlot = append(schema.Properties.ValueSlot,
        evalᴛ2);
}

internal static void CopyOfficialSchemaProperties⁔(/*this*/ ref Schema schema, slice<@string> names) {
    foreach (var (_, name) in range(names)) {
        schema.CopyOfficialSchemaProperty(name);
    }
}

} // end jsonschema_package
