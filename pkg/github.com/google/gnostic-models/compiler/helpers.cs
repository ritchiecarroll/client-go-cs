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
using regexp = regexp_package;
using sort = sort_package;
using strconv = strconv_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using jsonschema = global::go.github.com.google.gnostic_models.jsonschema_package;
using global::go.github.com.google.gnostic_models;

partial class compiler_package {

public static (ж<yaml.Node>, bool) UnpackMap(ж<yaml.Node> @in) {
    if (@in == nil) {
        return (default, false);
    }
    return (@in, true);
}

public static slice<@string> SortedKeysForMap(ж<yaml.Node> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var keys = new slice<@string>(0);
    if (m.Kind == yaml.MappingNode) {
        for (nint i = 0; i < len(m.Content); i += 2) {
            keys = append(keys, (~m.Content[i]).Value);
        }
    }
    sort.Strings(keys);
    return keys;
}

public static bool MapHasKey(ж<yaml.Node> Ꮡm, @string key) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return false;
    }
    if (m.Kind == yaml.MappingNode) {
        for (nint i = 0; i < len(m.Content); i += 2) {
            @string itemKey = m.Content[i].Value.Value;
            if (key == itemKey) {
                return true;
            }
        }
    }
    return false;
}

public static ж<yaml.Node> MapValueForKey(ж<yaml.Node> Ꮡm, @string key) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return default;
    }
    if (m.Kind == yaml.MappingNode) {
        for (nint i = 0; i < len(m.Content); i += 2) {
            @string itemKey = m.Content[i].Value.Value;
            if (key == itemKey) {
                return m.Content[i + 1];
            }
        }
    }
    return default;
}

public static slice<@string> ConvertInterfaceArrayToStringArray(slice<any> interfaceArray) {
    var stringArray = new slice<@string>(0);
    foreach (var (_, item) in range(interfaceArray)) {
        var (v, ok) = item._<@string>(ᐧ);
        if (ok) {
            stringArray = append(stringArray, v);
        }
    }
    return stringArray;
}

public static (ж<yaml.Node>, bool) SequenceNodeForNode(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Kind != yaml.SequenceNode) {
        return (default, false);
    }
    return (Ꮡnode, true);
}

public static (bool, bool) BoolForScalarNode(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (Ꮡnode == nil) {
        return (false, false);
    }
    if (node.Kind == yaml.DocumentNode) {
        return BoolForScalarNode(node.Content[0]);
    }
    if (node.Kind != yaml.ScalarNode) {
        return (false, false);
    }
    if (node.Tag != "!!bool"u8) {
        return (false, false);
    }
    var (v, err) = strconv.ParseBool(node.Value);
    if (err != nil) {
        return (false, false);
    }
    return (v, true);
}

public static (int64, bool) IntForScalarNode(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (Ꮡnode == nil) {
        return (0, false);
    }
    if (node.Kind == yaml.DocumentNode) {
        return IntForScalarNode(node.Content[0]);
    }
    if (node.Kind != yaml.ScalarNode) {
        return (0, false);
    }
    if (node.Tag != "!!int"u8) {
        return (0, false);
    }
    var (v, err) = strconv.ParseInt(node.Value, 10, 64);
    if (err != nil) {
        return (0, false);
    }
    return (v, true);
}

public static (float64, bool) FloatForScalarNode(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (Ꮡnode == nil) {
        return (0.0D, false);
    }
    if (node.Kind == yaml.DocumentNode) {
        return FloatForScalarNode(node.Content[0]);
    }
    if (node.Kind != yaml.ScalarNode) {
        return (0.0D, false);
    }
    if ((node.Tag != "!!int"u8) && (node.Tag != "!!float"u8)) {
        return (0.0D, false);
    }
    var (v, err) = strconv.ParseFloat(node.Value, 64);
    if (err != nil) {
        return (0.0D, false);
    }
    return (v, true);
}

public static (@string, bool) StringForScalarNode(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (Ꮡnode == nil) {
        return ("", false);
    }
    if (node.Kind == yaml.DocumentNode) {
        return StringForScalarNode(node.Content[0]);
    }
    switch (node.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        var exprᴛ2 = node.Tag;
        switch (ᐧ) {
        case {} when exprᴛ2 == "!!int"u8: {
            return (node.Value, true);
        }
        case {} when exprᴛ2 == "!!str"u8: {
            return (node.Value, true);
        }
        case {} when exprᴛ2 == "!!timestamp"u8: {
            return (node.Value, true);
        }
        case {} when exprᴛ2 == "!!null"u8: {
            return ("", true);
        }
        default: {
            return ("", false);
        }}

        break;
    }
    default: {
        return ("", false);
    }}

}

public static slice<@string> StringArrayForSequenceNode(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var stringArray = new slice<@string>(0);
    foreach (var (_, item) in range(node.Content)) {
        var (v, ok) = StringForScalarNode(item);
        if (ok) {
            stringArray = append(stringArray, v);
        }
    }
    return stringArray;
}

