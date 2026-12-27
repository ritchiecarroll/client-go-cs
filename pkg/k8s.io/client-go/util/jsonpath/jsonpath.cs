/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using bytes = bytes_package;
using json = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using strings = strings_package;
using template = go.k8s.io.client_go.third_party.forked.golang.template_package;
using encoding;
using go.k8s.io.client_go.third_party.forked.golang;

partial class jsonpath_package {

partial struct JSONPath {
    internal @string name;
    internal ж<Parser> parser;
    internal nint beginRange;
    internal nint inRange;
    internal nint endRange;
    internal ж<Node> lastEndNode;
    internal bool allowMissingKeys;
    internal bool outputJSON;
}

public static ж<JSONPath> New(@string name) {
    return Ꮡ(new JSONPath(
        name: name,
        beginRange: 0,
        inRange: 0,
        endRange: 0
    ));
}

internal static ж<JSONPath> AllowMissingKeys⁔(/*this*/ ж<JSONPath> Ꮡj, bool allow) {
    ref var j = ref Ꮡj.DerefOrNull();

    j.allowMissingKeys = allow;
    return Ꮡj;
}

internal static error Parse⁔(/*this*/ ref JSONPath j, @string text) {
    error err = default;
    (j.parser, err) = Parse(j.name, text);
    return err;
}

internal static error Execute⁔(/*this*/ ref JSONPath j, io.Writer wr, any data) {
    var (fullResults, err) = j.FindResults(data);
    if (err != nil) {
        return err;
    }
    foreach (var ix in range(len(fullResults))) {
        var errΔ1 = j.PrintResults(wr, fullResults[ix]); if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    return default;
}

internal static (slice<slice<reflect.Value>>, error) FindResults⁔(/*this*/ ref JSONPath j, any data) {
    if (j.parser == nil) {
        return (default, fmt.Errorf("%s is an incomplete jsonpath template"u8, j.name));
    }

    var cur = slice<reflect.Value>([reflect.ValueOf(data)]);
    var nodes = j.parser.Root.Nodes;
    var fullResult = slice<slice<reflect.Value>>([]);
    for (nint i = 0; i < len(nodes); i++) {
        var node = nodes[i];
        var (results, err) = j.walk(cur, node);
        if (err != nil) {
            return (default, err);
        }

        if (j.endRange > 0 && j.endRange <= j.inRange) {
            j.endRange--;
            j.lastEndNode = Ꮡ(nodes, i);
            break;
        }
        if (j.beginRange > 0) {
            j.beginRange--;
            j.inRange++;
            if (len(results) > 0) {
                foreach (var (_, value) in range(results)) {
                    j.parser.Root.Nodes = nodes.slice(i + 1);
                    var (nextResults, errΔ1) = j.FindResults(value.Interface());
                    if (errΔ1 != nil) {
                        return (default, errΔ1);
                    }
                    fullResult = appendꓸꓸꓸ(fullResult, nextResults);
                }
            } else {
                j.parser.Root.Nodes = nodes.slice(i + 1);
                var (_, errΔ2) = j.FindResults(default);
                if (errΔ2 != nil) {
                    return (default, errΔ2);
                }
            }
            j.inRange--;

            for (nint k = i + 1; k < len(nodes); k++) {
                if (Ꮡ(nodes, k) == j.lastEndNode) {
                    i = k;
                    break;
                }
            }
            continue;
        }
        fullResult = append(fullResult, results);
    }
    return (fullResult, default);
}

internal static void EnableJSONOutput⁔(/*this*/ ref JSONPath j, bool v) {
    j.outputJSON = v;
}

internal static error PrintResults⁔(/*this*/ ref JSONPath j, io.Writer wr, slice<reflect.Value> results) {
    if (j.outputJSON) {
        var r = new slice<any>(0, len(results));
        foreach (var i in range(len(results))) {
            r = append(r, results[i].Interface());
        }
        results = slice<reflect.Value>([reflect.ValueOf(r)]);
    }
    foreach (var (i, r) in range(results)) {
        slice<byte> text = default;
        error err = default;
        var outputJSON = true;
        reflect.Kind kind = r.Kind();
        if (kind == reflect.Interface) {
            kind = r.Elem().Kind();
        }
        switch (kind) {
        case var ᴛ when ᴛ == reflect.Map: {
            break;
        }
        case var ᴛ when ᴛ == reflect.Array: {
            break;
        }
        case var ᴛ when ᴛ == reflect.Slice: {
            break;
        }
        case var ᴛ when ᴛ == reflect.Struct: {
            break;
        }
        default: {
            outputJSON = false;
            break;
        }}

        switch (ᐧ) {
        case {} when outputJSON || j.outputJSON: {
            if (j.outputJSON) {
                (text, err) = json.MarshalIndent(r.Interface(), "", "    ");
                text = append(text, (byte)'\n');
            } else {
                (text, err) = json.Marshal(r.Interface());
            }
            break;
        }
        default: {
            (text, err) = j.evalToText(r);
            break;
        }}

        if (err != nil) {
            return err;
        }
        if (i != len(results) - 1) {
            text = append(text, (byte)' ');
        }
        (_, err) = wr.Write(text); if (err != nil) {
            return err;
        }
    }

    return default;
}

internal static (slice<reflect.Value>, error) walk⁔(/*this*/ ref JSONPath j, slice<reflect.Value> value, Node node) {
    switch (node.type()) {
    case ж<ListNode> nodeΔ1: {
        return j.evalList(value, nodeΔ1);
    }
    case ж<TextNode> nodeΔ1: {
        return (slice<reflect.Value>([reflect.ValueOf(nodeΔ1.Text)]), default);
    }
    case ж<FieldNode> nodeΔ1: {
        return j.evalField(value, nodeΔ1);
    }
    case ж<ArrayNode> nodeΔ1: {
        return j.evalArray(value, nodeΔ1);
    }
    case ж<FilterNode> nodeΔ1: {
        return j.evalFilter(value, nodeΔ1);
    }
    case ж<IntNode> nodeΔ1: {
        return j.evalInt(value, nodeΔ1);
    }
    case ж<BoolNode> nodeΔ1: {
        return j.evalBool(value, nodeΔ1);
    }
    case ж<FloatNode> nodeΔ1: {
        return j.evalFloat(value, nodeΔ1);
    }
    case ж<WildcardNode> nodeΔ1: {
        return j.evalWildcard(value, nodeΔ1);
    }
    case ж<RecursiveNode> nodeΔ1: {
        return j.evalRecursive(value, nodeΔ1);
    }
    case ж<UnionNode> nodeΔ1: {
        return j.evalUnion(value, nodeΔ1);
    }
    case ж<IdentifierNode> nodeΔ1: {
        return j.evalIdentifier(value, nodeΔ1);
    }
    default: {
        var nodeΔ1 = node;
        return (value, fmt.Errorf("unexpected Node %v"u8, nodeΔ1));
    }}
}

internal static (slice<reflect.Value>, error) evalInt⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<IntNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var result = new slice<reflect.Value>(len(input), () => new(nil));
    foreach (var i in range(len(input))) {
        result[i] = reflect.ValueOf(node.Value);
    }
    return (result, default);
}

internal static (slice<reflect.Value>, error) evalFloat⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<FloatNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var result = new slice<reflect.Value>(len(input), () => new(nil));
    foreach (var i in range(len(input))) {
        result[i] = reflect.ValueOf(node.Value);
    }
    return (result, default);
}

