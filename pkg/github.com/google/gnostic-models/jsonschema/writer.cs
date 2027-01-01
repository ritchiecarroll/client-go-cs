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
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;

partial class jsonschema_package {

internal static readonly @string indentation = "  "u8;

internal static @string /*result*/ renderMappingNode(ref yaml.Node node, @string indent) {
    @string result = default;

    result = "{\n";
    @string innerIndent = indent + indentation;
    for (nint i = 0; i < len(node.Content); i += 2) {
        @string key = node.Content[i].Value.Value;
        result += fmt.Sprintf("%s\"%+v\": "u8, innerIndent, key);
        var value = node.Content[i + 1];
        switch (value.Kind) {
        case var ᴛ when ᴛ == yaml.ScalarNode: {
            result += "\""u8 + (~value).Value + "\""u8;
            break;
        }
        case var ᴛ when ᴛ == yaml.MappingNode: {
            result += renderMappingNode(ref (value).DerefOrNull(), innerIndent);
            break;
        }
        case var ᴛ when ᴛ == yaml.SequenceNode: {
            result += renderSequenceNode(ref (value).DerefOrNull(), innerIndent);
            break;
        }
        default: {
            result += fmt.Sprintf("???MapItem(Key:%+v, Value:%T)"u8, value.OrTypedNil(), value.OrTypedNil());
            break;
        }}

        if (i < len(node.Content) - 2) {
            result += ","u8;
        }
        result += "\n"u8;
    }

    result += indent + "}"u8;
    return result;
}

internal static @string /*result*/ renderSequenceNode(ref yaml.Node node, @string indent) {
    @string result = default;

    result = "[\n";
    @string innerIndent = indent + indentation;
    for (nint i = 0; i < len(node.Content); i++) {
        var item = node.Content[i];
        switch (item.Kind) {
        case var ᴛ when ᴛ == yaml.ScalarNode: {
            result += innerIndent + "\""u8 + (~item).Value + "\""u8;
            break;
        }
        case var ᴛ when ᴛ == yaml.MappingNode: {
            result += innerIndent + renderMappingNode(ref (item).DerefOrNull(), innerIndent) + ""u8;
            break;
        }
        default: {
            result += innerIndent + fmt.Sprintf("???ArrayItem(%+v)"u8, item.OrTypedNil());
            break;
        }}

        if (i < len(node.Content) - 1) {
            result += ","u8;
        }
        result += "\n"u8;
    }
    result += indent + "]"u8;
    return result;
}

internal static @string /*result*/ renderStringArray(slice<@string> Δarray, @string indent) {
    @string result = default;

    result = "[\n";
    @string innerIndent = indent + indentation;
    foreach (var (i, item) in range(Δarray)) {
        result += innerIndent + "\""u8 + item + "\""u8;
        if (i < len(Δarray) - 1) {
            result += ","u8;
        }
        result += "\n"u8;
    }
    result += indent + "]"u8;
    return result;
}

public static @string Render(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Kind == yaml.DocumentNode) {
        if (len(node.Content) == 1) {
            return Render(node.Content[0]);
        }
    } else if (node.Kind == yaml.MappingNode) {
        return renderMappingNode(ref (Ꮡnode).DerefOrNull(), "") + "\n"u8;
    } else if (node.Kind == yaml.SequenceNode) {
        return renderSequenceNode(ref (Ꮡnode).DerefOrNull(), "") + "\n"u8;
    }
    return "";
}

internal static ж<yaml.Node> nodeValue⁔(/*this*/ ref SchemaNumber @object) {
    if (@object.Integer != nil) {
        return nodeForInt64(@object.Integer.Value);
    } else if (@object.Float != nil) {
        return nodeForFloat64(@object.Float.Value);
    } else {
        return default;
    }
}

internal static ж<yaml.Node> nodeValue⁔(/*this*/ ref SchemaOrBoolean @object) {
    if (@object.Schema != nil) {
        return @object.Schema.nodeValue();
    } else if (@object.Boolean != nil) {
        return nodeForBoolean(@object.Boolean.Value);
    } else {
        return default;
    }
}

internal static ж<yaml.Node> nodeForStringArray(slice<@string> Δarray) {
    var content = new slice<ж<yaml.Node>>(0);
    foreach (var (_, item) in range(Δarray)) {
        content = append(content, nodeForString(item));
    }
    return nodeForSequence(content);
}

internal static ж<yaml.Node> nodeForSchemaArray(slice<ж<Schema>> Δarray) {
    var content = new slice<ж<yaml.Node>>(0);
    foreach (var (_, item) in range(Δarray)) {
        content = append(content, item.nodeValue());
    }
    return nodeForSequence(content);
}

