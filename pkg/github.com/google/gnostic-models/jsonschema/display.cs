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
using strings = strings_package;

partial class jsonschema_package {

internal static @string Description⁔(/*this*/ ref StringOrStringArray s) {
    if (s.String != nil) {
        return s.String.Value;
    }
    if (s.StringArray != nil) {
        return strings.Join(s.StringArray.ValueSlot, ", ");
    }
    return "";
}

internal static @string String⁔(/*this*/ ref Schema schema) {
    return schema.describeSchema("");
}

internal static @string describeSchema⁔(/*this*/ ref Schema schema, @string indent) {
    @string result = "";
    if (schema.ΔSchema != nil) {
        result += indent + "$schema: "u8 + (schema.ΔSchema).Value + "\n"u8;
    }
    if (schema.ID != nil) {
        result += indent + "id: "u8 + (schema.ID).Value + "\n"u8;
    }
    if (schema.MultipleOf != nil) {
        result += indent + fmt.Sprintf("multipleOf: %+v\n"u8, (schema.MultipleOf).Value);
    }
    if (schema.Maximum != nil) {
        result += indent + fmt.Sprintf("maximum: %+v\n"u8, (schema.Maximum).Value);
    }
    if (schema.ExclusiveMaximum != nil) {
        result += indent + fmt.Sprintf("exclusiveMaximum: %+v\n"u8, (schema.ExclusiveMaximum).Value);
    }
    if (schema.Minimum != nil) {
        result += indent + fmt.Sprintf("minimum: %+v\n"u8, (schema.Minimum).Value);
    }
    if (schema.ExclusiveMinimum != nil) {
        result += indent + fmt.Sprintf("exclusiveMinimum: %+v\n"u8, (schema.ExclusiveMinimum).Value);
    }
    if (schema.MaxLength != nil) {
        result += indent + fmt.Sprintf("maxLength: %+v\n"u8, (schema.MaxLength).Value);
    }
    if (schema.MinLength != nil) {
        result += indent + fmt.Sprintf("minLength: %+v\n"u8, (schema.MinLength).Value);
    }
    if (schema.Pattern != nil) {
        result += indent + fmt.Sprintf("pattern: %+v\n"u8, (schema.Pattern).Value);
    }
    if (schema.AdditionalItems != nil) {
        var s = schema.AdditionalItems.Schema;
        if (s != nil) {
            result += indent + "additionalItems:\n"u8;
            result += s.describeSchema(indent + "  "u8);
        } else {
            var b = (schema.AdditionalItems.Boolean).Value;
            result += indent + fmt.Sprintf("additionalItems: %+v\n"u8, b);
        }
    }
    if (schema.Items != nil) {
        result += indent + "items:\n"u8;
        var items = schema.Items;
        if (items.SchemaArray != nil) {
            foreach (var (i, s) in range((items.SchemaArray).ValueSlot)) {
                result += indent + "  "u8 + fmt.Sprintf("%d"u8, i) + ":\n"u8;
                result += s.describeSchema(indent + "  "u8 + "  "u8);
            }
        } else if (items.Schema != nil) {
            result += items.Schema.describeSchema(indent + "  "u8 + "  "u8);
        }
    }
    if (schema.MaxItems != nil) {
        result += indent + fmt.Sprintf("maxItems: %+v\n"u8, (schema.MaxItems).Value);
    }
    if (schema.MinItems != nil) {
        result += indent + fmt.Sprintf("minItems: %+v\n"u8, (schema.MinItems).Value);
    }
    if (schema.UniqueItems != nil) {
        result += indent + fmt.Sprintf("uniqueItems: %+v\n"u8, (schema.UniqueItems).Value);
    }
    if (schema.MaxProperties != nil) {
        result += indent + fmt.Sprintf("maxProperties: %+v\n"u8, (schema.MaxProperties).Value);
    }
    if (schema.MinProperties != nil) {
        result += indent + fmt.Sprintf("minProperties: %+v\n"u8, (schema.MinProperties).Value);
    }
    if (schema.Required != nil) {
        result += indent + fmt.Sprintf("required: %+v\n"u8, (schema.Required).ValueSlot);
    }
    if (schema.AdditionalProperties != nil) {
        var s = schema.AdditionalProperties.Schema;
        if (s != nil) {
            result += indent + "additionalProperties:\n"u8;
            result += s.describeSchema(indent + "  "u8);
        } else {
            var b = (schema.AdditionalProperties.Boolean).Value;
            result += indent + fmt.Sprintf("additionalProperties: %+v\n"u8, b);
        }
    }
    if (schema.Properties != nil) {
        result += indent + "properties:\n"u8;
        foreach (var (_, pair) in range((schema.Properties).ValueSlot)) {
            @string name = pair.Name;
            var s = pair.Value.Value;
            result += indent + "  "u8 + name + ":\n"u8;
            result += s.describeSchema(indent + "  "u8 + "  "u8);
        }
    }
    if (schema.PatternProperties != nil) {
        result += indent + "patternProperties:\n"u8;
        foreach (var (_, pair) in range((schema.PatternProperties).ValueSlot)) {
            @string name = pair.Name;
            var s = pair.Value.Value;
            result += indent + "  "u8 + name + ":\n"u8;
            result += s.describeSchema(indent + "  "u8 + "  "u8);
        }
    }
    if (schema.Dependencies != nil) {
        result += indent + "dependencies:\n"u8;
        foreach (var (_, pair) in range((schema.Dependencies).ValueSlot)) {
            @string name = pair.Name;
            var schemaOrStringArray = pair.Value.Value;
            var s = schemaOrStringArray.Schema;
            if (s != nil) {
                result += indent + "  "u8 + name + ":\n"u8;
                result += s.describeSchema(indent + "  "u8 + "  "u8);
            } else {
                var a = schemaOrStringArray.StringArray;
                if (a != nil) {
                    result += indent + "  "u8 + name + ":\n"u8;
                    foreach (var (_, s2) in range(a.ValueSlot)) {
                        result += indent + "  "u8 + "  "u8 + s2 + "\n"u8;
                    }
                }
            }
        }
    }
    if (schema.Enumeration != nil) {
        result += indent + "enumeration:\n"u8;
        foreach (var (_, value) in range((schema.Enumeration).ValueSlot)) {
            if (value.String != nil) {
                result += indent + "  "u8 + fmt.Sprintf("%+v\n"u8, value.String.Value);
            } else {
                result += indent + "  "u8 + fmt.Sprintf("%+v\n"u8, value.Bool.Value);
            }
        }
    }
    if (schema.Type != nil) {
        result += indent + fmt.Sprintf("type: %+v\n"u8, schema.Type.Description());
    }
    if (schema.AllOf != nil) {
        result += indent + "allOf:\n"u8;
        foreach (var (_, s) in range((schema.AllOf).ValueSlot)) {
            result += s.describeSchema(indent + "  "u8);
            result += indent + "-\n"u8;
        }
    }
    if (schema.AnyOf != nil) {
        result += indent + "anyOf:\n"u8;
        foreach (var (_, s) in range((schema.AnyOf).ValueSlot)) {
            result += s.describeSchema(indent + "  "u8);
            result += indent + "-\n"u8;
        }
    }
    if (schema.OneOf != nil) {
        result += indent + "oneOf:\n"u8;
        foreach (var (_, s) in range((schema.OneOf).ValueSlot)) {
            result += s.describeSchema(indent + "  "u8);
            result += indent + "-\n"u8;
        }
    }
    if (schema.Not != nil) {
        result += indent + "not:\n"u8;
        result += schema.Not.describeSchema(indent + "  "u8);
    }
    if (schema.Definitions != nil) {
        result += indent + "definitions:\n"u8;
        foreach (var (_, pair) in range((schema.Definitions).ValueSlot)) {
            @string name = pair.Name;
            var s = pair.Value.Value;
            result += indent + "  "u8 + name + ":\n"u8;
            result += s.describeSchema(indent + "  "u8 + "  "u8);
        }
    }
    if (schema.Title != nil) {
        result += indent + "title: "u8 + (schema.Title).Value + "\n"u8;
    }
    if (schema.Description != nil) {
        result += indent + "description: "u8 + (schema.Description).Value + "\n"u8;
    }
    if (schema.Default != nil) {
        result += indent + "default:\n"u8;
        result += indent + fmt.Sprintf("  %+v\n"u8, (schema.Default).Value);
    }
    if (schema.Format != nil) {
        result += indent + "format: "u8 + (schema.Format).Value + "\n"u8;
    }
    if (schema.Ref != nil) {
        result += indent + "$ref: "u8 + (schema.Ref).Value + "\n"u8;
    }
    return result;
}

} // end jsonschema_package
