// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using json = encoding.json_package;
using fmt = fmt_package;
using strconv = strconv_package;
using Δjsonutils = global::go.github.com.go_openapi.swag.jsonutils_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using global::go.github.com.go_openapi.swag;
using global::go.go.yaml.@in.yaml.v3;

partial class yamlutils_package {

internal static UntypedInt defaultMaxNestingDepth => 10000;

internal static UntypedInt aliasCountThreshold => 100;
internal static UntypedInt decodeCountThreshold => 1000;
internal static UntypedInt aliasRatioRangeLow => 400000;
internal static UntypedInt aliasRatioRangeHigh => 4000000;
internal const float64 aliasRatioRange = /* float64(aliasRatioRangeHigh - aliasRatioRangeLow) */ 3.6e+06;
internal static UntypedFloat aliasRatioSmall => 0.99;
internal static UntypedFloat aliasRatioLarge => 0.10;
internal static UntypedFloat aliasRatioSlope => /* aliasRatioSmall - aliasRatioLarge */ 0.89;

internal static error errMaxNestingDepth;
internal static void initᴛerrMaxNestingDepth() { errMaxNestingDepth = fmt.Errorf("maximum nesting depth of %d exceeded: %w"u8, (nint)(defaultMaxNestingDepth), ErrYAML); }
internal static error errExcessiveAliasing;
internal static void initᴛerrExcessiveAliasing() { errExcessiveAliasing = fmt.Errorf("document contains excessive aliasing: %w"u8, ErrYAML); }

internal static float64 allowedAliasRatio(nint decodeCount) {
    switch (ᐧ) {
    case {} when decodeCount <= aliasRatioRangeLow: {
        return aliasRatioSmall;
    }
    case {} when decodeCount >= aliasRatioRangeHigh: {
        return aliasRatioLarge;
    }
    default: {
        return (float64)aliasRatioSmall - (float64)aliasRatioSlope * ((float64)(decodeCount - (nint)aliasRatioRangeLow) / aliasRatioRange);
    }}

}

partial struct yamlWalker {
    internal nint decodeCount;
    internal nint aliasCount;
    internal nint aliasDepth;
    internal map<ж<yaml.Node>, bool> aliases;
}

internal static ж<yamlWalker> newYAMLWalker() {
    return Ꮡ(new yamlWalker(aliases: new map<ж<yaml.Node>, bool>()));
}

internal static error account⁔(/*this*/ ref yamlWalker w) {
    w.decodeCount++;
    if (w.aliasDepth > 0) {
        w.aliasCount++;
    }

    if (w.aliasCount > aliasCountThreshold && w.decodeCount > decodeCountThreshold && ((allowedAliasRatio(w.decodeCount)) is var evalᴛ1 && (float64)w.aliasCount / (float64)w.decodeCount > evalᴛ1)) {
        return errExcessiveAliasing;
    }

    return default;
}

public static (json.RawMessage, error) YAMLToJSON(any value) {
    var (jm, err) = transformData(value, 0);
    if (err != nil) {
        return (default, err);
    }

    (var b, err) = Δjsonutils.WriteJSON(jm);

    return ((json.RawMessage)b, err);
}

public static (any, error) BytesToYAMLDoc(slice<byte> data) {
    ref var document = ref heap(new yaml.Node(), out var Ꮡdocument);
    var err = yaml.Unmarshal(data, Ꮡdocument); if (err != nil) {
        return (default, err);
    }
    if (document.Kind != yaml.DocumentNode || len(document.Content) != 1 || document.Content[0].Kind != yaml.MappingNode) {
        return (default, fmt.Errorf("only YAML documents that are objects are supported: %w"u8, ErrYAML));
    }
    return (Ꮡdocument, default);
}

internal static (any, error) node⁔(/*this*/ ж<yamlWalker> Ꮡw, ж<yaml.Node> Ꮡroot, nint depth) {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var root = ref Ꮡroot.DerefOrNull();

    if (depth > defaultMaxNestingDepth) {
        return (default, errMaxNestingDepth);
    }
    var err = w.account(); if (err != nil) {
        return (default, err);
    }

    switch (root.Kind) {
    case var ᴛ when ᴛ == yaml.DocumentNode: {
        return Ꮡw.document(Ꮡroot, depth);
    }
    case var ᴛ when ᴛ == yaml.SequenceNode: {
        return Ꮡw.sequence(Ꮡroot, depth);
    }
    case var ᴛ when ᴛ == yaml.MappingNode: {
        return Ꮡw.mapping(Ꮡroot, depth);
    }
    case var ᴛ when ᴛ == yaml.ScalarNode: {
        return yamlScalar(Ꮡroot);
    }
    case var ᴛ when ᴛ == yaml.AliasNode: {
        return Ꮡw.alias(Ꮡroot, depth);
    }
    default: {
        return (default, fmt.Errorf("unsupported YAML node type: %v: %w"u8, root.Kind, ErrYAML));
    }}

}

internal static (any, error) alias⁔(/*this*/ ж<yamlWalker> Ꮡw, ж<yaml.Node> Ꮡnode, nint depth) {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Alias == nil) {
        return (default, fmt.Errorf("invalid YAML alias node %q: %w"u8, node.Value, ErrYAML));
    }
    if (w.aliases[node.Alias]) {
        return (default, fmt.Errorf("anchor %q contains itself: %w"u8, node.Value, ErrYAML));
    }