internal static ж<yaml.Node> nodeValue⁔(/*this*/ ref StringOrStringArray @object) {
    if (@object.String != nil) {
        return nodeForString(@object.String.Value);
    } else if (@object.StringArray != nil) {
        return nodeForStringArray((@object.StringArray).ValueSlot);
    } else {
        return default;
    }
}

internal static ж<yaml.Node> nodeValue⁔(/*this*/ ref SchemaOrStringArray @object) {
    if (@object.Schema != nil) {
        return @object.Schema.nodeValue();
    } else if (@object.StringArray != nil) {
        return nodeForStringArray((@object.StringArray).ValueSlot);
    } else {
        return default;
    }
}

internal static ж<yaml.Node> nodeValue⁔(/*this*/ ref SchemaOrSchemaArray @object) {
    if (@object.Schema != nil) {
        return @object.Schema.nodeValue();
    } else if (@object.SchemaArray != nil) {
        return nodeForSchemaArray((@object.SchemaArray).ValueSlot);
    } else {
        return default;
    }
}

internal static ж<yaml.Node> nodeValue⁔(/*this*/ ref SchemaEnumValue @object) {
    if (@object.String != nil) {
        return nodeForString(@object.String.Value);
    } else if (@object.Bool != nil) {
        return nodeForBoolean(@object.Bool.Value);
    } else {
        return default;
    }
}

internal static ж<yaml.Node> nodeForNamedSchemaArray(ref slice<ж<NamedSchema>> Δarray) {
    var content = new slice<ж<yaml.Node>>(0);
    foreach (var (_, pair) in range(Δarray)) {
        var evalᴛ1 = (~pair).Value.nodeValue();
        content = appendPair(content, pair.Name, evalᴛ1);
    }
    return nodeForMapping(content);
}

internal static ж<yaml.Node> nodeForNamedSchemaOrStringArray(ref slice<ж<NamedSchemaOrStringArray>> Δarray) {
    var content = new slice<ж<yaml.Node>>(0);
    foreach (var (_, pair) in range(Δarray)) {
        var evalᴛ1 = (~pair).Value.nodeValue();
        content = appendPair(content, pair.Name, evalᴛ1);
    }
    return nodeForMapping(content);
}

internal static ж<yaml.Node> nodeForSchemaEnumArray(ref slice<SchemaEnumValue> Δarray) {
    var content = new slice<ж<yaml.Node>>(0);
    foreach (var (_, vᴛ1) in range(Δarray)) {
        var item = vᴛ1;

        content = append(content, item.nodeValue());
    }
    return nodeForSequence(content);
}

internal static ж<yaml.Node> nodeForMapping(slice<ж<yaml.Node>> content) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.MappingNode,
        Content: content
    ));
}

internal static ж<yaml.Node> nodeForSequence(slice<ж<yaml.Node>> content) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.SequenceNode,
        Content: content
    ));
}

internal static ж<yaml.Node> nodeForString(@string value) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!str",
        Value: value
    ));
}

internal static ж<yaml.Node> nodeForBoolean(bool value) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!bool",
        Value: fmt.Sprintf("%t"u8, value)
    ));
}

internal static ж<yaml.Node> nodeForInt64(int64 value) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!int",
        Value: fmt.Sprintf("%d"u8, value)
    ));
}

internal static ж<yaml.Node> nodeForFloat64(float64 value) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!float",
        Value: fmt.Sprintf("%f"u8, value)
    ));
}

internal static slice<ж<yaml.Node>> appendPair(slice<ж<yaml.Node>> nodes, @string name, ж<yaml.Node> value) {
    nodes = append(nodes, nodeForString(name));
    nodes = append(nodes, value);
    return nodes;
}