internal static (slice<reflect.Value>, error) evalBool⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<BoolNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var result = new slice<reflect.Value>(len(input), () => new(nil));
    foreach (var i in range(len(input))) {
        result[i] = reflect.ValueOf(node.Value);
    }
    return (result, default);
}

internal static (slice<reflect.Value>, error) evalList⁔(/*this*/ ref JSONPath j, slice<reflect.Value> value, ж<ListNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    error err = default;
    var curValue = value;
    foreach (var (_, nodeΔ1) in range(node.Nodes)) {
        (curValue, err) = j.walk(curValue, nodeΔ1);
        if (err != nil) {
            return (curValue, err);
        }
    }
    return (curValue, default);
}

internal static (slice<reflect.Value>, error) evalIdentifier⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<IdentifierNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var results = slice<reflect.Value>([]);
    var exprᴛ1 = node.Name;
    switch (ᐧ) {
    case {} when exprᴛ1 == "range"u8: {
        j.beginRange++;
        results = input;
        break;
    }
    case {} when exprᴛ1 == "end"u8: {
        if (j.inRange > 0) {
            j.endRange++;
        } else {
            return (results, fmt.Errorf("not in range, nothing to end"u8));
        }
        break;
    }
    default: {
        return (input, fmt.Errorf("unrecognized identifier %v"u8, node.Name));
    }}

    return (results, default);
}