    w.aliases[node.Alias] = true;
    w.aliasDepth++;
    var (@out, err) = Ꮡw.node(node.Alias, depth + 1);
    w.aliasDepth--;
    delete(w.aliases, node.Alias);

    return (@out, err);
}

internal static (any, error) document⁔(/*this*/ ж<yamlWalker> Ꮡw, ж<yaml.Node> Ꮡnode, nint depth) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (len(node.Content) != 1) {
        return (default, fmt.Errorf("unexpected YAML Document node content length: %d: %w"u8, len(node.Content), ErrYAML));
    }
    return Ꮡw.node(node.Content[0], depth + 1);
}

internal static (any, error) mapping⁔(/*this*/ ж<yamlWalker> Ꮡw, ж<yaml.Node> Ꮡnode, nint depth) {
    ref var node = ref Ꮡnode.DerefOrNull();

    const nint sensibleAllocDivider = 2;
    var m = new YAMLMapSlice(len(node.Content) / sensibleAllocDivider);

    var err = m.unmarshalYAML(Ꮡw, Ꮡnode, depth); if (err != nil) {
        return (default, err);
    }

    return (m, default);
}

internal static (any, error) sequence⁔(/*this*/ ж<yamlWalker> Ꮡw, ж<yaml.Node> Ꮡnode, nint depth) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var s = new slice<any>(0);

    foreach (var i in range(len(node.Content))) {
        var (v, err) = Ꮡw.node(node.Content[i], depth + 1);
        if (err != nil) {
            return (default, fmt.Errorf("unable to decode YAML sequence value: %w: %w"u8, err, ErrYAML));
        }
        s = append(s, v);
    }
    return (s, default);
}

internal static readonly @string yamlStringScalar = "tag:yaml.org,2002:str"u8;
internal static readonly @string yamlIntScalar = "tag:yaml.org,2002:int"u8;
internal static readonly @string yamlBoolScalar = "tag:yaml.org,2002:bool"u8;
internal static readonly @string yamlFloatScalar = "tag:yaml.org,2002:float"u8;
internal static readonly @string yamlTimestamp = "tag:yaml.org,2002:timestamp"u8;
internal static readonly @string yamlNull = "tag:yaml.org,2002:null"u8;