internal static ж<yaml.Node> nodeValue⁔(/*this*/ ref Schema schema) {
    var n = Ꮡ(new yaml.Node(Kind: yaml.MappingNode));
    var content = new slice<ж<yaml.Node>>(0);
    if (schema.Title != nil) {
        content = appendPair(content, "title", nodeForString(schema.Title.Value));
    }
    if (schema.ID != nil) {
        content = appendPair(content, "id", nodeForString(schema.ID.Value));
    }
    if (schema.ΔSchema != nil) {
        content = appendPair(content, "$schema", nodeForString(schema.ΔSchema.Value));
    }
    if (schema.Type != nil) {
        content = appendPair(content, "type", schema.Type.nodeValue());
    }
    if (schema.Items != nil) {
        content = appendPair(content, "items", schema.Items.nodeValue());
    }
    if (schema.Description != nil) {
        content = appendPair(content, "description", nodeForString(schema.Description.Value));
    }
    if (schema.Required != nil) {
        content = appendPair(content, "required", nodeForStringArray(schema.Required.ValueSlot));
    }
    if (schema.AdditionalProperties != nil) {
        content = appendPair(content, "additionalProperties", schema.AdditionalProperties.nodeValue());
    }
    if (schema.PatternProperties != nil) {
        content = appendPair(content, "patternProperties", nodeForNamedSchemaArray(ref (schema.PatternProperties).DerefOrNull()));
    }
    if (schema.Properties != nil) {
        content = appendPair(content, "properties", nodeForNamedSchemaArray(ref (schema.Properties).DerefOrNull()));
    }
    if (schema.Dependencies != nil) {
        content = appendPair(content, "dependencies", nodeForNamedSchemaOrStringArray(ref (schema.Dependencies).DerefOrNull()));
    }
    if (schema.Ref != nil) {
        content = appendPair(content, "$ref", nodeForString(schema.Ref.Value));
    }
    if (schema.MultipleOf != nil) {
        content = appendPair(content, "multipleOf", schema.MultipleOf.nodeValue());
    }
    if (schema.Maximum != nil) {
        content = appendPair(content, "maximum", schema.Maximum.nodeValue());
    }
    if (schema.ExclusiveMaximum != nil) {
        content = appendPair(content, "exclusiveMaximum", nodeForBoolean(schema.ExclusiveMaximum.Value));
    }
    if (schema.Minimum != nil) {
        content = appendPair(content, "minimum", schema.Minimum.nodeValue());
    }
    if (schema.ExclusiveMinimum != nil) {
        content = appendPair(content, "exclusiveMinimum", nodeForBoolean(schema.ExclusiveMinimum.Value));
    }
    if (schema.MaxLength != nil) {
        content = appendPair(content, "maxLength", nodeForInt64(schema.MaxLength.Value));
    }
    if (schema.MinLength != nil) {
        content = appendPair(content, "minLength", nodeForInt64(schema.MinLength.Value));
    }
    if (schema.Pattern != nil) {
        content = appendPair(content, "pattern", nodeForString(schema.Pattern.Value));
    }
    if (schema.AdditionalItems != nil) {
        content = appendPair(content, "additionalItems", schema.AdditionalItems.nodeValue());
    }
    if (schema.MaxItems != nil) {
        content = appendPair(content, "maxItems", nodeForInt64(schema.MaxItems.Value));
    }
    if (schema.MinItems != nil) {
        content = appendPair(content, "minItems", nodeForInt64(schema.MinItems.Value));
    }
    if (schema.UniqueItems != nil) {
        content = appendPair(content, "uniqueItems", nodeForBoolean(schema.UniqueItems.Value));
    }
    if (schema.MaxProperties != nil) {
        content = appendPair(content, "maxProperties", nodeForInt64(schema.MaxProperties.Value));
    }
    if (schema.MinProperties != nil) {
        content = appendPair(content, "minProperties", nodeForInt64(schema.MinProperties.Value));
    }
    if (schema.Enumeration != nil) {
        content = appendPair(content, "enum", nodeForSchemaEnumArray(ref (schema.Enumeration).DerefOrNull()));
    }
    if (schema.AllOf != nil) {
        content = appendPair(content, "allOf", nodeForSchemaArray(schema.AllOf.ValueSlot));
    }
    if (schema.AnyOf != nil) {
        content = appendPair(content, "anyOf", nodeForSchemaArray(schema.AnyOf.ValueSlot));
    }
    if (schema.OneOf != nil) {
        content = appendPair(content, "oneOf", nodeForSchemaArray(schema.OneOf.ValueSlot));
    }
    if (schema.Not != nil) {
        content = appendPair(content, "not", schema.Not.nodeValue());
    }
    if (schema.Definitions != nil) {
        content = appendPair(content, "definitions", nodeForNamedSchemaArray(ref (schema.Definitions).DerefOrNull()));
    }
    if (builtin.nonnil(ref schema).Default != nil) {
    }
    if (schema.Format != nil) {
        content = appendPair(content, "format", nodeForString(schema.Format.Value));
    }
    n.Content = content;
    return n;
}

internal static @string JSONString⁔(/*this*/ ref Schema schema) {
    var node = schema.nodeValue();
    return Render(node);
}

} // end jsonschema_package