internal static (slice<reflect.Value>, error) evalArray⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<ArrayNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var result = slice<reflect.Value>([]);
    foreach (var (_, value) in range(input)) {
        var (valueΔ1, isNil) = template.Indirect(value);
        if (isNil) {
            continue;
        }
        if (valueΔ1.Kind() != reflect.Array && valueΔ1.Kind() != reflect.Slice) {
            return (input, fmt.Errorf("%v is not array or slice"u8, valueΔ1.Type()));
        }
        var @params = node.Params.Clone();
        if (!@params[0].Known) {
            @params[0].Value = 0;
        }
        if (@params[0].Value < 0) {
            @params[0].Value += valueΔ1.Len();
        }
        if (!@params[1].Known) {
            @params[1].Value = valueΔ1.Len();
        }

        if (@params[1].Value < 0 || (@params[1].Value == 0 && @params[1].Derived)) {
            @params[1].Value += valueΔ1.Len();
        }
        nint sliceLength = valueΔ1.Len();
        if (@params[1].Value != @params[0].Value) {
            if (@params[0].Value >= sliceLength || @params[0].Value < 0) {
                return (input, fmt.Errorf("array index out of bounds: index %d, length %d"u8, @params[0].Value, sliceLength));
            }
            if (@params[1].Value > sliceLength || @params[1].Value < 0) {
                return (input, fmt.Errorf("array index out of bounds: index %d, length %d"u8, @params[1].Value - 1, sliceLength));
            }
            if (@params[0].Value > @params[1].Value) {
                return (input, fmt.Errorf("starting index %d is greater than ending index %d"u8, @params[0].Value, @params[1].Value));
            }
        } else {
            return (result, default);
        }

        valueΔ1 = valueΔ1.Slice(@params[0].Value, @params[1].Value);

        nint step = 1;
        if (@params[2].Known) {
            if (@params[2].Value <= 0) {
                return (input, fmt.Errorf("step must be > 0"u8));
            }
            step = @params[2].Value;
        }
        for (nint i = 0; i < valueΔ1.Len(); i += step) {
            result = append(result, valueΔ1.Index(i));
        }
    }
    return (result, default);
}

internal static (slice<reflect.Value>, error) evalUnion⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<UnionNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var result = slice<reflect.Value>([]);
    foreach (var (_, listNode) in range(node.Nodes)) {
        var (temp, err) = j.evalList(input, listNode);
        if (err != nil) {
            return (input, err);
        }
        result = appendꓸꓸꓸ(result, temp);
    }
    return (result, default);
}