public static slice<@string> MissingKeysInMap(ж<yaml.Node> m, slice<@string> requiredKeys) {
    var missingKeys = new slice<@string>(0);
    foreach (var (_, k) in range(requiredKeys)) {
        if (!MapHasKey(m, k)) {
            missingKeys = append(missingKeys, k);
        }
    }
    return missingKeys;
}

public static slice<@string> InvalidKeysInMap(ж<yaml.Node> Ꮡm, slice<@string> allowedKeys, slice<ж<regexp.Regexp>> allowedPatterns) {
    ref var m = ref Ꮡm.DerefOrNull();

    var invalidKeys = new slice<@string>(0);
    if (Ꮡm == nil || m.Kind != yaml.MappingNode) {
        return invalidKeys;
    }
    for (nint i = 0; i < len(m.Content); i += 2) {
        @string key = m.Content[i].Value.Value;
        var found = false;
        foreach (var (_, allowedKey) in range(allowedKeys)) {
            if (key == allowedKey) {
                found = true;
                break;
            }
        }
        if (!found) {
            foreach (var (_, allowedPattern) in range(allowedPatterns)) {
                if (allowedPattern.MatchString(key)) {
                    found = true;
                    break;
                }
            }
            if (!found) {
                invalidKeys = append(invalidKeys, key);
            }
        }
    }
    return invalidKeys;
}

public static ж<yaml.Node> NewNullNode() {
    var node = Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!null"
    ));
    return node;
}

public static ж<yaml.Node> NewMappingNode() {
    return Ꮡ(new yaml.Node(
        Kind: yaml.MappingNode,
        Content: new slice<ж<yaml.Node>>(0)
    ));
}

public static ж<yaml.Node> NewSequenceNode() {
    var node = Ꮡ(new yaml.Node(
        Kind: yaml.SequenceNode,
        Content: new slice<ж<yaml.Node>>(0)
    ));
    return node;
}

public static ж<yaml.Node> NewScalarNodeForString(@string s) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!str",
        Value: s
    ));
}

public static ж<yaml.Node> NewSequenceNodeForStringArray(slice<@string> strings) {
    var node = Ꮡ(new yaml.Node(
        Kind: yaml.SequenceNode,
        Content: new slice<ж<yaml.Node>>(0)
    ));
    foreach (var (_, s) in range(strings)) {
        var evalᴛ1 = NewScalarNodeForString(s);
        node.Content = append(node.Content, evalᴛ1);
    }
    return node;
}

public static ж<yaml.Node> NewScalarNodeForBool(bool b) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!bool",
        Value: fmt.Sprintf("%t"u8, b)
    ));
}

public static ж<yaml.Node> NewScalarNodeForFloat(float64 f) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!float",
        Value: fmt.Sprintf("%g"u8, f)
    ));
}

public static ж<yaml.Node> NewScalarNodeForInt(int64 i) {
    return Ꮡ(new yaml.Node(
        Kind: yaml.ScalarNode,
        Tag: "!!int",
        Value: fmt.Sprintf("%d"u8, i)
    ));
}

public static @string PluralProperties(nint count) {
    if (count == 1) {
        return "property";
    }
    return "properties";
}

public static bool StringArrayContainsValue(slice<@string> Δarray, @string value) {
    foreach (var (_, item) in range(Δarray)) {
        if (item == value) {
            return true;
        }
    }
    return false;
}

public static bool StringArrayContainsValues(slice<@string> Δarray, slice<@string> values) {
    foreach (var (_, value) in range(values)) {
        if (!StringArrayContainsValue(Δarray, value)) {
            return false;
        }
    }
    return true;
}

public static (@string value, bool ok) StringValue(any item) {
    @string value = default;
    bool ok = default;

    (value, ok) = item._<@string>(ᐧ);
    if (ok) {
        return (value, ok);
    }
    (var intValue, ok) = item._<nint>(ᐧ);
    if (ok) {
        return (strconv.Itoa(intValue), true);
    }
    return ("", false);
}

public static @string Description(any item) {
    var (value, ok) = item._<ж<yaml.Node>>(ᐧ);
    if (ok) {
        return jsonschema.Render(value);
    }
    return fmt.Sprintf("%+v"u8, item);
}

public static @string Display(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    switch (node.Kind) {
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        var exprᴛ2 = node.Tag;
        switch (ᐧ) {
        case {} when exprᴛ2 == "!!str"u8: {
            return fmt.Sprintf("%s (string)"u8, node.Value);
        }}

        break;
    }}

    return fmt.Sprintf("%+v (%T)"u8, Ꮡnode.OrTypedNil(), Ꮡnode.OrTypedNil());
}

public static slice<byte> Marshal(ж<yaml.Node> @in) {
    clearStyle(ref (@in).DerefOrNull());
    var (bytes, _) = yaml.Marshal(@in.OrTypedNil());

    return bytes;
}

internal static void clearStyle(ref yaml.Node node) {
    node.Style = 0;
    foreach (var (_, c) in range(node.Content)) {
        clearStyle(ref (c).DerefOrNull());
    }
}

} // end compiler_package