internal static (any, error) yamlScalar(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    var exprᴛ1 = node.LongTag();
    switch (ᐧ) {
    case {} when exprᴛ1 == yamlStringScalar: {
        return (node.Value, default);
    }
    case {} when exprᴛ1 == yamlBoolScalar: {
        var (b, err) = strconv.ParseBool(node.Value);
        if (err != nil) {
            return (default, fmt.Errorf("unable to process scalar node. Got %q. Expecting bool content: %w: %w"u8, node.Value, err, ErrYAML));
        }
        return (b, default);
    }
    case {} when exprᴛ1 == yamlIntScalar: {
        var (i, err) = strconv.ParseInt(node.Value, 10, 64);
        if (err != nil) {
            return (default, fmt.Errorf("unable to process scalar node. Got %q. Expecting integer content: %w: %w"u8, node.Value, err, ErrYAML));
        }
        return (i, default);
    }
    case {} when exprᴛ1 == yamlFloatScalar: {
        var (f, err) = strconv.ParseFloat(node.Value, 64);
        if (err != nil) {
            return (default, fmt.Errorf("unable to process scalar node. Got %q. Expecting float content: %w: %w"u8, node.Value, err, ErrYAML));
        }
        return (f, default);
    }
    case {} when exprᴛ1 == yamlTimestamp: {
        return (node.Value, default);
    }
    case {} when exprᴛ1 == yamlNull: {
        return (default, default);
    }
    default: {
        return (default, fmt.Errorf("YAML tag %q is not supported: %w"u8, node.LongTag(), ErrYAML));
    }}

}

internal static (@string, error) yamlStringScalarC(ж<yaml.Node> Ꮡnode) {
    ref var node = ref Ꮡnode.DerefOrNull();

    if (node.Kind != yaml.ScalarNode) {
        return ("", fmt.Errorf("expecting a string scalar but got %q: %w"u8, node.Kind, ErrYAML));
    }
    var exprᴛ1 = node.LongTag();
    switch (ᐧ) {
    case {} when exprᴛ1 == yamlStringScalar || exprᴛ1 == yamlIntScalar || exprᴛ1 == yamlFloatScalar: {
        return (node.Value, default);
    }
    default: {
        return ("", fmt.Errorf("YAML tag %q is not supported as map key: %w"u8, node.LongTag(), ErrYAML));
    }}

}

internal static (@string, error) format(any t) {
    switch (t.type()) {
    case @string k: {
        return (k, default);
    }
    case nuint k: {
        return (strconv.FormatUint((uint64)k, 10), default);
    }
    case uint8 k: {
        return (strconv.FormatUint((uint64)k, 10), default);
    }
    case uint16 k: {
        return (strconv.FormatUint((uint64)k, 10), default);
    }
    case uint32 k: {
        return (strconv.FormatUint((uint64)k, 10), default);
    }
    case uint64 k: {
        return (strconv.FormatUint(k, 10), default);
    }
    case nint k: {
        return (strconv.Itoa(k), default);
    }
    case int8 k: {
        return (strconv.FormatInt((int64)k, 10), default);
    }
    case int16 k: {
        return (strconv.FormatInt((int64)k, 10), default);
    }
    case int32 k: {
        return (strconv.FormatInt((int64)k, 10), default);
    }
    case int64 k: {
        return (strconv.FormatInt(k, 10), default);
    }
    default: {
        var k = t;
        return ("", fmt.Errorf("unexpected map key type, got: %T: %w"u8, k, ErrYAML));
    }}
}

internal static (any @out, error err) transformData(any input, nint depth) {
    error err = default;

    if (depth > defaultMaxNestingDepth) {
        return (default, errMaxNestingDepth);
    }

    switch (input.type()) {
    case yaml.Node inᴛ1: {
        ref var @in = ref heap(inᴛ1, out var Ꮡin);
        return newYAMLWalker().node(Ꮡin, depth);
    }
    case ж<yaml.Node> @in: {
        return newYAMLWalker().node(@in, depth);
    }
    case map<any, any> @in: {
        var o = new YAMLMapSlice(0, len(@in));
        foreach (var (ke, va) in @in) {
            YAMLMapItem nmi = default;
            (nmi.Key, err) = format(ke); if (err != nil) {
                return (default, err);
            }

            var (v, ert) = transformData(va, depth + 1);
            if (ert != nil) {
                return (default, ert);
            }
            nmi.Value = v;
            o = append(o, nmi);
        }
        return (o, default);
    }
    case slice<any> @in: {
        nint len1 = len(@in);
        var o = new slice<any>(len1);
        foreach (var i in range(len1)) {
            (o[i], err) = transformData(@in[i], depth + 1);
            if (err != nil) {
                return (default, err);
            }
        }
        return (o, default);
    }}
    return (input, default);
}

} // end yamlutils_package