internal static (reflect.Value, error) findFieldInValue⁔(/*this*/ ref JSONPath j, ж<reflect.Value> value, ж<FieldNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var t = value.Type();
    ж<reflect.Value> inlineValue = default;
    for (nint ix = 0; ix < t.NumField(); ix++) {
        var f = t.Field(ix);
        var (jsonTag, _) = f.Tag.Lookup("json");
        var parts = strings.Split(jsonTag, ",");
        if (len(parts) == 0) {
            continue;
        }
        if (parts[0] == node.Value) {
            return (value.Field(ix), default);
        }
        if (len(parts[0]) == 0 && f.Anonymous) {
            ref var val = ref heap<reflect.Value>(value.Field(ix), out var Ꮡval);
            inlineValue = Ꮡval;
        }
    }
    if (inlineValue != nil) {
        if (inlineValue.Kind() == reflect.Struct) {
            var (match, err) = j.findFieldInValue(inlineValue, Ꮡnode);
            if (err != nil) {
                return (new reflect.Value(), err);
            }
            if (match.IsValid()) {
                return (match, default);
            }
        }
    }
    return (value.FieldByName(node.Value), default);
}

internal static (slice<reflect.Value>, error) evalField⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<FieldNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var results = slice<reflect.Value>([]);
    if (len(input) == 0) {
        return (results, default);
    }
    foreach (var (_, value) in range(input)) {
        reflect.Value result = new(nil);
        ref var valueΔ1 = ref heap<reflect.Value>(out var ᏑvalueΔ1);
        (valueΔ1, var isNil) = template.Indirect(value);
        if (isNil) {
            continue;
        }

        if (valueΔ1.Kind() == reflect.Struct) {
            error err = default;
            (result, err) = j.findFieldInValue(ᏑvalueΔ1, Ꮡnode); if (err != nil) {
                return (default, err);
            }
        } else if (valueΔ1.Kind() == reflect.Map) {
            var mapKeyType = valueΔ1.Type().Key();
            var nodeValue = reflect.ValueOf(node.Value);
            if (!nodeValue.Type().ConvertibleTo(mapKeyType)) {
                return (results, fmt.Errorf("%s is not convertible to %s"u8, nodeValue, mapKeyType));
            }
            var evalᴛ1 = nodeValue.Convert(mapKeyType);
            result = valueΔ1.MapIndex(evalᴛ1);
        }
        if (result.IsValid()) {
            results = append(results, result);
        }
    }
    if (len(results) == 0) {
        if (j.allowMissingKeys) {
            return (results, default);
        }
        return (results, fmt.Errorf("%s is not found"u8, node.Value));
    }
    return (results, default);
}

internal static (slice<reflect.Value>, error) evalWildcard⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<WildcardNode> node) {
    var results = slice<reflect.Value>([]);
    foreach (var (_, value) in range(input)) {
        var (valueΔ1, isNil) = template.Indirect(value);
        if (isNil) {
            continue;
        }

        reflect.Kind kind = valueΔ1.Kind();
        if (kind == reflect.Struct) {
            for (nint i = 0; i < valueΔ1.NumField(); i++) {
                results = append(results, valueΔ1.Field(i));
            }
        } else if (kind == reflect.Map) {
            foreach (var (_, key) in range(valueΔ1.MapKeys())) {
                results = append(results, valueΔ1.MapIndex(key));
            }
        } else if (kind == reflect.Array || kind == reflect.Slice || kind == reflect.String) {
            for (nint i = 0; i < valueΔ1.Len(); i++) {
                results = append(results, valueΔ1.Index(i));
            }
        }
    }
    return (results, default);
}

internal static (slice<reflect.Value>, error) evalRecursive⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<RecursiveNode> node) {
    var result = slice<reflect.Value>([]);
    foreach (var (_, value) in range(input)) {
        var results = slice<reflect.Value>([]);
        var (valueΔ1, isNil) = template.Indirect(value);
        if (isNil) {
            continue;
        }

        reflect.Kind kind = valueΔ1.Kind();
        if (kind == reflect.Struct) {
            for (nint i = 0; i < valueΔ1.NumField(); i++) {
                results = append(results, valueΔ1.Field(i));
            }
        } else if (kind == reflect.Map) {
            foreach (var (_, key) in range(valueΔ1.MapKeys())) {
                results = append(results, valueΔ1.MapIndex(key));
            }
        } else if (kind == reflect.Array || kind == reflect.Slice || kind == reflect.String) {
            for (nint i = 0; i < valueΔ1.Len(); i++) {
                results = append(results, valueΔ1.Index(i));
            }
        }
        if (len(results) != 0) {
            result = append(result, valueΔ1);
            var (output, err) = j.evalRecursive(results, node);
            if (err != nil) {
                return (result, err);
            }
            result = appendꓸꓸꓸ(result, output);
        }
    }
    return (result, default);
}

internal static (slice<reflect.Value>, error) evalFilter⁔(/*this*/ ref JSONPath j, slice<reflect.Value> input, ж<FilterNode> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var results = slice<reflect.Value>([]);
    foreach (var (_, vᴛ1) in range(input)) {
        var value = vᴛ1;

        (value, _) = template.Indirect(value);

        if (value.Kind() != reflect.Array && value.Kind() != reflect.Slice) {
            return (input, fmt.Errorf("%v is not array or slice and cannot be filtered"u8, value));
        }
        for (nint i = 0; i < value.Len(); i++) {
            var temp = slice<reflect.Value>([value.Index(i)]);
            var (lefts, err) = j.evalList(temp, node.Left);

            if (node.Operator == "exists"u8) {
                if (len(lefts) > 0) {
                    results = append(results, value.Index(i));
                }
                continue;
            }

            if (err != nil) {
                return (input, err);
            }

            any left = default, right = default;
            switch (ᐧ) {
            case {} when len(lefts) is 0: {
                continue;
                break;
            }
            case {} when len(lefts) is > 1: {
                return (input, fmt.Errorf("can only compare one element at a time"u8));
            }}

            left = lefts[0].Interface();

            (var rights, err) = j.evalList(temp, node.Right);
            if (err != nil) {
                return (input, err);
            }
            switch (ᐧ) {
            case {} when len(rights) is 0: {
                continue;
                break;
            }
            case {} when len(rights) is > 1: {
                return (input, fmt.Errorf("can only compare one element at a time"u8));
            }}

            right = rights[0].Interface();

            var pass = false;
            var exprᴛ1 = node.Operator;
            switch (ᐧ) {
            case {} when exprᴛ1 == "<"u8: {
                (pass, err) = template.Less(left, right);
                break;
            }
            case {} when exprᴛ1 == ">"u8: {
                (pass, err) = template.Greater(left, right);
                break;
            }
            case {} when exprᴛ1 == "=="u8: {
                (pass, err) = template.Equal(left, right);
                break;
            }
            case {} when exprᴛ1 == "!="u8: {
                (pass, err) = template.NotEqual(left, right);
                break;
            }
            case {} when exprᴛ1 == "<="u8: {
                (pass, err) = template.LessEqual(left, right);
                break;
            }
            case {} when exprᴛ1 == ">="u8: {
                (pass, err) = template.GreaterEqual(left, right);
                break;
            }
            default: {
                return (results, fmt.Errorf("unrecognized filter operator %s"u8, node.Operator));
            }}

            if (err != nil) {
                return (results, err);
            }
            if (pass) {
                results = append(results, value.Index(i));
            }
        }
    }
    return (results, default);
}

internal static (slice<byte>, error) evalToText⁔(/*this*/ ref JSONPath j, reflect.Value v) {
    var (iface, ok) = template.PrintableValue(v);
    if (!ok) {
        return (default, fmt.Errorf("can't print type %s"u8, v.Type()));
    }
    if (iface == nil) {
        return (slice<byte>("null"u8), default);
    }
    ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);
    fmt.Fprint(new bytes_BufferжWriter(Ꮡbuffer), iface);
    return (buffer.Bytes(), default);
}

} // end jsonpath_package
